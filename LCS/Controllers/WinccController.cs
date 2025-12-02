using BLL;
using Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace LCS.Controllers
{
    /// <summary>
    /// 森林系统上位机，专属API
    /// </summary>
    public class WinccController : Controller
    {
        /// <summary>
        /// 上位机获取出库USN信息
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> GetOutboundUSN()
        {
            string IP = GetCallerIP();

            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();

            sysinterface sif = new sysinterface(); sif.operationip = IP; sif.caller = "Wincc"; sif.provider = "Forest"; sif.interfacename = "GetOutboundUSN"; sif.methodparameters = data; sif.result = "成功"; sif.starttime = DateTime.UtcNow;
            var sw = new Stopwatch();
            sw.Start();
            string resData = string.Empty;
            string resmsg = "OK";
            try
            {
                OutboundUSN outinfo = JsonConvert.DeserializeObject<OutboundUSN>(data);
                if (outinfo != null && !string.IsNullOrEmpty(outinfo.Area))
                {
                    outboundreturn outboundre = new OutboundReturnSqlBll().QueryOutboundReturnExp(new outboundreturn { cfd = outinfo.Area }).FirstOrDefault();
                    if (outboundre != null && !string.IsNullOrEmpty(outboundre.carriercode) && !string.IsNullOrEmpty(outboundre.tlist))
                    {
                        setconfig config = new SetConfigSqlBll().QuerySetConfigExp(new setconfig { outarea = outboundre.cfd }).FirstOrDefault();
                        if (config != null && !string.IsNullOrEmpty(config.deliverymethod) && config.deliverymethod != "HTTP")
                        {
                            resData = CallOther.Instance.BuildOutSendData(outboundre.carriercode, outboundre.tlist);
                        }
                        else { resmsg = "出库任务下发未配置HTTP"; }
                    }
                    else
                    {
                        resmsg = "无任务";
                    }
                }
                else
                {
                    resmsg = $"请求参数有误,Area=“{outinfo?.Area}”";
                    sif.result = "失败";
                }
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                sif.responsecontent = e.Message;
                sif.result = "失败";
            }
            finally
            {
                sw.Stop();
                sif.responsecontent = JsonConvert.SerializeObject(new { code = "200", msg = resmsg, data = resData });
                sif.timeconsuming = sw.ElapsedMilliseconds.ToString();
                await new SysInterfaceBll().AddInterface(sif);
            }
            return Json(new { code = "200", msg = resmsg, data = resData });

        }

        /// <summary>
        /// 接收到外箱检测结果后通知森林系统服务端
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> AnnounceWX()
        {
            string IP = GetCallerIP();

            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();

            sysinterface sif = new sysinterface(); sif.operationip = IP; sif.caller = "Wincc"; sif.provider = "Forest"; sif.interfacename = "AnnounceWX"; sif.methodparameters = data; sif.starttime = DateTime.UtcNow;
            var sw = new Stopwatch();
            sw.Start();
            sysoperationlog sotl = new sysoperationlog
            {
                operationusers = "系统",
                operationip = IP,
                operationmodel = "机台信息",
                operating = "外箱结果",
                operatingtime = DateTime.UtcNow
            };
            try
            {
                WXRES wx = JsonConvert.DeserializeObject<WXRES>(data);
                #region [原逻辑] PP站分配后，外箱NG修改最终坐标
                //if (!wx.wxres.ToUpper().Contains("OK"))
                //{
                //    #region 清空原分配数据
                //    Dictionary<string, object> dd = new Dictionary<string, object>(); dd.Add("boxcell", "");
                //    new USNSqlBll().UpdateUSNObj(dd, "usn", wx.usn);
                //    List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = wx.usn });
                //    string boxcell = string.Empty;
                //    foreach (var i1 in bcus)
                //    {
                //        boxcell = i1.boxcell;
                //        i1.usn = "";
                //        i1.isok = false;
                //        new BoxCellUsnSqlBll().UpdateBoxCellUsn(i1);
                //    }
                //    #endregion

                //    sotl.operating = "解析";
                //}
                #endregion

                #region [替换上述原逻辑] 查询usn的分配记录表，存入外箱结果
                string wxres = wx.wxres.ToUpper().Trim();
                List<string> res = SplitKey(wxres, '-');

                //将外箱结果写入usn分配记录表里
                usnallocationrecord uar = new UsnAllocationRecordSqlBll().QueryUsnAllocationRecordExp(new usnallocationrecord { usn = wx.usn.Trim() }).FirstOrDefault();
                if (uar != null)
                {
                    uar.wxres = wxres;

                    //外箱这个节点，必查一次EC站，更新EC过站数据，以防出现IT流程《重新指站》、《清流程之后重走流程》等情况，导致第一次EC过站，但是第二次EC过不了站无法察觉
                    //查询是否过EC
                    string str = CallOther.Instance.CheckRoute(wx.usn.Trim());
                    //将EC过站结果写入usn分配记录表里
                    //uar.isec = str;

                    switch (uar.status)
                    {
                        case "经过PP站":
                        case "经过EC站":
                            //将EC过站结果写入usn分配记录表里
                            uar.isec = str;
                            uar.status = "经过EC站";
                            break;
                        case "取机台完成":
                            //将EC过站结果写入usn分配记录表里
                            uar.isec = str;
                            break;
                        case "放机台完成":
                            break;
                    }
                    int i = new UsnAllocationRecordSqlBll().UpdateUsnAllocationRecord(uar);
                }
                #endregion
                sotl.operationlog = $"该usn:{wx.usn}的外箱结果: {wx.wxres}";
                sotl.result = "成功";
                sif.responsecontent = JsonConvert.SerializeObject(new { code = "200", msg = "OK" });
                sif.result = "成功";
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                sotl.operationlog = e.Message;
                sotl.result = "失败";
                sif.responsecontent = e.Message;
                sif.result = "失败";
            }
            finally
            {
                sw.Stop();
                sif.timeconsuming = sw.ElapsedMilliseconds.ToString();
                await new SysOperationLogBll().AddOperationLog(sotl);
                await new SysInterfaceBll().AddInterface(sif);
            }
            return Json(new { code = "200", msg = "OK" });
        }

        /// <summary>
        /// 扫码后，携带USN码询问森林系统放置码垛的坐标
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> AllocateBox()
        {
            string IP = GetCallerIP();

            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();
            sysinterface sif = new sysinterface(); sif.operationip = IP; sif.caller = "Wincc"; sif.provider = "Forest"; sif.interfacename = "AllocateBox"; sif.methodparameters = data; sif.starttime = DateTime.UtcNow;
            var sw = new Stopwatch();
            sw.Start();
            sysoperationlog sotl = new sysoperationlog
            {
                operationusers = "系统",
                operationip = IP,
                operationmodel = "机台信息",
                operating = "分配料框",
                operatingtime = DateTime.UtcNow
            };
            USNCoordinate uc = new USNCoordinate();
            try
            {
                AllocateBoxInfo abi = JsonConvert.DeserializeObject<AllocateBoxInfo>(data);
                uc.usn = abi.usn;

                #region [新逻辑] [已启用] 6/23上线
                //将EC过站结果写入usn分配记录表里
                usnallocationrecord uar = new UsnAllocationRecordSqlBll().QueryUsnAllocationRecordExp(new usnallocationrecord { usn = abi.usn.Trim() }).FirstOrDefault();
                if (uar != null)
                {
                    if (uar.status == "放机台完成")
                    {
                        if (!string.IsNullOrEmpty(uar.error)) uar.error += ",";
                        uar.error += "重复过站";
                        uc.coordinate = $"armng|{abi.usn}|0|0";
                    }
                    else
                    {
                        uar.wxisenable = abi.isenable;
                        uar.status = "取机台完成";
                        //new UsnAllocationRecordSqlBll().UpdateUsnAllocationRecord(uar);

                        //如果未查询过EC，就查询一次 || 如果已查询但是EC过站有问题，就再查一次
                        if (string.IsNullOrEmpty(uar.isec) || !uar.isec.Contains("OK"))
                        {
                            //查询是否过EC
                            string str = CallOther.Instance.CheckRoute(abi.usn);
                            //将EC过站结果写入usn分配记录表里
                            uar.isec = str;
                        }

                        //将usn的基础数据抓出做现场分配料框
                        usninfo ui = new USNSqlBll().QueryUSNExp(new usninfo { usn = abi.usn }).FirstOrDefault();
                        //PackingUsnInfo ptest1 = UiToPui(ui);
                        PackingUsnInfo ptest = UiToPui(ui);
                        if (ui == null)
                        {
                            uar.error = $"{abi.usn}核心数据未找到，请重新过PP站";
                            uc.coordinate = $"armng|{abi.usn}|0|0";
                        }
                        else if (ui.oversizeflag.Contains("Y"))
                        {
                            uar.error = "大机台";
                            uc.coordinate = $"armng|{abi.usn}|0|3";


                            #region 清空原分配数据
                            uar.coordinatebox = "";
                            uar.coordinateboxcell = "";
                            uar.coordinaterack = "";
                            uar.coordinaterackcell = "";

                            boxcellusn bb = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = abi.usn }).FirstOrDefault();
                            if (bb != null)
                            {
                                bb.usn = "";
                                bb.isok = false;
                                new BoxCellUsnSqlBll().UpdateBoxCellUsn(bb);

                                Dictionary<string, object> dd = new Dictionary<string, object>(); dd.Add("boxcell", "");
                                new USNSqlBll().UpdateUSNObj(dd, "usn", abi.usn);
                            }
                            #endregion
                        }
                        else if (ui.area.Contains("Exception"))
                        {
                            uar.error = "PP站区域NG";
                            uc.coordinate = $"armng|{abi.usn}|0|0";

                            #region 清空原分配数据
                            uar.coordinatebox = "";
                            uar.coordinateboxcell = "";
                            uar.coordinaterack = "";
                            uar.coordinaterackcell = "";

                            boxcellusn bb = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = abi.usn }).FirstOrDefault();
                            if (bb != null)
                            {
                                bb.usn = "";
                                bb.isok = false;
                                new BoxCellUsnSqlBll().UpdateBoxCellUsn(bb);

                                Dictionary<string, object> dd = new Dictionary<string, object>(); dd.Add("boxcell", "");
                                new USNSqlBll().UpdateUSNObj(dd, "usn", abi.usn);
                            }
                            #endregion
                        }
                        else if (ui.area.Contains("OOB"))
                        {
                            uar.error = "OOB机台";
                            uc.coordinate = $"armng|{abi.usn}|0|1";

                            #region 清空原分配数据
                            uar.coordinatebox = "";
                            uar.coordinateboxcell = "";
                            uar.coordinaterack = "";
                            uar.coordinaterackcell = "";

                            boxcellusn bb = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = abi.usn }).FirstOrDefault();
                            if (bb != null)
                            {
                                bb.usn = "";
                                bb.isok = false;
                                new BoxCellUsnSqlBll().UpdateBoxCellUsn(bb);

                                Dictionary<string, object> dd = new Dictionary<string, object>(); dd.Add("boxcell", "");
                                new USNSqlBll().UpdateUSNObj(dd, "usn", abi.usn);
                            }
                            #endregion
                        }
                        else if (!uar.isec.Contains("OK"))
                        {
                            uar.error = "EC站别有问题";
                            uc.coordinate = $"armng|{abi.usn}|0|2";


                            #region 清空原分配数据
                            uar.coordinatebox = "";
                            uar.coordinateboxcell = "";
                            uar.coordinaterack = "";
                            uar.coordinaterackcell = "";

                            boxcellusn bb = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = abi.usn }).FirstOrDefault();
                            if (bb != null)
                            {
                                bb.usn = "";
                                bb.isok = false;
                                new BoxCellUsnSqlBll().UpdateBoxCellUsn(bb);

                                Dictionary<string, object> dd = new Dictionary<string, object>(); dd.Add("boxcell", "");
                                new USNSqlBll().UpdateUSNObj(dd, "usn", abi.usn);
                            }
                            #endregion
                        }
                        else
                        {
                            if ((uar.wxres.Trim().Contains("OK") || abi.isenable != "Y") && uar.isec.Contains("OK"))
                            {
                                //usninfo test1 = new usninfo();
                                ////将usn的基础数据抓出做现场分配料框
                                //usninfo test = new USNSqlBll().QueryUSNExp(new usninfo { usn = abi.usn }).FirstOrDefault();

                                if (!string.IsNullOrEmpty(uar.coordinateboxcell))
                                {
                                    string cell = uar.coordinateboxcell.Substring(uar.coordinateboxcell.Length - 2);            //armip = System.Configuration.ConfigurationManager.AppSettings["armip"];
                                    string rackcell = uar.coordinaterackcell;

                                    uc.coordinate = $"arm|{uar.usn}|0|0|{rackcell}|{cell}";
                                }
                                else
                                {
                                    ////配置文件里的IP
                                    //List<configip> ciList = new ConfigIPSqlBll().QueryConfigIP();
                                    //configip lineip = ciList.Where(o => o.ipname == ptest1.Line).FirstOrDefault();
                                    //if (lineip == null) { lineip = new configip(); lineip.ip = "127.0.0.1"; lineip.port = 1111; }

                                    #region [新逻辑] 扫码枪传入数据后，实行最终分配料框
                                    if (ptest.Area != "Exception")       //分区为Exception的机台，将进行NG回流，不分配料框
                                    {
                                        List<usninfo> uiList = new USNSqlBll().QueryUSNObj("key", ptest.Key);

                                        #region 清空原分配数据
                                        if (false)
                                        {
                                            Dictionary<string, object> dd = new Dictionary<string, object>(); dd.Add("boxcell", ""); new USNSqlBll().UpdateUSNObj(dd, "usn", ptest.Usn);
                                            List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = ptest.Usn });
                                            foreach (var i1 in bcus)
                                            {
                                                i1.usn = "";
                                                i1.isok = false;
                                                int j = new BoxCellUsnSqlBll().UpdateBoxCellUsn(i1);
                                            }
                                        }
                                        #endregion

                                        //暂时性举措：OOB入NG回流线
                                        if (ptest.Area.Contains("OOB"))
                                        {
                                            uc.coordinate = $"armng|{ptest.Usn}|0|0";
                                            //await CallOther.Instance.SendArmWindows("分配料框", lineip.ip, $"armng|{ui.usn}|0|0", "OOB机台入NG回流线");
                                        }
                                        else
                                        {
                                            //分配料框
                                            string boxcell = await AllocationBox(ptest, uiList);
                                            if (!string.IsNullOrEmpty(boxcell))
                                            {
                                                //将分配好的料框储位，记录到usn里去
                                                Dictionary<string, object> dict = new Dictionary<string, object>(); dict.Add("boxcell", boxcell); new USNSqlBll().UpdateUSNObj(dict, "usn", ptest.Usn);
                                                //将该料框储位占用
                                                Dictionary<string, object> dic = new Dictionary<string, object>(); dic.Add("usn", ptest.Usn); dic.Add("isok", false); new BoxCellUsnSqlBll().UpdateBoxCellUsnObj(dic, "boxcell", boxcell);
                                                //Dictionary<string, object> dic = new Dictionary<string, object>(); dic.Add("usn", ui.usn); dic.Add("isok", false); new BoxCellUsnSqlBll().UpdateBoxCellUsnObj(dic, "boxcell", boxcell);

                                                string box = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { boxcell = boxcell }).Select(o => o.box).FirstOrDefault();
                                                boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = box }).FirstOrDefault();

                                                if (string.IsNullOrEmpty(brc.time))                 //分配料框储位后的该料框，如果time值为空就添加时间，做超时倒计时
                                                {
                                                    Dictionary<string, object> d = new Dictionary<string, object>();
                                                    d.Add("time", DateTime.Now.AddMinutes(60));     //增加30分钟 TODO:变量
                                                    new BoxRackCellSqlBll().UpdateBoxRackCellObj(d, "box", box);
                                                }
                                                string cell = boxcell.Substring(boxcell.Length - 2);            //armip = System.Configuration.ConfigurationManager.AppSettings["armip"];

                                                //将usn的分配数据，存入usn分配表
                                                uar.coordinateboxcell = boxcell;
                                                uar.coordinatebox = box;
                                                uar.coordinaterackcell = brc.rackcell;
                                                uar.coordinaterack = brc.rackcell.Substring(0, 6);//(brc.rackcell.Length - 2);

                                                uc.coordinate = $"arm|{ptest.Usn}|0|0|{brc.rackcell}|{cell}";
                                                //await CallOther.Instance.SendArmWindows("分配料框", lineip.ip, $"arm|{ui.usn}|0|0|{brc.rackcell}|{cell}");
                                                //await SendArmWindows(System.Configuration.ConfigurationManager.AppSettings[ui.Line], $"arm|{ui.Usn}|0|0|{brc.rackcell}|{cell}");
                                            }
                                            else
                                            {
                                                uc.coordinate = $"ignore|{ptest.Usn}|0|0";
                                                //await CallOther.Instance.SendArmWindows("分配料框", lineip.ip, $"armng|{ui.usn}|0|0", "(无料框可分配)");
                                                //await SendArmWindows(System.Configuration.ConfigurationManager.AppSettings[ui.Line], $"armng|{ui.Usn}|0|0", "(无料框可分配)");
                                            }
                                        }
                                    }
                                    else                               //分区为Exception的机台，将进行NG回流，不分配料框
                                    {
                                        //uar.error = $"区域为{ui.Area}";
                                        #region [原逻辑] 清空原分配数据
                                        //Dictionary<string, object> dd = new Dictionary<string, object>(); dd.Add("boxcell", ""); new USNSqlBll().UpdateUSNObj(dd, "usn", ui.Usn);
                                        //List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = ui.Usn });
                                        //foreach (var i1 in bcus)
                                        //{
                                        //    i1.usn = "";
                                        //    i1.isok = false;
                                        //    int j = new BoxCellUsnSqlBll().UpdateBoxCellUsn(i1);
                                        //}
                                        #endregion
                                        //await CallOther.Instance.SendArmWindows("分配料框", lineip.ip, $"armng|{ptest.Usn}|0|0");
                                        uc.coordinate = $"armng|{ptest.Usn}|0|0";
                                        //await SendArmWindows(System.Configuration.ConfigurationManager.AppSettings[ui.Line], $"armng|{ui.Usn}|0|0");
                                    }
                                    #endregion
                                }
                            }
                            else
                            {
                                uar.error = "外箱结果有问题";
                                uc.coordinate = $"armng|{abi.usn}|0|0";


                                #region 清空原分配数据
                                uar.coordinatebox = "";
                                uar.coordinateboxcell = "";
                                uar.coordinaterack = "";
                                uar.coordinaterackcell = "";

                                boxcellusn bb = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = abi.usn }).FirstOrDefault();
                                if (bb != null)
                                {
                                    bb.usn = "";
                                    bb.isok = false;
                                    new BoxCellUsnSqlBll().UpdateBoxCellUsn(bb);

                                    Dictionary<string, object> dd = new Dictionary<string, object>(); dd.Add("boxcell", "");
                                    new USNSqlBll().UpdateUSNObj(dd, "usn", abi.usn);
                                }
                                #endregion
                            }
                        }
                    }
                    int i = new UsnAllocationRecordSqlBll().UpdateUsnAllocationRecord(uar);
                    sotl.operationlog = $"{abi.usn}: {uc.coordinate}";
                    sotl.result = "成功";
                    sif.responsecontent = JsonConvert.SerializeObject(uc);
                    sif.result = "成功";
                }
                else
                {
                    sotl.operationlog = $"未为{abi.usn}建档，请重新过PP站";
                    sotl.result = "失败";
                    sif.result = "失败";
                    uc.coordinate = $"armng|{abi.usn}|0|0";
                    sif.responsecontent = JsonConvert.SerializeObject(uc);
                }
                #endregion

                #region [旧逻辑] [已注释] PP站分配
                //uc.usn = abi.usn;
                //bool isEC = str.Contains("OK") ? true : false;
                //if (isEC)
                //{
                //    boxcellusn bcu = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = uc.usn }).FirstOrDefault();
                //    if (bcu != null)
                //    {
                //        boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = bcu.box }).FirstOrDefault();
                //        if (brc != null)
                //        {
                //            string cell = bcu.boxcell.Substring(bcu.boxcell.Length - 2);
                //            uc.coordinate = $"arm|{abi.usn}|0|0|{brc.rackcell}|{cell}";
                //        }
                //        else
                //        {
                //            //日志:分配的料框找不到对应货架仓位
                //            await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "系统", operationip = "服务器", operationmodel = "机台信息", operating = "解析", operationlog = $"分配的料框{bcu.box}找不到对应货架仓位", result = "失败", operatingtime = DateTime.UtcNow });
                //            uc.coordinate = $"armng|{abi.usn}|0|0";

                //            #region [原逻辑] 清空原分配数据
                //            //Dictionary<string, object> dd = new Dictionary<string, object>(); dd.Add("boxcell", "");
                //            //new USNSqlBll().UpdateUSNObj(dd, "usn", abi.usn);
                //            //List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = abi.usn });
                //            //string boxcell = string.Empty;
                //            //foreach (var i1 in bcus)
                //            //{
                //            //    boxcell = i1.boxcell;
                //            //    i1.usn = "";
                //            //    i1.isok = false;
                //            //    new BoxCellUsnSqlBll().UpdateBoxCellUsn(i1);
                //            //}
                //            #endregion
                //        }
                //    }
                //    else
                //    {
                //        usninfo ui = new USNSqlBll().QueryUSNExp(new usninfo { usn = abi.usn }).FirstOrDefault();
                //        if (ui != null)
                //        {
                //            if (ui.area.Contains("OOB"))
                //            {
                //                //日志:OOB机台
                //                await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "系统", operationip = "服务器", operationmodel = "机台信息", operating = "解析", operationlog = $"该usn:{uc.usn}是OOB机台", result = "失败", operatingtime = DateTime.UtcNow });
                //                uc.coordinate = $"armng|{abi.usn}|0|0";
                //                //uc.coordinate = $"armng|{abi.usn}|0|1";
                //            }
                //            else
                //            {
                //                //日志:找不到分配的料框储位
                //                await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "系统", operationip = "服务器", operationmodel = "机台信息", operating = "解析", operationlog = $"该usn:{uc.usn}找不到分配的料框储位", result = "失败", operatingtime = DateTime.UtcNow });
                //                uc.coordinate = $"armng|{abi.usn}|0|0";
                //                //普通NG："armng|{abi.usn}|0|0";
                //                //OOB："armng|{abi.usn}|0|1";
                //                //EC未过："armng|{abi.usn}|0|2";
                //                //大机台："armng|{abi.usn}|0|3";
                //            }
                //        }
                //        else
                //        {
                //            //日志:找不到机台数据
                //            await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "系统", operationip = "服务器", operationmodel = "机台信息", operating = "解析", operationlog = $"该usn:{uc.usn}找不到机台数据", result = "失败", operatingtime = DateTime.UtcNow });
                //            uc.coordinate = $"armng|{abi.usn}|0|0";
                //        }

                //        #region [原逻辑] 清空原分配数据
                //        //Dictionary<string, object> dd = new Dictionary<string, object>(); dd.Add("boxcell", "");
                //        //new USNSqlBll().UpdateUSNObj(dd, "usn", abi.usn);
                //        //List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = abi.usn });
                //        //string boxcell = string.Empty;
                //        //foreach (var i1 in bcus)
                //        //{
                //        //    boxcell = i1.boxcell;
                //        //    i1.usn = "";
                //        //    i1.isok = false;
                //        //    new BoxCellUsnSqlBll().UpdateBoxCellUsn(i1);
                //        //}
                //        #endregion
                //    }
                //}
                //else
                //{
                //    //日志:未过EC站
                //    await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "系统", operationip = "服务器", operationmodel = "机台信息", operating = "解析", operationlog = $"该usn:{uc.usn}未过EC站,res:{str}", result = "失败", operatingtime = DateTime.UtcNow });
                //    uc.coordinate = $"armng|{abi.usn}|0|0";
                //    //uc.coordinate = $"armng|{abi.usn}|0|2";

                //    #region [原逻辑] 清空原分配数据
                //    Dictionary<string, object> dd = new Dictionary<string, object>(); dd.Add("boxcell", "");
                //    new USNSqlBll().UpdateUSNObj(dd, "usn", abi.usn);
                //    List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = abi.usn });
                //    string boxcell = string.Empty;
                //    foreach (var i1 in bcus)
                //    {
                //        boxcell = i1.boxcell;
                //        i1.usn = "";
                //        i1.isok = false;
                //        new BoxCellUsnSqlBll().UpdateBoxCellUsn(i1);
                //    }
                //    #endregion
                //}
                #endregion
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                sotl.operationlog = e.Message;
                sotl.result = "失败";
                uc.coordinate = $"armng|xxx|0|0";
                sif.result = "失败";
            }
            finally
            {
                sw.Stop();
                sif.timeconsuming = sw.ElapsedMilliseconds.ToString();
                sif.responsecontent = JsonConvert.SerializeObject(uc);
                await new SysOperationLogBll().AddOperationLog(sotl);
                await new SysInterfaceBll().AddInterface(sif);
            }
            return Json(uc);
        }


        /// <summary>
        /// [码垛] 分配料框 核心分配逻辑
        /// </summary>
        /// <param name="pui">等待分配料框的新机台</param>
        /// <param name="uiList">key值相同的usninfo</param>
        /// <param name="bcuList">全部的bcu</param>
        /// <param name="brcList">全部的brc</param>
        /// <returns></returns>
        public async Task<string> AllocationBox(PackingUsnInfo pui, List<usninfo> uiList)
        {
            List<boxcellusn> bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsn();
            List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();

            List<string> rackcells = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { area = pui.Line }).Select(o => o.rackcell).ToList();
            List<boxrackcell> brcs = brcList.Where(o => o.rackcell.Contains("M")).Where(o => o.isok == true).Where(o => rackcells.Contains(o.rackcell)).ToList();

            #region 对brc对象集合的 禁用状态修改 实行禁用，至此不允许对状态进行修改
            foreach (var brc in brcs)
            {
                int count = bcuList.Where(o => o.box == brc.box && string.IsNullOrEmpty(o.usn)).Count();
                if (count == 0)
                {
                    continue;
                }
                else
                {
                    brc.disable = true;
                }
            }
            new BoxRackCellSqlBll().UpdateBoxRackCellList(brcs);
            #endregion

            try
            {

                List<string> usnboxcell = new USNSqlBll().QueryUSN().Select(o => o.boxcell).ToList();
                //将USN信息传入进来，

                //[表usninfo] 查询area和key值条件对应的料框储位，获取到第一个list1
                //1、如果有相同的，就在list1内查询该USN的对应Key值（假如是UPN，就查询UPN的值），获得到第二个list2
                //1.1 在list2中查询到涉及到的料框储位信息，
                //1.1.1 [表boxcellusn] 在料框储位表里，根据以上储位信息，找出储位对应料框储位是否含有“USN为空”的储位，随机分配给USN。

                //2、如果没有相同的，查询空料框，取出第一个料框空储位，分配给USN

                //如果area是OOB，则将所有的OOB分配到一起

                //[表boxrackcell] 判断分配的料框是否有time，如果没有，就添加“超时限制”，如果有，不做操作
                //将最终分配的位置，做成对应关系return出去。

                List<string> bbs = brcs.Select(o => o.box).ToList();

                //先选--再锁--再选

                List<string> boxcells = bcuList.Where(o => bbs.Contains(o.box)).Select(o => o.boxcell).ToList();
                //寻找未入库的同key机台
                uiList = uiList.Where(o => boxcells.Contains(o.boxcell)).ToList();
                // 初始化为恒真条件（相当于无过滤）
                Func<usninfo, bool> filter = o => true;
                //仅一台，不判断key值
                if (pui.OnlyOneUsnFlag == "Y")
                {
                    //特殊料号放栈板区单独一起，非特殊料号放Carton区单独一起
                    var previousFilter = filter;
                    filter = o => previousFilter(o) && o.specialupnflag == pui.SpecialUpnFlag && o.onlyoneusnflag == pui.OnlyOneUsnFlag && o.area == pui.Area && o.storeloc == pui.StoreLoc && o.plant == pui.Plant;

                    // 查找同条件，且同值的既有记录
                    var matchedGroup = uiList.Where(filter).ToList();

                    // 获取关联的boxcell列表
                    List<string> existingBoxcells = matchedGroup.Select(u => u.boxcell).ToList();

                    // 查找可用的boxcell
                    if (existingBoxcells.Any())
                    {
                        //string availableCell;
                        foreach (var item in existingBoxcells)
                        {
                            if (!string.IsNullOrEmpty(item))
                            {
                                // 获取当前box名称（如b2）
                                var currentBox = bcuList.First(b => b.boxcell == item).box;

                                // 获取该box的所有储位（如boxcell5-8）
                                var boxCellsInGroup = bcuList
                                    .Where(b => b.box == currentBox && string.IsNullOrEmpty(b.usn))
                                    .Select(b => b.boxcell)
                                    .ToList();

                                // 找到第一个未使用的储位
                                var availableCell = boxCellsInGroup.FirstOrDefault(cell => !existingBoxcells.Contains(cell));
                                if (availableCell != null)
                                {
                                    var targetbox = bcuList.Where(o => o.boxcell == availableCell).Select(o => o.box).FirstOrDefault();
                                    boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = targetbox }).FirstOrDefault();
                                    if (brc != null && brc.isok)
                                    {
                                        return availableCell;
                                    }
                                }
                            }
                        }
                    }

                    return await AllocationBoxNew(pui, brcList, bcuList, existingBoxcells);
                }
                else
                {
                    // 解析key类型
                    List<string> keyList = SplitKey(pui.Key);
                    // 匹配条件：
                    if (uiList.Count > 0)
                    {
                        var previousFilter1 = filter;
                        filter = o => previousFilter1(o) && o.key == pui.Key && o.area == pui.Area && o.storeloc == pui.StoreLoc && o.plant == pui.Plant;

                        if (keyList.Contains("Mo", StringComparer.OrdinalIgnoreCase))
                        {
                            // 组合新条件
                            var previousFilter = filter;
                            filter = o => previousFilter(o) && o.mo == pui.Mo;
                        }
                        if (keyList.Contains("So", StringComparer.OrdinalIgnoreCase))
                        {
                            var previousFilter = filter;
                            filter = o => previousFilter(o) && o.so == pui.So;
                        }
                        if (keyList.Contains("Upn", StringComparer.OrdinalIgnoreCase))
                        {
                            var previousFilter = filter;
                            filter = o => previousFilter(o) && o.upn == pui.Upn;
                        }
                        if (keyList.Contains("BatchId", StringComparer.OrdinalIgnoreCase))
                        {
                            var previousFilter = filter;
                            filter = o => previousFilter(o) && o.batchid == pui.BatchId;
                        }
                        if (keyList.Contains("CartonId", StringComparer.OrdinalIgnoreCase))
                        {
                            var previousFilter = filter;
                            filter = o => previousFilter(o) && o.cartonid == pui.CartonId;
                        }
                        if (keyList.Contains("Line", StringComparer.OrdinalIgnoreCase))
                        {
                            var previousFilter = filter;
                            filter = o => previousFilter(o) && o.line == pui.Line;
                        }
                        if (keyList.Contains("ModelFamily", StringComparer.OrdinalIgnoreCase))
                        {
                            var previousFilter = filter;
                            filter = o => previousFilter(o) && o.modelfamily == pui.ModelFamily;
                        }
                        string s = filter.ToString();
                        Debug.WriteLine("filter.ToString()" + filter.ToString());
                        // 查找同key，且同值的既有记录
                        var matchedGroup = uiList.Where(filter).ToList();

                        // 获取关联的boxcell列表
                        var existingBoxcells = matchedGroup.Select(u => u.boxcell).ToList();

                        // 查找可用的boxcell
                        if (existingBoxcells.Any())
                        {
                            //string availableCell;
                            foreach (var item in existingBoxcells)
                            {
                                if (!string.IsNullOrEmpty(item))
                                {
                                    // 获取当前box名称（如b2）
                                    string currentBox = bcuList.First(b => b.boxcell == item).box;
                                    // 获取该box的所有储位（如boxcell5-8）
                                    var boxCellsInGroup = bcuList
                                        .Where(b => b.box == currentBox && string.IsNullOrEmpty(b.usn))
                                        .Select(b => b.boxcell)
                                        .ToList();
                                    // 找到第一个未使用的储位
                                    var availableCell = boxCellsInGroup.FirstOrDefault(cell => !existingBoxcells.Contains(cell));
                                    if (availableCell != null)
                                    {
                                        var targetbox = bcuList.Where(o => o.boxcell == availableCell).Select(o => o.box).FirstOrDefault();
                                        boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = targetbox }).FirstOrDefault();
                                        if (brc != null && brc.isok)
                                        {
                                            return availableCell;
                                        }
                                    }
                                }
                            }

                            return await AllocationBoxNew(pui, brcList, bcuList, existingBoxcells);
                        }
                        return await AllocationBoxNew(pui, brcList, bcuList, existingBoxcells);
                    }
                    else
                    {
                        return await AllocationBoxNew(pui, brcList, bcuList, usnboxcell);
                    }
                }
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                return "";
            }
            finally
            {
                #region 对brc对象集合的 禁用状态修改 解除禁用，至此将允许后续程序对状态进行修改
                foreach (var brc in brcs)
                {
                    brc.disable = false;
                }
                new BoxRackCellSqlBll().UpdateBoxRackCellList(brcs);
                #endregion
            }
        }

        /// <summary>
        /// 没有可用储位或新组 → 分配新box-随机料框
        /// </summary>
        /// <param name="ui"></param>
        /// <param name="brcList"></param>
        /// <param name="bcuList"></param>
        /// <param name="existingBoxcells"></param>
        /// <returns></returns>
        public async Task<string> AllocationBoxNew(PackingUsnInfo ui, List<boxrackcell> brcList, List<boxcellusn> bcuList, List<string> existingBoxcells)
        {
            // 没有可用储位或新组 → 分配新box-随机料框
            List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellObj("area", ui.Line);

            rcis.Sort(new RCIComparer());

            //rcis.OrderBy(item =>
            //{
            //    // 按列和行的顺序解码自定义排序键 M00005P610101
            //    string row = item.rackcell.Substring(9, 2); // 获取列（例如 "01", "02", "03"）
            //    string column = item.rackcell.Substring(11, 2);    // 获取行（例如 "01", "02", "03"）
            //    return (column, row); // 按行次序优先排序，再按列排序
            //});

            // 判断是否触发料框预警
            await BoxAlerts(brcList, bcuList, rcis);
            foreach (var i1 in rcis)
            {
                var boxs = brcList.Where(b => b.rackcell == i1.rackcell).Where(b => b.isok == true).Select(b => b.box).ToList();
                foreach (var box in boxs)
                {
                    var boxCellsInGroup = bcuList
                        .Where(b => b.box == box && string.IsNullOrEmpty(b.usn))
                        .Select(b => b.boxcell)
                        .ToList();
                    if (boxCellsInGroup.Count() < 4)
                    {
                        break;
                    }
                    // 找到第一个未使用的储位
                    var availableCell = boxCellsInGroup.FirstOrDefault(cell => !existingBoxcells.Contains(cell));
                    if (availableCell != null)
                    {
                        var targetbox = bcuList.Where(o => o.boxcell == availableCell).Select(o => o.box).FirstOrDefault();
                        boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = targetbox }).FirstOrDefault();
                        if (brc != null && brc.isok)
                        {
                            return availableCell;
                        }
                    }
                }
            }
            return "";
        }

        /// <summary>
        /// 料框预警
        /// </summary>
        /// <param name="brcList"></param>
        /// <param name="bcuList"></param>
        /// <param name="rciList"></param>
        /// <returns></returns>
        public async Task BoxAlerts(List<boxrackcell> brcList, List<boxcellusn> bcuList, List<rackcellinfo> rciList)
        {
            #region 分配新box前，判断剩余空料框是否足够，如果不足，立马触发任务 [2025/06/06 13:57 暂时关闭料框预警功能，原因：CTU跑不过来]
            ////多表联合查询
            //var query =
            //    from rackcell in brcList
            //    join boxcell in bcuList
            //    on rackcell.box equals boxcell.box
            //    where rciList.Select(o => o.rackcell).ToList().Contains(rackcell.rackcell)
            //    group new { rackcell, boxcell } by rackcell.box into g
            //    select new
            //    {
            //        Box = g.Key,
            //        IsEmpty = g.All(x => string.IsNullOrEmpty(x.boxcell.usn)),
            //        BoxCells = g.Select(x => x.boxcell),
            //        Count = g.Where(x => !string.IsNullOrEmpty(x.boxcell.usn)).ToList().Count,
            //        Time = g.Where(x => x.rackcell.box == g.Key).FirstOrDefault().rackcell.time,
            //        IsOK = g.Where(x => x.rackcell.box == g.Key).FirstOrDefault().rackcell.isok
            //    };

            ////料框预警，空框个数
            //var emptyBoxes = query
            //    .Where(x => x.IsEmpty)
            //    .Select(x => new
            //    {
            //        x.Box,
            //        x.BoxCells,
            //        x.Count
            //    }).ToList();
            ////数字从数据库里动态抓取
            //if (emptyBoxes.Count() < (4 + 1))
            //{

            //    var emptyBoxes1 = query
            //        .Where(x => !x.IsEmpty)
            //        .Select(x => new
            //        {
            //            x.Box,
            //            x.BoxCells,
            //            x.Count,
            //            x.Time,
            //            x.IsOK
            //        })
            //        .OrderBy(x => x.Time)
            //        .OrderByDescending(x => x.Count)
            //        .ToList();
            //    foreach (var item in emptyBoxes1)
            //    {
            //        boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = item.Box }).FirstOrDefault();
            //        rackcellinfo rci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell }).FirstOrDefault();
            //        if (rci == null)
            //        {
            //            //料框不在储位
            //            continue;
            //        }
            //        else
            //        {
            //            //任务已经触发
            //            if (rci.occupy == 1)
            //            {
            //                continue;
            //            }
            //        }
            //        //获取当前box对应的所有usn数据
            //        List<boxcellusn> bcus = bcuList.Where(o => o.box == item.Box).ToList();
            //        //判断是否存在（usn非空且实体机台未到位）
            //        var bs = bcus.Where(o => (!string.IsNullOrEmpty(o.usn) && o.isok == false));
            //        //若存在还在路上的机台，则跳过本次循环，寻找下一个预警料框
            //        if (bs.Count() > 0)
            //        {
            //            continue;
            //        }
            //        sysoperationlog sotl = new sysoperationlog
            //        {
            //            operationusers = "系统",
            //            operationip = "服务器",
            //            operationmodel = "料框预警",
            //            operating = "Close料框",
            //            operatingtime = DateTime.UtcNow
            //        };
            //        try
            //        {
            //            //List<boxrackcell> brcs = new BoxRackCellSqlBll().QueryBoxRackCellByTime();
            //            //if (brcs == null)
            //            //{
            //            //    sotl.operationlog = $"无可close的料框";
            //            //}
            //            //else
            //            //{
            //            //foreach (var item in brcs)
            //            //{
            //            //    item.box
            //            //}
            //            //sotl.operationlog = $"料框预警，close掉料框{brcs.First().box}";

            //            sotl.operationlog = $"料框预警，close掉料框{item.Box}";

            //            bool boo = await CallOther.Instance.AccessWMStoObtainLocation(bcus, brc);
            //            //}
            //            sotl.result = "成功";
            //            if (boo)
            //            {
            //                return;
            //            }
            //        }
            //        catch (Exception e)
            //        {
            //            sotl.result = $"失败: {e.Message}";
            //            await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            //        }
            //        finally
            //        {
            //            await new SysOperationLogBll().AddOperationLog(sotl);
            //        }
            //    }
            //}
            #endregion
        }

        // 自定义排序器
        public class RCIComparer : IComparer<rackcellinfo>
        {
            public int Compare(rackcellinfo x, rackcellinfo y)
            {
                string colX = x.rackcell.Substring(9, 2);
                string rowX = x.rackcell.Substring(11, 2);
                string colY = y.rackcell.Substring(9, 2);
                string rowY = y.rackcell.Substring(11, 2);

                // 先比较行号 (rowX vs rowY)
                int rowComparison = rowX.CompareTo(rowY);
                if (rowComparison != 0)
                    return rowComparison;

                // 如果行号相同，则比较列号 (colX vs colY)
                return colX.CompareTo(colY);
            }
        }
        /// <summary>
        /// 手臂挑机台
        /// 20250821-13:43 updat 
        /// 20250828-15:45 updat 
        /// 20251104-10:22 updat 进close列表
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> Arm()
        {
            string IP = GetCallerIP();

            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();
            var sw = new Stopwatch();
            string Result = string.Empty; string Message = string.Empty;

            //List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();
            //List<boxcellusn> bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsn();
            sw.Start();
            sysinterface sif = new sysinterface(); sif.operationip = IP; sif.caller = "上位机"; sif.provider = "Forest"; sif.interfacename = "Arm"; sif.methodparameters = data; sif.starttime = DateTime.UtcNow;
            UsnInfo usn = JsonConvert.DeserializeObject<UsnInfo>(data);

            //出库码板相机发起比对结果
            if (!string.IsNullOrEmpty(usn.barcode))
            {
                //查询是否出库任务比对结果
                if (usn.usn == usn.barcode)
                {

                    Result = "SUCCESS";
                    Message = "已收到";
                }
                else if (usn.barcode == "NG")
                {
                    //外箱检测结果NG，清空分配位置，走回流
                    sysoperationlog log = new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "USN比对", operating = "USN比对", operationlog = $"外箱传入NG结果(非OK全部NG回流): usn:{usn.usn}", operatingtime = DateTime.UtcNow };

                    int i = 0; int j = 0;
                    try
                    {
                        #region 清空原分配数据
                        Dictionary<string, object> dd = new Dictionary<string, object>(); dd.Add("boxcell", "");
                        i = new USNSqlBll().UpdateUSNObj(dd, "usn", usn.usn);
                        List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = usn.usn });
                        string boxcell = string.Empty;
                        foreach (var i1 in bcus)
                        {
                            boxcell = i1.boxcell;
                            i1.usn = "";
                            i1.isok = false;
                            j = new BoxCellUsnSqlBll().UpdateBoxCellUsn(i1);
                        }
                        #endregion
                        log.operationlog = $"外箱NG取消分配料框成功:{usn.usn}-{boxcell}";
                        log.result = "成功";
                    }
                    catch (Exception e)
                    {
                        await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                        log.operationlog = $"外箱NG取消分配料框失败: {e.Message}";
                        log.result = "失败";
                    }
                    finally
                    {
                        await new SysOperationLogBll().AddOperationLog(log);
                    }
                    Result = "SUCCESS";
                    Message = "已收到";
                }
                else
                {
                    sysoperationlog log = new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "USN比对", operating = "USN比对", operationlog = $"usn:{usn.usn},barcode:{usn.barcode}", operatingtime = DateTime.UtcNow };

                    await new SysOperationLogBll().AddOperationLog(log);
                    Result = "SUCCESS";
                    Message = "已收到";
                }
            }
            //手臂发起挑机台完成
            else
            {
                //查询是否出库任务中的usn
                outboundreturn or = new OutboundReturnSqlBll().QueryOutboundReturnFuzzy(new outboundreturn { tlist = usn.usn }).FirstOrDefault();
                //outboundsingletask obst = new OutboundSingleTaskSqlBll().QueryOutboundSingleTaskFuzzy(new outboundsingletask { tlist = usn.usn }).FirstOrDefault();
                //查询是否理货中的usn
                outwarehouse ow = new OutWarehouseSqlBll().QueryOutWarehouseFuzzy(new outwarehouse { tlist = usn.usn }).FirstOrDefault();

                if (or != null)
                {
                    if (string.IsNullOrEmpty(or.tlistlog))
                    {
                        or.tlistlog = "";
                    }
                    //相同的usn传入不处理
                    if (or.tlistlog.Contains(usn.usn))
                    {

                    }
                    else
                    {
                        or.count = or.count - 1; or.tlistlog += $",{usn.usn}"; new OutboundReturnSqlBll().UpdateOutboundReturn(or);
                        if (usn.usn != "test")
                        {
                            //通知WMS出库USN
                            bool boo = await CallOther.Instance.AGVTransferOutForPackAndTicketGI(or.ittaskcode, new List<string> { usn.usn }, or.cfd, usn.PackMachineNo);
                            if (boo)
                            {
                                usninfo ui = new USNSqlBll().QueryUSNExp(new usninfo { usn = usn.usn }).FirstOrDefault();
                                new USNSqlBll().DeleteUSN(ui);

                                usnallocationrecord uar = new UsnAllocationRecordSqlBll().QueryUsnAllocationRecordExp(new usnallocationrecord { usn = usn.usn }).FirstOrDefault();
                                new UsnAllocationRecordSqlBll().DeleteUsnAllocationRecord(uar);
                            }
                            //await CallOther.Instance.AGVTransferOutForPack(new List<string> { usn.usn }, usn.PackMachineNo);
                        }
                        #region 自动出库完成, 清除usn, 释放出来boxcell
                        int i = 0; int j = 0;
                        Dictionary<string, object> dd = new Dictionary<string, object>(); dd.Add("boxcell", "已出");
                        i = new USNSqlBll().UpdateUSNObj(dd, "usn", usn.usn);
                        List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = usn.usn });
                        foreach (var i1 in bcus)
                        {
                            i1.usn = "";
                            i1.isok = false;
                            j = new BoxCellUsnSqlBll().UpdateBoxCellUsn(i1);
                        }
                        #endregion

                        if (or.count == 0)//出库完成
                        {
                            if (or.carriertype == "rack")
                            {
                                pointinfo startpoint = new PointSqlBll().QueryPointExp(new pointinfo { rack = or.carriercode }).FirstOrDefault();
                                taskrelationship trs = new TaskRelationshipSqlBll().QueryTaskRelationshipFuzzy(new taskrelationship { ittaskcode = or.ittaskcode, carriercode = or.carriercode }).LastOrDefault();

                                AGVRequestEntity are = new AGVRequestEntity();
                                are.taskType = "MOVEAGV";
                                are.targetRoute = new List<PositionCodePathNew>();
                                PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "SITE", code = startpoint.usercallcode };
                                PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "SITE", code = trs.startpoint };
                                are.targetRoute.Add(pcpn0);
                                are.targetRoute.Add(pcpn1);
                                are.extra = new Model.Extra();
                                are.extra.carrierInfo = new List<CarrierInfo>();
                                CarrierInfo ci = new CarrierInfo { carrierCode = or.carriercode };
                                are.extra.carrierInfo.Add(ci);
                                TaskCode tc = new TaskCode { };
                                AGVResEntity res = await new RCSBll().CreateTaskNew(are);
                                tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                                if (res.errorCode == "0")
                                {
                                    ///待修改--ittasktype
                                    await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = "MoveOutTask回库", ittasktype = trs.ittasktype == "MOVE" ? "PalletPacking" : trs.ittasktype, tasktype = are.taskType, startpoint = pcpn0.code, endpoint = pcpn1.code, isreturn = "N", taskstatus = "任务已创建", isdone = "未完成", carriertype = "rack", carriercode = or.carriercode, starttime = DateTime.UtcNow });
                                    await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "回库任务", operating = "出库后剩余触发回库", operationlog = $"货架{or.carriercode}回库任务: 从{startpoint.usercallcode}到{trs.startpoint}, 任务单号为: {tc.robotTaskCode}", result = "成功", operatingtime = DateTime.UtcNow });
                                }
                                else
                                {
                                    await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "回库任务", operating = "出库后剩余触发回库", operationlog = $"货架{or.carriercode}回库任务执行失败:{res.message}", result = "失败", operatingtime = DateTime.UtcNow });
                                }

                                //判断出库货架box没有usn的rackcell，让其状态变为无机台可用状态
                                List<pointinfo> pis = new PointSqlBll().QueryPoint().Where(o => o.area == "ManualPackingAndTicket" || o.area == "AutoPacking1" || o.area == "CTNPacking" || o.area == "ManualTicket").ToList();
                                List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();
                                foreach (var pi in pis)
                                {
                                    if (!string.IsNullOrEmpty(pi.rack))
                                    {
                                        List<string> rackcells = brcList.Where(o => o.rackcell.Contains(pi.rack)).Select(o => o.rackcell).ToList();
                                        List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCell();
                                        List<rackcellinfo> rcis = rciList.Where(o => rackcells.Contains(o.rackcell)).ToList();
                                        foreach (var item in rcis)
                                        {
                                            string box = brcList.Where(o => o.rackcell == item.rackcell).Select(o => o.box).FirstOrDefault();
                                            List<boxcellusn> bcusss = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = box });
                                            int count = bcusss.Where(o => !string.IsNullOrEmpty(o.usn)).Count();
                                            if (count == 0)
                                            {
                                                item.status = 2;
                                                new RackCellSqlBll().UpdateRackCell(item);
                                            }
                                        }
                                    }
                                }
                            }
                            else if (or.carriertype == "box")
                            {
                                boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = or.carriercode }).FirstOrDefault();
                                if (brc == null || string.IsNullOrEmpty(brc.rackcell))
                                {
                                    await new SysOperationLogBll().AddOperationLog(new sysoperationlog
                                    { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库回库", operating = "出库完成处理", operationlog = $"任务{or.ittaskcode}料框{or.carriercode}, 未找到所在仓位", result = "失败", operatingtime = DateTime.UtcNow });
                                }
                                else
                                {
                                    //判断出库货架box没有usn的rackcell，让其状态变为无机台可用状态
                                    List<boxcellusn> bbs = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = brc.box });
                                    rackcellinfo rackcell = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell }).FirstOrDefault();
                                    if (rackcell != null && !string.IsNullOrEmpty(rackcell.rackcell) && bbs != null && bbs.Count > 0)
                                    {
                                        int count = bbs.Where(o => !string.IsNullOrEmpty(o.usn)).Count();
                                        if (count == 0)//不回库
                                        {
                                            rackcell.status = 2;
                                            rackcell.occupy = 2;
                                            new RackCellSqlBll().UpdateRackCell(rackcell);
                                        }
                                        else //回库
                                        {
                                            List<boxcellusn> returnusn = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = brc.box });
                                            string usnNames = string.Join(",", returnusn.Select(p => p.usn));
                                            await CallOther.Instance.SaveCloseBoxQueues("NewCtuTask_Back", or.cfd, brc.box, 1, usnNames, returnusn.Where(o => !String.IsNullOrEmpty(o.usn)).ToList().Count, JsonConvert.SerializeObject(returnusn));
                                            #region close料框 2025.11.3废弃旧逻辑
                                            //await CallOther.Instance.AccessWMStoObtainLocation(bbs, brc, cfd: "NewCtuTask_Out");
                                            #endregion
                                        }
                                    }
                                    else
                                    {
                                        await new SysOperationLogBll().AddOperationLog(new sysoperationlog
                                        { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "回库任务", operating = "出库完成处理", operationlog = $"任务{or.ittaskcode}料框{or.carriercode}, 未找到料框所在储位/料框信息", result = "失败", operatingtime = DateTime.UtcNow });

                                    }
                                }
                            }
                            new OutboundReturnSqlBll().DeleteOutboundReturn(or);
                        }
                    }
                }
                else if (ow != null)     //理货，走理货完成逻辑
                {
                    if (ow.robottaskcode.Contains("理货"))
                    {
                        ////查询USN对应的boxcell数据，此时主要使用boxcell对应的box
                        //boxcellusn bcu = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = usn.usn }).FirstOrDefault();

                        ////usn到位信号
                        //bcu.isok = true; new BoxCellUsnSqlBll().UpdateBoxCellUsn(bcu);

                        tallyresult tr = new TallyResultSqlBll().QueryTallyResultExp(new tallyresult { usn = usn.usn }).FirstOrDefault();
                        if (tr != null)
                        {
                            Dictionary<string, object> dicttrold = new Dictionary<string, object>();
                            dicttrold.Add("usn", "");
                            int trold = new BoxCellUsnSqlBll().UpdateBoxCellUsnObj(dicttrold, "boxcell", tr.oldboxcell);

                            Dictionary<string, object> dicttrnew = new Dictionary<string, object>();
                            dicttrnew.Add("usn", tr.usn);
                            dicttrnew.Add("isok", true);
                            int trnew = new BoxCellUsnSqlBll().UpdateBoxCellUsnObj(dicttrnew, "boxcell", tr.newboxcell);

                            Dictionary<string, object> dicttrusn = new Dictionary<string, object>();
                            dicttrusn.Add("boxcell", tr.newboxcell);
                            int l = new USNSqlBll().UpdateUSNObj(dicttrusn, "usn", tr.usn);

                            #region 判断理货货架box没有usn的rackcell，让其状态变为无机台可用状态
                            string box = tr.oldboxcell.Substring(0, 6);
                            //查询非空usn
                            List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = box }).Where(o => !string.IsNullOrEmpty(o.usn)).ToList();
                            //如果非空usn数量=0
                            if (bcus.Count() == 0)
                            {
                                //则判断这是个空框,则更改对应位置的有无状态
                                rackcellinfo rci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = tr.oldrackcell }).FirstOrDefault();
                                if (rci != null)
                                {
                                    rci.status = 2;
                                    new RackCellSqlBll().UpdateRackCell(rci);
                                }
                            }
                            #endregion

                            new TallyResultSqlBll().DeleteTallyResult(tr);
                        }

                        //相同的usn传入不处理
                        if (ow.isdone.Contains(usn.usn)) { }
                        else
                        {
                            ow.count = ow.count - 1; ow.isdone += $",{usn.usn}";
                            new OutWarehouseSqlBll().UpdateOutWarehouse(ow);
                        }
                        if (ow.count == 0)//理货完成
                        {
                            string[] sArray = ow.tlist.Split(',');
                            List<string> usnList = sArray.ToList();
                            List<boxcellusn> bcuss = new BoxCellUsnSqlBll().QueryBoxCellUsnExpUsnList(usnList);
                            var bcus = bcuss.GroupBy(o => o.box).ToList();
                            bool boo = await CallOther.Instance.AccessWMStoMoveRack(bcuss, "Tally", "Tally", "Tally");
                            if (boo)
                            {
                                List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();
                                foreach (var bb in bcus)
                                {

                                    boxrackcell brc = brcList.Where(o => o.box == bb.Key).FirstOrDefault();
                                    rackcellinfo rci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell }).FirstOrDefault();
                                    List<boxcellusn> bbs = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = brc.box });

                                    string usnNames = string.Join(",", bbs.Select(p => p.usn));
                                    await CallOther.Instance.SaveCloseBoxQueues("NewCtuTask_Tally", rci.device, brc.box, 1, usnNames, bbs.Where(o => !String.IsNullOrEmpty(o.usn)).ToList().Count, JsonConvert.SerializeObject(bbs));
                                    #region close料框 2025.11.3废弃旧逻辑
                                    //await CallOther.Instance.AccessWMStoObtainLocation(bbs, brc, cfd: "NewCtuTask_Tally", line: rci.device);
                                    #endregion
                                }

                                new OutWarehouseSqlBll().DeleteOutWarehouse(ow);
                            }
                            else
                            {
                                string box = string.Empty;
                                foreach (var bb in bcus)
                                {
                                    if (!string.IsNullOrEmpty(box)) box += ",";
                                    box += bb.Key;
                                }
                                await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "系统", operationip = "服务器", operationmodel = "理货自动Moverack过账", operating = "MoveRack", operationlog = $"{box}: MoveRack失败，后续操作暂停", result = "失败", operatingtime = DateTime.UtcNow });
                            }
                        }
                        int i = new OutWarehouseSqlBll().UpdateOutWarehouse(ow);
                    }
                }
                else//非理货，走close料框逻辑
                {
                    usnallocationrecord uar = new UsnAllocationRecordSqlBll().QueryUsnAllocationRecordExp(new usnallocationrecord { usn = usn.usn.Trim() }).FirstOrDefault();
                    if (uar != null)
                    {
                        uar.status = "放机台完成";
                        new UsnAllocationRecordSqlBll().UpdateUsnAllocationRecord(uar);
                    }

                    #region [手臂挑料完成，记录一次]
                    usninfo lastusn = new USNSqlBll().QueryUSNExp(new usninfo { usn = usn.usn }).FirstOrDefault();
                    CallOther.Instance.RecordBoxAvailability(lastusn.line);
                    #endregion

                    #region [新逻辑] 卡4任务触发(满5任务判断)
                    if (true)
                    {
                        rackcellinfo rrci = new rackcellinfo();
                        //查询USN对应的boxcell数据，此时主要使用boxcell对应的box
                        boxcellusn bcu = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = usn.usn }).FirstOrDefault();

                        if (bcu != null)
                        {
                            bcu.isok = true;
                            new BoxCellUsnSqlBll().UpdateBoxCellUsn(bcu);

                            //查询对应box里的所有boxcell数据
                            List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = bcu.box });

                            //查询对应box里的rackcell数据
                            List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();
                            boxrackcell brc = brcList.Where(o => o.box == bcu.box).FirstOrDefault();
                            if (brc != null)
                            {
                                rrci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell }).FirstOrDefault();
                                if (lastusn.area.Contains("OOB"))     //OOB入SFCS，自行入库，后将结果通知SFCS
                                {
                                    string oList = string.Empty;
                                    //查询usn是否是最后一台，如果是，直接结框(逻辑错误，要将onlyone排除在外)
                                    var isValidCase = lastusn.lastusnflag == "Y" && lastusn.onlyoneusnflag == "N";
                                    //判断所有boxcell数据里，分配了USN的boxcell的数量(满4结框)
                                    var count = bcus.Where(b => !string.IsNullOrEmpty(b.usn) && b.isok).Count();
                                    if (isValidCase || count == 4)
                                    {
                                        sysoperationlog log = new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "构建OOB成对任务", operatingtime = DateTime.UtcNow };
                                        //初始点位
                                        rackcellinfo rci0 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell, occupy = 2 }).FirstOrDefault();
                                        //目标点位
                                        rackcellinfo rci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { area = lastusn.area, status = 2, occupy = 2 }).FirstOrDefault();
                                        //起点料框
                                        string box0 = brc.box;
                                        //目标料框
                                        string box = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci.rackcell }).Select(o => o.box).FirstOrDefault();
                                        if (string.IsNullOrEmpty(box0))
                                        {
                                            log.operationlog = $"OOB任务当前box: {bcu.box} 无对应的rackcell, 请检查"; log.result = "失败";
                                        }
                                        else if (rci0 == null)
                                        {
                                            log.operationlog = $"OOB任务当前box: {bcu.box} 对应的rackcell: {brc.rackcell}被任务占用, 请检查"; log.result = "失败";
                                        }
                                        else if (rci == null)
                                        {
                                            log.operationlog = $"OOB任务目标点位为空，可能rackcell: {lastusn.area} 无空闲且安全的点位"; log.result = "失败";
                                        }
                                        else if (string.IsNullOrEmpty(box))
                                        {
                                            log.operationlog = $"OOB任务请检查初始化数据: {rci.rackcell}货架仓位对应的box料框编号为空"; log.result = "失败";
                                        }
                                        else
                                        {
                                            //占用起点、终点位
                                            List<rackcellinfo> rss = new List<rackcellinfo>();
                                            rci0.occupy = 1; rss.Add(rci0);
                                            rci.occupy = 1; rss.Add(rci);
                                            new RackCellSqlBll().UpdateRackCellList(rss);

                                            brc.isok = false; new BoxRackCellSqlBll().UpdateBoxRackCell(brc);

                                            string usnNames = string.Join(",", bcus.Select(p => p.usn));
                                            await CallOther.Instance.SaveCloseBoxQueues("NewCtuTask_OOB", "OOB", bcus.FirstOrDefault().box, 1, usnNames, bcus.Where(o => !String.IsNullOrEmpty(o.usn)).ToList().Count, JsonConvert.SerializeObject(bcus));
                                            #region 2025.11.3废弃旧逻辑
                                            //string taskcodea = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                                            //string ittaskcodea = "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                                            //await CallOther.Instance.AddTaskQueues(new taskqueues
                                            //{
                                            //    taskcode = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                                            //    tasktype = "FACTUPufAde",
                                            //    usercallcodepath = JsonConvert.SerializeObject(new List<PositionCodePathNew>()),
                                            //    startpoint = rci0.usercallcode,
                                            //    endpoint = rci.usercallcode,
                                            //    cfd = "NewCtuTask_OOB",
                                            //    line = "",
                                            //    carriercode = brc.box,
                                            //    ittaskcode = ittaskcodea,
                                            //    ittasktype = "OOBCTU",
                                            //    flag = "N",
                                            //    priority = 1,
                                            //    starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                                            //}); 
                                            //await CallOther.Instance.AddOutTask(new outtaskinfo
                                            //{
                                            //    subtaskid = taskcodea,
                                            //    ittaskcode = ittaskcodea,
                                            //    tasktype = "IN",
                                            //    ittasktype = "OOBCTU",
                                            //    carriertype = "box",
                                            //    carriercode = brc.box,
                                            //    line = "OOB",
                                            //    starttime = DateTime.UtcNow.AddHours(8),
                                            //    system = "Forest",
                                            //    taskusninfo = "",
                                            //    usnscount = 0,
                                            //    priority = 1,
                                            //    subtaskinfo = ""
                                            //});
                                            #endregion

                                            //await CallOther.Instance.CreatePairedTasks(rci0, rci, "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), "OOBCTU", box0, box, brc);
                                            log.operationlog = $"任务构建执行完成"; log.result = "成功";
                                        }

                                        await new SysOperationLogBll().AddOperationLog(log);
                                    }
                                }
                                else//非OOB入WMS，询问WMS入库区哪个货架
                                {
                                    //查询usn是否是最后一台，如果是，直接结框(逻辑错误，要将onlyone排除在外)
                                    var isValidCase = lastusn.lastusnflag == "Y" && lastusn.onlyoneusnflag == "N";
                                    //判断所有boxcell数据里，是否包含为空的usn
                                    var count = bcus.Where(b => !string.IsNullOrEmpty(b.usn) && b.isok).Count();
                                    if (isValidCase || count == 4)
                                    {
                                        string line = rrci != null ? rrci.device : "";
                                        string usnNames = string.Join(",", bcus.Select(p => p.usn));
                                        #region [新逻辑] [CTU新调度] 先存待Close
                                        await CallOther.Instance.SaveCloseBoxQueues("NewCtuTask_In", line, bcus.FirstOrDefault().box, 1, usnNames, bcus.Where(o => !String.IsNullOrEmpty(o.usn)).ToList().Count, JsonConvert.SerializeObject(bcus));
                                        #endregion
                                    }
                                }
                            }
                        }
                    }
                    #endregion
                }
                Result = "SUCCESS"; Message = "已收到";
            }

            sw.Stop();
            sif.responsecontent = Json(new { Result = Result, Message = Message }).Data.ToString(); sif.result = "成功";
            sif.timeconsuming = sw.ElapsedMilliseconds.ToString();

            await new SysInterfaceBll().AddInterface(sif);
            return Json(new
            {
                CallerIP = IP,

                Result = Result,
                Message = Message
            }, JsonRequestBehavior.AllowGet);
        }

        public PackingUsnInfo UiToPui(usninfo test)
        {
            PackingUsnInfo ptest = new PackingUsnInfo
            {
                locationInfoForWMS = test.forwms,
                Plant = test.plant,
                Usn = test.usn,
                So = test.so,
                Motype = test.motype,
                StoreLoc = test.storeloc,
                Upn = test.upn,
                BatchId = test.batchid,
                Mcid = test.mcid,
                Area = test.area,
                Key = test.key,
                LastUsnFlag = test.lastusnflag,
                OnlyOneUsnFlag = test.onlyoneusnflag,
                PackingSlip = test.packingslip,
                PackingType = test.packingtype,
                CartonId = test.cartonid,
                UsnQtyByCarton = test.usnqtybycarton,
                QtyPer = test.qtyper,
                SpecialUpnFlag = test.specialupnflag,
                Line = test.line,
                Mo = test.mo,
                ModelFamily = test.modelfamily,
                OverSizeFlag = ""
            };
            return ptest;
        }


        public List<string> SplitKey(string key, char f = '|')
        {
            List<string> result = key.Split(new[] { f }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => s.Trim())
                        .Where(s => !string.IsNullOrEmpty(s))
                        .ToList();
            return result;
        }

        /// <summary>
        /// 获取调用方IP
        /// </summary>
        /// <returns></returns>
        public string GetCallerIP()
        {
            string ipAddress;
            if (System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null)
            {
                ipAddress = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            }
            else if (System.Web.HttpContext.Current.Request.UserHostAddress.Length > 0)
            {
                ipAddress = System.Web.HttpContext.Current.Request.UserHostAddress;
            }
            else
            {
                ipAddress = "无法获取";
            }

            return ipAddress;
        }
    }

    public class WXRES
    {
        /// <summary>
        /// 机台序列号
        /// </summary>
        public string usn { get; set; }
        /// <summary>
        /// 外箱检测结果
        /// </summary>
        public string wxres { get; set; }
    }

    public class AllocateBoxInfo
    {
        /// <summary>
        /// 场景
        /// </summary>
        public string scene { get; set; }
        /// <summary>
        /// 机台序列号
        /// </summary>
        public string usn { get; set; }
        /// <summary>
        /// 上位机是否启用
        /// </summary>
        public string isuse { get; set; }
        /// <summary>
        /// 外箱检测机是否启用
        /// </summary>
        public string isenable { get; set; }
    }

    public class USNCoordinate
    {
        /// <summary>
        /// 机台序列号
        /// </summary>
        public string usn { get; set; }
        /// <summary>
        /// 坐标
        /// </summary>
        public string coordinate { get; set; }
    }
    public class OutboundUSN
    {
        /// <summary>
        /// 出库区域
        /// </summary>
        [JsonProperty("Area")]
        public string Area { get; set; }
    }
}