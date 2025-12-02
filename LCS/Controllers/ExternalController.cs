using BLL;
using Model;
using Newtonsoft.Json;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace LCS.Controllers
{
    public class ExternalController : Controller
    {

        /// <summary>
        /// 检查料框数据
        /// </summary>
        public void aaaaaaa(string line = "DA5")
        {
            //根据 线别 寻找后段码垛 货架仓位list
            List<string> rackcells = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { area = line }).Select(o => o.rackcell).ToList();
            //根据上述 货架仓位list 寻找对应的 料框list
            List<string> boxs = new BoxRackCellSqlBll().QueryBoxRackCellExpListr(rackcells).Select(o => o.box).ToList();
            //根据上述 料框list 寻找对应的 boxcellusn对象集合
            List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExpBoxList(boxs);

            int zero = 0, one = 0, two = 0, three = 0, four = 0, one_three = 0, nullbox = 0;

            var box = bcus.GroupBy(o => o.box).Select(b => new { box = b.Key, usncount = b.Count(o => !string.IsNullOrEmpty(o.usn)) });
            var bbs = box.GroupBy(o => o.usncount);
            foreach (var item in bbs)
            {
                if (item.Key == 0) zero = item.Count();
                if (item.Key == 1) one = item.Count();
                if (item.Key == 2) two = item.Count();
                if (item.Key == 3) three = item.Count();
                if (item.Key == 4) four = item.Count();
            }
            one_three = one + two + three;
            nullbox = boxs.Count - zero - one_three - four;
        }

        public async Task<JsonResult> CheckRoute()
        {
            #region 抓取使用者身份及IP
            string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; // 处理代理转发
            if (string.IsNullOrWhiteSpace(ip))
            {
                ip = Request.UserHostAddress; // 直接获取客户端IP
            }
            sysuser su = Session["LoggedInUser"] as sysuser;
            if (su == null) su = new sysuser() { accountnumber = "Forest" };
            #endregion
            //string IP = GetCallerIP();

            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();
            CheckRouteResult crr = new CheckRouteResult();
            sysinterface sif = new sysinterface(); sif.operationip = ip; sif.caller = "上位机"; sif.provider = "Forest"; sif.interfacename = "CheckRoute"; sif.methodparameters = data; sif.starttime = DateTime.UtcNow;
            var sw = new Stopwatch();
            sw.Start();
            try
            {
                CheckRouteInfo cri = JsonConvert.DeserializeObject<CheckRouteInfo>(data);
                cri.stagecode = string.IsNullOrEmpty(cri.stagecode) ? "SN" : cri.stagecode;
                string str = CallOther.Instance.CheckRoute(cri.usn, cri.stagecode);

                await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "forest", operationip = ip, operationmodel = "CheckRoute", operating = $"CheckRoute-{cri.stagecode}", operationlog = cri.usn + ":" + str, result = "成功", operatingtime = DateTime.UtcNow });

                crr.usn = cri.usn;
                crr.result = str.Contains("OK") ? "OK" : "NG";
                sif.responsecontent = JsonConvert.SerializeObject(crr);
                sif.result = "成功";

                if (!str.Contains("OK"))
                {
                    #region 清空原分配数据
                    Dictionary<string, object> dd = new Dictionary<string, object>(); dd.Add("boxcell", "");
                    new USNSqlBll().UpdateUSNObj(dd, "usn", cri.usn);
                    List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = cri.usn });
                    string boxcell = string.Empty;
                    foreach (var i1 in bcus)
                    {
                        boxcell = i1.boxcell;
                        i1.usn = "";
                        i1.isok = false;
                        new BoxCellUsnSqlBll().UpdateBoxCellUsn(i1);
                    }
                    #endregion
                }
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                sif.responsecontent = "" + e.Message;
                sif.result = "失败";
            }
            finally
            {
                sw.Stop();
                sif.timeconsuming = sw.ElapsedMilliseconds.ToString();
                await new SysInterfaceBll().AddInterface(sif);
            }
            return Json(crr);
        }

        /// <summary>
        /// [手动close料框] LMS通知森林系统Close料框
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> CloseBox(string line)
        {
            string res = string.Empty;
            try
            {
                if (string.IsNullOrEmpty(line))
                {
                    res = "line不能为空";
                }
                else
                {
                    #region [新逻辑] [CTU新调度] 
                    //判断是否满5
                    List<closeboxqueues> cbqs = new CloseBoxQueuesSqlBll().QueryCloseBoxQueuesExp(new closeboxqueues { line = line, flag = "N" });
                    List<closeboxqueues> allbox = cbqs.Select(o => new closeboxqueues { id = o.id, box = o.box, flag = "Y", line = o.line }).ToList();
                    new CloseBoxQueuesSqlBll().UpdateCloseBoxQueuesList(allbox);
                    List<boxcellusn> bcuss = new BoxCellUsnSqlBll().QueryBoxCellUsn();
                    List<boxrackcell> brcss = new BoxRackCellSqlBll().QueryBoxRackCell();

                    foreach (var cbq in allbox)
                    {
                        //查询对应box里的所有boxcell数据
                        List<boxcellusn> boxcellusns = bcuss.Where(o => o.box == cbq.box).ToList();
                        boxrackcell boxrackcell = brcss.Where(o => o.box == cbq.box).FirstOrDefault();
                        if (boxrackcell != null)
                        {
                            //直接close
                            bool boo = await CallOther.Instance.AccessWMStoObtainLocation(boxcellusns, boxrackcell, line: line);
                            //bool boo = await CallOther.Instance.AccessWMStoCloseBox(boxcellusns, boxrackcell);
                            if (boo)
                            {
                                new CloseBoxQueuesSqlBll().DeleteCloseBoxQueues(cbq);
                                res += "box:" + cbq.box + ". ";
                            }
                            else
                            {
                                cbq.flag = "N";
                                new CloseBoxQueuesSqlBll().UpdateCloseBoxQueues(cbq);
                            }
                        }
                    }
                    #endregion
                }
            }
            catch (Exception e)
            {
            }

            return Json(new
            {
                code = 0,
                data = res
            }, JsonRequestBehavior.AllowGet);
        }

        public async Task<JsonResult> ClearNullBoxUsn()
        {
            string IP = GetCallerIP();

            string res = string.Empty;
            try
            {
                //获取当前时间
                DateTime now = DateTime.Now;
                DateTime recordTime = new DateTime();
                List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCellByTime();
                foreach (var item in brcList)//brcList为数据库boxrackcell数据
                {
                    if (
                        DateTime.TryParseExact(item.time, "yyyy-MM-dd HH:mm:ss.f", CultureInfo.InvariantCulture, DateTimeStyles.None, out recordTime)
                        ||
                        DateTime.TryParseExact(item.time, "yyyy-MM-dd HH:mm:ss.ff", CultureInfo.InvariantCulture, DateTimeStyles.None, out recordTime)
                        ||
                        DateTime.TryParseExact(item.time, "yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture, DateTimeStyles.None, out recordTime)
                        ||
                        DateTime.TryParseExact(item.time, "yyyy-MM-dd HH:mm:ss.ffff", CultureInfo.InvariantCulture, DateTimeStyles.None, out recordTime)
                        ||
                        DateTime.TryParseExact(item.time, "yyyy-MM-dd HH:mm:ss.fffff", CultureInfo.InvariantCulture, DateTimeStyles.None, out recordTime)
                        ||
                        DateTime.TryParseExact(item.time, "yyyy-MM-dd HH:mm:ss.ffffff", CultureInfo.InvariantCulture, DateTimeStyles.None, out recordTime)
                        ||
                        DateTime.TryParseExact(item.time, "yyyy-MM-dd HH:mm:ss.fffffff", CultureInfo.InvariantCulture, DateTimeStyles.None, out recordTime)
                        )
                    {
                        // 计算时间差
                        TimeSpan difference = now - recordTime;

                        // 检查是否大于0，大于0，即满足超时条件
                        if (difference.TotalMinutes > 0)
                        {
                            //查询对应box里的所有boxcell数据
                            List<boxcellusn> bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = item.box });
                            if (bcuList.Count() > 0)
                            {
                                #region  查找usn不为空，且未到位的usn数据，并将其清空
                                List<string> usns = bcuList.Where(o => !string.IsNullOrEmpty(o.usn) && o.isok == false).Select(o => o.usn).ToList();
                                if (usns.Count > 0)
                                {
                                    foreach (var usn in usns)
                                    {
                                        sysoperationlog log = new sysoperationlog { operationusers = "Forest", operationip = IP, operationmodel = "手动作业", operating = "手动取消分配料框", operatingtime = DateTime.UtcNow };

                                        int i = 0; int j = 0;
                                        try
                                        {
                                            #region 清空原分配数据
                                            Dictionary<string, object> dd = new Dictionary<string, object>(); dd.Add("boxcell", "");
                                            i = new USNSqlBll().UpdateUSNObj(dd, "usn", usn);
                                            List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = usn });
                                            string boxcell = string.Empty;
                                            foreach (var i1 in bcus)
                                            {
                                                boxcell = i1.boxcell;
                                                i1.usn = "";
                                                i1.isok = false;
                                                j = new BoxCellUsnSqlBll().UpdateBoxCellUsn(i1);
                                            }
                                            log.operationlog = $"料框超时手动取消分配料框成功:{usn}-{boxcell}";
                                            log.result = "成功";
                                            #endregion
                                        }
                                        catch (Exception e)
                                        {
                                            await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                                            log.operationlog = $"料框超时手动取消分配料框失败: {e.Message}";
                                            log.result = "失败";
                                        }
                                        finally
                                        {
                                            await new SysOperationLogBll().AddOperationLog(log);
                                        }
                                    }
                                }
                                #endregion

                                #region [已注释] 料框超时发车逻辑
                                //bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = item.box });
                                //usninfo ui = new USNSqlBll().QueryUSNExp(new usninfo { usn = bcuList.FirstOrDefault().usn }).FirstOrDefault();
                                //boxcellusn bcu = bcuList.Where(o => !string.IsNullOrEmpty(o.usn)).FirstOrDefault();
                                //if (bcu != null)
                                //{
                                //    usninfo ui = new USNSqlBll().QueryUSNExp(new usninfo { usn = bcu.usn }).FirstOrDefault();
                                //    if (ui != null)
                                //    {
                                //        if (ui.area.Contains("OOB"))
                                //        {
                                //            sysoperationlog log = new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "构建OOB成对任务", operatingtime = DateTime.UtcNow };
                                //            //初始点位
                                //            rackcellinfo rci0 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = item.rackcell, occupy = 2 }).FirstOrDefault();
                                //            //目标点位
                                //            rackcellinfo rci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { area = ui.area, status = 2, occupy = 2 }).FirstOrDefault();
                                //            //起点料框
                                //            string box0 = item.box;
                                //            //目标料框
                                //            string box1 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci.rackcell }).Select(o => o.box).FirstOrDefault();
                                //            if (string.IsNullOrEmpty(box0))
                                //            {
                                //                log.operationlog = $"OOB任务当前box: {item.box} 无对应的rackcell, 请检查"; log.result = "失败";
                                //            }
                                //            else if (rci0 == null)
                                //            {
                                //                log.operationlog = $"OOB任务当前box: {item.box} 对应的rackcell: {item.rackcell}被任务占用, 请检查"; log.result = "失败";
                                //            }
                                //            else if (rci == null)
                                //            {
                                //                log.operationlog = $"OOB任务目标点位为空，可能rackcell: {ui.area} 无空闲且安全的点位"; log.result = "失败";
                                //            }
                                //            else if (string.IsNullOrEmpty(box1))
                                //            {
                                //                log.operationlog = $"OOB任务请检查初始化数据: {rci.rackcell}货架仓位对应的box料框编号为空"; log.result = "失败";
                                //            }
                                //            else
                                //            {
                                //                Dictionary<string, object> dict = new Dictionary<string, object>();
                                //                dict.Add("occupy", 1);
                                //                new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci.rackcell);
                                //                new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci0.rackcell);

                                //                //await CallOther.Instance.CreateSingleTasks(rci0, rci, "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), box0, box1, brc, "OOBCTU");
                                //                //log.operationlog = $"任务构建（单任务）执行完成"; log.result = "成功";

                                //                await CallOther.Instance.CreatePairedTasks(rci0, rci, "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), "OOBCTU", box0, box1, item);
                                //                log.operationlog = $"OOB任务构建执行完成"; log.result = "成功";
                                //            }

                                //            await new SysOperationLogBll().AddOperationLog(log);
                                //        }
                                //        else
                                //        {
                                //            await CallOther.Instance.AccessWMStoObtainLocation(bcuList, item);
                                //        }
                                //    }
                                //}
                                #endregion
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
            }

            return Json(new
            {
                code = 0,
                data = res
            }, JsonRequestBehavior.AllowGet);
        }
        public string test1111(configip ci, string content)
        {
            string res = string.Empty;
            if (CallOther.Instance.clients.ContainsKey(ci.ip + ":" + ci.port))
            {
                res = Socket_Client1.Send(ci, CallOther.Instance.clients[ci.ip + ":" + ci.port], content);

                if (string.IsNullOrEmpty(res))
                {
                    res = test1111(ci, content);
                }
            }
            else
            {
                new Socket_Client1().ConnectInit(ci.ip, ci.port, out Socket ss);
                CallOther.Instance.clients.Add(ci.ip + ":" + ci.port, ss);

                res = Socket_Client1.Send(ci, CallOther.Instance.clients[ci.ip + ":" + ci.port], content);

                if (string.IsNullOrEmpty(res))
                {
                    res = test1111(ci, content);
                }
            }
            return res;
        }

        /// <summary>
        /// [自动码垛入库] For码垛码垛机自动放料入料框，SFCS抛送机台基本资讯和分区结果给森林系统
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> SyncPackingUsnInfo()
        {
            string Result = string.Empty; string Message = string.Empty;
            sysinterface sif = new sysinterface();
            PackingUsnInfo pui = new PackingUsnInfo();
            var sw = new Stopwatch();
            string data = string.Empty;


            //配置文件里的IP
            List<configip> ciList = new ConfigIPSqlBll().QueryConfigIP();

            try
            {
                var stream = new System.IO.StreamReader(Request.InputStream);
                data = stream.ReadToEnd();
                string IP = GetCallerIP(); sif.operationip = IP; sif.caller = "SFCS"; sif.provider = "Forest"; sif.interfacename = "SyncPackingUsnInfo"; sif.methodparameters = data; sif.starttime = DateTime.UtcNow;

                sw.Start();

                pui = JsonConvert.DeserializeObject<PackingUsnInfo>(data);
                configip lineip = ciList.Where(o => o.ipname == pui.Line).FirstOrDefault();
                if (lineip == null) { lineip = new configip(); lineip.ip = "127.0.0.1"; lineip.port = 1111; }


            }
            catch (Exception e)
            {
                Result = "FAIL";
                Message = $"解析数据失败,{e.Message}"; sif.result = "失败";
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });

            }
            finally
            {
                try
                {
                    if (pui != null)
                    {
                        usninfo ui = new USNSqlBll().QueryUSNExp(new usninfo { usn = pui.Usn }).FirstOrDefault();
                        int i = 0;
                        if (ui != null)
                        {
                            Dictionary<string, object> di = new Dictionary<string, object>();
                            di.Add("so", pui.So);
                            di.Add("motype", pui.Motype);
                            di.Add("storeloc", pui.StoreLoc);
                            di.Add("upn", pui.Upn);
                            di.Add("batchid", pui.BatchId);
                            di.Add("mcid", pui.Mcid);
                            di.Add("area", pui.Area);
                            di.Add("key", pui.Key);
                            di.Add("lastusnflag", pui.LastUsnFlag);
                            di.Add("onlyoneusnflag", pui.OnlyOneUsnFlag);
                            di.Add("packingslip", pui.PackingSlip);
                            di.Add("packingtype", pui.PackingType);
                            di.Add("cartonid", pui.CartonId);
                            di.Add("usnqtybycarton", pui.UsnQtyByCarton);
                            di.Add("qtyper", pui.QtyPer);
                            di.Add("specialupnflag", pui.SpecialUpnFlag);
                            di.Add("line", pui.Line);
                            di.Add("mo", pui.Mo);
                            di.Add("modelfamily", pui.ModelFamily);
                            di.Add("plant", pui.Plant);
                            di.Add("forwms", JsonConvert.SerializeObject(pui.locationInfoForWMS));
                            di.Add("oversizeflag", JsonConvert.SerializeObject(pui.OverSizeFlag));
                            i = new USNSqlBll().UpdateUSNObj(di, "usn", pui.Usn);
                        }
                        else
                        {
                            i = await new USNSqlBll().AddUSN(
                                new usninfo
                                {
                                    usn = pui.Usn,
                                    so = pui.So,
                                    motype = pui.Motype,
                                    storeloc = pui.StoreLoc,
                                    upn = pui.Upn,
                                    batchid = pui.BatchId,
                                    mcid = pui.Mcid,
                                    area = pui.Area,
                                    key = pui.Key,
                                    lastusnflag = pui.LastUsnFlag,
                                    onlyoneusnflag = pui.OnlyOneUsnFlag,
                                    packingslip = pui.PackingSlip,
                                    packingtype = pui.PackingType,
                                    cartonid = pui.CartonId,
                                    usnqtybycarton = pui.UsnQtyByCarton,
                                    qtyper = pui.QtyPer,
                                    specialupnflag = pui.SpecialUpnFlag,
                                    line = pui.Line,
                                    mo = pui.Mo,
                                    modelfamily = pui.ModelFamily,
                                    plant = pui.Plant,
                                    forwms = JsonConvert.SerializeObject(pui.locationInfoForWMS),
                                    oversizeflag = JsonConvert.SerializeObject(pui.OverSizeFlag)
                                }
                            );
                        }
                        if (i == 1)
                        {
                            Result = "SUCCESS";
                            Message = $"执行成功，更新{i}条数据";
                        }
                        else
                        {
                            Result = "FAIL";
                            Message = "数据更新失败，请再传一次";
                        }

                        #region [原逻辑] PP站传入数据后，森林系统直接分配料框
                        //if (pui.Area != "Exception")       //分区为Exception的机台，将进行NG回流，不分配料框
                        //{
                        //    List<usninfo> uiList = new USNSqlBll().QueryUSNObj("key", pui.Key);
                        //    List<boxcellusn> bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsn();

                        //    List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();
                        //    #region 清空原分配数据
                        //    Dictionary<string, object> dd = new Dictionary<string, object>(); dd.Add("boxcell", ""); new USNSqlBll().UpdateUSNObj(dd, "usn", pui.Usn);
                        //    List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = pui.Usn });
                        //    foreach (var i1 in bcus)
                        //    {
                        //        i1.usn = "";
                        //        i1.isok = false;
                        //        int j = new BoxCellUsnSqlBll().UpdateBoxCellUsn(i1);
                        //    }
                        //    #endregion

                        //    //暂时性举措：OOB入NG回流线
                        //    if (pui.Area.Contains("OOB"))
                        //    {
                        //        //await CallOther.Instance.SendArmWindows("分配料框", lineip.ip, $"armng|{pui.Usn}|0|0", "OOB机台入NG回流线");
                        //    }
                        //    else
                        //    {
                        //        //分配料框
                        //        string boxcell = await AllocationBox(pui, uiList, bcuList, brcList);
                        //        if (!string.IsNullOrEmpty(boxcell))
                        //        {
                        //            Dictionary<string, object> dict = new Dictionary<string, object>(); dict.Add("boxcell", boxcell); new USNSqlBll().UpdateUSNObj(dict, "usn", pui.Usn);
                        //            Dictionary<string, object> dic = new Dictionary<string, object>(); dic.Add("usn", pui.Usn); dic.Add("isok", false); new BoxCellUsnSqlBll().UpdateBoxCellUsnObj(dic, "boxcell", boxcell);

                        //            string box = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { boxcell = boxcell }).Select(o => o.box).FirstOrDefault();
                        //            boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = box }).FirstOrDefault();
                        //            if (string.IsNullOrEmpty(brc.time))                 //分配料框储位后的该料框，如果time值为空就添加时间，做超时倒计时
                        //            {
                        //                Dictionary<string, object> d = new Dictionary<string, object>();
                        //                d.Add("time", DateTime.Now.AddMinutes(30));     //增加30分钟
                        //                new BoxRackCellSqlBll().UpdateBoxRackCellObj(d, "box", box);
                        //            }
                        //            string cell = boxcell.Substring(boxcell.Length - 2);            //armip = System.Configuration.ConfigurationManager.AppSettings["armip"];

                        //            //await CallOther.Instance.SendArmWindows("分配料框", lineip.ip, $"arm|{pui.Usn}|0|0|{brc.rackcell}|{cell}");
                        //            //await SendArmWindows(System.Configuration.ConfigurationManager.AppSettings[pui.Line], $"arm|{pui.Usn}|0|0|{brc.rackcell}|{cell}");
                        //        }
                        //        else
                        //        {
                        //            //await CallOther.Instance.SendArmWindows("分配料框", lineip.ip, $"armng|{pui.Usn}|0|0", "(无料框可分配)");
                        //            //await SendArmWindows(System.Configuration.ConfigurationManager.AppSettings[pui.Line], $"armng|{pui.Usn}|0|0", "(无料框可分配)");
                        //        }
                        //    }
                        //}
                        //else                               //分区为Exception的机台，将进行NG回流，不分配料框
                        //{
                        //    #region 清空原分配数据
                        //    Dictionary<string, object> dd = new Dictionary<string, object>(); dd.Add("boxcell", ""); new USNSqlBll().UpdateUSNObj(dd, "usn", pui.Usn);
                        //    List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = pui.Usn });
                        //    foreach (var i1 in bcus)
                        //    {
                        //        i1.usn = "";
                        //        i1.isok = false;
                        //        int j = new BoxCellUsnSqlBll().UpdateBoxCellUsn(i1);
                        //    }
                        //    #endregion
                        //    //await CallOther.Instance.SendArmWindows("分配料框", lineip.ip, $"armng|{pui.Usn}|00|00");
                        //    //await SendArmWindows(System.Configuration.ConfigurationManager.AppSettings[pui.Line], $"armng|{pui.Usn}|00|00");
                        //}
                        #endregion

                        #region [新逻辑] [替换上述原逻辑] 将usn存入数据库后，暂不分配，将usn建档，等待后续外箱判定及EC站判定
                        usnallocationrecord uar = new UsnAllocationRecordSqlBll().QueryUsnAllocationRecordExp(new usnallocationrecord { usn = pui.Usn }).FirstOrDefault();
                        if (uar == null)
                        {
                            await new UsnAllocationRecordSqlBll().AddUsnAllocationRecord(new usnallocationrecord
                            {
                                usn = pui.Usn,
                                coordinaterack = "",
                                coordinaterackcell = "",
                                coordinatebox = "",
                                coordinateboxcell = "",
                                wxres = "",
                                isec = "",
                                status = "经过PP站",
                                error = ""
                            });
                        }
                        #endregion
                    }
                    else
                    {
                        Result = "FAIL";
                        Message = $"解析数据失败,请检查双方接口:{data}";
                    }
                    sif.result = "成功";
                }
                catch (Exception e)
                {
                    Result = "FAIL";
                    Message = $"解析数据失败,{e.Message}"; sif.result = "失败";
                    await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                }
                finally
                {
                    sw?.Stop();
                    sif.timeconsuming = sw.ElapsedMilliseconds.ToString();

                    sif.responsecontent = Json(new { Result = Result, Message = Message }).Data.ToString();
                    await new SysInterfaceBll().AddInterface(sif);
                }
            }
            return Json(new
            {
                Result = Result,
                Message = Message
            }, JsonRequestBehavior.AllowGet);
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
        /// [码垛] 分配料框 核心分配逻辑
        /// </summary>
        /// <param name="pui">等待分配料框的新机台</param>
        /// <param name="uiList">key值相同的usninfo</param>
        /// <param name="bcuList"></param>
        /// <param name="brcList"></param>
        /// <returns></returns>
        public async Task<string> AllocationBox(PackingUsnInfo pui, List<usninfo> uiList, List<boxcellusn> bcuList, List<boxrackcell> brcList)
        {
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
                List<string> rackcells = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { area = pui.Line }).Select(o => o.rackcell).ToList();
                List<boxrackcell> brcs = brcList.Where(o => o.rackcell.Contains("M")).Where(o => o.isok == true).Where(o => rackcells.Contains(o.rackcell)).ToList();

                brcs = brcs.Select(o => new boxrackcell
                {
                    id = o.id,
                    box = o.box,
                    rackcell = o.rackcell,
                    time = o.time,
                    isok = o.isok,
                    disable = true
                }).ToList();
                new BoxRackCellSqlBll().UpdateBoxRackCellList(brcs);

                List<string> bbs = brcs.Select(o => o.box).ToList();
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
                    //// 没有可用储位或新组 → 分配新box-随机料框
                    //List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellObj("area", pui.Line);
                    //// 判断是否触发料框预警
                    //await BoxAlerts(brcList, bcuList, rcis);
                    //foreach (var i1 in rcis)
                    //{
                    //    var boxs = brcList.Where(b => b.rackcell == i1.rackcell).Select(b => b.box).ToList();
                    //    foreach (var box in boxs)
                    //    {
                    //        var boxCellsInGroup = bcuList
                    //            .Where(b => b.box == box && string.IsNullOrEmpty(b.usn))
                    //            .Select(b => b.boxcell)
                    //            .ToList();
                    //        if (boxCellsInGroup.Count() < 4)
                    //        {
                    //            break;
                    //        }
                    //        // 找到第一个未使用的储位
                    //        var availableCell = boxCellsInGroup.FirstOrDefault(cell => !existingBoxcells.Contains(cell));
                    //        if (availableCell != null)
                    //        {
                    //            return availableCell;
                    //        }
                    //    }
                    //}
                    //return "";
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
                                        return availableCell;
                                    }
                                }
                            }

                            return await AllocationBoxNew(pui, brcList, bcuList, existingBoxcells);
                            //// 没有可用储位或新组 → 分配新box-随机料框
                            //List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellObj("area", pui.Line);
                            //// 判断是否触发料框预警
                            //await BoxAlerts(brcList, bcuList, rcis);
                            //foreach (var i1 in rcis)
                            //{
                            //    var boxs = brcList.Where(b => b.rackcell == i1.rackcell).Select(b => b.box).ToList();
                            //    foreach (var box in boxs)
                            //    {
                            //        var boxCellsInGroup = bcuList
                            //            .Where(b => b.box == box && b.usn == null)
                            //            .Select(b => b.boxcell)
                            //            .ToList();
                            //        if (boxCellsInGroup.Count() < 4)
                            //        {
                            //            break;
                            //        }
                            //        // 找到第一个未使用的储位
                            //        var availableCell = boxCellsInGroup.FirstOrDefault(cell => !existingBoxcells.Contains(cell));
                            //        if (availableCell != null)
                            //        {
                            //            return availableCell;
                            //        }
                            //    }
                            //}
                        }
                        return await AllocationBoxNew(pui, brcList, bcuList, existingBoxcells);
                        //// 没有可用储位或新组 → 分配新box-随机料框
                        //List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCellObj("area", pui.Line);
                        //// 判断是否触发料框预警
                        //await BoxAlerts(brcList, bcuList, rciList);
                        //foreach (var item in rciList)
                        //{
                        //    var boxs = brcList.Where(b => b.rackcell == item.rackcell).Select(b => b.box).ToList();
                        //    foreach (var box in boxs)
                        //    {
                        //        var boxCellsInGroup = bcuList
                        //            .Where(b => b.box == box && string.IsNullOrEmpty(b.usn))
                        //            .Select(b => b.boxcell)
                        //            .ToList();
                        //        if (boxCellsInGroup.Count() < 4)
                        //        {
                        //            break;
                        //        }
                        //        // 找到第一个未使用的储位
                        //        var availableCell = boxCellsInGroup.FirstOrDefault(cell => !existingBoxcells.Contains(cell));
                        //        if (availableCell != null)
                        //        {
                        //            return availableCell;
                        //        }
                        //    }
                        //}
                        //return "";
                    }
                    else
                    {
                        return await AllocationBoxNew(pui, brcList, bcuList, usnboxcell);
                        //// 没有同key值 → 分配新box-随机料框
                        //List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCellObj("area", pui.Line);
                        //// 判断是否触发料框预警
                        //await BoxAlerts(brcList, bcuList, rciList);
                        //foreach (var item in rciList)
                        //{
                        //    var boxs = brcList.Where(b => b.rackcell == item.rackcell).Select(b => b.box).ToList();
                        //    foreach (var box in boxs)
                        //    {
                        //        var boxCellsInGroup = bcuList
                        //            .Where(b => b.box == box && string.IsNullOrEmpty(b.usn))
                        //            .Select(b => b.boxcell)
                        //            .ToList();
                        //        if (boxCellsInGroup.Count() < 4)
                        //        {
                        //            break;
                        //        }
                        //        // 找到第一个未使用的储位
                        //        var availableCell = boxCellsInGroup.FirstOrDefault(cell => !usnboxcell.Contains(cell));
                        //        if (availableCell != null)
                        //        {
                        //            return availableCell;
                        //        }
                        //    }
                        //}
                        //return "";
                    }
                }
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                return "";
            }
        }

        /// <summary>
        /// 没有可用储位或新组 → 分配新box-随机料框
        /// </summary>
        /// <param name="pui"></param>
        /// <param name="brcList"></param>
        /// <param name="bcuList"></param>
        /// <param name="existingBoxcells"></param>
        /// <returns></returns>
        public async Task<string> AllocationBoxNew(PackingUsnInfo pui, List<boxrackcell> brcList, List<boxcellusn> bcuList, List<string> existingBoxcells)
        {
            // 没有可用储位或新组 → 分配新box-随机料框
            List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellObj("area", pui.Line);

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

        public async Task SendArmWindows(string armip = "", string content = "", string extra = "", string armport = "")
        {
            //armip = System.Configuration.ConfigurationManager.AppSettings["armip"];
            armport = System.Configuration.ConfigurationManager.AppSettings["armport"];
            sysoperationlog sotl = new sysoperationlog
            {
                operationusers = "系统",
                operationip = "服务器",
                operationmodel = "机台信息",
                operating = "分配料框",
                operationlog = $"{extra}往{armip}:{armport}里发送数据如下: {content}",
                operatingtime = DateTime.UtcNow
            };
            try
            {
                Socket_Client.Send(armip, int.Parse(armport), content);
                sotl.result = "成功";
            }
            catch (Exception e)
            {
                sotl.result = $"失败: {e.Message}";
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            }
            finally
            {
                await new SysOperationLogBll().AddOperationLog(sotl);
            }
        }
        public async Task<JsonResult> Tally1()
        {
            List<string> boxList = new List<string>() { "K00198", "K00030", "K00021", "K00266" };
            //List<TallyResult> trList = await CallOther.Instance.Tally(boxList);
            List<TallyResult> trList = new InventoryOptimizer().OptimizeBoxes(boxList);
            return Json(new
            {
                code = 200,
                list = trList,
                datetime = DateTime.Now.ToString()
            });
        }

        /// <summary>
        /// [机台手动码板出库] LMS计算完出库任务后，通知森林系统搬运机台出库
        /// 20250821-10:14 updat
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> MoveOutTask()
        {
            string IP = GetCallerIP();

            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();

            sysinterface sif = new sysinterface(); sif.operationip = IP; sif.caller = "LMS"; sif.provider = "Forest"; sif.interfacename = "MoveOutTask"; sif.methodparameters = data; sif.starttime = DateTime.UtcNow;
            var sw = new Stopwatch();
            string Result = string.Empty; string Message = string.Empty;

            sw.Start();

            #region new code 20250818
            string messageid = string.Empty;
            List<MoveOutTaskInfo> motiList = new List<MoveOutTaskInfo>();
            try
            {
                #region 上述代码优化版本
                motiList = JsonConvert.DeserializeObject<List<MoveOutTaskInfo>>(data);

                var motis = motiList.Select(item => new
                {
                    MessageID = item.MessageID,
                    Plant = item.Plant,
                    MoveOutType = item.MoveOutType,
                    DN = item.DN,
                    PN = item.PN,
                    DestinationCode = item.DestinationCode,
                    PalletQty = item.PalletQty,
                    Layer = item.Layer,
                    QtyPerLayer = item.QtyPerLayer,
                    SnQty = item.SnQty,
                    Usns = item.SnInfos.Select(o => o.SubTaskInfo.Select(s => s.USN)).FirstOrDefault(),
                    PalletType = item.PalletType,
                    Diagram = item.Diagram,
                    FillerPN = item.FillerPN,
                    CartonSize = item.CartonSize,
                    FillerSize = item.FillerSize
                });
                string str = JsonConvert.SerializeObject(motis);

                foreach (var moti in motiList)
                {
                    if (!string.IsNullOrEmpty(messageid)) messageid += ",";
                    messageid += moti.MessageID;
                    string targetArea = string.Empty;
                    string ittasktype = string.Empty;
                    string device = string.Empty;
                    if (moti.MoveOutType == 1 || moti.MoveOutType == 2 || moti.MoveOutType == 5)
                    {
                        targetArea = "AutoPacking1";
                        ittasktype = "PalletPacking";
                        device = "AP1FixedShelf";
                    }
                    else if (moti.MoveOutType == 3)
                    {
                        targetArea = "CTNPacking";
                        ittasktype = "CTNPacking";
                        device = "";
                    }
                    else if (moti.MoveOutType == 8)
                    {
                        targetArea = moti.DestinationCode;//"ManualPackingAndTicket";
                        ittasktype = "PalletPacking";
                        device = "MP1FixedShelf";
                    }
                    else
                    {
                        targetArea = "";
                        ittasktype = "";
                        device = "";
                    }

                    if (moti.Result == "Y")
                    {
                        foreach (var item in moti.SnInfos)
                        {
                            var group = item.SubTaskInfo.GroupBy(o => o.MoveBy).Select(g => new
                            {
                                MoveBy = g.Key, //分组键
                                Racks = g.Select(x => x.Rack).Distinct(),
                                RackInfos = g.GroupBy(o => o.Rack).Select(r => new
                                {
                                    rack = r.Key,
                                    Usns = r.Select(u => u.USN)
                                }).Distinct(),
                                Boxs = g.Select(x => x.Box).Distinct(),
                                BoxInfos = g.GroupBy(o => o.Box).Select(r => new
                                {
                                    box = r.Key,
                                    Usns = r.Select(u => u.USN)
                                }).Distinct(),
                            });

                            List<pointinfo> piList = new PointSqlBll().QueryPoint();
                            List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();
                            foreach (var i1 in group)
                            {
                                if (i1.MoveBy == "AGV")
                                {
                                    foreach (var i2 in i1.RackInfos)
                                    {
                                        #region 存入任务队列
                                        AGVRequestEntity are = new AGVRequestEntity();
                                        are.taskType = "MOVEAGV";
                                        are.targetRoute = new List<PositionCodePathNew>();
                                        PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "SITE", code = piList.Where(o => o.rack == i2.rack)?.FirstOrDefault()?.usercallcode };
                                        are.targetRoute.Add(pcpn0);
                                        are.extra = new Model.Extra();
                                        are.extra.carrierInfo = new List<CarrierInfo>();
                                        CarrierInfo ci = new CarrierInfo { carrierCode = i2.rack };
                                        are.extra.carrierInfo.Add(ci);
                                        string taskcodea = "ManualTaskAGV" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                                        await CallOther.Instance.AddTaskQueues(new taskqueues
                                        {
                                            taskcode = taskcodea,
                                            tasktype = are.taskType,
                                            usercallcodepath = JsonConvert.SerializeObject(are.targetRoute),
                                            startpoint = pcpn0?.code,
                                            endpoint = "",
                                            cfd = targetArea,
                                            carriercode = i2.rack,
                                            ittaskcode = moti.MessageID,
                                            ittasktype = ittasktype,
                                            flag = "N",
                                            outflag = "N",
                                            priority = 1,
                                            starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff"),
                                            usns = string.Join(",", i2.Usns),
                                            usnscount = i2.Usns.Count(),
                                            issendmb = "Y",
                                            isarrive = "N",
                                        });
                                        await CallOther.Instance.AddOutTask(new outtaskinfo
                                        {
                                            subtaskid = taskcodea,
                                            ittaskcode = moti.MessageID,
                                            tasktype = "OUT",
                                            ittasktype = ittasktype,
                                            carriertype = "rack",
                                            carriercode = i2.rack,
                                            taskusninfo = string.Join(",", i2.Usns),
                                            usnscount = i2.Usns.Count(),
                                            line = targetArea,
                                            priority = 1,
                                            subtaskinfo = JsonConvert.SerializeObject(item.SubTaskInfo),
                                            starttime = DateTime.UtcNow.AddHours(8),
                                            system = "LMS"
                                        });
                                        await CallOther.Instance.AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务获取", operationlog = $"货架{i2.rack}出库任务：IT任务号{moti.MessageID}, 已添加到任务队列", result = "成功", operatingtime = DateTime.UtcNow });
                                        #endregion
                                    }
                                }
                                else if (i1.MoveBy == "CTU")
                                {
                                    foreach (var i2 in i1.BoxInfos)
                                    {
                                        #region 存入任务队列
                                        boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = i2.box }).FirstOrDefault();
                                        //起点
                                        rackcellinfo rci0 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc?.rackcell })?.FirstOrDefault();
                                        string taskcodea = "ManualTaskCTU" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                                        await CallOther.Instance.AddTaskQueues(new taskqueues
                                        {
                                            taskcode = taskcodea,
                                            tasktype = "FACTUPufAde",
                                            startpoint = rci0?.usercallcode,
                                            endpoint = "",
                                            cfd = targetArea,
                                            carriercode = i2.box,
                                            ittaskcode = moti.MessageID,
                                            ittasktype = ittasktype,
                                            priority = 1,
                                            starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff"),
                                            flag = "N",
                                            outflag = "N",
                                            issendmb = "Y",
                                            isarrive = "N",
                                            usns = string.Join(",", i2.Usns),
                                            usnscount = i2.Usns.Count()
                                        });
                                        await CallOther.Instance.AddOutTask(new outtaskinfo
                                        {
                                            subtaskid = taskcodea,
                                            ittaskcode = moti.MessageID,
                                            tasktype = "OUT",
                                            ittasktype = ittasktype,
                                            carriertype = "box",
                                            carriercode = i2.box,
                                            taskusninfo = string.Join(",", i2.Usns),
                                            usnscount = i2.Usns.Count(),
                                            line = targetArea,
                                            priority = 1,
                                            subtaskinfo = JsonConvert.SerializeObject(item.SubTaskInfo),
                                            starttime = DateTime.UtcNow.AddHours(8),
                                            system = "LMS"
                                        });
                                        await CallOther.Instance.AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务获取", operationlog = $"料框{i2.box}出库任务：IT任务号{moti.MessageID}, 已添加到任务队列", result = "成功", operatingtime = DateTime.UtcNow });
                                        #endregion
                                    }
                                }
                            }
                            // 将出库任务保存到数据库内部outtaskinfo
                        }
                    }
                    else
                    {
                        await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务获取", operationlog = $"LMS返回任务为空", result = "成功", operatingtime = DateTime.UtcNow });
                    }
                }
                #endregion

                sif.responsecontent = JsonConvert.SerializeObject(new { MessageID = messageid, Result = Result, Message = Message });
                sif.result = "成功";
            }
            catch (Exception e)
            {
                sif.responsecontent = $"{e.Message}"; sif.result = "失败";
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            }
            finally
            {
                await new SysInterfaceBll().AddInterface(sif);
            }
            #endregion

            return Json(new
            {
                MessageID = messageid,
                Result = Result,
                Message = Message
            }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// OOB机台出OOB LCS,OOB人员指定需要搬运的料框或货架，SFCS通知森林系统进行搬运
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> InformMoveOutOOBLocation()
        {
            string IP = GetCallerIP();

            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();

            sysinterface sif = new sysinterface(); sif.operationip = IP; sif.caller = "SFCS"; sif.provider = "Forest"; sif.interfacename = "InformMoveOutOOBLocation"; sif.methodparameters = data; sif.starttime = DateTime.UtcNow;
            var sw = new Stopwatch();
            string Result = string.Empty; string Message = string.Empty;

            sw.Start();
            Result = "SUCCESS"; Message = "已收到";

            sif.responsecontent = Json(new { Result = Result, Message = Message }).Data.ToString(); sif.result = "成功";

            sw.Stop();
            sif.timeconsuming = sw.ElapsedMilliseconds.ToString();
            await new SysInterfaceBll().AddInterface(sif);
            return Json(new
            {
                CallerIP = IP,

                Result = Result,
                Message = Message
            }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// 码板机通知森林系统触发AGV搬运任务
        /// 提供给华海达
        /// </summary>
        public async Task<JsonResult> PalletDispatch()
        {
            string IP = GetCallerIP();

            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();

            sysoperationlog log = new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "构建AGV任务", operatingtime = DateTime.UtcNow };

            sysinterface sif = new sysinterface(); sif.operationip = IP; sif.caller = "华海达"; sif.provider = "Forest"; sif.interfacename = "PalletDispatch"; sif.methodparameters = data; sif.starttime = DateTime.UtcNow;
            var sw = new Stopwatch();
            string Result = string.Empty; string Message = string.Empty;


            sw.Start();
            Result = "SUCCESS"; Message = "已收到";
            PalletDispatchClass pdc = new PalletDispatchClass();
            try
            {
                pdc = JsonConvert.DeserializeObject<PalletDispatchClass>(data);

                //pointinfo pi0 = new PointSqlBll().QueryPointExp(new pointinfo { rack = i1.rack }).FirstOrDefault();
                //pointinfo pi1 = new PointSqlBll().QueryPointExp(new pointinfo { area = wi.WorkStation, occupy = 2, status = 2 }).FirstOrDefault();
                pointinfo pi0 = new PointSqlBll().QueryPointExp(new pointinfo { usercallcode = pdc.CurrentCallCode }).FirstOrDefault();
                pointinfo pi1 = new PointSqlBll().QueryPointExp(new pointinfo { usercallcode = "stacktaskcode", occupy = 2, status = 2 }).FirstOrDefault();
                if (pi1 != null)
                {
                    pi1.occupy = 1; new PointSqlBll().UpdatePoint(pi1);
                    AGVRequestEntity are = new AGVRequestEntity();
                    are.robotCode = new string[] { "8202" };
                    are.robotType = "ROBOTS";
                    are.taskType = "GTAGV";
                    are.targetRoute = new List<PositionCodePathNew>();
                    PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "SITE", code = pi0.usercallcode };
                    PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "SITE", code = pi1.usercallcode };
                    PositionCodePathNew pcpn2 = new PositionCodePathNew { seq = 2, type = "SITE", code = "stacktaskcodetest" };
                    are.targetRoute.Add(pcpn0);
                    are.targetRoute.Add(pcpn1);
                    are.targetRoute.Add(pcpn2);
                    are.extra = new Model.Extra();
                    are.extra.carrierInfo = new List<CarrierInfo>();
                    //CarrierInfo ci = new CarrierInfo { carrierCode = i1.rack };
                    //are.extra.carrierInfo.Add(ci);
                    AGVResEntity res = await new RCSBll().CreateTaskNew(are);

                    TaskCode tc = new TaskCode { };
                    tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                    if (res.errorCode == "0")
                    {
                        log.operationlog = $"任务{pdc.MessageID}: 从{pcpn0.code}搬运到{pcpn1.code},任务单号为:{tc.robotTaskCode}";
                        log.result = "成功";
                        await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship
                        {
                            robottaskcode = tc.robotTaskCode,
                            ittaskcode = pdc.MessageID,
                            ittasktype = "codeboard_stackedboard",
                            tasktype = are.taskType,
                            startpoint = pi0.usercallcode,
                            endpoint = pi1.usercallcode,
                            isreturn = "Y",
                            taskstatus = "任务已创建",
                            isdone = "未完成",
                            carriertype = "",
                            carriercode = "",
                            starttime = DateTime.UtcNow,
                            extra = data
                        });
                        //racks.Add(i1.rack);
                        //rtwextra.Rack.Add(i1.rack);
                    }
                    else
                    {
                        log.operationlog = $"任务{pdc.MessageID}: 从{pcpn0.code}搬运到{pcpn1.code},失败: {res.message}";
                        log.result = "失败";
                        Dictionary<string, object> d = new Dictionary<string, object>(); d.Add("occupy", 2); new PointSqlBll().UpdatePointObj(d, "usercallcode", pi1.usercallcode);
                    }
                }
                else
                {
                    await CallOther.Instance.AddTaskQueues(new taskqueues
                    {
                        taskcode = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                        tasktype = "GTAGV",
                        usercallcodepath = JsonConvert.SerializeObject(new List<PositionCodePathNew>()),
                        startpoint = pi0.usercallcode,
                        endpoint = "stacktaskcode",
                        cfd = "NewCtuTask_YZAGV",
                        line = "",
                        carriercode = "",
                        ittaskcode = pdc.MessageID,
                        ittasktype = "codeboard_stackedboard",
                        flag = "N",
                        priority = 1,
                        starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff"),
                        usns = data
                    });
                    log.operationlog = $"任务{pdc.MessageID}: 移载AGV已进入队列:从{pi0.usercallcode}=>stacktaskcode"; log.result = "成功";
                }
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            }
            finally
            {
                sw.Stop();
                sif.timeconsuming = sw.ElapsedMilliseconds.ToString();
                sif.responsecontent = Json(new
                {
                    code = 200,
                    msg = "访问成功",
                    MessageID = pdc.MessageID
                }).Data.ToString(); sif.result = "成功";
                await new SysInterfaceBll().AddInterface(sif);
                await new SysOperationLogBll().AddOperationLog(log);
            }

            return Json(new
            {
                code = 200,
                msg = "访问成功",
                MessageID = pdc.MessageID
            }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// 码板机通知森林系统码板机台离开
        /// 提供给华海达
        /// </summary>
        public async Task<JsonResult> TransportEnd()
        {
            string IP = GetCallerIP();

            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();

            sysinterface sif = new sysinterface(); sif.operationip = IP; sif.caller = "华海达"; sif.provider = "Forest"; sif.interfacename = "TransportEnd"; sif.methodparameters = data; sif.starttime = DateTime.UtcNow;
            var sw = new Stopwatch();
            string Result = string.Empty; string Message = string.Empty;

            sw.Start();
            Result = "SUCCESS"; Message = "已收到";
            TransportEndClass tec = new TransportEndClass();
            try
            {
                tec = JsonConvert.DeserializeObject<TransportEndClass>(data);
                if (tec.Command == "EndMask")
                {
                    taskrelationship trs = new TaskRelationshipSqlBll().QueryTaskRelationshipExp(new taskrelationship { ittaskcode = tec.MessageID, ittasktype = "codeboard_stackedboard", isdone = "未完成" }).LastOrDefault();
                    if (trs != null)
                    {
                        AGVRequestEntity are = new AGVRequestEntity();
                        are.triggerType = "TASK";
                        are.triggerCode = trs.robottaskcode;
                        are.extra = new Model.Extra();
                        are.extra.values = new ContinueData();
                        //are.extra.values.materialCode = rci.usercallcode;
                        TaskCode tc = new TaskCode { };
                        AGVResEntity res = await new RCSBll().ContinueTaskNew(are);
                        if (res.errorCode == "0")
                        {
                            await new SysOperationLogBll().AddOperationLog(
                                new sysoperationlog
                                {
                                    operationusers = "Forest",
                                    operationip = "10.60.209.99",
                                    operationmodel = "继续RCS任务",
                                    operating = "继续码板点任务",
                                    operationlog = $"任务{trs.ittaskcode}: 从{trs.startpoint}搬运到{trs.endpoint},任务继续成功,任务单号为:{trs.robottaskcode}",
                                    result = "成功",
                                    operatingtime = DateTime.UtcNow
                                }
                            );
                        }
                        else
                        {
                            await new SysOperationLogBll().AddOperationLog(
                                new sysoperationlog
                                {
                                    operationusers = "Forest",
                                    operationip = "10.60.209.99",
                                    operationmodel = "继续RCS任务",
                                    operating = "继续码板点任务",
                                    operationlog = $"任务{trs.ittaskcode}: 从{trs.startpoint}搬运到{trs.endpoint},任务继续失败,任务单号为:{trs.robottaskcode},报错:{res.message}",
                                    result = "失败",
                                    operatingtime = DateTime.UtcNow
                                }
                            );
                        }
                    }
                }
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            }
            finally
            {
                sif.responsecontent = Json(new { Result = Result, Message = Message }).Data.ToString(); sif.result = "成功";

                sw.Stop();
                sif.timeconsuming = sw.ElapsedMilliseconds.ToString();
                await new SysInterfaceBll().AddInterface(sif);
            }

            return Json(new
            {
                code = 200,
                msg = "访问成功",
                MessageID = tec.MessageID
            }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// 龙门架接收机台完成通知森林系统
        /// 提供给华海达
        /// </summary>
        public async Task<JsonResult> ReceiveEnd()
        {
            string IP = GetCallerIP();

            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();

            sysinterface sif = new sysinterface(); sif.operationip = IP; sif.caller = "华海达"; sif.provider = "Forest"; sif.interfacename = "ReceiveEnd"; sif.methodparameters = data; sif.starttime = DateTime.UtcNow;
            var sw = new Stopwatch();
            string Result = string.Empty; string Message = string.Empty;

            sw.Start();
            Result = "SUCCESS"; Message = "已收到";
            PalletEndClass pec = new PalletEndClass();
            try
            {
                pec = JsonConvert.DeserializeObject<PalletEndClass>(data);

                if (pec.Command == "EndReceive")
                {
                    taskrelationship trs = new TaskRelationshipSqlBll().QueryTaskRelationshipExp(new taskrelationship { ittaskcode = pec.MessageID, ittasktype = "codeboard_stackedboard", isdone = "未完成" }).LastOrDefault();
                    if (trs != null)
                    {
                        AGVRequestEntity are = new AGVRequestEntity();
                        are.triggerType = "TASK";
                        are.triggerCode = trs.robottaskcode;
                        are.extra = new Model.Extra();
                        are.extra.values = new ContinueData();
                        //are.extra.values.materialCode = rci.usercallcode;
                        TaskCode tc = new TaskCode { };
                        AGVResEntity res = await new RCSBll().ContinueTaskNew(are);
                        if (res.errorCode == "0")
                        {
                            await new SysOperationLogBll().AddOperationLog(
                                new sysoperationlog
                                {
                                    operationusers = "Forest",
                                    operationip = "10.60.209.99",
                                    operationmodel = "继续RCS任务",
                                    operating = "继续码板点任务",
                                    operationlog = $"任务{trs.ittaskcode}: 从{trs.startpoint}搬运到{trs.endpoint},任务继续成功,任务单号为:{trs.robottaskcode}",
                                    result = "成功",
                                    operatingtime = DateTime.UtcNow
                                }
                            );
                        }
                        else
                        {
                            await new SysOperationLogBll().AddOperationLog(
                                new sysoperationlog
                                {
                                    operationusers = "Forest",
                                    operationip = "10.60.209.99",
                                    operationmodel = "继续RCS任务",
                                    operating = "继续码板点任务",
                                    operationlog = $"任务{trs.ittaskcode}: 从{trs.startpoint}搬运到{trs.endpoint},任务继续失败,任务单号为:{trs.robottaskcode},报错:{res.message}",
                                    result = "失败",
                                    operatingtime = DateTime.UtcNow
                                }
                            );
                        }
                    }
                }
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            }
            finally
            {
                sif.responsecontent = Json(new { Result = Result, Message = Message }).Data.ToString(); sif.result = "成功";

                sw.Stop();
                sif.timeconsuming = sw.ElapsedMilliseconds.ToString();
                await new SysInterfaceBll().AddInterface(sif);
            }
            return Json(new
            {
                code = 200,
                msg = "访问成功",
                MessageID = pec.MessageID
            }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// 龙门架叠板作业完成通知森林系统
        /// 提供给华海达
        /// </summary>
        public async Task<JsonResult> PalletEnd()
        {
            string IP = GetCallerIP();

            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();

            sysinterface sif = new sysinterface(); sif.operationip = IP; sif.caller = "华海达"; sif.provider = "Forest"; sif.interfacename = "PalletEnd"; sif.methodparameters = data; sif.starttime = DateTime.UtcNow;
            var sw = new Stopwatch();
            string Result = string.Empty; string Message = string.Empty;

            sw.Start();
            Result = "SUCCESS"; Message = "已收到";
            PalletEndClass pec = new PalletEndClass();
            try
            {
                pec = JsonConvert.DeserializeObject<PalletEndClass>(data);

                if (pec.Command == "EndStack")
                {
                    //触发新搬运任务
                }
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            }
            finally
            {

            }
            sif.responsecontent = Json(new { Result = Result, Message = Message }).Data.ToString(); sif.result = "成功";

            sw.Stop();
            sif.timeconsuming = sw.ElapsedMilliseconds.ToString();
            await new SysInterfaceBll().AddInterface(sif);
            return Json(new
            {
                code = 200,
                msg = "访问成功",
                MessageID = pec.MessageID
            }, JsonRequestBehavior.AllowGet);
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

        /// <summary>
        /// [上位机] 获取出库码板点位是否有可用货架状态
        /// </summary>
        /// <returns></returns>
        public JsonResult GetPointStatus()
        {
            string IP = GetCallerIP();

            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();

            RequestPoint rp = JsonConvert.DeserializeObject<RequestPoint>(data);
            if (rp.Func == "isok")
            {
                PointInfo point = rp.PointName == "A" ? new PointInfo { PointName = "A", PointStatus = "ok" } :
                rp.PointName == "B" ? new PointInfo { PointName = "B", PointStatus = "ok" } :
                new PointInfo { };

                return Json(point);
            }
            return Json(new
            {
                code = 200,
                msg = "访问成功",
                SubTaskID = "任务ID"
            }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// [上位机] 点位满车呼叫AGV搬运离开
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> CallAGVTransport()
        {
            string IP = GetCallerIP();

            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();
            sysinterface sif = new sysinterface(); sif.operationip = IP; sif.caller = "上位机"; sif.provider = "Forest"; sif.interfacename = "CallAGVTransport"; sif.methodparameters = data; sif.starttime = DateTime.UtcNow;
            var sw = new Stopwatch();
            sw.Start();
            sysoperationlog log = new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "手动出库区满车出", operatingtime = DateTime.UtcNow };

            try
            {
                RequestPoint rp = JsonConvert.DeserializeObject<RequestPoint>(data);
                if (rp != null)
                {
                    string ini = rp.PointName == "A" ? "APoint" :
                        rp.PointName == "B" ? "BPoint" :
                        "CPoint";
                    string fin = "DPoint";

                    AGVRequestEntity are = new AGVRequestEntity();
                    are.taskType = "MOVEAGV";
                    are.targetRoute = new List<PositionCodePathNew>();
                    PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "SITE", code = ini };
                    PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "SITE", code = fin };
                    are.targetRoute.Add(pcpn0);
                    are.targetRoute.Add(pcpn1);
                    are.extra = new Model.Extra();

                    TaskCode tc = new TaskCode { };
                    AGVResEntity res = await new RCSBll().CreateTaskNew(are);
                    tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                    if (res.errorCode == "0")
                    {
                        await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = rp.PointName + "_Transport_" + DateTime.Now.ToString("yyMMddHHmmss"), ittasktype = "FullCar", tasktype = are.taskType, startpoint = pcpn0.code, endpoint = pcpn1.code, isreturn = "N", taskstatus = "任务已创建", isdone = "未完成", carriertype = "rack", carriercode = "A", starttime = DateTime.UtcNow });
                        await new SysOperationLogBll().AddOperationLog(new sysoperationlog
                        {
                            operationusers = "forest",
                            operationip = "10.60.209.51",
                            operationmodel = "手动出库区满车出",
                            operating = "触发RCS任务",
                            operationlog = $"{rp.PointName}点位{ini}: 从{ini}搬运到{fin},任务单号为:{tc.robotTaskCode}",
                            result = "成功",
                            operatingtime = DateTime.UtcNow
                        });
                    }
                    else
                    {
                        //Dictionary<string, object> d = new Dictionary<string, object>(); d.Add("occupy", 2); new PointSqlBll().UpdatePointObj(d, "usercallcode", pi.usercallcode);
                        await new SysOperationLogBll().AddOperationLog(new sysoperationlog
                        {
                            operationusers = "forest",
                            operationip = "10.60.209.51",
                            operationmodel = "手动出库区满车出",
                            operating = "触发RCS任务",
                            operationlog = $"{rp.PointName}点位{ini}满车任务触发失败：从{ini}搬运到{fin}, {res.message}",
                            result = "失败",
                            operatingtime = DateTime.UtcNow
                        });
                    }
                }
                else
                {
                    await new SysOperationLogBll().AddOperationLog(new sysoperationlog
                    {
                        operationusers = "forest",
                        operationip = "10.60.209.51",
                        operationmodel = "手动出库区满车出",
                        operating = "触发RCS任务",
                        operationlog = $"原始数据解析为空：{data}",
                        result = "失败",
                        operatingtime = DateTime.UtcNow
                    });
                }
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            }
            finally
            {
                sw.Stop();
                sif.timeconsuming = sw.ElapsedMilliseconds.ToString();
                await new SysInterfaceBll().AddInterface(sif);
            }
            return Json(new
            {
                code = 200,
                msg = "访问成功",
                SubTaskID = "任务ID"
            }, JsonRequestBehavior.AllowGet);
        }



        /// <summary>
        /// 手动close料框功能
        /// </summary>
        /// <param name="box"></param>
        /// <returns></returns>
        public async Task<JsonResult> ManualCloseBox(string box)
        {
            #region 抓取使用者身份及IP
            string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; // 处理代理转发
            if (string.IsNullOrWhiteSpace(ip))
            {
                ip = Request.UserHostAddress; // 直接获取客户端IP
            }
            sysuser su = Session["LoggedInUser"] as sysuser;
            if (su == null) su = new sysuser() { accountnumber = "Forest" };
            #endregion

            try
            {
                rackcellinfo rrci = new rackcellinfo();
                boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = box }).FirstOrDefault();
                if (brc != null)
                {
                    brc.isok = false;
                    int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
                    rrci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell }).FirstOrDefault();
                }

                //查询对应box里的所有boxcell数据
                List<boxcellusn> bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = box });
                if (bcuList.Count() > 0)
                {
                    List<string> usns = bcuList.Where(o => !string.IsNullOrEmpty(o.usn) && o.isok == false).Select(o => o.usn).ToList();
                    if (usns.Count > 0)
                    {
                        await new SysOperationLogBll().AddOperationLog(new sysoperationlog
                        {
                            operationusers = su.accountnumber,
                            operationip = ip,
                            operationmodel = "手动作业",
                            operating = "手动close料框",
                            operationlog = $"手动close料框{box}失败: 存在未到位的usn-{string.Join(",", usns)}",
                            result = "失败",
                            operatingtime = DateTime.UtcNow
                        });
                        return Json(new { code = 200, msg = $"结框失败: 存在未到位的usn-{string.Join(", ", usns)}" });
                    }

                    usninfo ui = new USNSqlBll().QueryUSNExp(new usninfo { usn = bcuList.FirstOrDefault().usn }).FirstOrDefault();
                    if (ui != null)
                    {
                        if (ui.area.Contains("OOB"))
                        {
                            sysoperationlog log = new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "构建OOB成对任务", operatingtime = DateTime.UtcNow };
                            //初始点位
                            rackcellinfo rci0 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell, occupy = 2 }).FirstOrDefault();
                            //目标点位
                            rackcellinfo rci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { area = ui.area, status = 2, occupy = 2 }).FirstOrDefault();
                            //起点料框
                            string box0 = brc.box;
                            //目标料框
                            string box1 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci.rackcell }).Select(o => o.box).FirstOrDefault();
                            if (string.IsNullOrEmpty(box0))
                            {
                                log.operationlog = $"OOB任务当前box: {box} 无对应的rackcell, 请检查"; log.result = "失败";
                            }
                            else if (rci0 == null)
                            {
                                log.operationlog = $"OOB任务当前box: {box} 对应的rackcell: {brc.rackcell}被任务占用, 请检查"; log.result = "失败";
                            }
                            else if (rci == null)
                            {
                                log.operationlog = $"OOB任务目标点位为空，可能rackcell: {ui.area} 无空闲且安全的点位"; log.result = "失败";
                            }
                            else if (string.IsNullOrEmpty(box1))
                            {
                                log.operationlog = $"OOB任务请检查初始化数据: {rci.rackcell}货架仓位对应的box料框编号为空"; log.result = "失败";
                            }
                            else
                            {
                                //Dictionary<string, object> dict = new Dictionary<string, object>();
                                //dict.Add("occupy", 1);
                                //new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci.rackcell);
                                //new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci0.rackcell);
                                //占用起点、终点位
                                List<rackcellinfo> rss = new List<rackcellinfo>();
                                rci0.occupy = 1; rss.Add(rci0);
                                rci.occupy = 1; rss.Add(rci);
                                new RackCellSqlBll().UpdateRackCellList(rss);

                                await new TaskQueuesSqlBll().AddTaskQueues(new taskqueues
                                {
                                    taskcode = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                                    tasktype = "FACTUPufAde",
                                    usercallcodepath = JsonConvert.SerializeObject(new List<PositionCodePathNew>()),
                                    startpoint = rci0.usercallcode,
                                    endpoint = rci.usercallcode,
                                    cfd = "NewCtuTask_OOB",
                                    carriercode = brc.box,
                                    ittaskcode = "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                                    ittasktype = "OOBCTU",
                                    flag = "N",
                                    priority = 1,
                                    starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                                });
                                //await CallOther.Instance.CreatePairedTasks(rci0, rci, "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), "OOBCTU", box0, box1, brc);
                                log.operationlog = $"OOB任务构建执行完成"; log.result = "成功";
                            }

                            await new SysOperationLogBll().AddOperationLog(log);
                        }
                        else
                        {
                            string line = rrci != null ? rrci.device : "";
                            #region [旧逻辑] CTU两两交换 [新逻辑] 2025/07/26 更新
                            await CallOther.Instance.AccessWMStoObtainLocation(bcuList, brc, line: line);
                            #endregion

                            #region [新逻辑] [CTU新调度] 按次搬运
                            ////查询空框任务数量
                            //List<ctutask> ctList = new CtuTaskSqlBll().QueryCtuTask();
                            //var ctGroup = ctList.GroupBy(o => o.ctu).Select(o => new
                            //{
                            //    Key = o.Key,
                            //    KCount = o.Where(c => c.property == "K").Count(),
                            //    Count = o.Count()
                            //});

                            ////选出空框数量==4的CTU编号，且ctu整体任务数，指定该CTU编号触发任务
                            //string ctu = string.Empty;
                            //List<string> ctucodes = ctGroup.Where(o => o.KCount == 4).Where(o => o.Count < 8).Select(o => o.Key).ToList();
                            //foreach (var ctucode in ctucodes)
                            //{
                            //    int ctutaskcount = ctList.Where(o => o.ctu == ctucode).Count();
                            //    if (ctutaskcount < 8)
                            //    {
                            //        ctu = ctucode;
                            //        break;
                            //    }
                            //}
                            //if (!string.IsNullOrEmpty(ctu))
                            //{
                            //    //直接close
                            //    bool boo = await CallOther.Instance.AccessWMStoCloseBox(bcuList, brc, ctucode: ctu);
                            //}
                            #endregion
                        }
                    }
                }
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            }
            finally
            {
            }
            return Json(new { code = 200, msg = "结框处理中" });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="box"></param>
        /// <returns></returns>
        public async Task<JsonResult> aa(string str)
        {
            #region 抓取使用者身份及IP
            string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; // 处理代理转发
            if (string.IsNullOrWhiteSpace(ip))
            {
                ip = Request.UserHostAddress; // 直接获取客户端IP
            }
            sysuser su = Session["LoggedInUser"] as sysuser;
            if (su == null) su = new sysuser() { accountnumber = "Forest" };
            #endregion
            string res = string.Empty;
            string content = DateTime.Now.ToString();
            try
            {
                if (str == "A")
                {
                    configip ci = new ConfigIPSqlBll().QueryConfigIPFuzzy(new Model.configip { ipname = "out1" }).FirstOrDefault();
                    res = bb(ci, content);
                }
                else if (str == "B")
                {
                    configip ci = new ConfigIPSqlBll().QueryConfigIPFuzzy(new Model.configip { ipname = "out2" }).FirstOrDefault();
                    res = bb(ci, content);
                }
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            }
            finally
            {
            }
            return Json(new { code = 200, msg = res });
        }

        public string bb(configip ci, string content)
        {
            string res = Socket_Client1.Send(ci, CallOther.Instance.clients[ci.ip + ":" + ci.port], content);

            if (string.IsNullOrEmpty(res))
            {
                res = bb(ci, content);
            }
            return res;
        }
    }

    /// <summary>
    /// LMS通知森林系统Close料框发的信息集合
    /// </summary>
    public class CloseBoxInfo
    {
        /// <summary>
        /// 厂别
        /// </summary>
        public string Plant { get; set; }

        /// <summary>
        /// 需要Close料框的PN
        /// </summary>
        public List<string> Pns { get; set; }
    }

    /// <summary>
    /// For码垛码垛机自动放料入料框，SFCS抛送机台基本资讯和分区结果给森林系统的信息集合
    /// </summary>
    public class PackingUsnInfo
    {
        /// <summary>
        /// 给到WMS的数据
        /// </summary>
        public object locationInfoForWMS { get; set; }
        /// <summary>
        /// 厂别
        /// </summary>
        public string Plant { get; set; }
        /// <summary>
        /// 机台序列号(Unit Serial Number)
        /// </summary>
        public string Usn { get; set; }
        /// <summary>
        /// 销售订单号(Sales order)
        /// </summary>
        public string So { get; set; }
        /// <summary>
        /// MO的类型(Motype)
        /// 它的值都是4码，代表这个MO是什么类型。例如：ZMPR=>rework mo, ZBTO=>Normal MO-F/A(BTO)
        /// </summary>
        public string Motype { get; set; }
        /// <summary>
        /// 库别(Store Location) 例如：W101 ,W102
        /// </summary>
        public string StoreLoc { get; set; }
        /// <summary>
        /// 外箱料号(Unit Part Number)
        /// </summary>
        public string Upn { get; set; }
        /// <summary>
        /// (Batchid)-----------(BatchNO?)
        /// </summary>
        public string BatchId { get; set; }
        /// <summary>
        /// 集货地
        /// </summary>
        public string Mcid { get; set; }
        /// <summary>
        /// OOB通过Area来区分:比如:"CTN",且会包含error信息
        /// </summary>
        public string Area { get; set; }
        /// <summary>
        /// "Key":"UPN | BATCHID"
        /// </summary>
        public string Key { get; set; }
        /// <summary>
        /// "LastUsnFlag":"Y"
        /// By key 检查是否是最后一台
        /// </summary>
        public string LastUsnFlag { get; set; }
        /// <summary>
        /// By key 判断仅1台还是多台
        /// "OnlyUsnQtyFlag":"Y/N"
        /// </summary>
        public string OnlyOneUsnFlag { get; set; }
        /// <summary>
        /// 是否属于PackingSlip
        /// "PackingSlip":"Y"
        /// </summary>
        public string PackingSlip { get; set; }
        /// <summary>
        /// 一包一还是多合一(Packing Type)
        /// S/M(Single pack / Multiple pack)
        /// </summary>
        public string PackingType { get; set; }
        /// <summary>
        /// Carton ID
        /// “CartonId":"CT20240409XXX"
        /// </summary>
        public string CartonId { get; set; }
        /// <summary>
        /// carton的数量
        /// "UsnQtyByCarton":5
        /// </summary>
        public int UsnQtyByCarton { get; set; }
        /// <summary>
        /// 一个carton里面有多少机台
        /// 这是一个standard数据
        /// </summary>
        public int QtyPer { get; set; }
        /// <summary>
        /// 机台是否是特殊料号的
        /// 是的话key值是不带SO的
        /// </summary>
        public string SpecialUpnFlag { get; set; }
        /// <summary>
        /// "Line":"A01"
        /// </summary>
        public string Line { get; set; }
        /// <summary>
        /// MO工单
        /// </summary>
        public string Mo { get; set; }
        /// <summary>
        /// 机种
        /// </summary>
        public string ModelFamily { get; set; }
        /// <summary>
        /// 是否是大箱子
        /// Y/N
        /// </summary>
        public string OverSizeFlag { get; set; }
    }
    public class SFCSForWMS
    {
        /// <summary>
        /// LMS base data,放满栈板一层的机台数量
        /// </summary>
        public int FullPalletQty { get; set; }
        /// <summary>
        /// By Key 值机台总量
        /// </summary>
        public int TotalSoQtyByKey { get; set; }
    }


    //public class ForestToLMS
    //{
    //    /// <summary>
    //    /// 厂别
    //    /// </summary>
    //    public string Plant { get; set; }
    //    /// <summary>
    //    /// 打包方式（PLT/CTN）
    //    /// </summary>
    //    public string PackMethod { get; set; }
    //}
    ///// <summary>
    ///// LMS计算完出库任务后，通知森林系统搬运机台出库的任务集合
    ///// </summary>
    //public class MoveOutTaskInfo
    //{
    //    /// <summary>
    //    /// 呼叫的流水号
    //    /// </summary>
    //    public string MessageID { get; set; }
    //    /// <summary>
    //    /// 厂别
    //    /// </summary>
    //    public string Plant { get; set; }
    //    /// <summary>
    //    /// 出库类型
    //    /// 1:有DN满板(byDN)----自动码板区
    //    /// 2:有DN满层----自动码板区
    //    /// 3:有DN散箱(CTN打包出库)----CTN打包区
    //    /// 4:有DN CTN打包出库(无)
    //    /// 5:无DN满板(by料号)----自动码板区
    //    /// 6.自动码板(无)
    //    /// 7.手动码板(无)
    //    /// 8.手工出库----by workstation自选
    //    /// </summary>
    //    public int MoveOutType { get; set; }
    //    /// <summary>
    //    /// DN订单
    //    /// </summary>
    //    public string DN { get; set; }
    //    /// <summary>
    //    /// 料号
    //    /// </summary>
    //    public string PN { get; set; }
    //    /// <summary>
    //    /// 手动出库目的地
    //    /// </summary>
    //    public string DestinationCode { get; set; }
    //    /// <summary>
    //    /// 满板/满层的栈板数量(例如20个满板，20个满层)
    //    /// </summary>
    //    public int PalletQty { get; set; }
    //    /// <summary>
    //    /// 满板时放单个栈板的层数
    //    /// 满层时放整个栈板的层数
    //    /// </summary>
    //    public int Layer { get; set; }
    //    /// <summary>
    //    /// 单层的机台数
    //    /// </summary>
    //    public int QtyPerLayer { get; set; }
    //    /// <summary>
    //    /// SN总数量
    //    /// </summary>
    //    public int SnQty { get; set; }
    //    /// <summary>
    //    /// 任务信息包含所有的USN
    //    /// </summary>
    //    public List<SNInfo> SnInfos { get; set; }
    //    /// <summary>
    //    /// 栈板类型
    //    /// </summary>
    //    public string PalletType { get; set; }
    //    /// <summary>
    //    /// 堆叠图编号
    //    /// </summary>
    //    public string Diagram { get; set; }
    //    /// <summary>
    //    /// 填充物料号
    //    /// </summary>
    //    public string FillerPN { get; set; }
    //    /// <summary>
    //    /// 机台尺寸
    //    /// </summary>
    //    public string CartonSize { get; set; }
    //    /// <summary>
    //    /// 填充物尺寸
    //    /// </summary>
    //    public string FillerSize { get; set; }
    //    /// <summary>
    //    /// MoveType=3/4时有值(有DN)
    //    /// Overpack Carton的详情:
    //    /// 如
    //    /// "4in1CartonQty": "2",
    //    /// "4in1CartonPN": "41PN.0001",
    //    /// 意为
    //    /// 有2个4和1 Carton，
    //    /// 4和1 Carton的外箱料号是41PN.0001
    //    /// </summary>
    //    public CTNData CTNData { get; set; }
    //    /// <summary>
    //    /// 返回结果判断
    //    /// Y/N
    //    /// </summary>
    //    public string Result { get; set; }
    //    /// <summary>
    //    /// 对Result的详细说明
    //    /// </summary>
    //    public string Message { get; set; }
    //}
    //public class SNInfo
    //{
    //    /// <summary>
    //    /// LMS出库任务ID
    //    /// </summary>
    //    public string SubTaskID { get; set; }
    //    /// <summary>
    //    /// 出库任务优先级
    //    /// </summary>
    //    public int Priority { get; set; }
    //    /// <summary>
    //    /// LMS出库任务机台USN
    //    /// </summary>
    //    public List<SubTaskInfo> SubTaskInfo { get; set; }
    //}
    //public class SubTaskInfo
    //{
    //    /// <summary>
    //    /// 机台USN
    //    /// </summary>
    //    public string USN { get; set; }
    //    /// <summary>
    //    /// 任务优先级
    //    /// </summary>
    //    public int Priority { get; set; }
    //    /// <summary>
    //    /// 外箱料号
    //    /// </summary>
    //    public string UPN { get; set; }
    //    /// <summary>
    //    /// 料框储位
    //    /// </summary>
    //    public string BoxCell { get; set; }//BOXID { get; set; }
    //    /// <summary>
    //    /// 料框编号
    //    /// </summary>
    //    public string Box { get; set; }
    //    /// <summary>
    //    /// 货架储位
    //    /// </summary>
    //    public string RackCell { get; set; }//RackID { get; set; }
    //    /// <summary>
    //    /// 货架编号
    //    /// </summary>
    //    public string Rack { get; set; }
    //    /// <summary>
    //    /// SO订单号
    //    /// </summary>
    //    public string So { get; set; }
    //    /// <summary>
    //    /// 搬运方式
    //    /// </summary>
    //    public string MoveBy { get; set; }
    //}
    ///// <summary>
    ///// MoveType=3/4时有值(有DN)
    ///// Overpack Carton的详情:
    ///// 如
    ///// "4in1CartonQty": "2",
    ///// "4in1CartonPN": "41PN.0001",
    ///// 意为
    ///// 有2个4和1 Carton，
    ///// 4和1 Carton的外箱料号是41PN.0001
    ///// </summary>
    //public class CTNData
    //{
    //    /// <summary>
    //    /// 4in1CartonQty (4合1的个数)
    //    /// </summary>
    //    public int FourInOneCartonQty { get; set; }
    //    /// <summary>
    //    /// 4in1CartonPN (4合1的外箱料号)
    //    /// </summary>
    //    public string FourInOneCartonPN { get; set; }
    //    /// <summary>
    //    /// 3in1CartonQty (3合1的个数)
    //    /// </summary>
    //    public int ThreeInOneCartonQty { get; set; }
    //    /// <summary>
    //    /// 3in1CartonPN (3合1的外箱料号)
    //    /// </summary>
    //    public string ThreeInOneCartonPN { get; set; }
    //    /// <summary>
    //    /// 2in1CartonQty (2合1的个数)
    //    /// </summary>
    //    public int TwoInOneCartonQty { get; set; }
    //    /// <summary>
    //    /// 2in1CartonPN (2合1的外箱料号)
    //    /// </summary>
    //    public string TwoInOneCartonPN { get; set; }
    //    /// <summary>
    //    /// 1in1CartonQty (1合1的个数)
    //    /// </summary>
    //    public int OneInOneCartonQty { get; set; }
    //    /// <summary>
    //    /// 1in1CartonQty (1合1的外箱料号)
    //    /// </summary>
    //    public string OneInOneCartonPN { get; set; }
    //}




    /// <summary>
    /// 码板完成通知派送至叠板机 接收类
    /// </summary>
    public class PalletDispatchClass
    {
        /// <summary>
        /// 任务ID，用以区分不同任务
        /// </summary>
        public string MessageID { get; set; }
        /// <summary>
        /// 当前地码点位
        /// </summary>
        public string CurrentCallCode { get; set; }
        /// <summary>
        /// 码放的层数
        /// </summary>
        public string Layer { get; set; }
        /// <summary>
        /// 单层的台数
        /// </summary>
        public string QtyPerLayer { get; set; }
        /// <summary>
        /// SN 总数量
        /// </summary>
        public string SnQty { get; set; }
        /// <summary>
        /// 栈板类型
        /// </summary>
        public string PalletType { get; set; }
        /// <summary>
        /// 整体实际尺寸
        /// </summary>
        public string PalletSize { get; set; }
        /// <summary>
        /// 单个机台尺寸
        /// </summary>
        public string CartonSize { get; set; }
        /// <summary>
        /// 堆叠图编号
        /// </summary>
        public string Diagram { get; set; }
    }

    /// <summary>
    /// 码板机通知森林系统码板机台离开 接收类
    /// </summary>
    public class TransportEndClass
    {
        /// <summary>
        /// 任务ID，用以区分不同任务
        /// </summary>
        public string MessageID { get; set; }
        /// <summary>
        /// 指令：EndMask
        /// </summary>
        public string Command { get; set; }
        /// <summary>
        /// 码板机编号（可提前约定好，每个编号都唯一）
        /// </summary>
        public string MaskCode { get; set; }
    }

    /// <summary>
    /// 龙门架通知 接收类
    /// </summary>
    public class PalletEndClass
    {
        /// <summary>
        /// 任务ID，用以区分不同任务
        /// </summary>
        public string MessageID { get; set; }
        /// <summary>
        /// 指令：EndReceive/EndStack
        /// </summary>
        public string Command { get; set; }
        /// <summary>
        /// 任务结果
        /// </summary>
        public string Result { get; set; }
    }

    #region 与森林系统上位机交互相关类
    /// <summary>
    /// 定义点位状态类，程序里静态调用全局变量
    /// </summary>
    public class PointState
    {
        /// <summary>
        /// 出库点A
        /// </summary>
        public PointInfo StateA { get; set; }
        /// <summary>
        /// 出库点B
        /// </summary>
        public PointInfo StateB { get; set; }
    }
    /// <summary>
    /// 点位信息
    /// </summary>
    public class PointInfo
    {
        /// <summary>
        /// 点位名称
        /// </summary>
        public string PointName { get; set; }
        /// <summary>
        /// 点位有无(可用货架)的状态
        /// </summary>
        public string PointStatus { get; set; }
    }
    /// <summary>
    /// 点位信息访问类(ToForest)
    /// </summary>
    public class RequestPoint
    {
        /// <summary>
        /// 点位名称
        /// </summary>
        public string PointName { get; set; }
        /// <summary>
        /// 方法参数
        /// isok: 当前点位是否存在(可用货架)
        /// go:当前点位满车需要搬运离开
        /// </summary>
        public string Func { get; set; }
    }
    public class CheckRouteInfo
    {
        public string usn;
        public string stagecode;
    }
    public class CheckRouteResult
    {
        public string usn;
        public string result;
    }
    #endregion
}