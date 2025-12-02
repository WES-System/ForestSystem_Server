using BLL;
using Model;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace LCS.Controllers
{
    public class ManualController : Controller
    {
        /// <summary>
        /// 初始化UI
        /// </summary>
        /// <returns></returns>
        public ActionResult Init()
        {
            return View();
        }

        /// <summary>
        /// [正常码垛] 手动码垛UI
        /// 人為Cover手臂正常碼垛作業時, USN及料框綁定UI for正常碼垛
        /// </summary>
        /// <returns></returns>
        public ActionResult Palletizing()
        {
            return View();
        }

        /// <summary>
        /// 手动Close料框UI
        /// 用於手動觸發料框Close同時觸發搬運任務
        /// </summary>
        /// <returns></returns>
        public ActionResult BoxClosing()
        {
            return View();
        }

        /// <summary>
        /// 手动Close料框UI_理货版
        /// 用於手動觸發料框Close同時觸發搬運任務
        /// </summary>
        /// <returns></returns>
        public ActionResult BoxClosing_Tally()
        {
            return View();
        }

        /// <summary>
        /// 多合一手动绑定料框UI
        /// 人為Cover正常碼垛手臂作業, USN及料框綁定UI for多合一
        /// </summary>
        /// <returns></returns>
        public ActionResult BoxBinding()
        {
            return View();
        }

        /// <summary>
        /// OOB手动绑定料框UI
        /// 人為Cover掃描門作業, USN及料框綁定UI forOOB機台
        /// </summary>
        /// <returns></returns>
        public ActionResult OOBBoxBinding()
        {
            return View();
        }

        /// <summary>
        /// 清除usn分配料框信息UI
        /// 用於手動觸發料框Close同時觸發搬運任務
        /// </summary>
        /// <returns></returns>
        public ActionResult UnUsnAllocationBox()
        {
            return View();
        }

        /// <summary>
        /// 手动补救理货流程
        /// </summary>
        /// <returns></returns>
        public ActionResult ManualTally()
        {
            return View();
        }

        /// <summary>
        /// 查询
        /// </summary>
        /// <returns></returns>
        public ActionResult USNBOXRACK()
        {
            return View();
        }

        /// <summary>
        /// CTN打包线手动出库
        /// </summary>
        /// <returns></returns>
        public ActionResult TransferOutPack()
        {
            return View();
        }

        /// <summary>
        /// 重发RCS任务
        /// </summary>
        /// <returns></returns>
        public ActionResult ResendTask()
        {
            return View();
        }

        /// <summary>
        /// 刷枪绑定货架和料框
        /// </summary>
        /// <returns></returns>
        public ActionResult Bind()
        {
            return View();
        }

        public ActionResult SimulatedArm()
        {
            return View();
        }

        public ActionResult ManualPacking()
        {
            return View();
        }

        #region [2025.10.20 夜班更新 已测试] 库区强制出库页面及配套方法
        public ActionResult ForcedOutbound()
        {
            return View();
        }
        public async Task<JsonResult> ForcedOutboundFunc(string usn)
        {
            #region 抓取使用者身份及IP
            string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; // 处理代理转发
            if (string.IsNullOrWhiteSpace(ip))
            {
                ip = Request.UserHostAddress; // 直接获取客户端IP
            }
            sysuser su = Session["LoggedInUser"] as sysuser;
            if (su == null) su = new sysuser() { accountnumber = "forest" };
            #endregion

            sysoperationlog log = new sysoperationlog { operationusers = su.accountnumber, operationip = ip, operationmodel = "出库", operating = "库区强制出库", operatingtime = DateTime.UtcNow };

            string code = string.Empty;
            string msg = string.Empty;
            bool boo = true;
            try
            {
                List<outwarehouse> owList = new OutWarehouseSqlBll().QueryOutWarehouse();
                List<taskqueues> tqList = new TaskQueuesSqlBll().QueryTaskQueues();
                List<outboundreturn> obrList = new OutboundReturnSqlBll().QueryOutboundReturn();

                boxcellusn bcu = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = usn }).FirstOrDefault();

                outwarehouse ow = owList.Where(o => o.tlist.Contains(bcu.box)).FirstOrDefault();

                if (bcu == null)
                {
                    boo = false;
                }
                if (boo)
                {
                    if (ow != null)
                    {
                        new OutWarehouseSqlBll().DeleteOutWarehouse(ow);
                    }

                    if (boo)
                    {
                        if (tqList.Any(t => t.usns != null && t.usns.Contains(usn)))
                        {
                            boo = false;
                        }
                        else
                        {
                            if (obrList.Any(t => t.tlist != null && t.tlist.Contains(usn)))
                            {
                                boo = false;
                            }
                            #region [2025.11.04 白班修改] 添加限制，只有库区的才允许强制出库
                            else
                            {
                                boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = bcu.box }).FirstOrDefault();
                                if (brc == null)
                                {
                                    boo = false;
                                }
                                else
                                {
                                    rackcellinfo rci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell }).FirstOrDefault();
                                    if (rci == null || !rci.area.Contains("LCS"))
                                    {
                                        boo = false;
                                    }
                                }
                            }
                            #endregion
                        }
                    }
                }

                if (boo)
                {
                    boo = await CallOther.Instance.AGVTransferOutForPackAndTicketGI("ForcedOutbound", new List<string> { usn }, "ManualPacking", "Hand", true, true);
                }
                if (boo)
                {
                    usninfo ui = new USNSqlBll().QueryUSNExp(new usninfo { usn = usn }).FirstOrDefault();
                    new USNSqlBll().DeleteUSN(ui);

                    usnallocationrecord usnallocationrecord = new UsnAllocationRecordSqlBll().QueryUsnAllocationRecordExp(new usnallocationrecord { usn = usn }).FirstOrDefault();
                    new UsnAllocationRecordSqlBll().DeleteUsnAllocationRecord(usnallocationrecord);

                    #region 出库完成, 清除usn, 释放出来boxcell
                    int i = 0; int j = 0;
                    Dictionary<string, object> dd = new Dictionary<string, object>(); dd.Add("boxcell", "已出");
                    i = new USNSqlBll().UpdateUSNObj(dd, "usn", usn);
                    List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = usn });
                    foreach (var i1 in bcus)
                    {
                        i1.usn = "";
                        i1.isok = false;
                        j = new BoxCellUsnSqlBll().UpdateBoxCellUsn(i1);
                    }
                    #endregion
                    log.operationlog = $"库区强制下架{usn}成功";
                    log.result = "成功";
                    code = "200"; msg = $"库区强制下架{usn}成功";
                }
                else
                {
                    log.operationlog = $"库区强制下架{usn}失败";
                    log.result = "失败";
                    code = "111"; msg = $"库区强制下架{usn}失败";
                }

            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                log.operationlog = $"发生异常，清检查除账，异常:{e.Message}";
                log.result = "失败";
            }
            finally
            {
                await new SysOperationLogBll().AddOperationLog(log);
            }

            return Json(new
            {
                code = code,
                msg = ""
            }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        /// <summary>
        /// 配置界面
        /// </summary>
        /// <returns></returns>
        public ActionResult SetConfig()
        {
            return View();
        }

        #region 出库配置
        //增加出库配置
        public ActionResult AddSetConfig(string data)
        {
            return Json(new { code = 200, dateTime = DateTime.Now.ToString("G"), msg = $"待完善功能！" }, JsonRequestBehavior.AllowGet);
            try
            {

            }
            catch (Exception ex)
            {

            }
            finally
            {
            }
        }
        //删除出库配置
        public ActionResult DelSetConfig(string data)
        {
            return Json(new { code = 200, dateTime = DateTime.Now.ToString("G"), msg = $"待完善功能！" }, JsonRequestBehavior.AllowGet);
            try
            {

            }
            catch (Exception ex)
            {

            }
            finally
            {

            }
        }
        //修改出库配置
        public async Task<JsonResult> ChangeSetConfig(string data)
        {
            #region 抓取使用者身份及IP
            string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; // 处理代理转发
            if (string.IsNullOrWhiteSpace(ip))
            {
                ip = Request.UserHostAddress; // 直接获取客户端IP
            }
            sysuser su = Session["LoggedInUser"] as sysuser;
            if (su == null) su = new sysuser() { accountnumber = "forest" };
            #endregion
            sysoperationlog log = new sysoperationlog { operationusers = su.accountnumber, operationip = ip, operationmodel = "出库", operating = "修改出库配置", operatingtime = DateTime.UtcNow };

            DateTime startTime = DateTime.Now;
            try
            {
                if (string.IsNullOrEmpty(data))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString("G"), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                SetConfig entity = JsonConvert.DeserializeObject<SetConfig>(data);
                if (entity == null)
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString("G"), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                setconfig config = new SetConfigSqlBll().QuerySetConfigExp(entity.data).FirstOrDefault();
                if (entity.settype == 1)//所有出库停
                {
                    config.isallstop = true;
                }
                else if (entity.settype == 2)//自动出库停
                {
                    config.isautostop = true;
                }
                else//出库开启
                {
                    config.isallstop = false;
                    config.isautostop = false;
                }
                log.operationlog = $"修改内容{data}-类型：{entity.settype}（1:所有出库停,2:自动出库停,3:出库开启）";
                log.result = "成功";
                new SetConfigSqlBll().UpdateSetConfig(config);
                return Json(new { code = 200, dateTime = DateTime.Now.ToString("G"), msg = "Success!" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                log.operationlog = $"修改内容{data}-（entity.settype--1:所有出库停,2:自动出库停,3:出库开启）";
                log.result = "失败";
                return Json(new { code = 500, dateTime = DateTime.Now.ToString("G"), msg = $"请求内容{data}后台处理异常！{ex.Message}" }, JsonRequestBehavior.AllowGet);
            }
            finally
            {
                await new SysOperationLogBll().AddOperationLog(log);
            }
        }
        /// <summary>
        /// 查询出库配置
        /// </summary>
        /// <param name="data">
        /// </param>
        /// <returns></returns>
        public string SelectSetConfig(int page, int limit, string Area = "")
        {
            try
            {
                List<setconfig> configs = new SetConfigSqlBll().QuerySetConfig();
                if (configs == null)
                {
                    return JsonConvert.SerializeObject(new { code = 100, dateTime = DateTime.Now.ToString("G"), msg = $"未找到出库配置信息", data = "" });
                }
                return JsonConvert.SerializeObject(new { code = 0, count = configs.Count, msg = "Success", data = configs });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new { code = 500, dateTime = DateTime.Now.ToString("G"), msg = $"后台处理异常！" });
            }
        }

        /// <summary>
        /// 出库配置UI初始化
        /// </summary>
        /// <param name="data">
        /// </param>
        /// <returns></returns>
        public ActionResult SetConfigInitView()
        {
            try
            {
                List<string> outbuncarriercode = new List<string> { };
                List<outboundreturn> outboundreturns = new OutboundReturnSqlBll().QueryOutboundReturn();
                if (outboundreturns != null && outboundreturns.Count > 0)
                {
                    foreach (var item in outboundreturns)
                    {
                        outbuncarriercode.Add(item.carriercode);
                    }
                }

                Hashtable data = new Hashtable();
                data.Add("code", "200");
                data.Add("carriercode", outbuncarriercode);
                return new JsonResult()
                {
                    Data = data,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求失败 后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        /// <summary>
        /// 出库区域互转查询接口
        /// </summary>
        /// <returns></returns>
        public string SelectTask(int page, int limit, string carriercode = "", string area = "")
        {
            try
            {
                if (string.IsNullOrEmpty(area)) area = "Packing";

                List<taskqueues> tasks = new TaskQueuesSqlBll().QueryTaskQueuesFuzzy(new taskqueues { carriercode = carriercode, cfd = area });
                List<outboundreturn> outtasks = new OutboundReturnSqlBll().QueryOutboundReturnFuzzy(new outboundreturn { carriercode = carriercode, cfd = area });
                List<SelectTaskReturnData> data = new List<SelectTaskReturnData>();
                foreach (taskqueues task in tasks)
                {
                    data.Add(new SelectTaskReturnData { carriercode = task.carriercode, ittaskcode = task.ittaskcode, area = task.cfd, send = "N" });
                }
                foreach (outboundreturn outtask in outtasks)
                {
                    data.Add(new SelectTaskReturnData { carriercode = outtask.carriercode, ittaskcode = outtask.ittaskcode, area = outtask.cfd, send = "Y" });
                }
                return JsonConvert.SerializeObject(new { code = 0, count = 1, msg = "Success", data = data });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new { code = 500, dateTime = DateTime.Now.ToString("G"), msg = $"后台处理异常！", data = ex.Message });
            }
        }
        public class SelectTaskReturnData
        {
            /// <summary>
            /// 任务单号
            /// </summary>
            [JsonProperty("carriercode")]
            public string carriercode { get; set; }
            /// <summary>
            /// IT任务单号
            /// </summary>
            [JsonProperty("ittaskcode")]
            public string ittaskcode { get; set; }
            /// <summary>
            /// 区域
            /// </summary>
            [JsonProperty("area")]
            public string area { get; set; }
            /// <summary>
            /// 是否发送上位机
            /// </summary>
            [JsonProperty("send")]
            public string send { get; set; }
        }
        /// <summary>
        /// 任务变更区域
        /// 1.手动不能转自动
        /// 2.自动任务需要把同ittaskcode的任务都转换
        /// 3.已经做过的自动任务只能转手动
        /// 20251015 updat 测试基本完成
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> ChangeTaskArea(string carriercodes, string area, string changemode)
        {
            #region 抓取使用者身份及IP
            string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; // 处理代理转发
            if (string.IsNullOrWhiteSpace(ip))
            {
                ip = Request.UserHostAddress; // 直接获取客户端IP
            }
            sysuser su = Session["LoggedInUser"] as sysuser;
            if (su == null) su = new sysuser() { accountnumber = "forest" };
            #endregion
            sysoperationlog log = new sysoperationlog { operationusers = su.accountnumber, operationip = ip, operationmodel = "出库操作", operating = "任务区域互转", operationlog = $"转换出库任务-货架{carriercodes}到{area}区域,", result = "成功", operatingtime = DateTime.UtcNow };
            try
            {
                if (string.IsNullOrEmpty(carriercodes) || string.IsNullOrEmpty(area))
                {
                    log.operationlog += $"输入字串不合法{carriercodes}-{area}";
                    log.result = "失败";
                    return Json(new { code = 100, dateTime = DateTime.Now.ToString("G"), msg = $"输入字串不合法{carriercodes}-{area}" });
                }

                List<taskqueues> Alltasks = new TaskQueuesSqlBll().QueryTaskQueues();
                List<outboundreturn> Allouttasks = new OutboundReturnSqlBll().QueryOutboundReturn();
                string[] mytasks = carriercodes.Split(new char[] { ',', '，' }, StringSplitOptions.RemoveEmptyEntries);
                //转IT任务
                if (changemode == "1")
                {
                    //一.数据准备
                    string ittaskcc = string.Empty;
                    string istasksend = string.Empty;
                    string changetaskArea = string.Empty;
                    foreach (string item in mytasks)
                    {
                        taskqueues taskcode = new taskqueues();
                        try { taskcode = Alltasks.Where(o => o.carriercode == item).FirstOrDefault(); } catch { }
                        if (taskcode == null || string.IsNullOrEmpty(taskcode.ittaskcode))
                        {
                            outboundreturn taskcodea = new outboundreturn();
                            try { taskcodea = Allouttasks.Where(o => o.carriercode == item).FirstOrDefault(); } catch { }
                            if (taskcodea != null && !string.IsNullOrEmpty(taskcodea.ittaskcode))
                            {
                                if (string.IsNullOrEmpty(ittaskcc) || ittaskcc == taskcodea.ittaskcode)
                                {
                                    istasksend = "Y";
                                    ittaskcc = taskcodea.ittaskcode;
                                    changetaskArea = taskcodea.cfd;
                                }
                                else
                                {
                                    log.operationlog += $"当前模式不允许转换两个任务{ittaskcc}-{taskcodea.ittaskcode}";
                                    log.result = "失败";
                                    return Json(new { code = 100, dateTime = DateTime.Now.ToString("G"), msg = $"当前模式不允许转换两个任务{ittaskcc}-{taskcodea.ittaskcode}" });
                                }
                            }
                        }
                        else
                        {
                            if (string.IsNullOrEmpty(ittaskcc) || ittaskcc == taskcode.ittaskcode)
                            {
                                ittaskcc = taskcode.ittaskcode;
                                changetaskArea = taskcode.cfd;
                                outboundreturn outtask = new outboundreturn();
                                try { outtask = Allouttasks.Where(o => o.ittaskcode == ittaskcc).FirstOrDefault(); } catch { }
                                if (outtask != null && !string.IsNullOrEmpty(outtask.ittaskcode)) { istasksend = "Y"; }
                            }
                            else
                            {
                                log.operationlog += $"当前模式不允许转换两个任务{ittaskcc}-{taskcode.ittaskcode}";
                                log.result = "失败";
                                return Json(new { code = 100, dateTime = DateTime.Now.ToString("G"), msg = $"当前模式不允许转换两个任务{ittaskcc}-{taskcode.ittaskcode}" });
                            }
                        }
                    }

                    //二.判断条件 手动不能转自动 已经做过的自动任务只能转手动
                    if (string.IsNullOrEmpty(changetaskArea))
                    {
                        log.operationlog += $"IT任务为空.";
                        log.result = "失败";
                        return Json(new { code = 100, dateTime = DateTime.Now.ToString("G"), msg = $"IT任务为空" });
                    }
                    if (area.Contains("AutoPacking") && !changetaskArea.Contains("AutoPacking"))
                    {
                        log.operationlog += $"任务不允许从{changetaskArea}转换到{area}.";
                        log.result = "失败";
                        return Json(new { code = 100, dateTime = DateTime.Now.ToString("G"), msg = $"任务不允许从{changetaskArea}转换到{area}" });
                    }
                    else if (area.Contains("AutoPacking") && istasksend.Contains("Y"))
                    {
                        log.operationlog += $"已经执行的任务不允许从转换到自动码板区{area}.";
                        log.result = "失败";
                        return Json(new { code = 100, dateTime = DateTime.Now.ToString("G"), msg = $"已经执行的IT任务不允许从转换到自动码板区{area}" });
                    }

                    taskqueues taskcs = new taskqueues();
                    if (istasksend.Contains("Y"))
                    {
                        outboundreturn outbound = new outboundreturn();
                        try { outbound = Allouttasks.Where(o => o.ittaskcode == ittaskcc).FirstOrDefault(); } catch { }
                        if (outbound == null || string.IsNullOrEmpty(outbound.ittaskcode))
                        {
                            log.operationlog += $"任务已经发送上位机，但未找到任务{ittaskcc}.";
                            log.result = "失败";
                            return Json(new { code = 100, dateTime = DateTime.Now.ToString("G"), msg = $"任务已经发送上位机，但未找到任务{ittaskcc}" });
                        }
                        string[] sArray = outbound.tlist.Split(',');
                        List<string> outdarms = sArray.ToList();
                        List<string> usns = new List<string>();
                        if (!string.IsNullOrEmpty(outbound.tlistlog))
                        {
                            string[] sArray1 = outbound.tlistlog.Split(',');
                            List<string> sendarms = sArray1.ToList();
                            usns = outdarms.Except(sendarms).ToList();
                        }
                        else { usns = outdarms; }
                        taskcs.taskcode = outbound.taskcode;
                        taskcs.cfd = area;
                        taskcs.carriercode = outbound.carriercode;
                        taskcs.usnscount = outbound.count;
                        taskcs.ittaskcode = outbound.ittaskcode;
                        taskcs.issendmb = area.Contains("Manual") ? "Y" : "N";
                        taskcs.isarrive = "N";
                        taskcs.usns = string.Join(",", usns);
                        taskcs.tasktype = outbound.carriertype.Contains("rack") ? "MOVEAGV" : "FACTUPufAde";
                        taskcs.usercallcodepath = "";
                        taskcs.startpoint = "";
                        taskcs.endpoint = "";
                        taskcs.ittasktype = "MOVE";
                        taskcs.flag = "N";
                        taskcs.outflag = "Y";
                        taskcs.priority = 1;
                        taskcs.starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff");
                        await CallOther.Instance.AddTaskQueues(taskcs);
                        new OutboundReturnSqlBll().DeleteOutboundReturn(outbound);
                    }
                    List<taskqueues> taskcodes = new List<taskqueues>();
                    try { taskcodes = Alltasks.Where(o => o.ittaskcode == ittaskcc).ToList(); } catch { }
                    foreach (taskqueues item in taskcodes)
                    {
                        item.cfd = area;
                        item.issendmb = area.Contains("Manual") ? "Y" : "N";
                        item.outflag = item.isarrive == "Y" ? "Y" : "N";
                        item.isarrive = "N";
                        int res = new TaskQueuesSqlBll().UpdateTaskQueues(item);
                    }
                }
                //勾选互转
                else
                {
                    string ittaskcc = string.Empty;
                    if (area.Contains("AutoPacking"))
                    {
                        log.operationlog += $"勾选转换不允许转换到{area}.";
                        return Json(new { code = 100, dateTime = DateTime.Now.ToString("G"), msg = $"勾选转换不允许转换到{area}.！" });
                    }

                    foreach (string item in mytasks)
                    {
                        taskqueues taskcode = new taskqueues();
                        try { taskcode = Alltasks.Where(o => o.carriercode == item).FirstOrDefault(); } catch { }
                        if (taskcode == null || string.IsNullOrEmpty(taskcode.ittaskcode))
                        {
                            outboundreturn outbound = new outboundreturn();
                            try { outbound = Allouttasks.Where(o => o.carriercode == item).FirstOrDefault(); } catch { }
                            if (outbound != null && !string.IsNullOrEmpty(outbound.ittaskcode))
                            {
                                string[] sArray = outbound.tlist.Split(',');
                                List<string> outdarms = sArray.ToList();
                                List<string> usns = new List<string>();
                                if (!string.IsNullOrEmpty(outbound.tlistlog))
                                {
                                    string[] sArray1 = outbound.tlistlog.Split(',');
                                    List<string> sendarms = sArray1.ToList();
                                    usns = outdarms.Except(sendarms).ToList();
                                }
                                else { usns = outdarms; }
                                taskqueues task = new taskqueues();
                                task.taskcode = outbound.taskcode;
                                task.cfd = area;
                                task.carriercode = outbound.carriercode;
                                task.usnscount = outbound.count;
                                task.ittaskcode = outbound.ittaskcode;
                                task.issendmb = area.Contains("Manual") ? "Y" : "N";
                                task.isarrive = "N";
                                task.usns = string.Join(",", usns);
                                task.tasktype = outbound.carriertype.Contains("rack") ? "MOVEAGV" : "FACTUPufAde";
                                task.usercallcodepath = "";
                                task.startpoint = "";
                                task.endpoint = "";
                                task.ittasktype = "MOVE";
                                task.flag = "N";
                                task.outflag = "Y";
                                task.priority = 1;
                                task.starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff");
                                await CallOther.Instance.AddTaskQueues(task);
                                new OutboundReturnSqlBll().DeleteOutboundReturn(outbound);
                            }
                            else
                            {
                                log.operationlog += $"货架{item}无任务信息.";
                            }
                        }
                        else
                        {
                            taskcode.cfd = area;
                            taskcode.issendmb = area.Contains("Manual") ? "Y" : "N";
                            taskcode.outflag = taskcode.isarrive == "Y" ? "Y" : "N";
                            taskcode.isarrive = "N";
                            int res = new TaskQueuesSqlBll().UpdateTaskQueues(taskcode);
                        }
                    }


                }
                return Json(new { code = 200, dateTime = DateTime.Now.ToString("G"), msg = $"成功！" });
            }
            catch (Exception ex)
            {
                log.operationlog += ex.Message;
                log.result = "失败";
                return Json(new { code = 500, dateTime = DateTime.Now.ToString("G"), msg = $"后台处理异常！" });
            }
            finally
            {
                await new SysOperationLogBll().AddOperationLog(log);
            }
        }
        /// <summary>
        /// 重发上位机任务
        /// 20251031 updat 增加判断任务发送方式
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> WinResend(string ResendCarriercode, string ResendMode)
        {
            #region 抓取使用者身份及IP
            string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; // 处理代理转发
            if (string.IsNullOrWhiteSpace(ip))
            {
                ip = Request.UserHostAddress; // 直接获取客户端IP
            }
            sysuser su = Session["LoggedInUser"] as sysuser;
            if (su == null) su = new sysuser() { accountnumber = "forest" };
            #endregion
            sysoperationlog log = new sysoperationlog { operationusers = su.accountnumber, operationip = ip, operationmodel = "出库操作", operating = "上位机任务重发", result = "成功", operatingtime = DateTime.UtcNow };
            try
            {

                outboundreturn outbound = new OutboundReturnSqlBll().QueryOutboundReturnExp(new outboundreturn { carriercode = ResendCarriercode }).FirstOrDefault();
                if (outbound != null && outbound.carriercode == ResendCarriercode)
                {
                    //配置文件里的IP
                    List<configip> ciList = new ConfigIPSqlBll().QueryConfigIP();
                    setconfig config = new SetConfigSqlBll().QuerySetConfigExp(new setconfig { outarea = outbound.cfd }).FirstOrDefault();
                    if (config.deliverymethod.Contains("SOCKET"))
                    {
                        string[] sArray = outbound.tlist.Split(',');
                        List<string> outdarms = sArray.ToList();
                        List<string> usns = new List<string>();
                        if (!string.IsNullOrEmpty(outbound.tlistlog))
                        {
                            string[] sArray1 = outbound.tlistlog.Split(',');
                            List<string> sendarms = sArray1.ToList();
                            usns = outdarms.Except(sendarms).ToList();
                        }
                        else { usns = outdarms; }
                        if (ResendMode == "1")
                        {
                            #region 方式一
                            if (outbound.cfd == "AutoPacking1")
                            {
                                //发送上位机  1=单夹爪，2=双夹爪
                                if (config.gripper == "1")
                                {
                                    List<TallyResult> trList = CallOther.Instance.Outbound(usns).Result;
                                    //将出库usn数据发送手臂上位机
                                    foreach (var item in trList)
                                    {
                                        string oldcell = item.oldboxcell.Substring(item.oldboxcell.Length - 2);
                                        //string newcell = item.newboxcell.Substring(item.newboxcell.Length - 2);
                                        pointinfo pi = new PointSqlBll().QueryPointExp(new pointinfo { rack = item.oldrack }).FirstOrDefault();
                                        string oldrackcell = string.Empty;
                                        if (pi != null)
                                        {
                                            if (pi.usercallcode == "LCS0139")
                                            {
                                                // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                                                oldrackcell = string.Concat("P00012P6", item.oldrackcell.Substring(8));
                                            }
                                            else if (pi.usercallcode == "LCS0138")
                                            {
                                                // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                                                oldrackcell = string.Concat("P00011P6", item.oldrackcell.Substring(8));
                                            }
                                            else
                                            {
                                                oldrackcell = item.oldrackcell;
                                            }
                                        }

                                        configip outip = ciList.Where(o => o.ipname == outbound.cfd).FirstOrDefault();
                                        if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                        await CallOther.Instance.SendArmWindows1(
                                                        "通知出库",
                                                        outip,
                                                        $"#out1|{item.usn}|{oldrackcell}|{oldcell}|0|0|#"
                                                        );
                                    }
                                    log.operationlog = $"货架{ResendCarriercode}，重发上位机成功";
                                    log.result = "成功";
                                }
                                else if (config.gripper == "2")
                                {
                                    #region 双夹爪发送上位机
                                    string reData = CallOther.Instance.BuildOutSendData(outbound.carriercode, outbound.tlist);
                                    if (string.IsNullOrEmpty(reData))
                                    {
                                        log.operationlog = $"货架{ResendCarriercode}，重发上位机失败，构建数据失败";
                                        log.result = "失败";
                                    }
                                    else
                                    {
                                        configip outip = ciList.Where(o => o.ipname == outbound.cfd).FirstOrDefault();
                                        if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                        await CallOther.Instance.SendArmWindows1("码板1通知出库", outip, reData);
                                        log.operationlog = $"货架{ResendCarriercode}，重发上位机成功";
                                        log.result = "成功";
                                    }
                                    #endregion
                                }
                                else
                                {
                                    log.operationlog = $"货架{ResendCarriercode}，重发上位机失败 未配置夹爪模式";
                                    log.result = "失败";
                                }
                            }
                            else if (outbound.cfd == "AutoPacking2")
                            {
                                //发送上位机 1=单夹爪，2=双夹爪
                                if (config.gripper == "1")
                                {
                                    #region 单夹爪发送上位机
                                    List<TallyResult> trList = CallOther.Instance.Outbound(usns).Result;
                                    //将出库usn数据发送手臂上位机
                                    foreach (var item in trList)
                                    {
                                        string oldcell = item.oldboxcell.Substring(item.oldboxcell.Length - 2);
                                        //string newcell = item.newboxcell.Substring(item.newboxcell.Length - 2);
                                        pointinfo pi = new PointSqlBll().QueryPointExp(new pointinfo { rack = item.oldrack }).FirstOrDefault();
                                        string oldrackcell = string.Empty;
                                        if (pi != null)
                                        {
                                            if (pi.usercallcode == "LCS0148")
                                            {
                                                // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                                                oldrackcell = string.Concat("P00011P6", item.oldrackcell.Substring(8));
                                            }
                                            else if (pi.usercallcode == "LCS0146")//右侧位置
                                            {
                                                // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                                                oldrackcell = string.Concat("P00012P6", item.oldrackcell.Substring(8));
                                            }
                                            else
                                            {
                                                //LCS0145是固定货架位置
                                                oldrackcell = item.oldrackcell;
                                            }
                                        }

                                        configip outip = ciList.Where(o => o.ipname == outbound.cfd).FirstOrDefault();
                                        if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                        await CallOther.Instance.SendArmWindows1(
                                             "通知出库",
                                             outip,
                                             $"#out1|{item.usn}|{oldrackcell}|{oldcell}|0|0|#");
                                    }
                                    log.operationlog = $"货架{ResendCarriercode}，重发上位机成功";
                                    log.result = "成功";
                                    #endregion
                                }
                                else if (config.gripper == "2")
                                {
                                    #region 双夹爪发送上位机
                                    string reData = CallOther.Instance.BuildOutSendData(outbound.carriercode, outbound.tlist);
                                    if (string.IsNullOrEmpty(reData))
                                    {
                                        log.operationlog = $"货架{ResendCarriercode}，重发上位机失败 构建数据失败";
                                        log.result = "失败";
                                    }
                                    else
                                    {
                                        configip outip = ciList.Where(o => o.ipname == outbound.cfd).FirstOrDefault();
                                        if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                        await CallOther.Instance.SendArmWindows1("码板2通知出库", outip, reData);
                                        log.operationlog = $"货架{ResendCarriercode}，重发上位机成功";
                                        log.result = "成功";
                                    }
                                    #endregion
                                }
                                else
                                {
                                    log.operationlog = $"货架{ResendCarriercode}，重发上位机失败 未配置夹爪模式";
                                    log.result = "失败";
                                }
                            }
                            else if (outbound.cfd == "ManualPackingAndTicket")
                            {
                                //发送上位机  1=单夹爪，2=双夹爪
                                if (config.gripper == "1")
                                {
                                    List<TallyResult> trList = CallOther.Instance.Outbound(usns).Result;
                                    //将出库usn数据发送手臂上位机
                                    foreach (var item in trList)
                                    {
                                        string oldcell = item.oldboxcell.Substring(item.oldboxcell.Length - 2);
                                        //string newcell = item.newboxcell.Substring(item.newboxcell.Length - 2);
                                        pointinfo pi = new PointSqlBll().QueryPointExp(new pointinfo { rack = item.oldrack }).FirstOrDefault();
                                        string oldrackcell = string.Empty;
                                        if (pi != null)
                                        {
                                            if (pi.usercallcode == "LCS0142")
                                            {
                                                // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                                                oldrackcell = string.Concat("H00037", item.oldrackcell.Substring(6));
                                            }
                                            else if (pi.usercallcode == "LCS0143")
                                            {
                                                // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                                                oldrackcell = string.Concat("P00001", item.oldrackcell.Substring(6));
                                            }
                                            else if (pi.usercallcode == "LCS0144")
                                            {
                                                // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                                                oldrackcell = string.Concat("P00002", item.oldrackcell.Substring(6));
                                            }
                                            else
                                            {
                                                oldrackcell = item.oldrackcell;
                                            }
                                        }

                                        configip outip = ciList.Where(o => o.ipname == "out2").FirstOrDefault();
                                        if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }

                                        //string newflag = string.IsNullOrEmpty(obsr.sendarms) ? "1" : "0";

                                        await CallOther.Instance.SendArmWindows1(
                                             "通知出库",
                                             outip,
                                             $"#out2|{item.usn}|{oldrackcell}|{oldcell}|0|0" + "|" + "1" + "#");
                                    }
                                    log.operationlog = $"货架{ResendCarriercode}，重发上位机成功";
                                    log.result = "成功";
                                }
                                else if (config.gripper == "2")
                                {
                                    #region 双夹爪发送上位机
                                    string reData = CallOther.Instance.BuildOutSendData(outbound.carriercode, outbound.tlist);
                                    if (string.IsNullOrEmpty(reData))
                                    {
                                        log.operationlog = $"货架{ResendCarriercode}，重发上位机失败 构建数据失败";
                                        log.result = "失败";
                                    }
                                    else
                                    {
                                        configip outip = ciList.Where(o => o.ipname == "out2").FirstOrDefault();
                                        if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                        await CallOther.Instance.SendArmWindows1("手动码板通知出库", outip, reData);
                                        log.operationlog = $"货架{ResendCarriercode}，重发上位机成功";
                                        log.result = "成功";
                                    }
                                    #endregion
                                }
                                else
                                {
                                    log.operationlog = $"货架{ResendCarriercode}，重发上位机失败 未配置夹爪模式";
                                    log.result = "失败";
                                }
                            }
                            log.operationlog = $"当前任务已由接口重发处理！";
                            #endregion
                        }
                        else
                        {
                            #region 方式二
                            await CallOther.Instance.AddTaskQueues(new taskqueues
                            {
                                taskcode = outbound.taskcode,
                                cfd = outbound.cfd,
                                carriercode = outbound.carriercode,
                                usnscount = outbound.count,
                                ittaskcode = outbound.ittaskcode,
                                issendmb = "Y",
                                isarrive = "Y",
                                usns = string.Join(",", usns),

                                tasktype = outbound.carriertype.Contains("rack") ? "MOVEAGV" : "FACTU",
                                usercallcodepath = "",
                                startpoint = "",
                                endpoint = "",
                                ittasktype = "",
                                flag = "N",
                                outflag = "N",
                                priority = 1,
                                starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                            });
                            new OutboundReturnSqlBll().DeleteOutboundReturn(outbound);
                            #endregion
                            log.operationlog = $"当前任务已由线程重发处理！";
                        }
                    }
                    else
                    {
                        log.operationlog = $"当前任务不需要重发，配置为{config.deliverymethod}！";
                        return Json(new { code = 100, dateTime = DateTime.Now.ToString("G"), msg = $"当前任务不需要重发，配置为:{config.deliverymethod}！" });
                    }
                }
                else
                {
                    log.operationlog = $"未找到货架当前相关出库信息！";
                    log.result = "失败";
                    return Json(new { code = 100, dateTime = DateTime.Now.ToString("G"), msg = $"未找到货架当前相关出库信息！" });
                }
                return Json(new { code = 200, dateTime = DateTime.Now.ToString("G"), msg = $"成功！" });
            }
            catch (Exception ex)
            {
                log.operationlog = $"货架{ResendCarriercode}，重发上位机失败";
                log.result = "失败";
                return Json(new { code = 500, dateTime = DateTime.Now.ToString("G"), msg = $"后台处理异常！" });
            }
            finally
            {
                await new SysOperationLogBll().AddOperationLog(log);
            }
        }

        #endregion

        /// <summary>
        /// [正常初始化] 初始化功能
        /// </summary>
        /// <param name="usn"></param>
        /// <param name="rackcell"></param>
        /// <returns></returns>
        public async Task<JsonResult> InitFunc(string rackcell, string usercallcode, string boxcell)
        {
            #region 抓取使用者身份及IP
            string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; // 处理代理转发
            if (string.IsNullOrWhiteSpace(ip))
            {
                ip = Request.UserHostAddress; // 直接获取客户端IP
            }
            sysuser su = Session["LoggedInUser"] as sysuser;
            if (su == null) su = new sysuser() { accountnumber = "forest" };
            #endregion

            sysoperationlog log = new sysoperationlog { operationusers = su.accountnumber, operationip = ip, operationmodel = "手动作业", operating = "手动初始化", operatingtime = DateTime.UtcNow };

            string code = string.Empty;
            try
            {
                //绑定boxcell和rackcell
                var box = new BoxCellUsnSqlBll().QueryBoxCellUsnObj("boxcell", boxcell).Select(o => o.box).FirstOrDefault();
                if (!string.IsNullOrEmpty(box))
                {
                    List<boxrackcell> brc_boxList = new BoxRackCellSqlBll().QueryBoxRackCellObj("box", box);
                    int a = new BoxRackCellSqlBll().DeleteBoxRackCellList(brc_boxList);
                    boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellObj("rackcell", rackcell).FirstOrDefault();
                    if (brc != null)
                    {
                        Dictionary<string, object> dict = new Dictionary<string, object>();
                        dict.Add("box", box);
                        //dict.Add("rackcell", rackcell);
                        int i = new BoxRackCellSqlBll().UpdateBoxRackCellObj(dict, "rackcell", rackcell);
                    }
                    else
                    {
                        int i = await new BoxRackCellSqlBll().AddBoxRackCell(new boxrackcell { box = box, rackcell = rackcell, isok = true, disable = false });
                    }
                    log.operationlog = $"初始化{rackcell}和{box}关系绑定成功";
                    log.result = "成功";
                }
                else
                {
                    log.operationlog = $"初始化{rackcell}和{usercallcode}关系绑定失败: 料框储位{boxcell}不在数据库里";
                    log.result = "失败";
                    return Json(new { code = "111", msg = $"boxcell:{boxcell} 不存在森林系统数据库，请寻找相关人员维护此数据" }, JsonRequestBehavior.AllowGet);
                }
                //绑定rackcell和usercallcode
                rackcellinfo rci = new RackCellSqlBll().QueryRackCellObj("rackcell", rackcell).FirstOrDefault();
                if (rci != null)
                {
                    Dictionary<string, object> dict = new Dictionary<string, object>();
                    dict.Add("usercallcode", usercallcode);
                    int i = new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rackcell);
                    log.operationlog += $"，初始化{rackcell}和{usercallcode}关系绑定成功";
                }
                else
                {
                    log.operationlog = $"初始化{rackcell}和{usercallcode}关系绑定失败: 货架仓位{rackcell}不在数据库里";
                    log.result = "失败";
                    return Json(new { code = "111", msg = $"rackcell:{rackcell} 不存在森林系统数据库，请寻找相关人员维护此数据" }, JsonRequestBehavior.AllowGet);
                }
                code = "200";
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                log.operationlog = $"初始化{rackcell}和{usercallcode}关系绑定失败: {e.Message}";
                log.result = "失败";
            }
            finally
            {
                await new SysOperationLogBll().AddOperationLog(log);
            }

            return Json(new
            {
                code = code,
                msg = "绑定成功"
            }, JsonRequestBehavior.AllowGet);
        }


        /// <summary>
        /// [正常码垛] 手动码垛
        /// </summary>
        /// <param name="usn"></param>
        /// <param name="rackcell"></param>
        /// <returns></returns>
        public async Task<JsonResult> PalletizFunc(string usn, string rackcell = "")
        {
            #region 抓取使用者身份及IP
            string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; // 处理代理转发
            if (string.IsNullOrWhiteSpace(ip))
            {
                ip = Request.UserHostAddress; // 直接获取客户端IP
            }
            sysuser su = Session["LoggedInUser"] as sysuser;
            if (su == null) su = new sysuser() { accountnumber = "forest" };
            #endregion

            sysoperationlog log = new sysoperationlog { operationusers = su.accountnumber, operationip = ip, operationmodel = "手动作业", operating = "手动码垛", operatingtime = DateTime.UtcNow };

            string code = string.Empty;
            try
            {
                if (string.IsNullOrEmpty(rackcell))                 //rack为空，刷到usn显示图像
                {
                    //查询数据库里USN的料框储位-料框

                    //查询料框的货架仓位-货架

                    //构建图表并返回前端
                    code = "200";
                    log.operationlog = $"刷到{usn}显示图像"; log.result = "成功";
                }
                else
                {
                    //查询数据库里USN的料框储位-料框

                    //判断料框储位 == rackcell
                    code = "111";

                    log.operationlog = $"判定{usn}放置{rackcell}上是否正确"; log.result = "成功";
                }
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                log.operationlog = $"手动码垛失败: {e.Message}";
                log.result = "失败";
            }
            finally
            {
                await new SysOperationLogBll().AddOperationLog(log);
            }
            return Json(new
            {
                code = code
            }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// 显示线尾码垛区需要手动close的料框box
        /// </summary>
        /// <param name="page"></param>
        /// <param name="limit"></param>
        /// <param name="box"></param>
        /// <param name="YorN"></param>
        /// <returns></returns>
        public async Task<string> BoxCloseFunc(int page, int limit, string box, string line, string area = "DA", string YorN = "Y")
        {

            string code = string.Empty;
            bool isok = true;
            if (YorN == "N")
            {
                isok = false;
            }
            try
            {
                List<string> rackcells = new RackCellSqlBll().QueryRackCellExpFuzzy(new rackcellinfo { area = area }).Select(o => o.rackcell).ToList();
                //List<string> boxList1 = new BoxRackCellSqlBll().QueryBoxRackCellExpFuzzy1(new boxrackcell { rackcell = "M", isok = isok }).Select(o => o.box).ToList();
                List<string> boxList = new BoxRackCellSqlBll().QueryBoxRackCellExpListr(rackcells).Where(o => o.isok == isok).Select(o => o.box).ToList();
                List<boxcellusn> bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsnExpBoxList(boxList);
                var result = bcuList
                    .Where(o => !string.IsNullOrEmpty(o.usn))
                    .GroupBy(item => item.box)                      // 按Box分组
                    .Select(group => new
                    {
                        box = group.Key,                            // 组名（如K01）
                        usncount = group.Count(item => !string.IsNullOrEmpty(item.usn)),  // 非空Usn的数量
                        usn = group.First().usn
                    })
                    .OrderBy(x => x.box)                            // 按Box排序（可选）
                    .ToList();
                List<string> usnList = result.Select(o => o.usn).ToList();
                List<usninfo> uiList = new USNSqlBll().QueryUSNExpUsnList(usnList);

                var data = result.Select(item => new
                {
                    box = item.box,
                    line = area == "Tally" ? "Tally" : uiList.FirstOrDefault(o => o.usn == item.usn)?.line,
                    usncount = item.usncount,
                    area = uiList.FirstOrDefault(o => o.usn == item.usn)?.area,
                    storeloc = uiList.FirstOrDefault(o => o.usn == item.usn)?.storeloc,
                    mo = uiList.FirstOrDefault(o => o.usn == item.usn)?.onlyoneusnflag == "Y" ? "onlyone" : uiList.FirstOrDefault(o => o.usn == item.usn)?.mo,
                    upn = uiList.FirstOrDefault(o => o.usn == item.usn)?.onlyoneusnflag == "Y" ? "onlyone" : uiList.FirstOrDefault(o => o.usn == item.usn)?.upn
                });
                //await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = su.accountnumber, operationip = ip, operationmodel = "结框", operating = "手动结框", operationlog = $"", result = "成功", operatingtime = DateTime.UtcNow });

                if (!string.IsNullOrEmpty(box))
                {
                    //result = result.Where(o => o.box.Contains(box)).ToList();
                    data = data.Where(o => o.box.Contains(box));

                    //if (!string.IsNullOrEmpty(line)) data = data.Where(o => o.line.Contains(line));
                }

                if (!string.IsNullOrEmpty(line)) data = data.Where(o => o.line.Contains(line));
                long count = data.Count();
                data = (data.Skip((page - 1) * limit).Take(limit)).ToList();
                return JsonConvert.SerializeObject(new { code = 0, msg = "", count = count, data = data });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new { code = 1, msg = "异常", count = 0, data = "" });
            }

        }

        /// <summary>
        /// 手动close料框功能
        /// 20251104-10:22 updat 进close列表
        /// TODO:判断是否close处理；日志完善
        /// </summary>
        /// <param name="box"></param>
        /// <returns></returns>
        public async Task<JsonResult> ManualCloseBox(string box, string area)
        {
            #region 抓取使用者身份及IP
            string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; // 处理代理转发
            if (string.IsNullOrWhiteSpace(ip))
            {
                ip = Request.UserHostAddress; // 直接获取客户端IP
            }
            sysuser su = Session["LoggedInUser"] as sysuser;
            if (su == null) su = new sysuser() { accountnumber = "forest" };
            #endregion

            //sysoperationlog log1 = new sysoperationlog { operationusers = su.accountnumber, operationip = ip, operationmodel = "手动作业", operating = "手动增加close料框", operatingtime = DateTime.UtcNow };
            try
            {
                closeboxqueues closebox = new CloseBoxQueuesSqlBll().QueryCloseBoxQueuesExp(new closeboxqueues { box = box }).FirstOrDefault();
                if (closebox != null && !string.IsNullOrEmpty(closebox.box))
                {
                    return Json(new { code = 100, msg = $"料框{box}已进Close列表" });
                }
                rackcellinfo rrci = new rackcellinfo();
                boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = box }).FirstOrDefault();
                if (brc != null)
                {
                    //brc.isok = false;
                    //int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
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
                            operationlog = $"手动close料框{box}失败：存在未到位的usn-{string.Join(",", usns)}",
                            result = "失败",
                            operatingtime = DateTime.UtcNow
                        });
                        return Json(new { code = 100, msg = $"手动close料框{box}失败：存在未到位的usn-{string.Join(",", usns)}" });
                    }

                    usninfo ui = new USNSqlBll().QueryUSNExp(new usninfo { usn = bcuList.Where(o => !string.IsNullOrEmpty(o.usn)).FirstOrDefault().usn }).FirstOrDefault();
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
                                Dictionary<string, object> dict = new Dictionary<string, object>();
                                dict.Add("occupy", 1);
                                new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci.rackcell);
                                new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci0.rackcell);

                                //await CallOther.Instance.CreateSingleTasks(rci0, rci, "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), box0, box1, brc, "OOBCTU");
                                //log.operationlog = $"任务构建（单任务）执行完成"; log.result = "成功";

                                string usnNames = string.Join(",", bcuList.Select(p => p.usn));
                                await CallOther.Instance.SaveCloseBoxQueues("NewCtuTask_OOB", "OOB", brc.box, 1, usnNames, bcuList.Where(o => !String.IsNullOrEmpty(o.usn)).ToList().Count, JsonConvert.SerializeObject(bcuList));
                                #region 2025.11.3废弃旧逻辑
                                //await new TaskQueuesSqlBll().AddTaskQueues(new taskqueues
                                //{
                                //    taskcode = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                                //    tasktype = "FACTUPufAde",
                                //    usercallcodepath = JsonConvert.SerializeObject(new List<PositionCodePathNew>()),
                                //    startpoint = rci0.usercallcode,
                                //    endpoint = rci.usercallcode,
                                //    cfd = "NewCtuTask_OOB",
                                //    carriercode = brc.box,
                                //    ittaskcode = "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                                //    ittasktype = "OOBCTU",
                                //    flag = "N",
                                //    priority = 1,
                                //    starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                                //});
                                //await CallOther.Instance.CreatePairedTasks(rci0, rci, "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), "OOBCTU", box0, box1, brc);
                                #endregion
                                log.operationlog = $"OOB任务已添加到close队列"; log.result = "成功";
                            }

                            await new SysOperationLogBll().AddOperationLog(log);
                        }
                        else
                        {
                            string line = rrci != null ? rrci.device : "";
                            string cfd = area == "Tally" ? "NewCtuTask_Tally" : "NewCtuTask_In";

                            string usnNames = string.Join(",", bcuList.Select(p => p.usn));
                            await CallOther.Instance.SaveCloseBoxQueues(cfd, line, brc.box, 1, usnNames, bcuList.Where(o => !String.IsNullOrEmpty(o.usn)).ToList().Count, JsonConvert.SerializeObject(bcuList));
                            #region [旧逻辑] CTU两两交换逻辑 2025.11.3废弃旧逻辑
                            //if (area == "Tally") await CallOther.Instance.AccessWMStoObtainLocation(bcuList, brc, cfd: "NewCtuTask_Tally", line: line);
                            //else await CallOther.Instance.AccessWMStoObtainLocation(bcuList, brc, line: line);
                            #endregion
                        }
                    }
                }
                //log1.operationlog = $"手动close料框成功"; log1.result = "成功";

            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                //log1.operationlog = $"手动close料框失败: {e.Message}";
                //log1.result = "失败";
                return Json(new { code = 100, msg = $"手动close料框{box}失败：异常{e.Message}" });
            }
            finally
            {
                //await new SysOperationLogBll().AddOperationLog(log1);
            }
            return Json(new { code = 200, msg = "结框处理" });
        }


        /// <summary>
        /// 手动取消分配料框
        /// </summary>
        /// <param name="usn"></param>
        /// <returns></returns>
        public async Task<JsonResult> UnAllocationBox(string usn)
        {
            #region 抓取使用者身份及IP
            string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; // 处理代理转发
            if (string.IsNullOrWhiteSpace(ip))
            {
                ip = Request.UserHostAddress; // 直接获取客户端IP
            }
            sysuser su = Session["LoggedInUser"] as sysuser;
            if (su == null) su = new sysuser() { accountnumber = "forest" };
            #endregion

            sysoperationlog log = new sysoperationlog { operationusers = su.accountnumber, operationip = ip, operationmodel = "手动作业", operating = "手动取消分配料框", operatingtime = DateTime.UtcNow };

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
                #endregion

                #region [2025.11.04 白班修改] 清完后检测料框内是否还有机台，无机台就修改仓位状态
                List<boxcellusn> bcus1 = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = boxcell.Substring(0, 6) });
                if (!bcus1.Any(b => !string.IsNullOrEmpty(b.usn)))
                {
                    boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = boxcell.Substring(0, 6) }).FirstOrDefault();
                    rackcellinfo rci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell }).FirstOrDefault();
                    rci.status = 2;
                    CallOther.Instance.UpdateRackCell(rci);
                }
                #endregion

                #region 顺便清空usn分配记录表, 以便于下一次回流后，可以重新分配料框储位
                usnallocationrecord uar = new UsnAllocationRecordSqlBll().QueryUsnAllocationRecordExp(new usnallocationrecord { usn = usn }).FirstOrDefault();
                if (uar != null)
                {
                    uar.coordinaterack = "";
                    uar.coordinaterackcell = "";
                    uar.coordinatebox = "";
                    uar.coordinateboxcell = "";
                    uar.status = "取机台完成";
                    new UsnAllocationRecordSqlBll().UpdateUsnAllocationRecord(uar);
                }
                #endregion
                log.operationlog = $"手动取消分配料框成功:{usn}-{boxcell}";
                log.result = "成功";
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                log.operationlog = $"手动取消分配料框失败: {e.Message}";
                log.result = "失败";
            }
            finally
            {
                await new SysOperationLogBll().AddOperationLog(log);
            }
            return Json(new { code = 200, msg = $"已清空{i}条usninfo数据和{j}条boxcellusn数据，可重新分配" });
        }

        /// <summary>
        /// 手动接续理货流程
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> aaa(string boxstr)
        {
            #region 抓取使用者身份及IP
            string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; // 处理代理转发
            if (string.IsNullOrWhiteSpace(ip))
            {
                ip = Request.UserHostAddress; // 直接获取客户端IP
            }
            sysuser su = Session["LoggedInUser"] as sysuser;
            if (su == null) su = new sysuser() { accountnumber = "forest" };
            #endregion

            sysoperationlog log = new sysoperationlog { operationusers = su.accountnumber, operationip = ip, operationmodel = "手动补救", operating = "手动接续理货流程", operatingtime = DateTime.UtcNow };

            List<string> boxs = boxstr.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                          .Select(s => s.Trim())
                                          .ToList();

            try
            {
                List<string> rackcellList = new BoxRackCellSqlBll().QueryBoxRackCellExpList(boxs).Select(o => o.rackcell).ToList();

                List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCellExpList(rackcellList);
                foreach (var i1 in rciList)
                {
                    rackcellinfo rci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { area = "Tally", status = 2, occupy = 2 }).FirstOrDefault();
                    boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = i1.rackcell }).FirstOrDefault();
                    if (rci == null)
                    {
                        log.operationlog = $"理货区的范围中均无空闲且安全的点位"; log.result = "失败";
                        brc.isok = true;
                        int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
                    }
                    #region 修正有无机台状态
                    //List<rackcellinfo> rciss = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { area = "Tally" });
                    //List<rackcellinfo> rs = new List<rackcellinfo>();
                    //List<boxcellusn> bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsn();
                    ////查询点位有机台的的点位
                    //foreach (var rr in rciss)
                    //{
                    //    List<boxrackcell> brcs = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rr.rackcell }).ToList();
                    //    foreach (var bb in brcs)
                    //    {
                    //        List<boxcellusn> bcus = bcuList.Where(o => o.box == bb.box).Where(o => !string.IsNullOrEmpty(o.usn)).ToList();
                    //        if (bcus.Count() == 0)
                    //        {
                    //            rr.status = 2;
                    //            rs.Add(rr);
                    //        }
                    //        else
                    //        {
                    //            rr.status = 1;
                    //            rs.Add(rr);
                    //        }
                    //    }
                    //}
                    //int ii = new RackCellSqlBll().UpdateRackCellList(rs);
                    #endregion

                    //Dictionary<string, object> dict = new Dictionary<string, object>();
                    //dict.Add("occupy", 1);
                    //new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", i1.rackcell);
                    //new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci.rackcell);

                    //占用起点、终点位
                    List<rackcellinfo> rss = new List<rackcellinfo>();
                    i1.occupy = 1; rss.Add(i1);
                    rci.occupy = 1; rss.Add(rci);
                    new RackCellSqlBll().UpdateRackCellList(rss);

                    string box1 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci.rackcell }).Select(o => o.box).FirstOrDefault();
                    if (box1 == null)
                    {
                        log.operationlog = $"请检查初始化数据: {rci.rackcell}货架仓位对应的box料框编号为空"; log.result = "失败";
                        brc.isok = true;
                        int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
                    }

                    brc.isok = false; new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
                    //await CallOther.Instance.CreateSingleTasks(i1, rci, "", brc.box, box1, brc, "MOVE_CTU1");
                    //log.operationlog = $"任务构建（单任务）执行完成"; log.result = "成功";
//TODO
                    //await CallOther.Instance.CreatePairedTasks(i1, rci, "", "Tally", brc.box, box1, brc);
                    log.operationlog = $"任务构建执行完成"; log.result = "成功";
                }
                //任务执行后，将机台理货的料框信息，存入表里，以供查询（完成任务时查询表里料框是否到位完成，若到位完成，开始理货）
                await new OutWarehouseSqlBll().AddOutWarehouse(new outwarehouse { robottaskcode = "理货任务", tlist = string.Join(",", boxs), count = boxs.Count(), isdone = "未完成" });
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                log.operationlog = $"手动接续理货流程失败: {e.Message}";
                log.result = "失败";
            }
            finally
            {
                await new SysOperationLogBll().AddOperationLog(log);
            }

            return Json(new { code = 200, msg = "执行完成" });
        }

        /// <summary>
        /// 根据参数查询USN-BOX-RACK
        /// </summary>
        /// <param name="page"></param>
        /// <param name="limit"></param>
        /// <param name="usn"></param>
        /// <param name="box"></param>
        /// <param name="rack"></param>
        /// <returns></returns>
        public async Task<string> QueryUSNBOXRACK(int page, int limit, string usn = "", string box = "", string rack = "")
        {
            List<object> data = new List<object>();
            List<boxcellusn> bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsn();
            List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();
            List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCell();
            List<pointinfo> piList = new PointSqlBll().QueryPoint();
            if (!string.IsNullOrEmpty(usn))
            {
                List<usninfo> uiList = new USNSqlBll().QueryUSNExpFuzzy(new usninfo { usn = usn });
                foreach (var item in uiList)
                {
                    string uu = string.Empty, bb = string.Empty, bbc = string.Empty, rrc = string.Empty, rr = string.Empty, ctucode = string.Empty, agvcode = string.Empty, area = string.Empty;
                    bool isok = false;
                    //uu = bcuList.Where(o => o.usn == item.usn).Select(o => o.usn).FirstOrDefault();
                    bb = bcuList.Where(o => o.usn == item.usn).Select(o => o.box).FirstOrDefault();
                    bbc = bcuList.Where(o => o.usn == item.usn).Select(o => o.boxcell).FirstOrDefault();
                    isok = bcuList.Where(o => o.usn == item.usn).Select(o => o.isok).FirstOrDefault();
                    if (!string.IsNullOrEmpty(bb))
                    {
                        rrc = brcList.Where(o => o.box == bb).Select(o => o.rackcell).FirstOrDefault();
                        if (!string.IsNullOrEmpty(rrc))
                        {
                            rr = rciList.Where(o => o.rackcell == rrc).Select(o => o.rack).FirstOrDefault();
                            ctucode = rciList.Where(o => o.rackcell == rrc).Select(o => o.usercallcode).FirstOrDefault();
                            if (!string.IsNullOrEmpty(rr))
                            {
                                agvcode = piList.Where(o => o.rack == rr).Select(o => o.usercallcode).FirstOrDefault();
                                area = piList.Where(o => o.rack == rr).Select(o => o.area).FirstOrDefault();
                            }
                        }
                    }

                    string agvcode1 = new PointSqlBll().QueryPointExp(new pointinfo { rack = rr }).Select(o => o.usercallcode).FirstOrDefault();

                    var usninfo = new
                    {
                        usn = item.usn,
                        isok = isok,
                        boxcell = bbc,
                        box = bb,
                        rackcell = rrc,
                        rack = rr,
                        ctucode = ctucode,
                        agvcode = agvcode,
                        area = area
                    };
                    data.Add(usninfo);
                }
                long count = data.Count();
                return JsonConvert.SerializeObject(new { code = 0, msg = "0", count = count, data = data });
            }
            else if (!string.IsNullOrEmpty(box))
            {
                List<boxcellusn> bcus = bcuList.Where(o => o.box.Contains(box)).ToList();
                foreach (var item in bcus)
                {
                    string rrc = brcList.Where(o => o.box == item.box).Select(o => o.rackcell).First();
                    string rr = rciList.Where(o => o.rackcell == rrc).Select(o => o.rack).First();
                    string ctucode = rciList.Where(o => o.rackcell == rrc).Select(o => o.usercallcode).First();
                    string agvcode = piList.Where(o => o.rack == rr).Select(o => o.usercallcode).FirstOrDefault();
                    string area = piList.Where(o => o.rack == rr).Select(o => o.area).FirstOrDefault();
                    //isok = bcuList.Where(o => o.usn == item.usn).Select(o => o.isok).FirstOrDefault();
                    var usninfo = new
                    {
                        usn = item.usn,
                        isok = item.isok,
                        boxcell = item.boxcell,
                        box = item.box,
                        rackcell = rrc,//brc.rackcell,
                        rack = rr,//rci.rack,
                        ctucode = ctucode,//rci.usercallcode,
                        agvcode = agvcode,//pi.usercallcode
                        area = area
                    };
                    data.Add(usninfo);
                }
                long count = data.Count();
                data = (data.Skip((page - 1) * limit).Take(limit)).ToList();
                return JsonConvert.SerializeObject(new { code = 0, msg = "0", count = count, data = data });
            }
            else if (!string.IsNullOrEmpty(rack))
            {
                List<rackcellinfo> rcis = rciList.Where(o => o.rack.Contains(rack)).ToList();
                foreach (var i1 in rcis)
                {
                    List<boxrackcell> brcs = brcList.Where(o => o.rackcell == i1.rackcell).ToList();
                    foreach (var i2 in brcs)
                    {
                        List<boxcellusn> bcus = bcuList.Where(o => o.box == i2.box).ToList();
                        foreach (var item in bcus)
                        {
                            string rrc = brcList.Where(o => o.box == item.box).Select(o => o.rackcell).First();
                            string rr = rciList.Where(o => o.rackcell == rrc).Select(o => o.rack).First();
                            string ctucode = rciList.Where(o => o.rackcell == rrc).Select(o => o.usercallcode).First();
                            string agvcode = piList.Where(o => o.rack == rr).Select(o => o.usercallcode).FirstOrDefault();
                            string area = piList.Where(o => o.rack == rr).Select(o => o.area).FirstOrDefault();

                            bool isok = false;
                            isok = bcuList.Where(o => o.usn == item.usn).Select(o => o.isok).FirstOrDefault();

                            var usninfo = new
                            {
                                usn = item.usn,
                                isok = isok,
                                boxcell = item.boxcell,
                                box = item.box,
                                rackcell = rrc,
                                rack = rr,
                                ctucode = ctucode,
                                agvcode = agvcode,
                                area = area
                            };
                            data.Add(usninfo);
                        }
                    }
                }
                long count = data.Count();
                data = (data.Skip((page - 1) * limit).Take(limit)).ToList();
                return JsonConvert.SerializeObject(new { code = 0, msg = "0", count = count, data = data });
            }

            return JsonConvert.SerializeObject(new { code = 0, msg = "0", count = 0, data = data });
        }
        public class OutUsnInfo
        {
            public string usn { get; set; }
            public string boxcell { get; set; }
            public string box { get; set; }
            public string rackcell { get; set; }
        }
        /// <summary>
        /// 手动刷枪显示
        /// 20251021 updat 
        /// </summary>
        /// <param name="page"></param>
        /// <param name="limit"></param>
        /// <param name="area"></param>
        /// <returns></returns>
        public string OutUsnShowNew(int page, int limit)
        {
            #region 抓取使用者身份及IP
            string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; // 处理代理转发
            if (string.IsNullOrWhiteSpace(ip))
            {
                ip = Request.UserHostAddress; // 直接获取客户端IP
            }
            sysuser su = Session["LoggedInUser"] as sysuser;
            if (su == null) su = new sysuser() { accountnumber = "forest" };
            #endregion
            string msg = string.Empty;
            long count = 0;
            List<OutUsnInfo> data = new List<OutUsnInfo>();
            try
            {
                List<pointinfo> piList = new PointSqlBll().QueryPointExp(new pointinfo { device = ip });
                if (piList != null && piList.Count > 0)
                {
                    List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCell();
                    List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();
                    List<outboundreturn> obrList = new OutboundReturnSqlBll().QueryOutboundReturn();
                    List<boxcellusn> bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsn();
                    foreach (pointinfo pit in piList)
                    {
                        if (!string.IsNullOrEmpty(pit.area)) { }
                        outboundreturn obr = obrList.Where(o => o.carriercode == pit.rack).FirstOrDefault();
                        if (obr == null)
                        {
                            continue;
                        }
                        string[] sArray = obr.tlist.Split(',');
                        List<string> usns = sArray.ToList();
                        foreach (var i4 in usns)
                        {
                            boxcellusn bcu = bcuList.Where(o => o.usn == i4).FirstOrDefault();
                            string boxcell = string.Empty;
                            string box = string.Empty;
                            string rackcell = string.Empty;
                            string rack = string.Empty;
                            if (bcu != null)
                            {
                                boxcell = bcu.boxcell.Substring(bcu.boxcell.Length - 2);
                                box = bcu.box;
                                rackcell = brcList.Where(o => o.box == box).Select(o => o.rackcell).FirstOrDefault();
                            }
                            data.Add(new OutUsnInfo
                            {
                                usn = i4,
                                boxcell = boxcell,
                                box = box,
                                rackcell = rackcell
                            });
                        }
                    }
                    //data = data.OrderBy(o => o.rackcell).OrderBy(o => o.boxcell).ToList();
                    data = data.OrderBy(o => o.boxcell).OrderBy(o => o.rackcell).ToList();

                    var pagedata = data.Skip((page - 1) * limit).Take(limit).ToList();
                    count = data.Count();
                    return JsonConvert.SerializeObject(new { code = 0, msg = msg, count = count, data = data });
                }
                else
                {
                    msg = $"IP：{ip}未绑定";
                    return JsonConvert.SerializeObject(new { code = 0, msg = msg });
                }
            }
            catch { msg = "异常"; }
            return JsonConvert.SerializeObject(new { code = 0, msg = msg, count = count, data = data });
        }

        /// <summary>
        /// CTN出库
        /// </summary>
        /// <param name="rackcell"></param>
        /// <returns></returns>
        public async Task<JsonResult> TransferOutForPackFunc(string rackcell)
        {
            #region 抓取使用者身份及IP
            string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; // 处理代理转发
            if (string.IsNullOrWhiteSpace(ip))
            {
                ip = Request.UserHostAddress; // 直接获取客户端IP
            }
            sysuser su = Session["LoggedInUser"] as sysuser;
            if (su == null) su = new sysuser() { accountnumber = "forest" };
            #endregion

            sysoperationlog log = new sysoperationlog { operationusers = su.accountnumber, operationip = ip, operationmodel = "手动作业", operating = "手动出库通知WMS", operatingtime = DateTime.UtcNow };

            int code = 111;
            string msg = "";
            if (string.IsNullOrEmpty(rackcell))
            {
                log.operationlog = $"rackcell为空";
                log.result = "失败";
                code = 111; msg = $"rackcell为空";
            }
            else
            {
                try
                {
                    msg = "执行失败，请查看日志";
                    List<boxcellusn> bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsn();
                    List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();

                    string box = brcList.Where(o => o.rackcell == rackcell).Select(o => o.box).FirstOrDefault();
                    if (string.IsNullOrEmpty(box))
                    {
                        log.operationlog = $"rackcell为{rackcell}对应的box为空";
                        log.result = "失败";
                        code = 111; msg = $"rackcell为{rackcell}对应的box为空";
                    }
                    else
                    {
                        outboundreturn obr = new OutboundReturnSqlBll().QueryOutboundReturnExp(new outboundreturn { carriercode = box }).FirstOrDefault();
                        outboundsingletask obst = new OutboundSingleTaskSqlBll().QueryOutboundSingleTaskFuzzy(new outboundsingletask { carriercodes = box }).FirstOrDefault();
                        if (obr != null)
                        {
                            string[] sArray = obr.tlist.Split(',');
                            List<string> usns = sArray.ToList();
                            foreach (var usn in usns)
                            {
                                #region 手动出库完成, 清除usn, 释放出来boxcell
                                int i = 0; int j = 0;
                                Dictionary<string, object> dd = new Dictionary<string, object>(); dd.Add("boxcell", "已出");
                                i = new USNSqlBll().UpdateUSNObj(dd, "usn", usn);

                                usnallocationrecord usnallocationrecord = new UsnAllocationRecordSqlBll().QueryUsnAllocationRecordExp(new usnallocationrecord { usn = usn }).FirstOrDefault();
                                new UsnAllocationRecordSqlBll().DeleteUsnAllocationRecord(usnallocationrecord);

                                List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = usn });
                                foreach (var i1 in bcus)
                                {
                                    i1.usn = "";
                                    i1.isok = false;
                                    j = new BoxCellUsnSqlBll().UpdateBoxCellUsn(i1);
                                }
                                obr.tlistlog += $",{usn}";
                                obr.count -= 1;

                                if (obst != null)
                                {
                                    obst.tlistlog += $",{usn}";
                                    obst.count -= 1;
                                }
                                #endregion
                            }
                            #region 判断出库货架box没有usn的rackcell，让其状态变为无机台可用状态
                            //判断出库货架box没有usn的rackcell，让其状态变为无机台可用状态
                            List<string> rackcells = brcList.Where(o => o.rackcell.Contains("H00037") || o.rackcell.Contains("H00061")).Select(o => o.rackcell).ToList();
                            List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCell();
                            List<rackcellinfo> rcis = rciList.Where(o => rackcells.Contains(o.rackcell)).ToList();
                            //List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExpList(rackcells);
                            foreach (var item in rcis)
                            {
                                string bb = brcList.Where(o => o.rackcell == item.rackcell).Select(o => o.box).FirstOrDefault();
                                List<boxcellusn> bcusss = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = bb });
                                int count = bcusss.Where(o => !string.IsNullOrEmpty(o.usn)).Count();
                                if (count == 0)
                                {
                                    item.status = 2;
                                    new RackCellSqlBll().UpdateRackCell(item);
                                }
                            }
                            #endregion
                            //通知WMS出库USN
                            bool boo = await CallOther.Instance.AGVTransferOutForPackAndTicketGI(obr.ittaskcode, usns, "ManualPackingAndTicket");
                            //bool boo = await CallOther.Instance.AGVTransferOutForPack(usns);
                            //bool boo = true;
                            if (boo)
                            {
                                code = 200; msg = "执行完成";
                                log.operationlog = $"通知WMS成功";
                                log.result = "成功";

                                new OutboundReturnSqlBll().UpdateOutboundReturn(obr);
                                if (obst != null) new OutboundSingleTaskSqlBll().UpdateOutboundSingleTask(obst);
                                if (obr.count <= 0)
                                {
                                    //回库
                                    List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = box });
                                    boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = box }).FirstOrDefault();

                                    #region [旧逻辑] CTU两两交换逻辑
                                    bool isok = await CallOther.Instance.AccessWMStoObtainLocation(bcus, brc, cfd: "NewCtuTask_Out");
                                    if (isok)
                                    {
                                        new OutboundReturnSqlBll().DeleteOutboundReturn(obr);
                                        if (obst != null) new OutboundSingleTaskSqlBll().DeleteOutboundSingleTask(obst);
                                    }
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
                                    //    if (ctutaskcount < 5)
                                    //    {
                                    //        ctu = ctucode;
                                    //        break;
                                    //    }
                                    //}
                                    //if (!string.IsNullOrEmpty(ctu))
                                    //{
                                    //    //直接close
                                    //    bool isok = await CallOther.Instance.AccessWMStoCloseBox(bcus, brc, true, ctucode: ctu);
                                    //    if (isok)
                                    //    {
                                    //        new OutboundReturnSqlBll().DeleteOutboundReturn(obr);
                                    //        if (obst != null) new OutboundSingleTaskSqlBll().DeleteOutboundSingleTask(obst);
                                    //    }
                                    //}
                                    #endregion
                                }
                            }
                            else
                            {
                                log.operationlog = $"自身清除成功，但通知WMS失败";
                                log.result = "失败";
                            }
                        }
                        else
                        {
                            outboundreturn obr1 = new OutboundReturnSqlBll().QueryOutboundReturnExp(new outboundreturn { carriercode = rackcell.Substring(0, 6) }).FirstOrDefault();
                            outboundsingletask obst1 = new OutboundSingleTaskSqlBll().QueryOutboundSingleTaskFuzzy(new outboundsingletask { carriercodes = rackcell.Substring(0, 6) }).FirstOrDefault();

                            if (obr1 != null)
                            {
                                string[] sArray = obr1.tlist.Split(',');
                                List<string> usns = sArray.ToList();
                                foreach (var usn in usns)
                                {
                                    #region 手动出库完成, 清除usn, 释放出来boxcell
                                    int i = 0; int j = 0;
                                    Dictionary<string, object> dd = new Dictionary<string, object>(); dd.Add("boxcell", "已出");
                                    i = new USNSqlBll().UpdateUSNObj(dd, "usn", usn);

                                    usnallocationrecord usnallocationrecord = new UsnAllocationRecordSqlBll().QueryUsnAllocationRecordExp(new usnallocationrecord { usn = usn }).FirstOrDefault();
                                    new UsnAllocationRecordSqlBll().DeleteUsnAllocationRecord(usnallocationrecord);

                                    List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = usn });
                                    foreach (var i1 in bcus)
                                    {
                                        i1.usn = "";
                                        i1.isok = false;
                                        j = new BoxCellUsnSqlBll().UpdateBoxCellUsn(i1);
                                    }
                                    obr1.tlistlog += $",{usn}";
                                    obr1.count -= 1;

                                    if (obst1 != null)
                                    {
                                        obst1.tlistlog += $",{usn}";
                                        obst1.count -= 1;
                                    }
                                    #endregion
                                }

                                #region 判断出库货架box没有usn的rackcell，让其状态变为无机台可用状态
                                //判断出库货架box没有usn的rackcell，让其状态变为无机台可用状态
                                List<pointinfo> pis = new PointSqlBll().QueryPoint().Where(o => o.area == "ManualPackingAndTicket" || o.area == "AutoPacking1" || o.area == "CTNPacking" || o.area == "ManualTicket").ToList();
                                foreach (var pi in pis)
                                {
                                    if (!string.IsNullOrEmpty(pi.rack))
                                    {
                                        List<string> rackcells = brcList.Where(o => o.rackcell.Contains(pi.rack)).Select(o => o.rackcell).ToList();
                                        List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCell();
                                        List<rackcellinfo> rcis = rciList.Where(o => rackcells.Contains(o.rackcell)).ToList();
                                        foreach (var item in rcis)
                                        {
                                            string bb = brcList.Where(o => o.rackcell == item.rackcell).Select(o => o.box).FirstOrDefault();
                                            List<boxcellusn> bcusss = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = bb });
                                            int count = bcusss.Where(o => !string.IsNullOrEmpty(o.usn)).Count();
                                            if (count == 0)
                                            {
                                                item.status = 2;
                                                new RackCellSqlBll().UpdateRackCell(item);
                                            }
                                        }
                                    }
                                }
                                #endregion
                                //通知WMS出库USN
                                bool boo = await CallOther.Instance.AGVTransferOutForPackAndTicketGI(obr1.ittaskcode, usns, "ManualPackingAndTicket");
                                //bool boo = await CallOther.Instance.AGVTransferOutForPack(usns);

                                //bool boo = true;
                                if (boo)
                                {
                                    code = 200; msg = "执行完成";
                                    log.operationlog = $"通知WMS成功";
                                    log.result = "成功";

                                    new OutboundReturnSqlBll().UpdateOutboundReturn(obr1);
                                    if (obst1 != null) new OutboundSingleTaskSqlBll().UpdateOutboundSingleTask(obst1);

                                    if (obr1.count <= 0)
                                    {
                                        taskrelationship trs = new TaskRelationshipSqlBll().QueryTaskRelationshipExp(new taskrelationship { carriercode = rackcell.Substring(0, 6) }).FirstOrDefault();

                                        Dictionary<string, object> dict = new Dictionary<string, object>();
                                        dict.Add("occupy", 1);
                                        new PointSqlBll().UpdatePointObj(dict, "usercallcode", trs.endpoint);
                                        new PointSqlBll().UpdatePointObj(dict, "usercallcode", trs.startpoint);

                                        AGVRequestEntity are = new AGVRequestEntity();
                                        are.taskType = "MOVEAGV";
                                        are.targetRoute = new List<PositionCodePathNew>();
                                        PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "SITE", code = trs.endpoint };
                                        PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "SITE", code = trs.startpoint };
                                        are.targetRoute.Add(pcpn0);
                                        are.targetRoute.Add(pcpn1);
                                        are.extra = new Model.Extra();
                                        are.extra.carrierInfo = new List<CarrierInfo>();
                                        CarrierInfo ci = new CarrierInfo { carrierCode = rackcell.Substring(0, 6) };
                                        are.extra.carrierInfo.Add(ci);
                                        TaskCode tc = new TaskCode { };
                                        AGVResEntity res = await new RCSBll().CreateTaskNew(are);
                                        tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                                        if (res.errorCode == "0")
                                        {
                                            ///待修改--ittasktype
                                            await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = "MoveOutTask回库", ittasktype = trs.ittasktype, tasktype = are.taskType, startpoint = pcpn0.code, endpoint = pcpn1.code, isreturn = "N", taskstatus = "任务已创建", isdone = "未完成", carriertype = "rack", carriercode = rackcell.Substring(0, 6), starttime = DateTime.UtcNow });
                                            await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "回库任务", operating = "出库后剩余触发回库", operationlog = $"货架{rackcell.Substring(0, 6)}回库任务: 从{trs.endpoint}到{trs.startpoint}, 任务单号为: {tc.robotTaskCode}", result = "成功", operatingtime = DateTime.UtcNow });
                                        }
                                        else
                                        {
                                            await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "回库任务", operating = "出库后剩余触发回库", operationlog = $"货架{rackcell.Substring(0, 6)}回库任务执行失败:{res.message}", result = "失败", operatingtime = DateTime.UtcNow });
                                        }

                                        ////回库
                                        //List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = box });
                                        //boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = box }).FirstOrDefault();
                                        //bool isok = await CallOther.Instance.AccessWMStoObtainLocation(bcus, brc);
                                        //if (isok) new OutboundReturnSqlBll().DeleteOutboundReturn(obr1);

                                        new OutboundReturnSqlBll().DeleteOutboundReturn(obr1);
                                        if (obst1 != null) new OutboundSingleTaskSqlBll().DeleteOutboundSingleTask(obst1);
                                    }
                                }
                                else
                                {
                                    log.operationlog = $"自身清除成功，但通知WMS失败";
                                    log.result = "失败";
                                }
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                    log.operationlog = $"手动出库通知WMS失败: {e.Message}";
                    log.result = "失败";
                    code = 0; msg = e.Message;
                }
                finally
                {
                    await new SysOperationLogBll().AddOperationLog(log);
                }
            }
            return Json(new { code = code, msg = msg }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// 手动出库刷枪下架 
        /// 20250821-10:14 updat
        /// 20251021-20:14 updat area根据出库表中区域传参
        /// 20251022-15:14 updat AGVTransferOutForPackAndTicketGI传packMachineNo；
        /// </summary>
        /// <param name="targetusn"></param>
        /// <returns></returns>
        public async Task<JsonResult> TransferOutForPackFunc1(string targetusn)
        {
            #region 抓取使用者身份及IP
            string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; // 处理代理转发
            if (string.IsNullOrWhiteSpace(ip))
            {
                ip = Request.UserHostAddress; // 直接获取客户端IP
            }
            sysuser su = Session["LoggedInUser"] as sysuser;
            if (su == null) su = new sysuser() { accountnumber = "forest" };
            #endregion

            sysoperationlog log = new sysoperationlog { operationusers = su.accountnumber, operationip = ip, operationmodel = "出库", operating = "手动刷枪下架", operatingtime = DateTime.UtcNow };

            int code = 111;
            string msg = "";
            if (string.IsNullOrEmpty(targetusn))
            {
                log.operationlog = $"usn为空";
                log.result = "失败";
                code = 111; msg = $"usn为空";
            }
            else
            {
                try
                {
                    msg = "执行失败，请查看日志";
                    List<boxcellusn> bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsn();
                    List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();

                    //usn合法存在，才走下一步
                    List<usninfo> uis = new USNSqlBll().QueryUSNExp(new usninfo { usn = targetusn });
                    if (uis.Count > 0)
                    {
                        outboundreturn or = new OutboundReturnSqlBll().QueryOutboundReturnFuzzy(new outboundreturn { tlist = targetusn }).FirstOrDefault();
                        if (or != null)
                        {
                            if (string.IsNullOrEmpty(or.tlistlog)) or.tlistlog = "";
                            //相同的usn传入不处理
                            if (or.tlistlog.Contains(targetusn))
                            {

                            }
                            else
                            {
                                or.count = or.count - 1; or.tlistlog += $",{targetusn}"; new OutboundReturnSqlBll().UpdateOutboundReturn(or);
                                pointinfo pit = new PointSqlBll().QueryPointExp(new pointinfo { device = ip }).FirstOrDefault();
                                string area = or.cfd;
                                string packMachineNo = string.Empty;
                                switch (area)
                                {
                                    case "ManualPacking": packMachineNo = "MPACKH"; break;
                                    case "ManualPacking2": packMachineNo = "MPACKH2"; break;
                                    case "ManualPacking3": packMachineNo = "MPACKH3"; break;
                                }

                                if (targetusn != "test")
                                {
                                    //通知WMS出库USN
                                    bool boo = await CallOther.Instance.AGVTransferOutForPackAndTicketGI(or.ittaskcode, new List<string> { targetusn }, area, packMachineNo);
                                    if (boo)
                                    {
                                        usninfo ui = new USNSqlBll().QueryUSNExp(new usninfo { usn = targetusn }).FirstOrDefault();
                                        new USNSqlBll().DeleteUSN(ui);

                                        usnallocationrecord usnallocationrecord = new UsnAllocationRecordSqlBll().QueryUsnAllocationRecordExp(new usnallocationrecord { usn = targetusn }).FirstOrDefault();
                                        new UsnAllocationRecordSqlBll().DeleteUsnAllocationRecord(usnallocationrecord);
                                    }
                                }
                                #region 自动出库完成, 清除usn, 释放出来boxcell
                                int i = 0; int j = 0;
                                Dictionary<string, object> dd = new Dictionary<string, object>(); dd.Add("boxcell", "已出");
                                i = new USNSqlBll().UpdateUSNObj(dd, "usn", targetusn);
                                List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = targetusn });
                                foreach (var i1 in bcus)
                                {
                                    i1.usn = "";
                                    i1.isok = false;
                                    j = new BoxCellUsnSqlBll().UpdateBoxCellUsn(i1);
                                }
                                #endregion
                                log.operationlog = $"{targetusn} 已下架！";

                                if (or.count == 0)//出库完成
                                {
                                    if (or.carriertype == "rack")
                                    {
                                        try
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
                                                await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = "MoveOutTask回库", ittasktype = trs.ittasktype == "MOVE" ? "PalletPacking" : trs.ittasktype, tasktype = are.taskType, startpoint = pcpn0.code, endpoint = pcpn1.code, isreturn = "N", taskstatus = "任务已创建", isdone = "未完成", carriertype = "rack", carriercode = or.carriercode, starttime = DateTime.UtcNow });
                                                await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "回库任务", operating = "出库后剩余触发回库", operationlog = $"货架{or.carriercode}回库任务: 从{startpoint.usercallcode}到{trs.startpoint}, 任务单号为: {tc.robotTaskCode}", result = "成功", operatingtime = DateTime.UtcNow });
                                            }
                                            else
                                            {
                                                await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "回库任务", operating = "出库后剩余触发回库", operationlog = $"货架{or.carriercode}回库任务执行失败:{res.message}", result = "失败", operatingtime = DateTime.UtcNow });
                                            }

                                            //判断出库货架box没有usn的rackcell，让其状态变为无机台可用状态
                                            List<pointinfo> pis = new PointSqlBll().QueryPoint().Where(o => o.area == "ManualPackingAndTicket" || o.area == "AutoPacking1" || o.area == "CTNPacking" || o.area == "ManualPacking" || o.area == "ManualPacking2" || o.area == "ManualPacking3").ToList();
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
                                        catch (Exception ex) { log.operationlog += $"货架{or.carriercode} 回库处理流程发生异常:{ex.Message}！"; }
                                    }
                                    else if (or.carriertype == "box")
                                    {
                                        try
                                        {
                                            boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = or.carriercode }).FirstOrDefault();
                                            List<boxcellusn> bbs = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = brc.box });

                                            #region [旧逻辑] CTU两两交换逻辑
                                            await CallOther.Instance.AccessWMStoObtainLocation(bbs, brc, cfd: "NewCtuTask_Out");
                                            #endregion

                                            //判断出库货架box没有usn的rackcell，让其状态变为无机台可用状态
                                            List<string> rackcells = brcList.Where(o => o.rackcell.Contains("H00037") || o.rackcell.Contains("H00061")).Select(o => o.rackcell).ToList();
                                            List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCell();
                                            List<rackcellinfo> rcis = rciList.Where(o => rackcells.Contains(o.rackcell)).ToList();
                                            //List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExpList(rackcells);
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
                                        catch (Exception ex) { log.operationlog += $"货架{or.carriercode} 回库处理流程发生异常:{ex.Message}！"; }
                                    }

                                    new OutboundReturnSqlBll().DeleteOutboundReturn(or);
                                    log.operationlog += $"手动出库刷枪下架: 货架{or.carriercode} 下架完成！";
                                }
                            }
                            log.result = "成功";
                            msg = "执行成功";
                            code = 200;
                        }
                    }
                }
                catch (Exception e)
                {
                    await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                    log.operationlog = $"手动出库刷枪下架 异常: {e.Message}";
                    log.result = "失败";
                    code = 111; msg = e.Message;
                }
                finally
                {
                    await new SysOperationLogBll().AddOperationLog(log);
                }
            }
            return Json(new { code = code, msg = msg }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// 显示任务重发相关数据
        /// </summary>
        /// <param name="page"></param>
        /// <param name="limit"></param>
        /// <param name="robottaskcode"></param>
        /// <param name="ittaskcode"></param>
        /// <param name="ittasktype"></param>
        /// <param name="startpoint"></param>
        /// <param name="endpoint"></param>
        /// <param name="carriertype"></param>
        /// <param name="carriercode"></param>
        /// <returns></returns>
        public string ResendTaskFunc(int page, int limit, string robottaskcode = "", string ittaskcode = "", string ittasktype = "", string startpoint = "", string endpoint = "", string carriertype = "", string carriercode = "")
        {
            List<string> TaskType = new List<string>() { "Tally", "AGVTicketGI", "PalletPacking", "CTNPacking", "OOBCTU" };
            List<taskrelationship> trsList = new TaskRelationshipSqlBll().QueryTaskRelationshipFuzzy(new taskrelationship { robottaskcode = robottaskcode, ittaskcode = ittaskcode, startpoint = startpoint, endpoint = endpoint, isdone = "已取消", carriertype = carriertype, carriercode = carriercode });
            List<taskrelationship> trss = trsList.Where(o => TaskType.Contains(o.ittasktype)).ToList();
            var data = trss.Select(item => new
            {
                id = item.id,
                robottaskcode = item.robottaskcode,
                ittaskcode = item.ittaskcode,
                ittasktype = item.ittasktype,
                tasktype = item.tasktype,
                startpoint = item.startpoint,
                endpoint = item.endpoint,
                isreturn = item.isreturn,
                taskstatus = item.taskstatus,
                isdone = item.isdone,
                carriertype = item.carriertype,
                carriercode = item.carriercode,
                starttime = item.starttime.AddHours(8).ToString("yyyy-MM-dd HH:mm:ss"),
                endtime = item.endtime.AddHours(8).ToString("yyyy-MM-dd HH:mm:ss"),
            });
            long count = data.Count();
            data = (data.Skip((page - 1) * limit).Take(limit)).ToList();
            return JsonConvert.SerializeObject(new { code = 0, msg = "", count = count, data = data });
        }

        /// <summary>
        /// 手动重发功能
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<JsonResult> ManualResendTask(int id)
        {
            #region 抓取使用者身份及IP
            string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; // 处理代理转发
            if (string.IsNullOrWhiteSpace(ip))
            {
                ip = Request.UserHostAddress; // 直接获取客户端IP
            }
            sysuser su = Session["LoggedInUser"] as sysuser;
            if (su == null) su = new sysuser() { accountnumber = "forest" };
            #endregion

            sysoperationlog log = new sysoperationlog { operationusers = su.accountnumber, operationip = ip, operationmodel = "手动作业", operating = "重发RCS任务", operatingtime = DateTime.UtcNow };

            taskrelationship trs = new TaskRelationshipSqlBll().QueryTaskRelationshipExp(new taskrelationship { id = id }).FirstOrDefault();
            List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCell();
            List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();
            try
            {
                switch (trs.ittasktype) //任务重发，不考虑起点，默认起点在原位置
                {
                    case "Tally":
                        if (true)
                        {
                            rackcellinfo rci0 = rciList.Where(o => o.usercallcode == trs.startpoint).FirstOrDefault();                      //[重发任务]起点不变
                            rackcellinfo rci1 = rciList.Where(o => o.area == "Tally" && o.status == 2 && o.occupy == 2).FirstOrDefault();   //[重发任务]终点在tally区重新找一个
                            if (rci1 == null)
                            {
                                log.operationlog = $"重发失败, 等待下一次重发: 料框{trs.carriercode}-理货区的范围中均无空闲且安全的点位"; log.result = "失败";
                                #region 修正有无机台状态
                                //List<rackcellinfo> rs = new List<rackcellinfo>();
                                //List<string> boxs = new List<string>() { trs.carriercode };
                                //List<string> rackcellList = new BoxRackCellSqlBll().QueryBoxRackCellExpList(boxs).Select(o => o.rackcell).ToList();
                                //List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExpList(rackcellList);
                                //List<boxcellusn> bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsn();
                                ////查询点位有机台的的点位
                                //foreach (var rr in rcis)
                                //{
                                //    List<boxrackcell> brcs = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rr.rackcell }).ToList();
                                //    foreach (var bb in brcs)
                                //    {
                                //        List<boxcellusn> bcus = bcuList.Where(o => o.box == bb.box).Where(o => !string.IsNullOrEmpty(o.usn)).ToList();
                                //        if (bcus.Count() == 0)
                                //        {
                                //            rr.status = 2;
                                //            rs.Add(rr);
                                //        }
                                //        else
                                //        {
                                //            rr.status = 1;
                                //            rs.Add(rr);
                                //        }
                                //    }
                                //}
                                //int i = new RackCellSqlBll().UpdateRackCellList(rs);
                                #endregion
                                //[永远不，直至任务完成为止] 恢复box的可用状态
                                //brc.isok = true; new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
                                break;
                            }
                            string box1 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci1.rackcell }).Select(o => o.box).FirstOrDefault();
                            if (string.IsNullOrEmpty(box1))
                            {
                                log.operationlog = $"重发失败, 等待下一次重发: {rci1.rackcell}货架仓位对应的box料框编号为空"; log.result = "失败";
                                //[永远不，直至任务完成为止] 恢复box的可用状态
                                //brc.isok = true; new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
                                break;
                            }

                            //Dictionary<string, object> dict = new Dictionary<string, object>();
                            //dict.Add("occupy", 1);
                            //new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci0.rackcell);
                            //new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci1.rackcell);

                            //占用起点、终点位
                            List<rackcellinfo> rss = new List<rackcellinfo>();
                            rci0.occupy = 1; rss.Add(rci0);
                            rci1.occupy = 1; rss.Add(rci1);
                            new RackCellSqlBll().UpdateRackCellList(rss);
                            ////占用终点
                            //rci1.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci1);

                            boxrackcell brc0 = brcList.Where(o => o.box == trs.carriercode).FirstOrDefault();     //虚构一个起始点料框数据进去，避免任务触发失败-系统恢复料框可用状态
//TODU
                            //bool boo = await CallOther.Instance.CreatePairedTasks(rci0, rci1, trs.ittaskcode, trs.ittasktype, trs.carriercode, box1, brc0, robottaskcode: "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"));
                            //if (boo)
                            //{
                            //    trs.isdone = "已重发";
                            //    log.operationlog = $"已重发, 料框{trs.carriercode}-任务重发成功"; log.result = "成功";
                            //}
                            //else
                            //{
                            //    log.operationlog = $"重发失败, 等待下一次重发: {rci1.rackcell}货架仓位对应的box料框编号为空"; log.result = "失败";
                            //}
                        }
                        break;
                    case "AGVTicketGI":
                        if (trs.carriertype == "box")
                        {
                            rackcellinfo rci0 = rciList.Where(o => o.usercallcode == trs.startpoint).FirstOrDefault();                      //[重发任务]起点不变
                            rackcellinfo targetrci = rciList.Where(o => o.usercallcode == trs.endpoint).FirstOrDefault();                   //[重发任务]终点在原来的终点条件里重新找一个
                            rackcellinfo rci1 = rciList.Where(o => o.area == targetrci.area && o.status == 2 && o.occupy == 2).FirstOrDefault();
                            if (rci1 == null)
                            {
                                log.operationlog = $"重发失败, 等待下一次重发: 料框{trs.carriercode}-没有找到Area-device为{targetrci.area}的空闲且安全的工作站点"; log.result = "失败";
                                break;
                            }
                            string box1 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci1.rackcell }).Select(o => o.box).FirstOrDefault();
                            if (string.IsNullOrEmpty(box1))
                            {
                                log.operationlog = $"重发失败, 等待下一次重发: {rci1.rackcell}货架仓位对应的box料框编号为空"; log.result = "失败";
                                //[永远不，直至任务完成为止] 恢复box的可用状态
                                //brc.isok = true; new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
                                break;
                            }
                            //占用起点、终点位
                            List<rackcellinfo> rss = new List<rackcellinfo>();
                            rci0.occupy = 1; rss.Add(rci0);
                            rci1.occupy = 1; rss.Add(rci1);
                            new RackCellSqlBll().UpdateRackCellList(rss);
                            ////占用终点位
                            //rci1.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci1);

                            boxrackcell brc0 = brcList.Where(o => o.box == trs.carriercode).FirstOrDefault();     //虚构一个起始点料框数据进去，避免任务触发失败-系统恢复料框可用状态
//TODO
                            //await CallOther.Instance.CreatePairedTasks(rci0, rci1, trs.ittaskcode, trs.ittasktype, trs.carriercode, box1, brc0, robottaskcode: "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), tasktype: "FACTUPufAde");

                            trs.isdone = "已重发";
                            log.operationlog = $"已重发: 料框{trs.carriercode}-任务重发成功"; log.result = "成功";
                        }
                        else
                        {
                            pointinfo pi0 = new PointSqlBll().QueryPointExp(new pointinfo { usercallcode = trs.startpoint }).FirstOrDefault();                      //[重发任务]起点不变
                            pointinfo targetpi = new PointSqlBll().QueryPointExp(new pointinfo { usercallcode = trs.endpoint }).FirstOrDefault();                   //[重发任务]终点在原来的终点条件里重新找一个
                            pointinfo pi1 = new PointSqlBll().QueryPointExp(new pointinfo { area = targetpi.area, status = 2, occupy = 2 }).FirstOrDefault();

                            if (pi1 != null)
                            {
                                //Dictionary<string, object> dic = new Dictionary<string, object>(); dic.Add("occupy", 1); int j = new PointSqlBll().UpdatePointObj(dic, "usercallcode", pi1.usercallcode);
                                pi1.occupy = 1; new PointSqlBll().UpdatePoint(pi1);
                                AGVRequestEntity are = new AGVRequestEntity();
                                if (!string.IsNullOrEmpty(trs.robottaskcode)) { are.robotTaskCode = trs.robottaskcode; }
                                are.taskType = trs.tasktype;
                                are.targetRoute = new List<PositionCodePathNew>();
                                PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "SITE", code = pi0.usercallcode };
                                PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "SITE", code = pi1.usercallcode };
                                are.targetRoute.Add(pcpn0);
                                are.targetRoute.Add(pcpn1);
                                are.extra = new Model.Extra();
                                are.extra.carrierInfo = new List<CarrierInfo>();
                                CarrierInfo ci = new CarrierInfo { carrierCode = trs.carriercode };
                                are.extra.carrierInfo.Add(ci);
                                AGVResEntity res = await new RCSBll().CreateTaskNew(are);

                                TaskCode tc = new TaskCode { };
                                tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                                if (res.errorCode == "0")
                                {
                                    log.operationlog = $"已重发: 货架{trs.carriercode}-从{pcpn0.code}搬运到{pcpn1.code},任务单号为:{tc.robotTaskCode}";
                                    log.result = "成功";
                                    await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship
                                    {
                                        robottaskcode = tc.robotTaskCode,
                                        ittaskcode = trs.ittaskcode,
                                        ittasktype = trs.ittasktype,
                                        tasktype = are.taskType,
                                        startpoint = pi0.usercallcode,
                                        endpoint = pi1.usercallcode,
                                        isreturn = "Y",
                                        taskstatus = "任务已创建",
                                        isdone = "未完成",
                                        carriertype = "rack",
                                        carriercode = trs.carriercode,
                                        starttime = DateTime.UtcNow
                                    });
                                }
                                else
                                {
                                    log.operationlog = $"重发失败, 等待下一次重发: 货架{trs.carriercode}-在Area-device为{pi1.device}的任务, {res.message}";
                                    log.result = "失败";
                                    Dictionary<string, object> d = new Dictionary<string, object>(); d.Add("occupy", 2); new PointSqlBll().UpdatePointObj(d, "usercallcode", pi1.usercallcode);
                                }

                                trs.isdone = "已重发";
                            }
                            else
                            {
                                log.operationlog = $"重发失败, 等待下一次重发: 货架{trs.carriercode}-没有找到Area-device为{pi1.device}的工作站点";
                                log.result = "失败";
                            }
                        }
                        break;
                    case "PalletPacking":
                        if (trs.carriertype == "box")
                        {
                            rackcellinfo rci0 = rciList.Where(o => o.usercallcode == trs.startpoint).FirstOrDefault();                      //[重发任务]起点不变
                            rackcellinfo targetrci = rciList.Where(o => o.usercallcode == trs.endpoint).FirstOrDefault();                   //[重发任务]终点在原来的终点条件里重新找一个
                            rackcellinfo rci1 = rciList.Where(o => o.area == targetrci.area && o.status == 2 && o.occupy == 2).FirstOrDefault();
                            if (rci1 == null)
                            {
                                log.operationlog = $"重发失败, 等待下一次重发: 料框{trs.carriercode}-没有找到Area-device为{targetrci.area}的空闲且安全的工作站点"; log.result = "失败";
                                break;
                            }
                            string box1 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci1.rackcell }).Select(o => o.box).FirstOrDefault();
                            if (string.IsNullOrEmpty(box1))
                            {
                                log.operationlog = $"重发失败, 等待下一次重发: {rci1.rackcell}货架仓位对应的box料框编号为空"; log.result = "失败";
                                //[永远不，直至任务完成为止] 恢复box的可用状态
                                //brc.isok = true; new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
                                break;
                            }

                            //占用起点、终点位
                            List<rackcellinfo> rss = new List<rackcellinfo>();
                            rci0.occupy = 1; rss.Add(rci0);
                            rci1.occupy = 1; rss.Add(rci1);
                            new RackCellSqlBll().UpdateRackCellList(rss);
                            ////占用终点位
                            //rci1.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci1);

                            boxrackcell brc0 = brcList.Where(o => o.box == trs.carriercode).FirstOrDefault();     //虚构一个起始点料框数据进去，避免任务触发失败-系统恢复料框可用状态
//TODO
                            //await CallOther.Instance.CreatePairedTasks(rci0, rci1, trs.ittaskcode, trs.ittasktype, trs.carriercode, box1, brc0, robottaskcode: "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), tasktype: "FACTUPufAde");

                            trs.isdone = "已重发";
                            log.operationlog = $"已重发: 料框{trs.carriercode}-任务重发成功"; log.result = "成功";
                        }
                        else
                        {
                            pointinfo pi0 = new PointSqlBll().QueryPointExp(new pointinfo { usercallcode = trs.startpoint }).FirstOrDefault();                      //[重发任务]起点不变
                            pointinfo targetpi = new PointSqlBll().QueryPointExp(new pointinfo { usercallcode = trs.endpoint }).FirstOrDefault();                   //[重发任务]终点在原来的终点条件里重新找一个
                            pointinfo pi1 = new PointSqlBll().QueryPointExp(new pointinfo { area = targetpi.area, status = 2, occupy = 2 }).FirstOrDefault();

                            if (pi1 != null)
                            {
                                //Dictionary<string, object> dic = new Dictionary<string, object>(); dic.Add("occupy", 1); int j = new PointSqlBll().UpdatePointObj(dic, "usercallcode", pi1.usercallcode);
                                pi1.occupy = 1; new PointSqlBll().UpdatePoint(pi1);
                                AGVRequestEntity are = new AGVRequestEntity();
                                //if (!string.IsNullOrEmpty(trs.robottaskcode)) { are.robotTaskCode = trs.robottaskcode; }
                                are.taskType = trs.tasktype;
                                are.targetRoute = new List<PositionCodePathNew>();
                                PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "SITE", code = pi0.usercallcode };
                                PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "SITE", code = pi1.usercallcode };
                                are.targetRoute.Add(pcpn0);
                                are.targetRoute.Add(pcpn1);
                                are.extra = new Model.Extra();
                                are.extra.carrierInfo = new List<CarrierInfo>();
                                CarrierInfo ci = new CarrierInfo { carrierCode = trs.carriercode };
                                are.extra.carrierInfo.Add(ci);
                                AGVResEntity res = await new RCSBll().CreateTaskNew(are);

                                TaskCode tc = new TaskCode { };
                                tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                                if (res.errorCode == "0")
                                {
                                    log.operationlog = $"已重发: 货架{trs.carriercode}-从{pcpn0.code}搬运到{pcpn1.code},任务单号为:{tc.robotTaskCode}";
                                    log.result = "成功";
                                    await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship
                                    {
                                        robottaskcode = tc.robotTaskCode,
                                        ittaskcode = trs.ittaskcode,
                                        ittasktype = trs.ittasktype,
                                        tasktype = are.taskType,
                                        startpoint = pi0.usercallcode,
                                        endpoint = pi1.usercallcode,
                                        isreturn = "Y",
                                        taskstatus = "任务已创建",
                                        isdone = "未完成",
                                        carriertype = "rack",
                                        carriercode = trs.carriercode,
                                        starttime = DateTime.UtcNow
                                    });
                                }
                                else
                                {
                                    log.operationlog = $"重发失败, 等待下一次重发: 货架{trs.carriercode}-在Area-device为{pi1.device}的任务, {res.message}";
                                    log.result = "失败";
                                    Dictionary<string, object> d = new Dictionary<string, object>(); d.Add("occupy", 2); new PointSqlBll().UpdatePointObj(d, "usercallcode", pi1.usercallcode);
                                }

                                trs.isdone = "已重发";
                            }
                            else
                            {
                                log.operationlog = $"重发失败, 等待下一次重发: 货架{trs.carriercode}-没有找到Area-device为{pi1.device}的工作站点";
                                log.result = "失败";
                            }
                        }
                        break;
                    case "CTNPacking":
                        if (trs.carriertype == "box")
                        {
                            rackcellinfo rci0 = rciList.Where(o => o.usercallcode == trs.startpoint).FirstOrDefault();                      //[重发任务]起点不变
                            string targetrciarea = rciList.Where(o => o.usercallcode == trs.endpoint).Select(o => o.area).FirstOrDefault();                   //[重发任务]终点在原来的终点条件里重新找一个
                            rackcellinfo rci1 = rciList.Where(o => o.area == targetrciarea && o.status == 2 && o.occupy == 2).FirstOrDefault();
                            if (rci1 == null)
                            {
                                log.operationlog = $"重发失败, 等待下一次重发: 料框{trs.carriercode}-没有找到Area-device为{targetrciarea}的空闲且安全的工作站点"; log.result = "失败";
                                break;
                            }
                            string box1 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci1.rackcell }).Select(o => o.box).FirstOrDefault();
                            if (string.IsNullOrEmpty(box1))
                            {
                                log.operationlog = $"重发失败, 等待下一次重发: {rci1.rackcell}货架仓位对应的box料框编号为空"; log.result = "失败";
                                //[永远不，直至任务完成为止] 恢复box的可用状态
                                //brc.isok = true; new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
                                break;
                            }

                            //占用起点、终点位
                            List<rackcellinfo> rss = new List<rackcellinfo>();
                            rci0.occupy = 1; rss.Add(rci0);
                            rci1.occupy = 1; rss.Add(rci1);
                            new RackCellSqlBll().UpdateRackCellList(rss);
                            ////占用终点位
                            //rci1.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci1);

                            boxrackcell brc0 = brcList.Where(o => o.box == trs.carriercode).FirstOrDefault();     //虚构一个起始点料框数据进去，避免任务触发失败-系统恢复料框可用状态
//TODO                            
                            //await CallOther.Instance.CreatePairedTasks(rci0, rci1, trs.ittaskcode, trs.ittasktype, trs.carriercode, box1, brc0, robottaskcode: "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), tasktype: "FACTUPufAde");

                            trs.isdone = "已重发";
                            log.operationlog = $"已重发: 料框{trs.carriercode}-任务重发成功"; log.result = "成功";
                        }
                        break;
                    case "OOBCTU":
                        break;
                }
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                log.operationlog = $"重发RCS任务失败: {e.Message}";
                log.result = "失败";
            }
            finally
            {
                new TaskRelationshipSqlBll().UpdateTaskRelationship(trs);
                await new SysOperationLogBll().AddOperationLog(log);
            }
            return Json(new { code = 200, msg = "已重发" }, JsonRequestBehavior.AllowGet);
        }


        /// <summary>
        /// [绑定] 绑定
        /// </summary>
        /// <param name="usn"></param>
        /// <param name="rackcell"></param>
        /// <returns></returns>
        public async Task<JsonResult> BindFunc(string usercallcode, string boxcell)
        {
            #region 抓取使用者身份及IP
            string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; // 处理代理转发
            if (string.IsNullOrWhiteSpace(ip))
            {
                ip = Request.UserHostAddress; // 直接获取客户端IP
            }
            sysuser su = Session["LoggedInUser"] as sysuser;
            if (su == null) su = new sysuser() { accountnumber = "forest" };
            #endregion

            sysoperationlog log = new sysoperationlog { operationusers = su.accountnumber, operationip = ip, operationmodel = "手动作业", operating = "手动刷枪绑定", operatingtime = DateTime.UtcNow };

            string code = string.Empty;
            try
            {
                //绑定boxcell和rackcell
                var box = new BoxCellUsnSqlBll().QueryBoxCellUsnObj("boxcell", boxcell).Select(o => o.box).FirstOrDefault();
                if (!string.IsNullOrEmpty(box))
                {
                    AGVResEntity res = await CallOther.Instance.BindStorageHandNew("CTU", usercallcode, box, "BIND");
                    if (res.errorCode == "0")
                    {
                        log.operationlog = $"绑定{usercallcode}和{box}关系绑定成功";
                        log.result = "成功";
                    }
                    else
                    {
                        log.operationlog = $"绑定{usercallcode}和{box}关系绑定失败, 错误信息:{res.message}";
                        log.result = "失败";
                    }
                }
                else
                {
                    log.operationlog = $"绑定{boxcell}和{usercallcode}关系绑定失败: 料框储位{boxcell}不在数据库里";
                    log.result = "失败";
                    return Json(new { code = "111", msg = $"boxcell:{boxcell} 不存在森林系统数据库，请寻找相关人员维护此数据" }, JsonRequestBehavior.AllowGet);
                }

                code = "200";
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                log.operationlog = $"绑定{boxcell}和{usercallcode}关系绑定失败: {e.Message}";
                log.result = "失败";
            }
            finally
            {
                await new SysOperationLogBll().AddOperationLog(log);
            }

            return Json(new
            {
                code = code,
                msg = "绑定成功"
            }, JsonRequestBehavior.AllowGet);
        }

        public async Task<JsonResult> SimulatedArmFunc(string usn)
        {

            string IP = CallOther.Instance.GetCallerIP();

            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();
            string Result = string.Empty; string Message = string.Empty;

            List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();

            sysinterface sif = new sysinterface(); sif.operationip = IP; sif.caller = "上位机"; sif.provider = "Forest"; sif.interfacename = "Arm"; sif.methodparameters = data; sif.starttime = DateTime.UtcNow;

            //手臂发起挑机台完成
            if (true)
            {
                #region 单任务触发
                usninfo lastusn = new USNSqlBll().QueryUSNExp(new usninfo { usn = usn }).FirstOrDefault();

                //查询USN对应的boxcell数据，此时主要使用boxcell对应的box
                boxcellusn bcu = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = usn }).FirstOrDefault();

                if (bcu != null)
                {
                    bcu.isok = true; new BoxCellUsnSqlBll().UpdateBoxCellUsn(bcu);

                    //查询对应box里的所有boxcell数据
                    List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = bcu.box });

                    //查询对应box里的rackcell数据
                    boxrackcell brc = brcList.Where(o => o.box == bcu.box).FirstOrDefault();

                    rackcellinfo rrci = new rackcellinfo();
                    if (brc != null) rrci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell }).FirstOrDefault();


                    if (brc != null)
                    {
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
                                    //Dictionary<string, object> dict = new Dictionary<string, object>();
                                    //dict.Add("occupy", 1);
                                    //new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci.rackcell);
                                    //new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci0.rackcell);

                                    //占用起点、终点位
                                    List<rackcellinfo> rss = new List<rackcellinfo>();
                                    rci0.occupy = 1; rss.Add(rci0);
                                    rci.occupy = 1; rss.Add(rci);
                                    new RackCellSqlBll().UpdateRackCellList(rss);

                                    brc.isok = false; new BoxRackCellSqlBll().UpdateBoxRackCell(brc);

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
                                    //await CallOther.Instance.CreatePairedTasks(rci0, rci, "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), "OOBCTU", box0, box, brc);
                                    log.operationlog = $"任务已添加到队列"; log.result = "成功";
                                }

                                await new SysOperationLogBll().AddOperationLog(log);
                            }
                        }
                        else                                  //非OOB入WMS，询问WMS入库区哪个货架
                        {
                            //查询usn是否是最后一台，如果是，直接结框(逻辑错误，要将onlyone排除在外)
                            var isValidCase = lastusn.lastusnflag == "Y" && lastusn.onlyoneusnflag == "N";
                            //判断所有boxcell数据里，是否包含为空的usn
                            var count = bcus.Where(b => !string.IsNullOrEmpty(b.usn) && b.isok).Count();
                            if (isValidCase || count == 4)
                            {
                                string line = rrci != null ? rrci.device : "";
                                #region [旧逻辑] CTU两两交换逻辑
                                await CallOther.Instance.AccessWMStoObtainLocation(bcus, brc, line: line);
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
                                //    if (ctutaskcount < 5)
                                //    {
                                //        ctu = ctucode;
                                //        break;
                                //    }
                                //}
                                //if (!string.IsNullOrEmpty(ctu))
                                //{
                                //    //直接close
                                //    bool isok = await CallOther.Instance.AccessWMStoCloseBox(bcus, brc, true, ctucode: ctu);
                                //}
                                #endregion
                            }
                        }
                    }
                }

                #endregion
                Result = "SUCCESS"; Message = "已收到";
            }

            sif.responsecontent = Json(new { Result = Result, Message = Message }).Data.ToString(); sif.result = "成功";

            await new SysInterfaceBll().AddInterface(sif);
            return Json(new
            {
                CallerIP = IP,

                Result = Result,
                Message = Message
            }, JsonRequestBehavior.AllowGet);
        }
    }

    public class SetConfig
    {
        /// <summary>
        /// 操作类型
        /// </summary>
        [JsonProperty("settype")]
        public int settype { get; set; }
        /// <summary>
        /// 数据内容
        /// </summary>
        [JsonProperty("data")]
        public setconfig data { get; set; }
        /// <summary>
        /// 变更任务
        /// </summary>
        [JsonProperty("changetaskcodes")]
        public string changetaskcodes { get; set; }
        /// <summary>
        /// 变更目标区域
        /// </summary>
        [JsonProperty("change")]
        public int changearea { get; set; }
    }
}