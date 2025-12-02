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
    public class RCSController : Controller
    {
        BoxCellUsnSqlBll BCUSB = new BoxCellUsnSqlBll();
        BoxRackCellSqlBll BRCSB = new BoxRackCellSqlBll();
        RackCellSqlBll RCSB = new RackCellSqlBll();
        OutTaskSqlBll OTSB = new OutTaskSqlBll();
        PointSqlBll PSB = new PointSqlBll();
        TaskRelationshipSqlBll TRSB = new TaskRelationshipSqlBll();
        public ActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// RCS 交互
        /// 20250821-13:43 updat 
        /// 20251022-00:43 updat CTU新逻辑
        /// 20251024-14:30 updat 查找任务条件忽略,增加修改任务结束时间
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> agv()
        {
            string IP = GetCallerIP();

            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();
            var sw = new Stopwatch();
            sw.Start();
            string code = "0";
            string message = "成功";
            sysinterface sif = new sysinterface(); sif.operationip = IP; sif.caller = "RCS"; sif.provider = "Forest"; sif.interfacename = "/RCS/agv"; sif.methodparameters = data; sif.starttime = DateTime.UtcNow;

            //配置文件里的IP
            List<configip> ciList = new ConfigIPSqlBll().QueryConfigIP();

            string result = "";
            RCStoForest rcs = JsonConvert.DeserializeObject<RCStoForest>(data);
            try
            {
                //通过RCS返回的任务单号，查询任务表里，执行搬运的料框编号。2025.10.22增加载具编号,10.24兼容原逻辑修改
                taskrelationship trs = TRSB.QueryTaskRelationshipExp(new taskrelationship { robottaskcode = rcs.robotTaskCode, carriercode = rcs.extra.values.carrierCode }).FirstOrDefault();
                if (trs == null && !rcs.extra.values.method.Contains("rcsemptybox"))
                {
                    trs = TRSB.QueryTaskRelationshipExp(new taskrelationship { robottaskcode = rcs.robotTaskCode }).FirstOrDefault();
                    if (trs != null && !string.IsNullOrEmpty(trs?.carriercode)) { message += $",但载具不一致：任务单号:{rcs.robotTaskCode}-RCS载具号:{rcs.extra.values.carrierCode},森林载具:{trs?.carriercode}"; }
                }
                //TODO:完善载具不一致问题
                else if (trs == null && rcs.extra.values.method.Contains("rcsemptybox"))
                {
                    rackcellinfo rackinfo = RCSB.QueryRackCellExp(new rackcellinfo { usercallcode = rcs.extra.values.slotCode }).FirstOrDefault();
                    boxrackcell boxrackinfo = BRCSB.QueryBoxRackCellExp(new boxrackcell { box = rcs.extra.values.carrierCode }).FirstOrDefault();
                    if (rackinfo != null && !string.IsNullOrEmpty(rackinfo?.rackcell) && boxrackinfo != null && !string.IsNullOrEmpty(boxrackinfo?.rackcell))
                    {
                        if (rackinfo?.rackcell != boxrackinfo?.rackcell)//料框不一致处理
                        {
                            message += $",但载具不一致：载具:{rcs.extra.values.carrierCode};RCS位置:{rackinfo?.rackcell},森林位置:{boxrackinfo?.rackcell}";
                            switch (rcs.extra.values.method)
                            {
                                case "rcsemptyboxstart"://规避空框起点不一致，导致我们数据错乱，以我们记录为准
                                    boxrackcell sboxrackinfo = BRCSB.QueryBoxRackCellExp(new boxrackcell { rackcell = rackinfo?.rackcell }).FirstOrDefault();
                                    if (sboxrackinfo != null && !string.IsNullOrEmpty(sboxrackinfo?.box))
                                    {
                                        rcs.extra.values.carrierCode = sboxrackinfo?.box;
                                        message += $",已修改为:{rcs.extra.values.carrierCode}";
                                    }
                                    else
                                    {
                                        code = "1"; message += $"空框开始，未查到料框:{rcs.extra.values.carrierCode}，请检查料框！";
                                        sif.result = "失败";
                                        sif.responsecontent = $"空框开始，未查到料框:{rcs.extra.values.carrierCode}，请检查料框！";
                                        return Json(new
                                        {
                                            code = code,
                                            message = message,
                                            result = result
                                        }, JsonRequestBehavior.AllowGet);
                                    }
                                    break;
                                case "rcsemptyboxend":
                                    //通过RCS返回的站点别名，查询rackcell表里对应的货架rackcell仓位。
                                    rackcellinfo rci = RCSB.QueryRackCellExp(new rackcellinfo { usercallcode = rcs.extra.values.slotName }).FirstOrDefault();
                                    //当前rackcell对应的box对象
                                    boxrackcell tbrc = new boxrackcell();
                                    #region 放空框【已完成，2025.10.22测试】
                                    if (true)
                                    {
                                        string log = string.Empty;
                                        //补空任务，只解除rackcell的任务占用
                                        rci.occupy = 2;
                                        //同时认为这里是没东西的，可以继续放的
                                        rci.status = 2;
                                        //更新当前货架仓位状态
                                        CallOther.Instance.UpdateRackCell(rci);
                                        //int update_startpoint_i = new RackCellSqlBll().UpdateRackCell(rci);

                                        #region 更换料框
                                        //获取该料框编号对应的对象数据
                                        boxrackcell brc = BRCSB.QueryBoxRackCellExp(new boxrackcell { box = rcs.extra.values.carrierCode }).FirstOrDefault();
                                        if (brc != null)
                                        {
                                            //将该料框编号原本rackcell仓位对应的己身数据清空
                                            brc.box = ""; brc.time = ""; brc.isok = true; CallOther.Instance.UpdateBoxRackCell(brc);
                                        }
                                        tbrc = BRCSB.QueryBoxRackCellExp(new boxrackcell { rackcell = rci.rackcell }).FirstOrDefault();
                                        if (tbrc != null)
                                        {
                                            //将该rackcell仓位的料框box编号，更新为本单号任务所带的box
                                            tbrc.box = rcs.extra.values.carrierCode;
                                            tbrc.isok = true;
                                            tbrc.time = "";
                                            CallOther.Instance.UpdateBoxRackCell(tbrc);
                                            log = $",将{tbrc.rackcell}与{tbrc.box}绑定一起";
                                        }
                                        else
                                        {
                                            log = $",货架仓位{rci.rackcell}找不到boxrackcell对象,无法完成绑定";
                                        }
                                        #endregion

                                        //2025.10.22.20:18 updat 删除CTUtask空框,管控CTU任务
                                        try
                                        {
                                            ctutask ctutask = new CtuTaskSqlBll().QueryCtuTaskExp(new ctutask { carriercode = rcs.extra.values.carrierCode }).FirstOrDefault();
                                            if (ctutask != null) { new CtuTaskSqlBll().DeleteCtuTask(ctutask); }
                                        }
                                        catch { }

                                        await CallOther.Instance.AddOperationLog(new sysoperationlog
                                        {
                                            operationusers = "系统",
                                            operationip = "10.60.209.99",
                                            operationmodel = "CTU逻辑日志",
                                            operating = "空框任务结束，绑定空框和货架仓位的位置",
                                            operationlog = $"在{rci.rackcell}位置{rcs.robotTaskCode}任务结束=>{rcs.extra.values.carrierCode}{log}",//并修改状态数量为{update_startpoint_i}",
                                            result = "成功",
                                            operatingtime = DateTime.UtcNow
                                        });
                                    }
                                    #endregion
                                    break;
                            }
                        }
                    }
                }


                if (trs != null && !string.IsNullOrEmpty(trs?.robottaskcode))
                {
                    try
                    {
                        outtaskinfo task = OTSB.QueryOutTaskExp(new outtaskinfo { ittaskcode = trs.ittaskcode, carriercode = trs.carriercode }).FirstOrDefault();
                        if (task != null && !string.IsNullOrEmpty(task.ittaskcode))
                        {
                            if (rcs.extra.values.method == "agvdone" || rcs.extra.values.method == "ctudone" || rcs.extra.values.method == "fullframeend" || rcs.extra.values.method == "rcsfullboxend")
                                task.endtime = DateTime.UtcNow.AddHours(8);
                            else if (rcs.extra.values.method == "agvleave" || rcs.extra.values.method == "ctuleave" || rcs.extra.values.method == "fullframestart" || rcs.extra.values.method == "rcsfullboxstart")
                                task.runstarttime = DateTime.UtcNow.AddHours(8);
                            OTSB.UpdateOutTask(task);
                        }
                    }
                    catch { }
                    //通过RCS返回的站点别名，查询rackcell表里对应的货架rackcell仓位。
                    rackcellinfo rci = RCSB.QueryRackCellExp(new rackcellinfo { usercallcode = rcs.extra.values.slotName }).FirstOrDefault();
                    boxrackcell tbrc = new boxrackcell();
                    //当前rackcell对应的box对象

                    //获取该料框编号对应的对象数据
                    boxrackcell brc = BRCSB.QueryBoxRackCellExp(new boxrackcell { box = trs.carriercode }).FirstOrDefault();
                    //初始点位
                    rackcellinfo rci0 = RCSB.QueryRackCellExp(new rackcellinfo { usercallcode = trs.startpoint }).FirstOrDefault();
                    switch (rcs.extra.values.method)
                    {
                        case "initdone":
                            if (true)
                            {
                                #region 货架初始化模板，调用AGV，返回initdone
                                Dictionary<string, object> initdict = new Dictionary<string, object>();
                                initdict.Add("status", 1);
                                initdict.Add("occupy", 2);
                                initdict.Add("rack", rcs.extra.values.carrierName);
                                PSB.UpdatePointObj(initdict, "usercallcode", rcs.extra.values.slotName);
                                #endregion

                                //更新任务表里的任务状态记录
                                Dictionary<string, object> donetask = new Dictionary<string, object>();
                                donetask.Add("taskstatus", "任务已结束");
                                donetask.Add("isdone", "已完成");
                                TRSB.UpdateTaskRelationshipObj(donetask, "robottaskcode", rcs.robotTaskCode);
                            }
                            break;
                        case "agvleave":
                            if (true)
                            {
                                #region 调用AGV，返回moveagvleave
                                Dictionary<string, object> moveagvleave = new Dictionary<string, object>();
                                moveagvleave.Add("status", 2);      //清空当前点位的无货架状态
                                moveagvleave.Add("occupy", 2);      //清空当前点位的任务占用状态
                                moveagvleave.Add("rack", "");       //清空当前点位的rack信息
                                PSB.UpdatePointObj(moveagvleave, "usercallcode", rcs.extra.values.slotName);

                                #endregion

                                #region 离开储位，释放点位后，判断任务队列里，是否包含相关任务 20250821废弃
                                //pointinfo tpi = new PointSqlBll().QueryPointExp(new pointinfo { usercallcode = rcs.extra.values.slotName }).FirstOrDefault();

                                //// 如果目标点位是自动出库区//TODO:自动码板任务不执行
                                //if (tpi.area.Contains("AutoPacking"))
                                //{
                                //    break;
                                //}

                                ////若当前点位在点位库里不为空
                                //if (tpi != null)
                                //{
                                //    //查询此点位区域是否属于任务队列触发点区域
                                //    taskqueues tq = new TaskQueuesSqlBll().QueryTaskQueuesExp(new taskqueues { cfd = tpi.area }).FirstOrDefault();
                                //    //若存在此触发点，执行队列任务

                                //    if (tq != null)
                                //    {

                                //        #region 判断货架本身是否存在未完成任务（入库任务未完成，不允许出库）
                                //        List<string> rackcells = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rack = tq.carriercode }).Where(o => o.occupy == 1).Select(o => o.rackcell).ToList();
                                //        if (rackcells.Count > 0)
                                //        {
                                //            await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "队列任务", operating = "队列任务触发", operationlog = $"载具{tq.carriercode}队列任务触发失败：{string.Join(",", rackcells)}被其他任务占用，不允许移动, 保持在任务队列", result = "成功", operatingtime = DateTime.UtcNow });
                                //            break;
                                //        }
                                //        #endregion

                                //        if (tq.carriercode.Contains("H"))
                                //        {
                                //            Dictionary<string, object> dic = new Dictionary<string, object>(); dic.Add("occupy", 1); int j = new PointSqlBll().UpdatePointObj(dic, "usercallcode", tpi.usercallcode);
                                //            //List<PositionCodePathNew> pcpnList = JsonConvert.DeserializeObject<List<PositionCodePathNew>>(tq.usercallcodepath);

                                //            AGVRequestEntity are = new AGVRequestEntity();
                                //            are.taskType = "MOVEAGV";
                                //            are.targetRoute = new List<PositionCodePathNew>();
                                //            PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "SITE", code = tq.startpoint };
                                //            PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "SITE", code = tpi.usercallcode };
                                //            are.targetRoute.Add(pcpn0);
                                //            are.targetRoute.Add(pcpn1);
                                //            are.extra = new Model.Extra();
                                //            are.extra.carrierInfo = new List<CarrierInfo>();
                                //            CarrierInfo ci = new CarrierInfo { carrierCode = tq.carriercode };
                                //            are.extra.carrierInfo.Add(ci);

                                //            AGVResEntity res = await new RCSBll().CreateTaskNew(are);

                                //            TaskCode tc = new TaskCode { };
                                //            tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                                //            if (res.errorCode == "0")
                                //            {
                                //                await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "队列任务", operating = "队列任务触发", operationlog = $"载具{tq.carriercode}: 从{pcpn0.code}搬运到{pcpn1.code},任务单号为:{tc.robotTaskCode}", result = "成功", operatingtime = DateTime.UtcNow });
                                //                await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = tq.ittaskcode, ittasktype = tq.ittasktype, tasktype = are.taskType, startpoint = pcpn0.code, endpoint = pcpn1.code, isreturn = "Y", taskstatus = "任务已创建", isdone = "未完成", carriertype = "rack", carriercode = tq.carriercode, starttime = DateTime.UtcNow });
                                //                new TaskQueuesSqlBll().DeleteTaskQueues(tq);
                                //            }
                                //            else
                                //            {
                                //                await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "队列任务", operating = "队列任务触发", operationlog = $"载具{tq.carriercode}队列任务触发失败：在区域{tpi.area}的任务, {res.message}", result = "失败", operatingtime = DateTime.UtcNow });
                                //                Dictionary<string, object> d = new Dictionary<string, object>(); d.Add("occupy", 2); new PointSqlBll().UpdatePointObj(d, "usercallcode", tpi.usercallcode);
                                //            }
                                //        }
                                //        else if (tq.carriercode.Contains("K"))
                                //        {
                                //            //查询空框任务数量
                                //            List<ctutask> ctList = new CtuTaskSqlBll().QueryCtuTask();
                                //            var ctGroup = ctList.GroupBy(o => o.ctu).Select(o => new
                                //            {
                                //                Key = o.Key,
                                //                KCount = o.Where(c => c.property == "K").Count(),
                                //                Count = o.Count()
                                //            });

                                //            //选出空框数量==4的CTU编号，且ctu整体任务数，指定该CTU编号触发任务
                                //            string ctu = string.Empty;
                                //            List<string> ctucodes = ctGroup.Where(o => o.KCount == 4).Where(o => o.Count < 8).Select(o => o.Key).ToList();
                                //            foreach (var ctucode in ctucodes)
                                //            {
                                //                int ctutaskcount = ctList.Where(o => o.ctu == ctucode).Count();
                                //                if (ctutaskcount < 8)
                                //                {
                                //                    ctu = ctucode;
                                //                    break;
                                //                }
                                //            }
                                //            if (!string.IsNullOrEmpty(ctu))
                                //            {

                                //                boxrackcell boxrackcell = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = tq.carriercode }).FirstOrDefault();
                                //                rackcellinfo drci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = tq.startpoint }).FirstOrDefault();
                                //                rackcellinfo trci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { area = tpi.area, device = "AP1FixedShelf", occupy = 2, status = 2 }).FirstOrDefault();
                                //                if (trci != null)
                                //                {
                                //                    bool boo = await CallOther.Instance.CreateTasksNew(drci, trci, tq.ittaskcode, tq.ittasktype, boxrackcell, ctucode: ctu, line: tq.line);
                                //                    if (boo)
                                //                    {
                                //                        await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "队列任务", operating = "队列任务触发", operationlog = $"载具{tq.carriercode}: 从{drci.rackcell}搬运到{trci.rackcell},ctu码为{drci.usercallcode}=>{trci.usercallcode}", result = "成功", operatingtime = DateTime.UtcNow });
                                //                        //await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = tq.ittaskcode, ittasktype = tq.ittasktype, tasktype = are.taskType, startpoint = pcpn0.code, endpoint = pcpn1.code, isreturn = "Y", taskstatus = "任务已创建", isdone = "未完成", carriertype = "rack", carriercode = tq.carriercode, starttime = DateTime.UtcNow });
                                //                        new TaskQueuesSqlBll().DeleteTaskQueues(tq);
                                //                    }
                                //                    else
                                //                    {
                                //                        await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "队列任务", operating = "队列任务触发", operationlog = $"载具{tq.carriercode}队列任务触发失败：从{drci.rackcell}搬运到{trci.rackcell}, 失败详情请查看日志", result = "失败", operatingtime = DateTime.UtcNow });
                                //                        Dictionary<string, object> d = new Dictionary<string, object>(); d.Add("occupy", 2); new PointSqlBll().UpdatePointObj(d, "usercallcode", tpi.usercallcode);
                                //                    }
                                //                }
                                //            }
                                //        }
                                //    }
                                //}
                                #endregion
                            }
                            break;
                        case "agvdone":
                            if (true)
                            {
                                #region MoveRack模板，调用AGV，返回moveagvdone
                                Dictionary<string, object> moveagvdict = new Dictionary<string, object>();
                                moveagvdict.Add("status", 1);
                                moveagvdict.Add("occupy", 2);
                                moveagvdict.Add("rack", rcs.extra.values.carrierName);
                                PSB.UpdatePointObj(moveagvdict, "usercallcode", rcs.extra.values.slotName);
                                #endregion

                                #region MoveRack动作，
                                //将货架编号里所有的usn信息，上抛WMS，MoveRack
                                List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCellExpFuzzy(new boxrackcell { rackcell = rcs.extra.values.carrierName });
                                List<boxcellusn> moveagvbcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExpBoxList(brcList.Select(o => o.box).ToList());
                                pointinfo moveagvpoint = new PointSqlBll().QueryPointExp(new pointinfo { usercallcode = rcs.extra.values.slotName }).FirstOrDefault();
                                pointinfo startpoint = new PointSqlBll().QueryPointExp(new pointinfo { usercallcode = trs.startpoint }).FirstOrDefault();
                                pointinfo endpoint = new PointSqlBll().QueryPointExp(new pointinfo { usercallcode = trs.endpoint }).FirstOrDefault();
                                if (moveagvpoint == null)
                                {
                                    break;
                                }
                                bool boo = false;
                                //自动出库做队列任务修改到达状态 
                                taskqueues taskq = new TaskQueuesSqlBll().QueryTaskQueuesExp(new taskqueues { ittaskcode = trs.ittaskcode, carriercode = trs.carriercode }).FirstOrDefault();
                                if (taskq != null && !string.IsNullOrEmpty(taskq.isarrive))
                                {
                                    taskq.isarrive = "YN";
                                    //转区域任务跳过Move
                                    if (taskq.outflag == "Y") { rcs.extra.values.updat = "Y"; }
                                }
                                //自动出库码板任务，搬运到缓存点
                                if (trs.ittasktype == "MOVE" || (!string.IsNullOrEmpty(endpoint.device) && endpoint.device.Contains("buffer"))) rcs.extra.values.updat = "Y";
                                if (startpoint.area.Contains("AutoPacking") && startpoint.device.Contains("buffer") && !endpoint.area.Contains("LCS")) { startpoint.area = "LCS"; }
                                if (!string.IsNullOrEmpty(rcs.extra.values.updat))
                                {
                                    if (rcs.extra.values.updat == "Y")
                                    {
                                        boo = true;
                                    }
                                    else
                                    {

                                        boo = await CallOther.Instance.AccessWMStoMoveRack(moveagvbcus, startpoint.area, moveagvpoint.area, trs.ittasktype, "AGV");
                                    }
                                }
                                else
                                {
                                    boo = await CallOther.Instance.AccessWMStoMoveRack(moveagvbcus, startpoint.area, moveagvpoint.area, trs.ittasktype, "AGV");
                                }
                                try
                                {
                                    if (boo)
                                    {
                                        if (taskq != null) taskq.isarrive = "Y";
                                    }
                                    else
                                    {
                                        await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "系统", operationip = "服务器", operationmodel = "出库", operating = "MoveRack", operationlog = $"载具{rcs.extra.values.carrierName} MoveRack失败，后续操作暂停", result = "失败", operatingtime = DateTime.UtcNow });
                                    }

                                    if (taskq != null && !string.IsNullOrEmpty(taskq.ittaskcode) && moveagvpoint.device != "buffer")//20250815增加
                                    {
                                        CallOther.Instance.UpdateTaskQueues(taskq);
                                    }
                                }
                                catch { }

                                #endregion

                                //moveagvdict.Add("rack", rcs.extra.values.carrierName);
                                PSB.UpdatePointObj(moveagvdict, "usercallcode", rcs.extra.values.slotName);

                                #region 搬运完成后，更改当前载具的区域，所有区域以PointInfo里记载的为准
                                string aaa = string.Empty;
                                pointinfo pi1 = new PointSqlBll().QueryPointExp(new pointinfo { usercallcode = rcs.extra.values.slotName }).FirstOrDefault();
                                if (pi1 != null) aaa = pi1.area;
                                else aaa = null;

                                List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rack = rcs.extra.values.carrierName });
                                List<rackcellinfo> rcis = rciList.Select(item => new rackcellinfo
                                {
                                    id = item.id,
                                    rackcell = item.rackcell,
                                    rack = item.rack,
                                    area = aaa,
                                    device = item.device,
                                    usercallcode = item.usercallcode,
                                    status = item.status,
                                    occupy = item.occupy
                                }).ToList();
                                int iii = new RackCellSqlBll().UpdateRackCellList(rcis);
                                #endregion

                                //更新任务表里的任务状态记录
                                Dictionary<string, object> donetask = new Dictionary<string, object>();
                                donetask.Add("taskstatus", "任务已结束");
                                donetask.Add("isdone", "已完成");
                                TRSB.UpdateTaskRelationshipObj(donetask, "robottaskcode", rcs.robotTaskCode);
                            }
                            break;
                        case "agvcancel":
                            #region CTU任务取消通知
                            //更新任务表里的任务状态记录
                            trs.taskstatus = "已取消";
                            trs.isdone = "已取消";
                            TRSB.UpdateTaskRelationship(trs);

                            if (trs.ittasktype == "Tally" || trs.ittasktype == "PalletPacking" || trs.ittasktype == "CTNPacking")
                            {

                            }
                            else
                            {
                                //任务取消，还原起始点位的状态，料框人工搬回原位
                                if (trs.ittasktype == "return")
                                {
                                    //补空任务，只解除rackcell的任务占用
                                    rci0.occupy = 2;
                                    //同时认为这里是没东西的，可以继续放的
                                    rci0.status = 2;
                                }
                                else
                                {
                                    //正式任务，还原起始点位的有无料框状态
                                    rci0.status = 1;
                                    rci0.occupy = 2;
                                }
                                new RackCellSqlBll().UpdateRackCell(rci0);
                                //任务取消，解除对目标点位的任务占用
                                rci.occupy = 2; new RackCellSqlBll().UpdateRackCell(rci);


                                ////通过RCS返回的站点别名，查询rackcell表里对应的货架rackcell仓位。
                                //rackcellinfo cancelrci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = rcs.extra.values.slotName }).FirstOrDefault();

                                if (trs.ittasktype == "AllocateRack")
                                {
                                    //正式任务，通知WMS取消分配信息
                                    await CallOther.Instance.CancelAllocationOfLocation(trs.carriercode);
                                }
                                else if (trs.ittasktype == "MoveRack")
                                {

                                }
                                else if (trs.ittasktype == "AGVTicketGI")
                                {
                                    //手动工单出库任务，通知WMS解锁货架
                                    //await CallOther.Instance.AGVReleaseGIRack(trs.carriercode);
                                }
                            }
                            #endregion
                            break;
                        case "codeboard":
                            #region 到达码板点，通知码板机启动传输
                            if (rcs.extra.values.slotName.Contains("1"))
                            {
                                configip AutoPacking1ip = ciList.Where(o => o.ipname == "ZDDDJ1").FirstOrDefault();
                                if (AutoPacking1ip == null) { AutoPacking1ip = new configip(); AutoPacking1ip.ip = "127.0.0.1"; AutoPacking1ip.port = 1111; }

                                string url = "http://" + AutoPacking1ip.ip + ":" + AutoPacking1ip.port + "/API/StartMaskTask/";

                                var dt = new
                                {
                                    MessageID = trs.ittaskcode,//"Test1",//变量，主键查询
                                    Command = "StartMask",
                                    MaskCode = rcs.extra.values.slotName//"AutoPackingCode2"//变量
                                };

                                string str = JsonConvert.SerializeObject(dt);
                                await CallOther.Instance.ToZDDDJ(url, str);
                            }
                            if (rcs.extra.values.slotName.Contains("2"))
                            {
                                configip AutoPacking2ip = ciList.Where(o => o.ipname == "ZDDDJ2").FirstOrDefault();
                                if (AutoPacking2ip == null) { AutoPacking2ip = new configip(); AutoPacking2ip.ip = "127.0.0.1"; AutoPacking2ip.port = 1111; }

                                string url = "http://" + AutoPacking2ip.ip + ":" + AutoPacking2ip.port + "/API/StartMaskTask/";

                                var dt = new
                                {
                                    MessageID = trs.ittaskcode,//"Test1",//变量，主键查询
                                    Command = "StartMask",
                                    MaskCode = "AutoPackingCode2"//变量
                                };

                                string str = JsonConvert.SerializeObject(dt);
                                await CallOther.Instance.ToZDDDJ(url, str);
                            }
                            #endregion
                            break;
                        case "stackboard":
                            #region 到达叠板点，确认叠板状态，是否可以接收机台（如果可以，启动接收）
                            if (true)
                            {
                                configip AutoPacking2ip = ciList.Where(o => o.ipname == "LMQZJ").FirstOrDefault();
                                if (AutoPacking2ip == null) { AutoPacking2ip = new configip(); AutoPacking2ip.ip = "127.0.0.1"; AutoPacking2ip.port = 1111; }

                                string url = "http://" + AutoPacking2ip.ip + ":" + AutoPacking2ip.port + "/API/StartLMTask/";

                                object dt = new object();
                                if (!string.IsNullOrEmpty(trs.extra))
                                {
                                    PalletDispatchClass pdc = JsonConvert.DeserializeObject<PalletDispatchClass>(trs.extra);
                                    if (pdc != null)
                                    {
                                        dt = new
                                        {
                                            MessageID = trs.ittaskcode,//"Test1",//变量，主键查询
                                            Layer = pdc.Layer,// "3",//变量
                                            QtyPerLayer = pdc.QtyPerLayer,// "20",//变量
                                            SnQty = pdc.SnQty,//"60",//变量
                                            PalletType = pdc.PalletType,//"LNB",//变量
                                            //CartonSize = pdc.CartonSize,//"460*85*287",//变量
                                            PalletSize = pdc.CartonSize,//变量
                                            Diagram = pdc.Diagram, //"图59"//变量
                                            MaskCode = pdc.CurrentCallCode//当前地码点位==码板机编号（设为相同值）
                                        };
                                    }
                                }
                                else
                                {
                                    dt = new
                                    {
                                        MessageID = trs.ittaskcode,//"Test1",//变量，主键查询
                                        Layer = "3",//变量
                                        QtyPerLayer = "20",//变量
                                        SnQty = "60",//变量
                                        PalletType = "LNB",//变量
                                        //CartonSize = "460*85*287",//变量
                                        PalletSize = "400*400*400",//变量
                                        Diagram = "图59",//变量
                                        MaskCode = "AutoPackingCode1"//当前地码点位==码板机编号（设为相同值）
                                    };
                                }
                                string str = JsonConvert.SerializeObject(dt);
                                await CallOther.Instance.ToZDDDJ(url, str);
                            }
                            #endregion
                            break;
                        case "boardend":
                            if (true)
                            {
                                //更新任务表里的任务状态记录
                                Dictionary<string, object> donetask = new Dictionary<string, object>();
                                donetask.Add("taskstatus", "任务已结束");
                                donetask.Add("isdone", "已完成");
                                TRSB.UpdateTaskRelationshipObj(donetask, "robottaskcode", rcs.robotTaskCode);

                                Dictionary<string, object> boardenddict = new Dictionary<string, object>();
                                boardenddict.Add("status", 2);
                                boardenddict.Add("occupy", 2);
                                PSB.UpdatePointObj(boardenddict, "usercallcode", trs.endpoint);
                            }
                            break;

                        case "ctuleave":
                            if (true)
                            {
                                #region CTU离开起点，清掉料框在起点的绑定信息
                                Dictionary<string, object> movectuleave = new Dictionary<string, object>();
                                movectuleave.Add("box", "");      //清空当前料框编号
                                movectuleave.Add("time", "");      //清空当前超时时间
                                movectuleave.Add("isok", true);       //恢复可用状态

                                var rackcell = RCSB.QueryRackCellExp(new rackcellinfo { usercallcode = rcs.extra.values.slotName }).Select(o => o.rackcell).FirstOrDefault();
                                BRCSB.UpdateBoxRackCellObj(movectuleave, "rackcell", rackcell);
                                #endregion

                                #region [码垛取满框任务完成，记录一次]
                                if (rci.area.Contains("DA"))
                                {
                                    CallOther.Instance.RecordBoxAvailability(rci.area);
                                }
                                #endregion

                                #region 普通任务搬运模板，调用CTU，返回ctuleave
                                //box离开当前货架仓位，禁用box与货架仓位对象，避免其他任务对box动作
                                brc.isok = false; BRCSB.UpdateBoxRackCell(brc);

                                //修改任务状态
                                Dictionary<string, object> leavetask = new Dictionary<string, object>();
                                leavetask.Add("taskstatus", "正在执行");
                                TRSB.UpdateTaskRelationshipObj(leavetask, "robottaskcode", rcs.robotTaskCode);

                                //更新当前货架仓位状态
                                rci.status = 2; rci.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci);
                                #endregion
                            }
                            break;
                        case "ctudone":
                            if (true)
                            {

                                #region [码垛放空框任务完成，记录一次]
                                if (rci.area.Contains("DA"))
                                {
                                    CallOther.Instance.RecordBoxAvailability(rci.area);
                                }
                                #endregion

                                #region 普通任务搬运模板，调用CTU，返回ctudone
                                if (brc != null)
                                {
                                    //将该料框编号原本rackcell仓位对应的己身数据清空
                                    brc.box = ""; brc.time = ""; brc.isok = true; BRCSB.UpdateBoxRackCell(brc);
                                }

                                //将该rackcell仓位的料框box编号，更新为本单号任务所带的box
                                Dictionary<string, object> donedict = new Dictionary<string, object>();
                                donedict.Add("box", trs.carriercode);
                                donedict.Add("time", "");
                                donedict.Add("isok", true);
                                BRCSB.UpdateBoxRackCellObj(donedict, "rackcell", rci.rackcell);

                                if (trs.ittasktype == "return")
                                {
                                    //补空任务，只解除rackcell的任务占用
                                    rci.occupy = 2;
                                    //同时认为这里是没东西的，可以继续放的
                                    rci.status = 2;
                                    //更新当前货架仓位状态
                                    new RackCellSqlBll().UpdateRackCell(rci);

                                    rackcellinfo rackcell = RCSB.QueryRackCellExp(new rackcellinfo { usercallcode = rcs.extra.values.slotName }).FirstOrDefault();
                                    if (rackcell != null)
                                    {
                                        if (rackcell.device == "DA5" || rackcell.device == "DA3" || rackcell.device == "DA1")
                                        {
                                            configip lineip = ciList.Where(o => o.ipname == rackcell.device).FirstOrDefault();
                                            //char str = rackcell.rackcell[rackcell.rackcell.Length - 3];
                                            //await CallOther.Instance.SendArmWindows("通知气缸", lineip.ip, $"_modbus|0|0|{rackcell.rackcell[rackcell.rackcell.Length - 3]}");
                                        }
                                    }

                                    #region 补空任务里判断当前点是否是理货区，如是，则判定队列里是否存在理货任务
                                    if (trs.carriertype == "box")
                                    {
                                        if (rci.area == "Tally")
                                        {
                                            //查询此点位区域是否属于任务队列触发点区域
                                            taskqueues tq = new TaskQueuesSqlBll().QueryTaskQueuesExp(new taskqueues { cfd = rci.area }).FirstOrDefault();
                                            //若存在此触发点，执行队列任务
                                            if (tq != null)
                                            {
                                                //将该点位(目标点位)进行任务占用
                                                rci.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci);

                                                rackcellinfo r0 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = tq.startpoint }).FirstOrDefault();
                                                boxrackcell b0 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = r0.rackcell }).FirstOrDefault();
//TODO                                                
                                                //bool boo = await CallOther.Instance.CreatePairedTasks(r0, rci, tq.ittaskcode, "Tally", "r0", "r1", b0, tasktype: "FACTUPufAde");
                                                bool boo = true;

                                                if (boo)
                                                {
                                                    await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "队列任务", operating = "队列任务触发", operationlog = $"载具{tq.carriercode}: 从{r0.rackcell}搬运到{rci.rackcell}", result = "成功", operatingtime = DateTime.UtcNow });
                                                    new TaskQueuesSqlBll().DeleteTaskQueues(tq);
                                                }
                                                else
                                                {
                                                    await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "队列任务", operating = "队列任务触发", operationlog = $"载具{tq.carriercode}队列任务触发失败: 请分析日志", result = "失败", operatingtime = DateTime.UtcNow });

                                                    //任务创建失败，该点位(目标点位)任务占用自然会由CTU调用方法解除
                                                    //此时重新占用起点，以免任务未完成，理货任务无法执行下去。
                                                    r0.occupy = 1; new RackCellSqlBll().UpdateRackCell(r0);
                                                }
                                            }
                                        }
                                    }
                                    #endregion
                                }
                                else if (trs.ittasktype == "OOBCTU")
                                {
                                    //正式任务，更新当前点位有无料框状态
                                    rci.status = 1;
                                    rci.occupy = 2;
                                    //更新当前货架仓位状态
                                    new RackCellSqlBll().UpdateRackCell(rci);

                                    //将料框编号里所有的usn信息，上抛SFCS
                                    List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = trs.carriercode });
                                    await CallOther.Instance.AccessSFCStoObtainLocation(bcus);
                                }
                                else if (trs.ittasktype == "AllocateRack")
                                {
                                    //正式任务，更新当前点位有无料框状态
                                    rci.status = 1;
                                    rci.occupy = 2;
                                    //更新当前货架仓位状态
                                    new RackCellSqlBll().UpdateRackCell(rci);
                                    List<boxcellusn> bcuList = BCUSB.QueryBoxCellUsnExp(new boxcellusn { box = trs.carriercode });
                                    //将料框编号里所有的usn信息，上抛WMS
                                    await CallOther.Instance.AccessWMStoObtainLocation(bcuList);
                                }
                                else if (trs.ittasktype == "Tally")
                                {
                                    //正式任务，更新当前点位有无料框状态
                                    rci.status = 1;
                                    rci.occupy = 2;
                                    //更新当前货架仓位状态
                                    new RackCellSqlBll().UpdateRackCell(rci);

                                    #region MoveRack
                                    pointinfo tallypoint = new pointinfo();
                                    //将料框编号里所有的usn信息，上抛WMS，MoveRack
                                    List<boxcellusn> tallybcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = trs.carriercode });
                                    List<rackcellinfo> rrrList = new List<rackcellinfo>();
                                    if (rcs.extra.values.slotName.Contains("R"))
                                    {
                                        rrrList = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = rcs.extra.values.slotName });
                                        tallypoint = new PointSqlBll().QueryPointExp(new pointinfo { rack = rrrList.FirstOrDefault().rack }).FirstOrDefault();
                                    }
                                    else
                                    {
                                        tallypoint = new PointSqlBll().QueryPointExp(new pointinfo { usercallcode = rcs.extra.values.slotName }).FirstOrDefault();
                                        //if (moverackpoint == null)
                                        //{
                                        //    break;
                                        //}
                                    }
                                    string tarea = string.Empty;
                                    if (tallypoint == null)
                                    {
                                        foreach (var item in rrrList)
                                        {
                                            if (!string.IsNullOrEmpty(item.area))
                                            {
                                                tarea = item.area;
                                                break;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        tarea = tallypoint.area;
                                    }
                                    rackcellinfo rrr = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = trs.startpoint }).FirstOrDefault();

                                    bool boo = false;
                                    if (!string.IsNullOrEmpty(rcs.extra.values.updat))
                                    {
                                        if (rcs.extra.values.updat == "Y")
                                        {
                                            boo = true;
                                        }
                                        else
                                        {
                                            boo = await CallOther.Instance.AccessWMStoMoveRack(tallybcus, rrr.area, tarea, trs.ittasktype);
                                        }
                                    }
                                    else
                                    {
                                        boo = await CallOther.Instance.AccessWMStoMoveRack(tallybcus, rrr.area, tarea, trs.ittasktype);
                                    }
                                    #endregion

                                    if (boo)
                                    {
                                        #region 判定理货任务-手臂挑选部分是否触发（查询表里的料框是否全部到位）
                                        var rrrrr = new OutWarehouseSqlBll().QueryOutWarehouseFuzzy(new outwarehouse { tlist = trs.carriercode });
                                        if (rrrrr.Count() > 0)         //此料框理货任务存在
                                        {
                                            string[] sArray = rrrrr.FirstOrDefault().tlist.Split(',');
                                            List<string> boxList = sArray.ToList();

                                            //相同的box传入不处理
                                            if (rrrrr.FirstOrDefault().isdone.Contains(trs.carriercode))
                                            {

                                            }
                                            else
                                            {
                                                rrrrr.FirstOrDefault().isdone += $",{trs.carriercode}";
                                                rrrrr.FirstOrDefault().count = rrrrr.FirstOrDefault().count - 1;
                                                new OutWarehouseSqlBll().UpdateOutWarehouse(rrrrr.FirstOrDefault());
                                                if (rrrrr.FirstOrDefault().count == 0)
                                                {

                                                    #region 判断理货的料框里是否满4pcs的，有就直接close掉
                                                    //副本遍历, 好删除数据
                                                    // 根据传入的料框编号，查询料框内部的机台USN
                                                    foreach (var item in boxList.ToList())
                                                    {
                                                        List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = item });
                                                        //找出其中usn不为空的数据
                                                        var count = bcus.Where(o => !string.IsNullOrEmpty(o.usn)).Count();
                                                        //如果满4pcs
                                                        if (count == 4)
                                                        {
                                                            //查询对应box里的所有boxcell数据
                                                            List<boxcellusn> bcs = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = item });
                                                            //查询对应box里的rackcell数据
                                                            boxrackcell br = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = item }).FirstOrDefault();

                                                            #region [旧逻辑] CTU两两交换逻辑
                                                            await CallOther.Instance.AccessWMStoObtainLocation(bcs, br, cfd: "NewCtuTask_Tally", line: rci.device);
                                                            #endregion

                                                            #region [新逻辑] [CTU新调度] 
                                                            //boxrackcell bbb = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = item }).FirstOrDefault();
                                                            //if (bbb != null && bbb.isok)
                                                            //{
                                                            //    List<closeboxqueues> cbqss = new CloseBoxQueuesSqlBll().QueryCloseBoxQueuesExp(new closeboxqueues { box = item });
                                                            //    if (cbqss.Count == 0)
                                                            //    {
                                                            //        bbb.isok = false;
                                                            //        new BoxRackCellSqlBll().UpdateBoxRackCell(bbb);
                                                            //        await new CloseBoxQueuesSqlBll().AddCloseBoxQueues(new closeboxqueues
                                                            //        {
                                                            //            box = item,
                                                            //            line = "Tally",
                                                            //            flag = "N"
                                                            //        });
                                                            //    }
                                                            //}
                                                            #endregion
                                                            //清掉该box
                                                            boxList.Remove(item);
                                                        }
                                                    }

                                                    #region [新逻辑] [CTU新调度] 
                                                    ////判断是否满5
                                                    //List<closeboxqueues> cbqs = new CloseBoxQueuesSqlBll().QueryCloseBoxQueuesExp(new closeboxqueues { line = "Tally", flag = "N" });
                                                    //if (cbqs.Count > 1)
                                                    //{
                                                    //    List<closeboxqueues> firstFour = cbqs.Take(4).Select(o => new closeboxqueues { id = o.id, box = o.box, flag = "Y", line = o.line }).ToList();
                                                    //    new CloseBoxQueuesSqlBll().UpdateCloseBoxQueuesList(firstFour);

                                                    //    //查询空框任务数量
                                                    //    List<ctutask> ctList = new CtuTaskSqlBll().QueryCtuTask();
                                                    //    var ctGroup = ctList.GroupBy(o => o.ctu).Select(o => new
                                                    //    {
                                                    //        Key = o.Key,
                                                    //        KCount = o.Where(c => c.property == "K").Count(),
                                                    //        Count = o.Count()
                                                    //    });

                                                    //    //选出空框数量==4的CTU编号，且ctu整体任务数，指定该CTU编号触发任务
                                                    //    string ctu = string.Empty;
                                                    //    List<string> ctucodes = ctGroup.Where(o => o.KCount == 4).Where(o => o.Count < 8).Select(o => o.Key).ToList();
                                                    //    foreach (var ctucode in ctucodes)
                                                    //    {
                                                    //        int ctutaskcount = ctList.Where(o => o.ctu == ctucode).Count();
                                                    //        if (ctutaskcount < 5)
                                                    //        {
                                                    //            ctu = ctucode;
                                                    //            break;
                                                    //        }
                                                    //    }
                                                    //    if (!string.IsNullOrEmpty(ctu))
                                                    //    {
                                                    //        List<boxcellusn> bcusss = new BoxCellUsnSqlBll().QueryBoxCellUsn();
                                                    //        List<boxrackcell> brcss = new BoxRackCellSqlBll().QueryBoxRackCell();

                                                    //        //若存在4空框任务的CTU编号，则指定该CTU去触发满4个任务
                                                    //        foreach (var cbq in firstFour)
                                                    //        {
                                                    //            //查询对应box里的所有boxcell数据
                                                    //            List<boxcellusn> boxcellusns = bcusss.Where(o => o.box == cbq.box).ToList();
                                                    //            boxrackcell boxrackcell = brcss.Where(o => o.box == cbq.box).FirstOrDefault();
                                                    //            if (boxrackcell != null)
                                                    //            {
                                                    //                //直接close
                                                    //                bool boo1 = await CallOther.Instance.AccessWMStoCloseBox(boxcellusns, boxrackcell, ctucode: ctu);
                                                    //                if (boo1)
                                                    //                {
                                                    //                    new CloseBoxQueuesSqlBll().DeleteCloseBoxQueues(cbq);
                                                    //                }
                                                    //                else
                                                    //                {
                                                    //                    cbq.flag = "N";
                                                    //                    new CloseBoxQueuesSqlBll().UpdateCloseBoxQueues(cbq);
                                                    //                }
                                                    //            }
                                                    //        }
                                                    //    }
                                                    //    else
                                                    //    {
                                                    //        firstFour = firstFour.Select(o => new closeboxqueues { id = o.id, box = o.box, flag = "N", line = o.line }).ToList();
                                                    //        new CloseBoxQueuesSqlBll().UpdateCloseBoxQueuesList(firstFour);
                                                    //    }
                                                    //}
                                                    #endregion

                                                    #endregion

                                                    configip tallyip = ciList.Where(o => o.ipname == "Tally").FirstOrDefault();
                                                    if (tallyip == null) { tallyip = new configip(); tallyip.ip = "127.0.0.1"; tallyip.port = 1111; }

                                                    //List<TallyResult> trList = await CallOther.Instance.Tally(boxList);
                                                    List<TallyResult> trList = new InventoryOptimizer().OptimizeBoxes(boxList);
                                                    foreach (var item in trList)
                                                    {
                                                        string oldcell = item.oldboxcell.Substring(item.oldboxcell.Length - 2);
                                                        string newcell = item.newboxcell.Substring(item.newboxcell.Length - 2);
                                                        await CallOther.Instance.SendArmWindows(
                                                            "通知理货",
                                                            tallyip.ip,
                                                            $"tally|{item.usn}|{item.oldrackcell}|{oldcell}|{item.newrackcell}|{newcell}"
                                                            );
                                                    }
                                                    string strdata = string.Join(",", trList.Select(o => o.usn).ToList());
                                                    //将理货usn转移的数据暂存起来
                                                    await new OutWarehouseSqlBll().AddOutWarehouse(new outwarehouse { robottaskcode = "理货usn转移", tlist = strdata, count = trList.Count(), isdone = "N" });
                                                    int q = new OutWarehouseSqlBll().DeleteOutWarehouse(rrrrr.FirstOrDefault());
                                                }
                                                else
                                                {

                                                }
                                            }
                                        }
                                        #endregion
                                    }

                                }
                                else if (trs.ittasktype == "AGVTicketGI" || trs.ittasktype == "MoveRack" || trs.ittasktype == "AGVBoxReleaseAndBack" || trs.ittasktype == "Packing" || trs.ittasktype == "PalletPacking" || trs.ittasktype == "CTNPacking")
                                {
                                    //正式任务，更新当前点位有无料框状态
                                    rci.status = 1;
                                    rci.occupy = 2;
                                    //更新当前货架仓位状态
                                    new RackCellSqlBll().UpdateRackCell(rci);

                                    #region MoveRack
                                    pointinfo tallypoint = new pointinfo();
                                    //将料框编号里所有的usn信息，上抛WMS，MoveRack
                                    List<boxcellusn> tallybcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = trs.carriercode });
                                    List<rackcellinfo> rrrList = new List<rackcellinfo>();
                                    if (rcs.extra.values.slotName.Contains("R") || rcs.extra.values.slotName.Contains("P"))
                                    {
                                        rrrList = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = rcs.extra.values.slotName });
                                        tallypoint = new PointSqlBll().QueryPointExp(new pointinfo { rack = rrrList.FirstOrDefault().rack }).FirstOrDefault();
                                    }
                                    else
                                    {
                                        tallypoint = new PointSqlBll().QueryPointExp(new pointinfo { usercallcode = rcs.extra.values.slotName }).FirstOrDefault();
                                        //if (moverackpoint == null)
                                        //{
                                        //    break;
                                        //}
                                    }
                                    string tarea = string.Empty;
                                    if (tallypoint == null)
                                    {
                                        foreach (var item in rrrList)
                                        {
                                            if (!string.IsNullOrEmpty(item.area))
                                            {
                                                tarea = item.area;
                                                break;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        tarea = tallypoint.area;
                                    }
                                    rackcellinfo rrr = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = trs.startpoint }).FirstOrDefault();

                                    bool boo = false;
                                    if (!string.IsNullOrEmpty(rcs.extra.values.updat))
                                    {
                                        if (rcs.extra.values.updat == "Y")
                                        {
                                            boo = true;
                                        }
                                        else
                                        {
                                            boo = await CallOther.Instance.AccessWMStoMoveRack(tallybcus, rrr.area, tarea, trs.ittasktype);
                                        }
                                    }
                                    else
                                    {
                                        boo = await CallOther.Instance.AccessWMStoMoveRack(tallybcus, rrr.area, tarea, trs.ittasktype);
                                    }
                                    #endregion

                                    if (boo)
                                    {
                                        rackcellinfo rackcell = RCSB.QueryRackCellExp(new rackcellinfo { usercallcode = rcs.extra.values.slotName }).FirstOrDefault();
                                        if (trs.ittasktype == "PalletPacking" && rackcell.area.Contains("AutoPacking"))
                                        {
                                            var or = new OutboundReturnSqlBll().QueryOutboundReturnFuzzy(new outboundreturn { carriercode = trs.carriercode }).FirstOrDefault();
                                            if (or != null)
                                            {
                                                or.isok = "Y"; new OutboundReturnSqlBll().UpdateOutboundReturn(or);
                                            }

                                            string[] sArray = or.tlist.Split(',');
                                            List<string> usns = sArray.ToList();
                                            List<TallyResult> trList = await CallOther.Instance.Outbound(usns);

                                            int operating = 0;
                                            //List<sysoperationlog> solList = new List<sysoperationlog>();
                                            try
                                            {
                                                //将出库usn数据发送手臂上位机
                                                foreach (var item in trList)
                                                {
                                                    operating += 1;
                                                    //sysoperationlog sol = new sysoperationlog { operationip = "test", operationusers = "test", operationmodel = item.usn, operating = operating.ToString(), operationlog = $"将{item.usn}通知到手臂,此时trList的个数为{trList.Count()}", operatingtime = DateTime.UtcNow };
                                                    //solList.Add(sol);
                                                    string oldcell = item.oldboxcell.Substring(item.oldboxcell.Length - 2);
                                                    //string newcell = item.newboxcell.Substring(item.newboxcell.Length - 2);
                                                    pointinfo pi = new PointSqlBll().QueryPointExp(new pointinfo { rack = item.oldrack }).FirstOrDefault();
                                                    string oldrackcell = string.Empty;
                                                    if (pi != null)
                                                    {
                                                        if (pi.usercallcode == "LCS0137")
                                                        {
                                                            // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                                                            oldrackcell = string.Concat("H00061P6", item.oldrackcell.Substring(8));
                                                        }
                                                        else if (pi.usercallcode == "LCS0139")
                                                        {
                                                            // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                                                            oldrackcell = string.Concat("P00011P6", item.oldrackcell.Substring(8));
                                                        }
                                                        else if (pi.usercallcode == "LCS0138")
                                                        {
                                                            // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                                                            oldrackcell = string.Concat("P00012P6", item.oldrackcell.Substring(8));
                                                        }
                                                        else
                                                        {
                                                            oldrackcell = item.oldrackcell;
                                                        }
                                                    }

                                                    configip outip = ciList.Where(o => o.ipname == "out1").FirstOrDefault();
                                                    if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                                    await CallOther.Instance.SendArmWindows1(
                                                        "通知出库",
                                                        outip,
                                                        $"#out1|{item.usn}|{oldrackcell}|{oldcell}|0|0#"
                                                        );
                                                }
                                            }
                                            catch (Exception e)
                                            {
                                                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                                            }
                                            finally
                                            {
                                                //await new SysOperationLogBll().AddOperationLogList(solList);
                                            }
                                        }
                                        else if ((trs.ittasktype == "AGVTicketGI" || trs.ittasktype == "PalletPacking") && rackcell.area.Contains("ManualPackingAndTicket"))
                                        {
                                            var or = new OutboundReturnSqlBll().QueryOutboundReturnFuzzy(new outboundreturn { carriercode = trs.carriercode }).FirstOrDefault();
                                            if (or != null)
                                            {
                                                or.isok = "Y"; new OutboundReturnSqlBll().UpdateOutboundReturn(or);
                                            }
                                            var obsr = new OutboundSingleTaskSqlBll().QueryOutboundSingleTaskFuzzy(new outboundsingletask { carriercodes = trs.carriercode }).FirstOrDefault();
                                            if (obsr != null)
                                            {
                                                //目标出库usn集合
                                                List<string> tlists = obsr.tlist.Split(',').ToList();

                                                //当前载具的存在的usn集合
                                                List<string> targetusns = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = trs.carriercode }).Where(o => !string.IsNullOrEmpty(o.usn)).Select(o => o.usn).ToList();

                                                //当前载具的出库usn集合 = 当前载具的存在集合 和 目标出库集合 相交集合
                                                List<string> tlist = tlists.Intersect(targetusns).ToList();

                                                //发给上位机的usn集合
                                                List<string> usns = new List<string>();
                                                //如果有一部分usn发给了上位机
                                                if (!string.IsNullOrEmpty(obsr.sendarms))
                                                {
                                                    List<string> sendarms = obsr.sendarms.Split(',').ToList();
                                                    //发给上位机的usn集合 = 当前载具的出库集合 和 已经发给了上位机 互不相交集合
                                                    usns = tlist.Except(sendarms).ToList();
                                                }
                                                else
                                                {
                                                    //如果没有发给过上位机，则：发给上位机的usn集合 = 当前载具的出库usn集合
                                                    usns = tlist;
                                                }

                                                //将发给上位机的usn集合，获取完整状态（坐标，位置）
                                                List<TallyResult> trList = await CallOther.Instance.Outbound(usns);

                                                int operating = 0;
                                                //List<sysoperationlog> solList = new List<sysoperationlog>();
                                                try
                                                {
                                                    //将出库usn数据发送手臂上位机
                                                    foreach (var item in trList)
                                                    {
                                                        operating += 1;
                                                        //sysoperationlog sol = new sysoperationlog { operationip = "test", operationusers = "test", operationmodel = item.usn, operating = operating.ToString(), operationlog = $"将{item.usn}通知到手臂,此时trList的个数为{trList.Count()}", operatingtime = DateTime.UtcNow };
                                                        //solList.Add(sol);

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

                                                        string newflag = string.IsNullOrEmpty(obsr.sendarms) ? "1" : "0";
                                                        await CallOther.Instance.SendArmWindows1(
                                                            "通知出库",
                                                            outip,
                                                            $"#out2|{item.usn}|{oldrackcell}|{oldcell}|0|0" + "|" + newflag + "#"
                                                            );
                                                        if (!string.IsNullOrEmpty(obsr.sendarms)) obsr.sendarms += ",";
                                                        obsr.sendarms += item.usn;
                                                    }
                                                }
                                                catch (Exception e)
                                                {
                                                    await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                                                }
                                                finally
                                                {
                                                    //await new SysOperationLogBll().AddOperationLogList(solList);
                                                }
                                                new OutboundSingleTaskSqlBll().UpdateOutboundSingleTask(obsr);
                                            }
                                        }
                                    }
                                }
                                else if (trs.ittasktype == "AGVTicketGI")
                                {
                                    //正式任务，更新当前点位有无料框状态
                                    rci.status = 1;
                                    rci.occupy = 2;
                                    //更新当前货架仓位状态
                                    new RackCellSqlBll().UpdateRackCell(rci);
                                }
                                else if (trs.ittasktype == "ManualOut")
                                {
                                    //正式任务，更新当前点位有无料框状态
                                    rci.status = 1;
                                    rci.occupy = 2;
                                    //更新当前货架仓位状态
                                    new RackCellSqlBll().UpdateRackCell(rci);

                                    var or = new OutboundReturnSqlBll().QueryOutboundReturnFuzzy(new outboundreturn { carriercode = trs.carriercode }).FirstOrDefault();
                                    if (or != null)
                                    {
                                        or.isok = "Y"; new OutboundReturnSqlBll().UpdateOutboundReturn(or);
                                    }
                                    //查询这个载具是否在出库任务里
                                    outboundsingletask ost = new OutboundSingleTaskSqlBll().QueryOutboundSingleTaskExp(new outboundsingletask { carriercodes = trs.carriercode }).FirstOrDefault();
                                    //如果存在，将需要出库的usn集合与count一起添加到手动出库任务表里，
                                    ost.tlist += "," + or.tlist; ost.count += or.count;
                                }
                                else
                                {
                                    //未知任务，只解除rackcell的任务占用
                                    rci.occupy = 2;
                                    //占用掉该点位，避免重复转移
                                    rci.status = 1;
                                    //更新当前货架仓位状态
                                    new RackCellSqlBll().UpdateRackCell(rci);

                                }
                                //更新任务表里的任务状态记录
                                Dictionary<string, object> donetask = new Dictionary<string, object>();
                                donetask.Add("taskstatus", "任务已结束");
                                donetask.Add("isdone", "已完成");
                                TRSB.UpdateTaskRelationshipObj(donetask, "robottaskcode", rcs.robotTaskCode);

                                ////解除rackcell占用
                                //Dictionary<string, object> dic = new Dictionary<string, object>();
                                //dic.Add("occupy", 2);
                                //RCSB.UpdateRackCellObj(dic, "rackcell", rci0.rackcell);
                                //RCSB.UpdateRackCellObj(dic, "rackcell", rci.rackcell);

                                //更新当前货架仓位状态
                                new RackCellSqlBll().UpdateRackCell(rci);

                                #endregion

                            }
                            break;
                        case "ctucancel":
                            #region CTU任务取消通知
                            if (true)
                            {
                                //更新任务表里的任务状态记录
                                trs.taskstatus = "已取消";
                                trs.isdone = "已取消";
                                TRSB.UpdateTaskRelationship(trs);

                                ctutask ct = new CtuTaskSqlBll().QueryCtuTaskExp(new ctutask { taskcode = trs.robottaskcode }).FirstOrDefault();
                                new CtuTaskSqlBll().DeleteCtuTask(ct);

                                rackcellinfo rci11111 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = trs.endpoint }).FirstOrDefault();
                                //任务取消，解除对目标点位的任务占用
                                rci11111.occupy = 2; new RackCellSqlBll().UpdateRackCell(rci11111);

                                if (trs.ittasktype == "Tally" || trs.ittasktype == "PalletPacking" || trs.ittasktype == "CTNPacking")
                                {

                                }
                                else
                                {
                                    if (brc != null)
                                    {
                                        //恢复box的可用状态
                                        brc.isok = true;
                                        BRCSB.UpdateBoxRackCell(brc);
                                    }

                                    //任务取消，还原起始点位的状态，料框人工搬回原位
                                    if (trs.ittasktype == "return")
                                    {
                                        //补空任务，只解除rackcell的任务占用
                                        rci0.occupy = 2;
                                        //同时认为这里是没东西的，可以继续放的
                                        rci0.status = 2;
                                    }
                                    else
                                    {
                                        //正式任务，还原起始点位的有无料框状态
                                        rci0.status = 1;
                                        rci0.occupy = 2;
                                    }
                                    new RackCellSqlBll().UpdateRackCell(rci0);

                                    ////通过RCS返回的站点别名，查询rackcell表里对应的货架rackcell仓位。
                                    //rackcellinfo cancelrci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = rcs.extra.values.slotName }).FirstOrDefault();

                                    #region [旧逻辑] CTU两两交换逻辑 允许任务被取消后，重新回起点执行
                                    //if (trs.ittasktype == "AllocateRack")
                                    //{
                                    //    //正式任务，通知WMS取消分配信息
                                    //    await CallOther.Instance.CancelAllocationOfLocation(trs.carriercode);
                                    //}
                                    //else if (trs.ittasktype == "MoveRack")
                                    //{

                                    //}
                                    //else if (trs.ittasktype == "AGVTicketGI")
                                    //{
                                    //    //手动工单入库任务，通知WMS解锁货架
                                    //    await CallOther.Instance.AGVReleaseGIRack(trs.carriercode);
                                    //}
                                    #endregion
                                }
                            }
                            #endregion
                            break;
                        case "fullframestart":
                            #region [取得结束] 满框任务开始，继续空框任务
                            if (true)
                            {
                                ctutask ct = new CtuTaskSqlBll().QueryCtuTaskExp(new ctutask { taskcode = trs.robottaskcode }).FirstOrDefault();
                                List<ctutask> cts = new CtuTaskSqlBll().QueryCtuTaskExp(new ctutask { ctu = ct.ctu, property = "K" });

                                if (ct.isok != "任务已执行")
                                {
                                    #region 更新料框任务状态
                                    ct.isok = "任务已执行";
                                    new CtuTaskSqlBll().UpdateCtuTask(ct);
                                    #endregion

                                    #region 更换料框
                                    if (brc != null)
                                    {
                                        //将该料框编号原本rackcell仓位对应的己身数据清空
                                        brc.box = ""; brc.time = ""; brc.isok = true; BRCSB.UpdateBoxRackCell(brc);
                                    }
                                    #endregion

                                    Random random = new Random();
                                    ctutask previousCtuTask = new ctutask();
                                    await ContinueTask(cts, trs, rci, random, previousCtuTask);

                                    #region CTU离开起点，清掉料框在起点的绑定信息
                                    //Dictionary<string, object> movectuleave = new Dictionary<string, object>();
                                    //movectuleave.Add("box", "");      //清空当前料框编号
                                    //movectuleave.Add("time", "");      //清空当前超时时间
                                    //movectuleave.Add("isok", true);       //恢复可用状态

                                    //var rackcell = RCSB.QueryRackCellExp(new rackcellinfo { usercallcode = rcs.extra.values.slotName }).Select(o => o.rackcell).FirstOrDefault();
                                    //BRCSB.UpdateBoxRackCellObj(movectuleave, "rackcell", rackcell);
                                    #endregion

                                    #region 更新当前货架仓位状态
                                    if (rci != null)
                                    {
                                        rci.status = 2; rci.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci);
                                    }
                                    #endregion

                                    #region [码垛取满框任务完成，记录一次]
                                    if (rci.area.Contains("DA"))
                                    {
                                        CallOther.Instance.RecordBoxAvailability(rci.area);
                                    }
                                    #endregion

                                    #region 普通任务搬运模板，调用CTU，返回ctuleave
                                    ////box离开当前货架仓位，禁用box与货架仓位对象，避免其他任务对box动作
                                    //brc.isok = false; BRCSB.UpdateBoxRackCell(brc);

                                    //修改任务状态
                                    Dictionary<string, object> leavetask = new Dictionary<string, object>();
                                    leavetask.Add("taskstatus", "正在执行");
                                    TRSB.UpdateTaskRelationshipObj(leavetask, "robottaskcode", rcs.robotTaskCode);
                                    #endregion

                                    #region MoveRack-理货区离开，和出库区离开，抛送MoveRack为CTUTemp区
                                    //bool boo = false;
                                    ////查起点为固定货架的点位区域
                                    //rackcellinfo CTUTempPoint = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = trs.startpoint }).FirstOrDefault();
                                    //if (CTUTempPoint != null)
                                    //{
                                    //    //理货区起点，出库区起点，手动作业区起点
                                    //    if (CTUTempPoint.area == "Tally" || CTUTempPoint.area.Contains("Pack") || CTUTempPoint.area.Contains("Ticket") || CTUTempPoint.area.Contains("LCS"))
                                    //    {
                                    //        //将料框编号里所有的usn信息，上抛WMS，MoveRack
                                    //        List<boxcellusn> leavebcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = trs.carriercode });

                                    //        string tarea = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = trs.endpoint }).Select(o => o.area).FirstOrDefault();
                                    //        if (!string.IsNullOrEmpty(tarea))
                                    //        {
                                    //            if (!string.IsNullOrEmpty(rcs.extra.values.updat))
                                    //            {
                                    //                if (rcs.extra.values.updat == "Y")
                                    //                {
                                    //                    boo = true;
                                    //                }
                                    //                else
                                    //                {
                                    //                    boo = await CallOther.Instance.AccessWMStoMoveRack(leavebcus, carea: CTUTempPoint.area, tarea: tarea, MoveFor: "CTUTemp", ctu: rcs.singleRobotCode);
                                    //                }
                                    //            }
                                    //            else
                                    //            {
                                    //                boo = await CallOther.Instance.AccessWMStoMoveRack(leavebcus, carea: CTUTempPoint.area, tarea: tarea, MoveFor: "CTUTemp", ctu: rcs.singleRobotCode);
                                    //            }
                                    //        }
                                    //    }
                                    //}
                                    #endregion
                                }
                            }
                            #endregion
                            break;
                        case "fullframetrigger":
                            #region [放的开始] 满框任务到达终点，触发空框任务
                            if (true)
                            {
                                ctutask ct = new CtuTaskSqlBll().QueryCtuTaskExp(new ctutask { taskcode = trs.robottaskcode }).FirstOrDefault();
                                if (ct != null && ct.isok != "任务已触发")
                                {
                                    if (ct.isok == "未完成")
                                    {
                                        #region 更新料框任务状态
                                        ct.isok = "任务已触发";
                                        new CtuTaskSqlBll().UpdateCtuTask(ct);
                                        #endregion
                                    }
                                    List<ctutask> cts = new CtuTaskSqlBll().QueryCtuTaskExp(new ctutask { ctu = ct.ctu, property = "M" });

                                    int count = cts.Where(o => o.isok != "任务已执行" && o.isok != "任务已触发").Count();
                                    //代表任务已全部背在身上
                                    if (count == 0)
                                    {
                                        //ctutask ct1 = new CtuTaskSqlBll().QueryCtuTaskExp(new ctutask { ctu = ct.ctu, property = "K" }).FirstOrDefault();

                                        List<taskrelationship> trsList = new TaskRelationshipSqlBll().QueryTaskRelationship();
                                        foreach (var ctm in cts)
                                        {
                                            taskrelationship trs1 = trsList.Where(o => o.robottaskcode == ctm.taskcode).FirstOrDefault();
                                            rackcellinfo rrrrr = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = trs1.endpoint }).FirstOrDefault();
                                            //if (rrrrr == null)
                                            //{
                                            //    break;
                                            //}
                                            boxrackcell bbbbb = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rrrrr.rackcell }).FirstOrDefault();
                                            //if (bbbbb == null)
                                            //{
                                            //    break;
                                            //}
                                            AGVRequestEntity are = new AGVRequestEntity();
                                            are.robotCode = new string[] { ctm.ctu };
                                            are.robotType = "ROBOTS";
                                            are.taskType = "FACTU31";
                                            are.targetRoute = new List<PositionCodePathNew>();
                                            //PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "STORAGE", code = rci.usercallcode };
                                            PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "STORAGE", code = trs1.endpoint };
                                            PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "STORAGE", code = trs1.endpoint };
                                            are.targetRoute.Add(pcpn0);
                                            are.targetRoute.Add(pcpn1);
                                            are.extra = new Model.Extra();
                                            are.extra.carrierInfo = new List<CarrierInfo>();
                                            CarrierInfo ci = new CarrierInfo { carrierCode = bbbbb.box };
                                            are.extra.carrierInfo.Add(ci);
                                            TaskCode tc = new TaskCode { };
                                            AGVResEntity res = await new RCSBll().CreateTaskNew(are);
                                            if (res.errorCode == "0")
                                            {
                                                //成功
                                                tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                                                await new CtuTaskSqlBll().AddCtuTask(new ctutask
                                                {
                                                    ctu = ct.ctu,
                                                    taskcode = tc.robotTaskCode,
                                                    property = "K",
                                                    carriercode = bbbbb.box,
                                                    isok = "未完成"
                                                });

                                                await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = "Test_" + DateTime.Now.ToString("yyyyMMddHHmmssffff"), ittasktype = "CTU背空框", tasktype = are.taskType, startpoint = trs1.endpoint, endpoint = trs1.endpoint, isreturn = "N", taskstatus = "任务已创建", isdone = "未完成", carriertype = "box", carriercode = bbbbb.box, starttime = DateTime.UtcNow });

                                            }
                                            else
                                            {
                                                //失败
                                                await new SysOperationLogBll().AddOperationLog(
                                                    new sysoperationlog
                                                    {
                                                        operationusers = "Forest",
                                                        operationip = "10.60.209.51",
                                                        operationmodel = "触发RCS任务",
                                                        operating = "满框搬运任务",
                                                        operationlog = $"料框{bbbbb.box}: 从{rci.rackcell}搬运到CTU{ct.ctu}身上,CTU码为{rci.usercallcode}=>{rci.usercallcode},任务单号为:{tc.robotTaskCode},CTU编号指定为:{ct.ctu},错误信息:{res.message}",
                                                        result = "失败",
                                                        operatingtime = DateTime.UtcNow
                                                    });

                                                //brc.isok = true; new BoxRackCellSqlBll().UpdateBoxRackCell(brc);

                                                Dictionary<string, object> dict = new Dictionary<string, object>();
                                                dict.Add("occupy", 2);
                                                new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci.rackcell);

                                            }
                                            await new SysOperationLogBll().AddOperationLog(new sysoperationlog
                                            {
                                                operationusers = "系统",
                                                operationip = "10.60.209.99",
                                                operationmodel = "CTU逻辑日志",
                                                operating = "[放的开始] 满框任务到达终点，触发空框任务",
                                                operationlog = $"在{rci.rackcell}位置{trs1.robottaskcode}任务进行中=>{trs1.carriercode}，触发{tc.robotTaskCode}任务生成=>{bbbbb.box}",
                                                result = "成功",
                                                operatingtime = DateTime.UtcNow
                                            });
                                        }
                                    }
                                }
                            }
                            #endregion
                            break;
                        case "fullframeend":
                            #region [放的结束] 满框任务结束，转移满框数据
                            if (true)
                            {
                                //正式任务，更新当前点位有无料框状态
                                rci.status = 1;
                                rci.occupy = 2;
                                //更新当前货架仓位状态
                                CallOther.Instance.UpdateRackCell(rci);
                                //int update_endpoint_i = new RackCellSqlBll().UpdateRackCell(rci);

                                #region 更换料框
                                if (brc != null)
                                {
                                    //将该料框编号原本rackcell仓位对应的己身数据清空
                                    brc.box = ""; brc.time = ""; brc.isok = true; BRCSB.UpdateBoxRackCell(brc);
                                }
                                if (rci != null)
                                {
                                    tbrc = BRCSB.QueryBoxRackCellExp(new boxrackcell { rackcell = rci.rackcell }).FirstOrDefault();
                                }
                                //将该rackcell仓位的料框box编号，更新为本单号任务所带的box
                                tbrc.box = trs.carriercode;
                                tbrc.isok = true;
                                tbrc.time = "";
                                CallOther.Instance.UpdateBoxRackCell(tbrc);
                                //BRCSB.UpdateBoxRackCell(tbrc);
                                #endregion

                                ctutask ct = new CtuTaskSqlBll().QueryCtuTaskExp(new ctutask { taskcode = trs.robottaskcode }).FirstOrDefault();
                                if (ct != null)
                                {
                                    CallOther.Instance.DeleteCtuTask(ct);
                                    //new CtuTaskSqlBll().DeleteCtuTask(ct);
                                }

                                //更新任务表里的任务状态记录
                                Dictionary<string, object> donetask = new Dictionary<string, object>();
                                donetask.Add("taskstatus", "任务已结束");
                                donetask.Add("isdone", "已完成");
                                CallOther.Instance.UpdateTaskRelationshipObj(donetask, "robottaskcode", rcs.robotTaskCode);

                                #region [码垛放空框任务完成，记录一次]
                                if (rci.area.Contains("DA"))
                                {
                                    CallOther.Instance.RecordBoxAvailability(rci.area);
                                }
                                #endregion

                                #region 普通任务搬运模板，调用CTU，返回ctudone
                                if (trs.ittasktype == "return")
                                {
                                    #region 不存在的补空框任务
                                    #endregion
                                }
                                else if (trs.ittasktype == "OOBCTU")
                                {
                                    //将料框编号里所有的usn信息，上抛SFCS
                                    List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = trs.carriercode });
                                    await CallOther.Instance.AccessSFCStoObtainLocation(bcus);
                                }
                                else if (trs.ittasktype == "AllocateRack")
                                {
                                    List<boxcellusn> bcuList = BCUSB.QueryBoxCellUsnExp(new boxcellusn { box = trs.carriercode });
                                    //将料框编号里所有的usn信息，上抛WMS
                                    await CallOther.Instance.AccessWMStoObtainLocation(bcuList);
                                }
                                else if (trs.ittasktype == "Tally")
                                {
                                    #region MoveRack
                                    pointinfo tallypoint = new pointinfo();
                                    //将料框编号里所有的usn信息，上抛WMS，MoveRack
                                    List<boxcellusn> tallybcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = trs.carriercode });
                                    List<rackcellinfo> rrrList = new List<rackcellinfo>();
                                    if (rcs.extra.values.slotName.Contains("R"))
                                    {
                                        rrrList = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = rcs.extra.values.slotName });
                                        tallypoint = new PointSqlBll().QueryPointExp(new pointinfo { rack = rrrList.FirstOrDefault().rack }).FirstOrDefault();
                                    }
                                    else
                                    {
                                        tallypoint = new PointSqlBll().QueryPointExp(new pointinfo { usercallcode = rcs.extra.values.slotName }).FirstOrDefault();
                                        //if (moverackpoint == null)
                                        //{
                                        //    break;
                                        //}
                                    }
                                    string tarea = string.Empty;
                                    if (tallypoint == null)
                                    {
                                        foreach (var item in rrrList)
                                        {
                                            if (!string.IsNullOrEmpty(item.area))
                                            {
                                                tarea = item.area;
                                                break;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        tarea = tallypoint.area;
                                    }
                                    rackcellinfo rrr = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = trs.startpoint }).FirstOrDefault();

                                    bool boo = false;
                                    if (!string.IsNullOrEmpty(rcs.extra.values.updat))
                                    {
                                        if (rcs.extra.values.updat == "Y")
                                        {
                                            boo = true;
                                        }
                                        else
                                        {
                                            boo = await CallOther.Instance.AccessWMStoMoveRack(tallybcus, rrr.area, tarea, trs.ittasktype);
                                        }
                                    }
                                    else
                                    {
                                        boo = await CallOther.Instance.AccessWMStoMoveRack(tallybcus, rrr.area, tarea, trs.ittasktype);
                                    }
                                    #endregion

                                    if (boo)
                                    {
                                        #region 判定理货任务-手臂挑选部分是否触发（查询表里的料框是否全部到位）
                                        var rrrrr = new OutWarehouseSqlBll().QueryOutWarehouseFuzzy(new outwarehouse { tlist = trs.carriercode });
                                        if (rrrrr.Count() > 0)         //此料框理货任务存在
                                        {
                                            string[] sArray = rrrrr.FirstOrDefault().tlist.Split(',');
                                            List<string> boxList = sArray.ToList();

                                            //相同的box传入不处理
                                            if (rrrrr.FirstOrDefault().isdone.Contains(trs.carriercode))
                                            {

                                            }
                                            else
                                            {
                                                rrrrr.FirstOrDefault().isdone += $",{trs.carriercode}";
                                                rrrrr.FirstOrDefault().count = rrrrr.FirstOrDefault().count - 1;
                                                CallOther.Instance.UpdateOutWarehouse(rrrrr.FirstOrDefault());
                                                //new OutWarehouseSqlBll().UpdateOutWarehouse(rrrrr.FirstOrDefault());
                                                if (rrrrr.FirstOrDefault().count == 0)
                                                {

                                                    #region 判断理货的料框里是否满4pcs的，有就直接close掉
                                                    //副本遍历, 好删除数据
                                                    // 根据传入的料框编号，查询料框内部的机台USN
                                                    foreach (var item in boxList.ToList())
                                                    {
                                                        List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = item });
                                                        //找出其中usn不为空的数据
                                                        var count = bcus.Where(o => !string.IsNullOrEmpty(o.usn)).Count();
                                                        //如果满4pcs
                                                        if (count == 4)
                                                        {
                                                            //查询对应box里的所有boxcell数据
                                                            List<boxcellusn> bcs = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = item });
                                                            //查询对应box里的rackcell数据
                                                            boxrackcell br = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = item }).FirstOrDefault();

                                                            #region [旧逻辑] CTU两两交换逻辑
                                                            await CallOther.Instance.AccessWMStoObtainLocation(bcs, br, cfd: "NewCtuTask_Tally", line: rci.device);
                                                            #endregion

                                                            #region [新逻辑] [CTU新调度] 
                                                            //boxrackcell bbb = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = item }).FirstOrDefault();
                                                            //if (bbb != null && bbb.isok)
                                                            //{
                                                            //    List<closeboxqueues> cbqss = new CloseBoxQueuesSqlBll().QueryCloseBoxQueuesExp(new closeboxqueues { box = item });
                                                            //    if (cbqss.Count == 0)
                                                            //    {
                                                            //        bbb.isok = false;
                                                            //        new BoxRackCellSqlBll().UpdateBoxRackCell(bbb);
                                                            //        await new CloseBoxQueuesSqlBll().AddCloseBoxQueues(new closeboxqueues
                                                            //        {
                                                            //            box = item,
                                                            //            line = "Tally",
                                                            //            flag = "N"
                                                            //        });
                                                            //    }
                                                            //}
                                                            #endregion
                                                            //清掉该box
                                                            boxList.Remove(item);
                                                        }
                                                    }
                                                    #endregion

                                                    configip tallyip = ciList.Where(o => o.ipname == "Tally").FirstOrDefault();
                                                    if (tallyip == null) { tallyip = new configip(); tallyip.ip = "127.0.0.1"; tallyip.port = 1111; }

                                                    //List<TallyResult> trList = await CallOther.Instance.Tally(boxList);

                                                    List<TallyResult> trList = new InventoryOptimizer().OptimizeBoxes(boxList);
                                                    foreach (var item in trList)
                                                    {
                                                        string oldcell = item.oldboxcell.Substring(item.oldboxcell.Length - 2);
                                                        string newcell = item.newboxcell.Substring(item.newboxcell.Length - 2);
                                                        await CallOther.Instance.SendArmWindows(
                                                            "通知理货",
                                                            tallyip.ip,
                                                            $"tally|{item.usn}|{item.oldrackcell}|{oldcell}|{item.newrackcell}|{newcell}"
                                                            );
                                                    }
                                                    string strdata = string.Join(",", trList.Select(o => o.usn).ToList());
                                                    //将理货usn转移的数据暂存起来
                                                    await CallOther.Instance.AddOutWarehouse(new outwarehouse { robottaskcode = "理货usn转移", tlist = strdata, count = trList.Count(), isdone = "N" });
                                                    if (rrrrr.FirstOrDefault() != null)
                                                    {
                                                        CallOther.Instance.DeleteOutWarehouse(rrrrr.FirstOrDefault());
                                                        //int q = new OutWarehouseSqlBll().DeleteOutWarehouse(rrrrr.FirstOrDefault());
                                                    }
                                                }
                                                else
                                                {

                                                }
                                            }
                                        }
                                        #endregion
                                    }

                                }
                                else if (trs.ittasktype == "AGVTicketGI" || trs.ittasktype == "MoveRack" || trs.ittasktype == "AGVBoxReleaseAndBack" || trs.ittasktype == "Packing" ||
                                    trs.ittasktype == "PalletPacking" || trs.ittasktype == "CTNPacking")
                                {
                                    #region MoveRack
                                    pointinfo tallypoint = new pointinfo();
                                    //将料框编号里所有的usn信息，上抛WMS，MoveRack
                                    List<boxcellusn> tallybcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = trs.carriercode });
                                    List<rackcellinfo> rrrList = new List<rackcellinfo>();
                                    if (rcs.extra.values.slotName.Contains("R") || rcs.extra.values.slotName.Contains("P"))
                                    {
                                        rrrList = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = rcs.extra.values.slotName });
                                        tallypoint = new PointSqlBll().QueryPointExp(new pointinfo { rack = rrrList.FirstOrDefault().rack }).FirstOrDefault();
                                    }
                                    else
                                    {
                                        tallypoint = new PointSqlBll().QueryPointExp(new pointinfo { usercallcode = rcs.extra.values.slotName }).FirstOrDefault();
                                        //if (moverackpoint == null)
                                        //{
                                        //    break;
                                        //}
                                    }
                                    string tarea = string.Empty;
                                    if (tallypoint == null)
                                    {
                                        foreach (var item in rrrList)
                                        {
                                            if (!string.IsNullOrEmpty(item.area))
                                            {
                                                tarea = item.area;
                                                break;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        tarea = tallypoint.area;
                                    }
                                    rackcellinfo rrr = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = trs.startpoint }).FirstOrDefault();

                                    bool boo = false;
                                    if (!string.IsNullOrEmpty(rcs.extra.values.updat))
                                    {
                                        if (rcs.extra.values.updat == "Y")
                                        {
                                            boo = true;
                                        }
                                        else
                                        {
                                            boo = await CallOther.Instance.AccessWMStoMoveRack(tallybcus, rrr.area, tarea, trs.ittasktype);
                                        }
                                    }
                                    else
                                    {
                                        boo = await CallOther.Instance.AccessWMStoMoveRack(tallybcus, rrr.area, tarea, trs.ittasktype);
                                    }
                                    #endregion

                                    try
                                    {
                                        //自动出库做队列任务修改到达状态
                                        taskqueues taskq = new TaskQueuesSqlBll().QueryTaskQueuesExp(new taskqueues { ittaskcode = trs.ittaskcode, carriercode = trs.carriercode }).FirstOrDefault();
                                        if (taskq != null) taskq.isarrive = "YN";
                                        if (boo)
                                        {
                                            if (taskq != null) taskq.isarrive = "Y";
                                            rackcellinfo rackcell = RCSB.QueryRackCellExp(new rackcellinfo { usercallcode = rcs.extra.values.slotName }).FirstOrDefault();
                                            if ((trs.ittasktype == "AGVTicketGI" || trs.ittasktype == "PalletPacking"))
                                            {
                                                var or = new OutboundReturnSqlBll().QueryOutboundReturnFuzzy(new outboundreturn { carriercode = trs.carriercode }).FirstOrDefault();
                                                if (or != null)
                                                {
                                                    or.isok = "Y";
                                                    CallOther.Instance.UpdateOutboundReturn(or);
                                                    //new OutboundReturnSqlBll().UpdateOutboundReturn(or);
                                                    //List<sysoperationlog> solList = new List<sysoperationlog>();
                                                    try
                                                    {
                                                        pointinfo psb = PSB.QueryPointExp(new pointinfo { usercallcode = rackcell.rack }).FirstOrDefault();
                                                        if (psb.area == "AutoPacking1")
                                                        {
                                                            string[] sArray = or.tlist.Split(',');
                                                            List<string> outdarms = sArray.ToList();
                                                            List<string> usns = new List<string>();
                                                            if (!string.IsNullOrEmpty(or.tlistlog))
                                                            {
                                                                string[] sArray1 = or.tlistlog.Split(',');
                                                                List<string> sendarms = sArray1.ToList();
                                                                usns = outdarms.Except(sendarms).ToList();
                                                            }
                                                            else { usns = outdarms; }
                                                            List<TallyResult> trList = await CallOther.Instance.Outbound(usns);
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

                                                                configip outip = ciList.Where(o => o.ipname == psb.area).FirstOrDefault();
                                                                if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                                                await CallOther.Instance.SendArmWindows1(
                                                                    "通知出库",
                                                                    outip,
                                                                    $"#out1|{item.usn}|{oldrackcell}|{oldcell}|0|0|#"
                                                                    );
                                                            }
                                                        }
                                                        else if (psb.area == "AutoPacking2")
                                                        {
                                                            #region 双夹爪发送上位机
                                                            //string reData = CallOther.Instance.BuildOutSendData(or.carriercode, or.tlist);
                                                            //if (string.IsNullOrEmpty(reData))
                                                            //{
                                                            //    int WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库任务", operating = "出库任务下发", operationlog = $"构建上位机数据失败·任务·{or.ittaskcode},载具{or.carriercode}", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                                                            //}
                                                            //configip outip = ciList.Where(o => o.ipname == psb.area).FirstOrDefault();
                                                            //if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                                            //CallOther.Instance.SendArmWindows1("码板2通知出库", outip, reData).Wait();
                                                            #endregion

                                                            #region 单夹爪发送上位机
                                                            string[] sArray = or.tlist.Split(',');
                                                            List<string> outdarms = sArray.ToList();
                                                            List<string> usns = new List<string>();
                                                            if (!string.IsNullOrEmpty(or.tlistlog))
                                                            {
                                                                string[] sArray1 = or.tlistlog.Split(',');
                                                                List<string> sendarms = sArray1.ToList();
                                                                usns = outdarms.Except(sendarms).ToList();
                                                            }
                                                            else { usns = outdarms; }
                                                            List<TallyResult> trList = await CallOther.Instance.Outbound(usns);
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

                                                                configip outip = ciList.Where(o => o.ipname == psb.area).FirstOrDefault();
                                                                if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                                                CallOther.Instance.SendArmWindows1(
                                                                    "通知出库",
                                                                    outip,
                                                                    $"#out1|{item.usn}|{oldrackcell}|{oldcell}|0|0|#"
                                                                    ).Wait();
                                                            }
                                                            #endregion
                                                        }
                                                        else if (psb.area == "ManualPackingAndTicket")
                                                        {
                                                            string[] sArray = or.tlist.Split(',');
                                                            List<string> outdarms = sArray.ToList();
                                                            List<string> usns = new List<string>();
                                                            if (!string.IsNullOrEmpty(or.tlistlog))
                                                            {
                                                                string[] sArray1 = or.tlistlog.Split(',');
                                                                List<string> sendarms = sArray1.ToList();
                                                                usns = outdarms.Except(sendarms).ToList();
                                                            }
                                                            else { usns = outdarms; }
                                                            List<TallyResult> trList = await CallOther.Instance.Outbound(usns);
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

                                                                CallOther.Instance.SendArmWindows1(
                                                                    "通知出库",
                                                                    outip,
                                                                    $"#out2|{item.usn}|{oldrackcell}|{oldcell}|0|0" + "|" + "0" + "#"
                                                                    ).Wait();
                                                            }
                                                        }
                                                    }
                                                    catch (Exception e)
                                                    {
                                                        await CallOther.Instance.AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                                                        //await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                                                    }
                                                    finally
                                                    {
                                                        //await new SysOperationLogBll().AddOperationLogList(solList);
                                                    }
                                                }
                                            }

                                        }
                                        if (taskq != null && !string.IsNullOrEmpty(taskq.ittaskcode))
                                        {
                                            CallOther.Instance.UpdateTaskQueues(taskq);
                                        }
                                    }
                                    catch { }
                                }

                                #region [2025.10.20 夜班更新] 更新满框结束时对料框理货的moverack判断
                                else if (trs.ittasktype == "RackToRackTransfer")
                                {
                                    #region MoveRack
                                    pointinfo tallypoint = new pointinfo();
                                    //将料框编号里所有的usn信息，上抛WMS，MoveRack
                                    List<boxcellusn> tallybcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = trs.carriercode });
                                    List<rackcellinfo> rrrList = new List<rackcellinfo>();
                                    if (rcs.extra.values.slotName.Contains("R") || rcs.extra.values.slotName.Contains("P"))
                                    {
                                        rrrList = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = rcs.extra.values.slotName });
                                        tallypoint = new PointSqlBll().QueryPointExp(new pointinfo { rack = rrrList.FirstOrDefault().rack }).FirstOrDefault();
                                    }
                                    else
                                    {
                                        tallypoint = new PointSqlBll().QueryPointExp(new pointinfo { usercallcode = rcs.extra.values.slotName }).FirstOrDefault();
                                        //if (moverackpoint == null)
                                        //{
                                        //    break;
                                        //}
                                    }
                                    string tarea = string.Empty;
                                    if (tallypoint == null)
                                    {
                                        foreach (var item in rrrList)
                                        {
                                            if (!string.IsNullOrEmpty(item.area))
                                            {
                                                tarea = item.area;
                                                break;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        tarea = tallypoint.area;
                                    }
                                    rackcellinfo rrr = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = trs.startpoint }).FirstOrDefault();

                                    bool boo = false;
                                    if (!string.IsNullOrEmpty(rcs.extra.values.updat))
                                    {
                                        if (rcs.extra.values.updat == "Y")
                                        {
                                            boo = true;
                                        }
                                        else
                                        {
                                            boo = await CallOther.Instance.AccessWMStoMoveRack(tallybcus, rrr.area, tarea, trs.ittasktype);
                                        }
                                    }
                                    else
                                    {
                                        boo = await CallOther.Instance.AccessWMStoMoveRack(tallybcus, rrr.area, tarea, trs.ittasktype);
                                    }
                                    #endregion

                                    try
                                    {
                                        //自动出库做队列任务修改到达状态
                                        taskqueues taskq = new TaskQueuesSqlBll().QueryTaskQueuesExp(new taskqueues { ittaskcode = trs.ittaskcode, carriercode = trs.carriercode }).FirstOrDefault();
                                        if (taskq != null) taskq.isarrive = "YN";
                                        if (boo)
                                        {
                                            if (taskq != null) taskq.isarrive = "Y";
                                            rackcellinfo rackcell = RCSB.QueryRackCellExp(new rackcellinfo { usercallcode = rcs.extra.values.slotName }).FirstOrDefault();
                                            if ((trs.ittasktype == "AGVTicketGI" || trs.ittasktype == "PalletPacking"))
                                            {
                                                var or = new OutboundReturnSqlBll().QueryOutboundReturnFuzzy(new outboundreturn { carriercode = trs.carriercode }).FirstOrDefault();
                                                if (or != null)
                                                {
                                                    or.isok = "Y";
                                                    CallOther.Instance.UpdateOutboundReturn(or);
                                                    //new OutboundReturnSqlBll().UpdateOutboundReturn(or);
                                                    //List<sysoperationlog> solList = new List<sysoperationlog>();
                                                    try
                                                    {
                                                        pointinfo psb = PSB.QueryPointExp(new pointinfo { usercallcode = rackcell.rack }).FirstOrDefault();
                                                        if (psb.area == "AutoPacking1")
                                                        {
                                                            string[] sArray = or.tlist.Split(',');
                                                            List<string> outdarms = sArray.ToList();
                                                            List<string> usns = new List<string>();
                                                            if (!string.IsNullOrEmpty(or.tlistlog))
                                                            {
                                                                string[] sArray1 = or.tlistlog.Split(',');
                                                                List<string> sendarms = sArray1.ToList();
                                                                usns = outdarms.Except(sendarms).ToList();
                                                            }
                                                            else { usns = outdarms; }
                                                            List<TallyResult> trList = await CallOther.Instance.Outbound(usns);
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

                                                                configip outip = ciList.Where(o => o.ipname == psb.area).FirstOrDefault();
                                                                if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                                                await CallOther.Instance.SendArmWindows1(
                                                                    "通知出库",
                                                                    outip,
                                                                    $"#out1|{item.usn}|{oldrackcell}|{oldcell}|0|0|#"
                                                                    );
                                                            }
                                                        }
                                                        else if (psb.area == "AutoPacking2")
                                                        {
                                                            #region 双夹爪发送上位机
                                                            //string reData = CallOther.Instance.BuildOutSendData(or.carriercode, or.tlist);
                                                            //if (string.IsNullOrEmpty(reData))
                                                            //{
                                                            //    int WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库任务", operating = "出库任务下发", operationlog = $"构建上位机数据失败·任务·{or.ittaskcode},载具{or.carriercode}", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                                                            //}
                                                            //configip outip = ciList.Where(o => o.ipname == psb.area).FirstOrDefault();
                                                            //if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                                            //CallOther.Instance.SendArmWindows1("码板2通知出库", outip, reData).Wait();
                                                            #endregion

                                                            #region 单夹爪发送上位机
                                                            string[] sArray = or.tlist.Split(',');
                                                            List<string> outdarms = sArray.ToList();
                                                            List<string> usns = new List<string>();
                                                            if (!string.IsNullOrEmpty(or.tlistlog))
                                                            {
                                                                string[] sArray1 = or.tlistlog.Split(',');
                                                                List<string> sendarms = sArray1.ToList();
                                                                usns = outdarms.Except(sendarms).ToList();
                                                            }
                                                            else { usns = outdarms; }
                                                            List<TallyResult> trList = await CallOther.Instance.Outbound(usns);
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

                                                                configip outip = ciList.Where(o => o.ipname == psb.area).FirstOrDefault();
                                                                if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                                                CallOther.Instance.SendArmWindows1(
                                                                    "通知出库",
                                                                    outip,
                                                                    $"#out1|{item.usn}|{oldrackcell}|{oldcell}|0|0|#"
                                                                    ).Wait();
                                                            }
                                                            #endregion
                                                        }
                                                        else if (psb.area == "ManualPackingAndTicket")
                                                        {
                                                            string[] sArray = or.tlist.Split(',');
                                                            List<string> outdarms = sArray.ToList();
                                                            List<string> usns = new List<string>();
                                                            if (!string.IsNullOrEmpty(or.tlistlog))
                                                            {
                                                                string[] sArray1 = or.tlistlog.Split(',');
                                                                List<string> sendarms = sArray1.ToList();
                                                                usns = outdarms.Except(sendarms).ToList();
                                                            }
                                                            else { usns = outdarms; }
                                                            List<TallyResult> trList = await CallOther.Instance.Outbound(usns);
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

                                                                CallOther.Instance.SendArmWindows1(
                                                                    "通知出库",
                                                                    outip,
                                                                    $"#out2|{item.usn}|{oldrackcell}|{oldcell}|0|0" + "|" + "0" + "#"
                                                                    ).Wait();
                                                            }
                                                        }
                                                    }
                                                    catch (Exception e)
                                                    {
                                                        await CallOther.Instance.AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                                                        //await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                                                    }
                                                    finally
                                                    {
                                                        //await new SysOperationLogBll().AddOperationLogList(solList);
                                                    }
                                                }
                                            }

                                        }
                                        if (taskq != null && !string.IsNullOrEmpty(taskq.ittaskcode))
                                        {
                                            CallOther.Instance.UpdateTaskQueues(taskq);
                                        }
                                    }
                                    catch { }
                                }
                                #endregion

                                else if (trs.ittasktype == "ManualOut")
                                {
                                    var or = new OutboundReturnSqlBll().QueryOutboundReturnFuzzy(new outboundreturn { carriercode = trs.carriercode }).FirstOrDefault();
                                    if (or != null)
                                    {
                                        or.isok = "Y";
                                        CallOther.Instance.UpdateOutboundReturn(or);
                                        //new OutboundReturnSqlBll().UpdateOutboundReturn(or);
                                    }
                                    //查询这个载具是否在出库任务里
                                    outboundsingletask ost = new OutboundSingleTaskSqlBll().QueryOutboundSingleTaskExp(new outboundsingletask { carriercodes = trs.carriercode }).FirstOrDefault();
                                    //如果存在，将需要出库的usn集合与count一起添加到手动出库任务表里，
                                    ost.tlist += "," + or.tlist; ost.count += or.count;
                                }
                                else
                                {

                                }

                                await new SysOperationLogBll().AddOperationLog(new sysoperationlog
                                {
                                    operationusers = "系统",
                                    operationip = "10.60.209.99",
                                    operationmodel = "CTU逻辑日志",
                                    operating = "[放的结束] 满框任务结束，转移满框数据",
                                    operationlog = $"在{rci.rackcell}位置{trs.robottaskcode}任务结束=>{trs.carriercode}",//并修改状态数量{update_endpoint_i}",
                                    result = "成功",
                                    operatingtime = DateTime.UtcNow
                                });
                                //更新当前货架仓位状态
                                CallOther.Instance.UpdateRackCell(rci);
                                //new RackCellSqlBll().UpdateRackCell(rci);

                                #endregion
                            }
                            #endregion
                            break;
                        case "emptyboxstart":
                            #region 空框任务开始，转移(清掉)box数据
                            if (true)
                            {
                                ctutask ct = new CtuTaskSqlBll().QueryCtuTaskExp(new ctutask { taskcode = trs.robottaskcode }).FirstOrDefault();

                                #region 更新料框任务状态
                                ct.isok = "任务已执行";
                                CallOther.Instance.UpdateCtuTask(ct);
                                //new CtuTaskSqlBll().UpdateCtuTask(ct);
                                #endregion

                                #region 更换料框
                                if (brc != null)
                                {
                                    //将该料框编号原本rackcell仓位对应的己身数据清空
                                    brc.box = ""; brc.time = ""; brc.isok = true; BRCSB.UpdateBoxRackCell(brc);
                                }
                                #endregion

                                #region CTU离开起点，清掉料框在起点的绑定信息
                                //Dictionary<string, object> movectuleave = new Dictionary<string, object>();
                                //movectuleave.Add("box", "");      //清空当前料框编号
                                //movectuleave.Add("time", "");      //清空当前超时时间
                                //movectuleave.Add("isok", true);       //恢复可用状态

                                //var rackcell = RCSB.QueryRackCellExp(new rackcellinfo { usercallcode = rcs.extra.values.slotName }).Select(o => o.rackcell).FirstOrDefault();
                                //BRCSB.UpdateBoxRackCellObj(movectuleave, "rackcell", rackcell);
                                #endregion

                                #region 普通任务搬运模板，调用CTU，返回ctuleave
                                ////box离开当前货架仓位，禁用box与货架仓位对象，避免其他任务对box动作
                                //brc.isok = false; BRCSB.UpdateBoxRackCell(brc);

                                //修改任务状态
                                Dictionary<string, object> leavetask = new Dictionary<string, object>();
                                leavetask.Add("taskstatus", "正在执行");
                                CallOther.Instance.UpdateTaskRelationshipObj(leavetask, "robottaskcode", rcs.robotTaskCode);

                                //更新当前货架仓位状态
                                rci.status = 2; rci.occupy = 1;
                                CallOther.Instance.UpdateRackCell(rci);
                                //new RackCellSqlBll().UpdateRackCell(rci);
                                #endregion

                                await CallOther.Instance.AddOperationLog(new sysoperationlog
                                {
                                    operationusers = "系统",
                                    operationip = "10.60.209.99",
                                    operationmodel = "CTU逻辑日志",
                                    operating = "空框任务开始，转移(清掉)box数据",
                                    operationlog = $"在{rci.rackcell}位置{trs.robottaskcode}任务开始=>{trs.carriercode}",
                                    result = "成功",
                                    operatingtime = DateTime.UtcNow
                                });
                                //await new SysOperationLogBll().AddOperationLog(new sysoperationlog
                                //{
                                //    operationusers = "系统",
                                //    operationip = "10.60.209.99",
                                //    operationmodel = "CTU逻辑日志",
                                //    operating = "空框任务开始，转移(清掉)box数据",
                                //    operationlog = $"在{rci.rackcell}位置{trs.robottaskcode}任务开始=>{trs.carriercode}",
                                //    result = "成功",
                                //    operatingtime = DateTime.UtcNow
                                //}); 
                            }
                            #endregion
                            break;
                        case "emptyboxend":
                            #region 空框任务结束，删除表里空框任务
                            if (true)
                            {
                                string log = string.Empty;
                                //补空任务，只解除rackcell的任务占用
                                rci.occupy = 2;
                                //同时认为这里是没东西的，可以继续放的
                                rci.status = 2;
                                //更新当前货架仓位状态
                                CallOther.Instance.UpdateRackCell(rci);
                                //int update_startpoint_i = new RackCellSqlBll().UpdateRackCell(rci);

                                #region 更换料框
                                if (brc != null)
                                {
                                    //将该料框编号原本rackcell仓位对应的己身数据清空
                                    brc.box = ""; brc.time = ""; brc.isok = true; CallOther.Instance.UpdateBoxRackCell(brc);
                                }
                                tbrc = BRCSB.QueryBoxRackCellExp(new boxrackcell { rackcell = rci.rackcell }).FirstOrDefault();
                                if (tbrc != null)
                                {
                                    //将该rackcell仓位的料框box编号，更新为本单号任务所带的box
                                    tbrc.box = trs.carriercode;
                                    tbrc.isok = true;
                                    tbrc.time = "";
                                    CallOther.Instance.UpdateBoxRackCell(tbrc);
                                    log = $",将{tbrc.rackcell}与{tbrc.box}绑定一起";
                                }
                                else
                                {
                                    log = $",货架仓位{rci.rackcell}找不到boxrackcell对象,无法完成绑定";
                                }
                                #endregion

                                ctutask ct = new CtuTaskSqlBll().QueryCtuTaskExp(new ctutask { taskcode = trs.robottaskcode }).FirstOrDefault();
                                if (ct != null)
                                {
                                    CallOther.Instance.DeleteCtuTask(ct);
                                    //new CtuTaskSqlBll().DeleteCtuTask(ct);
                                }
                                //更新任务表里的任务状态记录
                                Dictionary<string, object> donetask = new Dictionary<string, object>();
                                donetask.Add("taskstatus", "任务已结束");
                                donetask.Add("isdone", "已完成");
                                CallOther.Instance.UpdateTaskRelationshipObj(donetask, "robottaskcode", rcs.robotTaskCode);
                                //TRSB.UpdateTaskRelationshipObj(donetask, "robottaskcode", rcs.robotTaskCode);


                                await CallOther.Instance.AddOperationLog(new sysoperationlog
                                {
                                    operationusers = "系统",
                                    operationip = "10.60.209.99",
                                    operationmodel = "CTU逻辑日志",
                                    operating = "空框任务结束，删除表里空框任务",
                                    operationlog = $"在{rci.rackcell}位置{trs.robottaskcode}任务结束=>{trs.carriercode}{log}",//并修改状态数量为{update_startpoint_i}",
                                    result = "成功",
                                    operatingtime = DateTime.UtcNow
                                });
                            }
                            #endregion
                            break;

                        #region [2025.10.20 夜班更新] RCS新模板满框的取放
                        case "rcsfullboxstart":
                            #region 取满框【已完成 2025.10.22测试，目前仍对CTU管控】
                            if (true)
                            {
                                #region 更换料框
                                if (brc != null)
                                {
                                    //将该料框编号原本rackcell仓位对应的己身数据清空
                                    brc.box = ""; brc.time = ""; brc.isok = true; CallOther.Instance.UpdateBoxRackCell(brc);
                                }
                                #endregion

                                ctutask ct = new CtuTaskSqlBll().QueryCtuTaskExp(new ctutask { taskcode = trs.robottaskcode }).FirstOrDefault();
                                if (ct != null && ct.isok != "任务已触发")
                                {
                                    if (ct.isok == "未完成")
                                    {
                                        #region 更新料框任务状态
                                        ct.isok = "任务已触发";
                                        new CtuTaskSqlBll().UpdateCtuTask(ct);
                                        #endregion
                                    }
                                    List<ctutask> cts = new CtuTaskSqlBll().QueryCtuTaskExp(new ctutask { ctu = ct.ctu, property = "M" });
                                }

                                await CallOther.Instance.AddOperationLog(new sysoperationlog
                                {
                                    operationusers = "系统",
                                    operationip = "10.60.209.99",
                                    operationmodel = "CTU逻辑日志",
                                    operating = "[取的结束]满框任务开始，转移(清掉)box数据",
                                    operationlog = $"在{rci.rackcell}位置{rcs.robotTaskCode}任务开始=>{rcs.extra.values.carrierCode}",
                                    result = "成功",
                                    operatingtime = DateTime.UtcNow
                                });


                                #region MoveRack-理货区离开，和出库区离开，抛送MoveRack为CTUTemp区
                                bool boo = false;
                                //查起点为固定货架的点位区域
                                rackcellinfo CTUTempPoint = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = trs.startpoint }).FirstOrDefault();
                                if (CTUTempPoint != null)
                                {
                                    //理货区起点，出库区起点，手动作业区起点
                                    if (CTUTempPoint.area == "Tally" || CTUTempPoint.area.Contains("Pack") || CTUTempPoint.area.Contains("Ticket") || CTUTempPoint.area.Contains("LCS"))
                                    {
                                        //将料框编号里所有的usn信息，上抛WMS，MoveRack
                                        List<boxcellusn> leavebcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = trs.carriercode });

                                        string tarea = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = trs.endpoint }).Select(o => o.area).FirstOrDefault();
                                        if (!string.IsNullOrEmpty(tarea))
                                        {
                                            if (!string.IsNullOrEmpty(rcs.extra.values.updat))
                                            {
                                                if (rcs.extra.values.updat == "Y")
                                                {
                                                    boo = true;
                                                }
                                                else
                                                {
                                                    boo = await CallOther.Instance.AccessWMStoMoveRack(leavebcus, carea: CTUTempPoint.area, tarea: tarea, MoveFor: "CTUTemp", ctu: rcs.singleRobotCode);
                                                }
                                            }
                                            else
                                            {
                                                boo = await CallOther.Instance.AccessWMStoMoveRack(leavebcus, carea: CTUTempPoint.area, tarea: tarea, MoveFor: "CTUTemp", ctu: rcs.singleRobotCode);
                                            }
                                        }
                                    }
                                }
                                #endregion
                            }
                            #endregion
                            break;
                        case "rcsfullboxend":
                            #region 放满框【已完成，2025.10.22测试】
                            if (true)
                            {
                                //正式任务，更新当前点位有无料框状态
                                rci.status = 1;
                                rci.occupy = 2;
                                //更新当前货架仓位状态
                                CallOther.Instance.UpdateRackCell(rci);
                                //int update_endpoint_i = new RackCellSqlBll().UpdateRackCell(rci);

                                #region 更换料框
                                if (brc != null)
                                {
                                    //将该料框编号原本rackcell仓位对应的己身数据清空
                                    brc.box = ""; brc.time = ""; brc.isok = true; CallOther.Instance.UpdateBoxRackCell(brc);
                                }
                                if (rci != null)
                                {
                                    tbrc = BRCSB.QueryBoxRackCellExp(new boxrackcell { rackcell = rci.rackcell }).FirstOrDefault();
                                }
                                //将该rackcell仓位的料框box编号，更新为本单号任务所带的box
                                tbrc.box = trs.carriercode;
                                tbrc.isok = true;
                                tbrc.time = "";
                                CallOther.Instance.UpdateBoxRackCell(tbrc);
                                //BRCSB.UpdateBoxRackCell(tbrc);
                                #endregion

                                ctutask ct = new CtuTaskSqlBll().QueryCtuTaskExp(new ctutask { taskcode = trs.robottaskcode }).FirstOrDefault();
                                if (ct != null)
                                {
                                    CallOther.Instance.DeleteCtuTask(ct);
                                    //new CtuTaskSqlBll().DeleteCtuTask(ct);
                                }

                                //更新任务表里的任务状态记录
                                Dictionary<string, object> donetask = new Dictionary<string, object>();
                                donetask.Add("taskstatus", "任务已结束");
                                donetask.Add("isdone", "已完成");
                                CallOther.Instance.UpdateTaskRelationshipObj(donetask, "robottaskcode", rcs.robotTaskCode);

                                #region [码垛放空框任务完成，记录一次]
                                if (!string.IsNullOrEmpty(rci.area) && rci.area.Contains("DA"))
                                {
                                    CallOther.Instance.RecordBoxAvailability(rci.area);
                                }
                                #endregion

                                #region 普通任务搬运模板，调用CTU，返回ctudone
                                if (trs.ittasktype == "return")
                                {
                                    #region 不存在的补空框任务
                                    #endregion
                                }
                                else if (trs.ittasktype == "OOBCTU")
                                {
                                    //将料框编号里所有的usn信息，上抛SFCS
                                    List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = trs.carriercode });
                                    await CallOther.Instance.AccessSFCStoObtainLocation(bcus);
                                }
                                else if (trs.ittasktype == "AllocateRack")
                                {
                                    List<boxcellusn> bcuList = BCUSB.QueryBoxCellUsnExp(new boxcellusn { box = trs.carriercode });
                                    //将料框编号里所有的usn信息，上抛WMS
                                    await CallOther.Instance.AccessWMStoObtainLocation(bcuList);
                                }
                                else if (trs.ittasktype == "Tally")
                                {
                                    #region MoveRack
                                    pointinfo tallypoint = new pointinfo();
                                    //将料框编号里所有的usn信息，上抛WMS，MoveRack
                                    List<boxcellusn> tallybcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = trs.carriercode });
                                    List<rackcellinfo> rrrList = new List<rackcellinfo>();
                                    if (rcs.extra.values.slotName.Contains("R"))
                                    {
                                        rrrList = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = rcs.extra.values.slotName });
                                        tallypoint = new PointSqlBll().QueryPointExp(new pointinfo { rack = rrrList.FirstOrDefault().rack }).FirstOrDefault();
                                    }
                                    else
                                    {
                                        tallypoint = new PointSqlBll().QueryPointExp(new pointinfo { usercallcode = rcs.extra.values.slotName }).FirstOrDefault();
                                        //if (moverackpoint == null)
                                        //{
                                        //    break;
                                        //}
                                    }
                                    string tarea = string.Empty;
                                    if (tallypoint == null)
                                    {
                                        foreach (var item in rrrList)
                                        {
                                            if (!string.IsNullOrEmpty(item.area))
                                            {
                                                tarea = item.area;
                                                break;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        tarea = tallypoint.area;
                                    }
                                    rackcellinfo rrr = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = trs.startpoint }).FirstOrDefault();

                                    bool boo = false;
                                    if (!string.IsNullOrEmpty(rcs.extra.values.updat))
                                    {
                                        if (rcs.extra.values.updat == "Y")
                                        {
                                            boo = true;
                                        }
                                        else
                                        {
                                            boo = await CallOther.Instance.AccessWMStoMoveRack(tallybcus, rrr.area, tarea, trs.ittasktype);
                                        }
                                    }
                                    else
                                    {
                                        boo = await CallOther.Instance.AccessWMStoMoveRack(tallybcus, rrr.area, tarea, trs.ittasktype);
                                    }
                                    #endregion

                                    if (boo)
                                    {
                                        #region 判定理货任务-手臂挑选部分是否触发（查询表里的料框是否全部到位）
                                        var rrrrr = new OutWarehouseSqlBll().QueryOutWarehouseFuzzy(new outwarehouse { tlist = trs.carriercode });
                                        if (rrrrr.Count() > 0)         //此料框理货任务存在
                                        {
                                            string[] sArray = rrrrr.FirstOrDefault().tlist.Split(',');
                                            List<string> boxList = sArray.ToList();

                                            //相同的box传入不处理
                                            if (rrrrr.FirstOrDefault().isdone.Contains(trs.carriercode))
                                            {

                                            }
                                            else
                                            {
                                                rrrrr.FirstOrDefault().isdone += $",{trs.carriercode}";
                                                rrrrr.FirstOrDefault().count = rrrrr.FirstOrDefault().count - 1;
                                                CallOther.Instance.UpdateOutWarehouse(rrrrr.FirstOrDefault());
                                                //new OutWarehouseSqlBll().UpdateOutWarehouse(rrrrr.FirstOrDefault());
                                                if (rrrrr.FirstOrDefault().count == 0)
                                                {

                                                    #region 判断理货的料框里是否满4pcs的，有就直接close掉
                                                    //副本遍历, 好删除数据
                                                    // 根据传入的料框编号，查询料框内部的机台USN
                                                    foreach (var item in boxList.ToList())
                                                    {
                                                        List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = item });
                                                        //找出其中usn不为空的数据
                                                        var count = bcus.Where(o => !string.IsNullOrEmpty(o.usn)).Count();
                                                        //如果满4pcs
                                                        if (count == 4)
                                                        {
                                                            //查询对应box里的所有boxcell数据
                                                            List<boxcellusn> bcs = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = item });
                                                            //查询对应box里的rackcell数据
                                                            boxrackcell br = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = item }).FirstOrDefault();

                                                            #region [旧逻辑] CTU两两交换逻辑
                                                            await CallOther.Instance.AccessWMStoObtainLocation(bcs, br, cfd: "NewCtuTask_Tally", line: rci.device);
                                                            #endregion

                                                            #region [新逻辑] [CTU新调度] 
                                                            //boxrackcell bbb = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = item }).FirstOrDefault();
                                                            //if (bbb != null && bbb.isok)
                                                            //{
                                                            //    List<closeboxqueues> cbqss = new CloseBoxQueuesSqlBll().QueryCloseBoxQueuesExp(new closeboxqueues { box = item });
                                                            //    if (cbqss.Count == 0)
                                                            //    {
                                                            //        bbb.isok = false;
                                                            //        new BoxRackCellSqlBll().UpdateBoxRackCell(bbb);
                                                            //        await new CloseBoxQueuesSqlBll().AddCloseBoxQueues(new closeboxqueues
                                                            //        {
                                                            //            box = item,
                                                            //            line = "Tally",
                                                            //            flag = "N"
                                                            //        });
                                                            //    }
                                                            //}
                                                            #endregion
                                                            //清掉该box
                                                            boxList.Remove(item);
                                                        }
                                                    }
                                                    #endregion

                                                    configip tallyip = ciList.Where(o => o.ipname == "Tally").FirstOrDefault();
                                                    if (tallyip == null) { tallyip = new configip(); tallyip.ip = "127.0.0.1"; tallyip.port = 1111; }

                                                    //List<TallyResult> trList = await CallOther.Instance.Tally(boxList);

                                                    List<TallyResult> trList = new InventoryOptimizer().OptimizeBoxes(boxList);
                                                    foreach (var item in trList)
                                                    {
                                                        string oldcell = item.oldboxcell.Substring(item.oldboxcell.Length - 2);
                                                        string newcell = item.newboxcell.Substring(item.newboxcell.Length - 2);
                                                        await CallOther.Instance.SendArmWindows(
                                                            "通知理货",
                                                            tallyip.ip,
                                                            $"tally|{item.usn}|{item.oldrackcell}|{oldcell}|{item.newrackcell}|{newcell}"
                                                            );
                                                    }
                                                    string strdata = string.Join(",", trList.Select(o => o.usn).ToList());
                                                    //将理货usn转移的数据暂存起来
                                                    await CallOther.Instance.AddOutWarehouse(new outwarehouse { robottaskcode = "理货usn转移", tlist = strdata, count = trList.Count(), isdone = "N" });
                                                    if (rrrrr.FirstOrDefault() != null)
                                                    {
                                                        CallOther.Instance.DeleteOutWarehouse(rrrrr.FirstOrDefault());
                                                        //int q = new OutWarehouseSqlBll().DeleteOutWarehouse(rrrrr.FirstOrDefault());
                                                    }
                                                }
                                                else
                                                {

                                                }
                                            }
                                        }
                                        #endregion
                                    }

                                }
                                else if (trs.ittasktype == "AGVTicketGI" || trs.ittasktype == "MoveRack" || trs.ittasktype == "AGVBoxReleaseAndBack" || trs.ittasktype == "Packing" ||
                                    trs.ittasktype == "PalletPacking" || trs.ittasktype == "CTNPacking")
                                {
                                    #region MoveRack
                                    pointinfo tallypoint = new pointinfo();
                                    //将料框编号里所有的usn信息，上抛WMS，MoveRack
                                    List<boxcellusn> tallybcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = trs.carriercode });
                                    List<rackcellinfo> rrrList = new List<rackcellinfo>();
                                    if (rcs.extra.values.slotName.Contains("R") || rcs.extra.values.slotName.Contains("P"))
                                    {
                                        rrrList = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = rcs.extra.values.slotName });
                                        tallypoint = new PointSqlBll().QueryPointExp(new pointinfo { rack = rrrList.FirstOrDefault().rack }).FirstOrDefault();
                                    }
                                    else
                                    {
                                        tallypoint = new PointSqlBll().QueryPointExp(new pointinfo { usercallcode = rcs.extra.values.slotName }).FirstOrDefault();
                                        //if (moverackpoint == null)
                                        //{
                                        //    break;
                                        //}
                                    }
                                    string tarea = string.Empty;
                                    if (tallypoint == null)
                                    {
                                        foreach (var item in rrrList)
                                        {
                                            if (!string.IsNullOrEmpty(item.area))
                                            {
                                                tarea = item.area;
                                                break;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        tarea = tallypoint.area;
                                    }
                                    rackcellinfo rrr = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = trs.startpoint }).FirstOrDefault();

                                    bool boo = false;
                                    if (!string.IsNullOrEmpty(rcs.extra.values.updat))
                                    {
                                        if (rcs.extra.values.updat == "Y")
                                        {
                                            boo = true;
                                        }
                                        else
                                        {
                                            boo = await CallOther.Instance.AccessWMStoMoveRack(tallybcus, rrr.area, tarea, trs.ittasktype);
                                        }
                                    }
                                    else
                                    {
                                        boo = await CallOther.Instance.AccessWMStoMoveRack(tallybcus, rrr.area, tarea, trs.ittasktype);
                                    }
                                    #endregion

                                    try
                                    {
                                        //自动出库做队列任务修改到达状态
                                        taskqueues taskq = new TaskQueuesSqlBll().QueryTaskQueuesExp(new taskqueues { ittaskcode = trs.ittaskcode, carriercode = trs.carriercode }).FirstOrDefault();
                                        if (taskq != null) taskq.isarrive = "YN";
                                        if (boo)
                                        {
                                            if (taskq != null) taskq.isarrive = "Y";
                                            rackcellinfo rackcell = RCSB.QueryRackCellExp(new rackcellinfo { usercallcode = rcs.extra.values.slotName }).FirstOrDefault();
                                            if ((trs.ittasktype == "AGVTicketGI" || trs.ittasktype == "PalletPacking"))
                                            {
                                                var or = new OutboundReturnSqlBll().QueryOutboundReturnFuzzy(new outboundreturn { carriercode = trs.carriercode }).FirstOrDefault();
                                                if (or != null)
                                                {
                                                    or.isok = "Y";
                                                    CallOther.Instance.UpdateOutboundReturn(or);
                                                    //new OutboundReturnSqlBll().UpdateOutboundReturn(or);
                                                    //List<sysoperationlog> solList = new List<sysoperationlog>();
                                                    try
                                                    {
                                                        pointinfo psb = PSB.QueryPointExp(new pointinfo { usercallcode = rackcell.rack }).FirstOrDefault();
                                                        if (psb.area == "AutoPacking1")
                                                        {
                                                            string[] sArray = or.tlist.Split(',');
                                                            List<string> outdarms = sArray.ToList();
                                                            List<string> usns = new List<string>();
                                                            if (!string.IsNullOrEmpty(or.tlistlog))
                                                            {
                                                                string[] sArray1 = or.tlistlog.Split(',');
                                                                List<string> sendarms = sArray1.ToList();
                                                                usns = outdarms.Except(sendarms).ToList();
                                                            }
                                                            else { usns = outdarms; }
                                                            List<TallyResult> trList = await CallOther.Instance.Outbound(usns);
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

                                                                configip outip = ciList.Where(o => o.ipname == psb.area).FirstOrDefault();
                                                                if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                                                await CallOther.Instance.SendArmWindows1(
                                                                    "通知出库",
                                                                    outip,
                                                                    $"#out1|{item.usn}|{oldrackcell}|{oldcell}|0|0|#"
                                                                    );
                                                            }
                                                        }
                                                        else if (psb.area == "AutoPacking2")
                                                        {
                                                            #region 双夹爪发送上位机
                                                            //string reData = CallOther.Instance.BuildOutSendData(or.carriercode, or.tlist);
                                                            //if (string.IsNullOrEmpty(reData))
                                                            //{
                                                            //    int WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库任务", operating = "出库任务下发", operationlog = $"构建上位机数据失败·任务·{or.ittaskcode},载具{or.carriercode}", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                                                            //}
                                                            //configip outip = ciList.Where(o => o.ipname == psb.area).FirstOrDefault();
                                                            //if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                                            //CallOther.Instance.SendArmWindows1("码板2通知出库", outip, reData).Wait();
                                                            #endregion

                                                            #region 单夹爪发送上位机
                                                            string[] sArray = or.tlist.Split(',');
                                                            List<string> outdarms = sArray.ToList();
                                                            List<string> usns = new List<string>();
                                                            if (!string.IsNullOrEmpty(or.tlistlog))
                                                            {
                                                                string[] sArray1 = or.tlistlog.Split(',');
                                                                List<string> sendarms = sArray1.ToList();
                                                                usns = outdarms.Except(sendarms).ToList();
                                                            }
                                                            else { usns = outdarms; }
                                                            List<TallyResult> trList = await CallOther.Instance.Outbound(usns);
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

                                                                configip outip = ciList.Where(o => o.ipname == psb.area).FirstOrDefault();
                                                                if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                                                CallOther.Instance.SendArmWindows1(
                                                                    "通知出库",
                                                                    outip,
                                                                    $"#out1|{item.usn}|{oldrackcell}|{oldcell}|0|0|#"
                                                                    ).Wait();
                                                            }
                                                            #endregion
                                                        }
                                                        else if (psb.area == "ManualPackingAndTicket")
                                                        {
                                                            string[] sArray = or.tlist.Split(',');
                                                            List<string> outdarms = sArray.ToList();
                                                            List<string> usns = new List<string>();
                                                            if (!string.IsNullOrEmpty(or.tlistlog))
                                                            {
                                                                string[] sArray1 = or.tlistlog.Split(',');
                                                                List<string> sendarms = sArray1.ToList();
                                                                usns = outdarms.Except(sendarms).ToList();
                                                            }
                                                            else { usns = outdarms; }
                                                            List<TallyResult> trList = await CallOther.Instance.Outbound(usns);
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

                                                                CallOther.Instance.SendArmWindows1(
                                                                    "通知出库",
                                                                    outip,
                                                                    $"#out2|{item.usn}|{oldrackcell}|{oldcell}|0|0" + "|" + "0" + "#"
                                                                    ).Wait();
                                                            }
                                                        }
                                                    }
                                                    catch (Exception e)
                                                    {
                                                        await CallOther.Instance.AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                                                        //await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                                                    }
                                                    finally
                                                    {
                                                        //await new SysOperationLogBll().AddOperationLogList(solList);
                                                    }
                                                }
                                            }

                                        }
                                        if (taskq != null && !string.IsNullOrEmpty(taskq.ittaskcode))
                                        {
                                            CallOther.Instance.UpdateTaskQueues(taskq);
                                        }
                                    }
                                    catch { }
                                }

                                #region [2025.10.20 夜班更新] 更新满框结束时对料框理货的moverack判断
                                else if (trs.ittasktype == "RackToRackTransfer")
                                {
                                    #region MoveRack
                                    pointinfo tallypoint = new pointinfo();
                                    //将料框编号里所有的usn信息，上抛WMS，MoveRack
                                    List<boxcellusn> tallybcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = trs.carriercode });
                                    List<rackcellinfo> rrrList = new List<rackcellinfo>();
                                    if (rcs.extra.values.slotName.Contains("R") || rcs.extra.values.slotName.Contains("P"))
                                    {
                                        rrrList = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = rcs.extra.values.slotName });
                                        tallypoint = new PointSqlBll().QueryPointExp(new pointinfo { rack = rrrList.FirstOrDefault().rack }).FirstOrDefault();
                                    }
                                    else
                                    {
                                        tallypoint = new PointSqlBll().QueryPointExp(new pointinfo { usercallcode = rcs.extra.values.slotName }).FirstOrDefault();
                                        //if (moverackpoint == null)
                                        //{
                                        //    break;
                                        //}
                                    }
                                    string tarea = string.Empty;
                                    if (tallypoint == null)
                                    {
                                        foreach (var item in rrrList)
                                        {
                                            if (!string.IsNullOrEmpty(item.area))
                                            {
                                                tarea = item.area;
                                                break;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        tarea = tallypoint.area;
                                    }
                                    rackcellinfo rrr = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = trs.startpoint }).FirstOrDefault();

                                    bool boo = false;
                                    if (!string.IsNullOrEmpty(rcs.extra.values.updat))
                                    {
                                        if (rcs.extra.values.updat == "Y")
                                        {
                                            boo = true;
                                        }
                                        else
                                        {
                                            boo = await CallOther.Instance.AccessWMStoMoveRack(tallybcus, rrr.area, tarea, trs.ittasktype);
                                        }
                                    }
                                    else
                                    {
                                        boo = await CallOther.Instance.AccessWMStoMoveRack(tallybcus, rrr.area, tarea, trs.ittasktype);
                                    }
                                    #endregion

                                    try
                                    {
                                        //自动出库做队列任务修改到达状态
                                        taskqueues taskq = new TaskQueuesSqlBll().QueryTaskQueuesExp(new taskqueues { ittaskcode = trs.ittaskcode, carriercode = trs.carriercode }).FirstOrDefault();
                                        if (taskq != null) taskq.isarrive = "YN";
                                        if (boo)
                                        {
                                            if (taskq != null) taskq.isarrive = "Y";
                                            rackcellinfo rackcell = RCSB.QueryRackCellExp(new rackcellinfo { usercallcode = rcs.extra.values.slotName }).FirstOrDefault();
                                            if ((trs.ittasktype == "AGVTicketGI" || trs.ittasktype == "PalletPacking"))
                                            {
                                                var or = new OutboundReturnSqlBll().QueryOutboundReturnFuzzy(new outboundreturn { carriercode = trs.carriercode }).FirstOrDefault();
                                                if (or != null)
                                                {
                                                    or.isok = "Y";
                                                    CallOther.Instance.UpdateOutboundReturn(or);
                                                    //new OutboundReturnSqlBll().UpdateOutboundReturn(or);
                                                    //List<sysoperationlog> solList = new List<sysoperationlog>();
                                                    try
                                                    {
                                                        pointinfo psb = PSB.QueryPointExp(new pointinfo { usercallcode = rackcell.rack }).FirstOrDefault();
                                                        if (psb.area == "AutoPacking1")
                                                        {
                                                            string[] sArray = or.tlist.Split(',');
                                                            List<string> outdarms = sArray.ToList();
                                                            List<string> usns = new List<string>();
                                                            if (!string.IsNullOrEmpty(or.tlistlog))
                                                            {
                                                                string[] sArray1 = or.tlistlog.Split(',');
                                                                List<string> sendarms = sArray1.ToList();
                                                                usns = outdarms.Except(sendarms).ToList();
                                                            }
                                                            else { usns = outdarms; }
                                                            List<TallyResult> trList = await CallOther.Instance.Outbound(usns);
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

                                                                configip outip = ciList.Where(o => o.ipname == psb.area).FirstOrDefault();
                                                                if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                                                await CallOther.Instance.SendArmWindows1(
                                                                    "通知出库",
                                                                    outip,
                                                                    $"#out1|{item.usn}|{oldrackcell}|{oldcell}|0|0|#"
                                                                    );
                                                            }
                                                        }
                                                        else if (psb.area == "AutoPacking2")
                                                        {
                                                            #region 双夹爪发送上位机
                                                            //string reData = CallOther.Instance.BuildOutSendData(or.carriercode, or.tlist);
                                                            //if (string.IsNullOrEmpty(reData))
                                                            //{
                                                            //    int WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库任务", operating = "出库任务下发", operationlog = $"构建上位机数据失败·任务·{or.ittaskcode},载具{or.carriercode}", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                                                            //}
                                                            //configip outip = ciList.Where(o => o.ipname == psb.area).FirstOrDefault();
                                                            //if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                                            //CallOther.Instance.SendArmWindows1("码板2通知出库", outip, reData).Wait();
                                                            #endregion

                                                            #region 单夹爪发送上位机
                                                            string[] sArray = or.tlist.Split(',');
                                                            List<string> outdarms = sArray.ToList();
                                                            List<string> usns = new List<string>();
                                                            if (!string.IsNullOrEmpty(or.tlistlog))
                                                            {
                                                                string[] sArray1 = or.tlistlog.Split(',');
                                                                List<string> sendarms = sArray1.ToList();
                                                                usns = outdarms.Except(sendarms).ToList();
                                                            }
                                                            else { usns = outdarms; }
                                                            List<TallyResult> trList = await CallOther.Instance.Outbound(usns);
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

                                                                configip outip = ciList.Where(o => o.ipname == psb.area).FirstOrDefault();
                                                                if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                                                CallOther.Instance.SendArmWindows1(
                                                                    "通知出库",
                                                                    outip,
                                                                    $"#out1|{item.usn}|{oldrackcell}|{oldcell}|0|0|#"
                                                                    ).Wait();
                                                            }
                                                            #endregion
                                                        }
                                                        else if (psb.area == "ManualPackingAndTicket")
                                                        {
                                                            string[] sArray = or.tlist.Split(',');
                                                            List<string> outdarms = sArray.ToList();
                                                            List<string> usns = new List<string>();
                                                            if (!string.IsNullOrEmpty(or.tlistlog))
                                                            {
                                                                string[] sArray1 = or.tlistlog.Split(',');
                                                                List<string> sendarms = sArray1.ToList();
                                                                usns = outdarms.Except(sendarms).ToList();
                                                            }
                                                            else { usns = outdarms; }
                                                            List<TallyResult> trList = await CallOther.Instance.Outbound(usns);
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

                                                                CallOther.Instance.SendArmWindows1(
                                                                    "通知出库",
                                                                    outip,
                                                                    $"#out2|{item.usn}|{oldrackcell}|{oldcell}|0|0" + "|" + "0" + "#"
                                                                    ).Wait();
                                                            }
                                                        }
                                                    }
                                                    catch (Exception e)
                                                    {
                                                        await CallOther.Instance.AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                                                        //await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                                                    }
                                                    finally
                                                    {
                                                        //await new SysOperationLogBll().AddOperationLogList(solList);
                                                    }
                                                }
                                            }

                                        }
                                        if (taskq != null && !string.IsNullOrEmpty(taskq.ittaskcode))
                                        {
                                            CallOther.Instance.UpdateTaskQueues(taskq);
                                        }
                                    }
                                    catch { }
                                }
                                #endregion

                                else if (trs.ittasktype == "ManualOut")
                                {
                                    var or = new OutboundReturnSqlBll().QueryOutboundReturnFuzzy(new outboundreturn { carriercode = trs.carriercode }).FirstOrDefault();
                                    if (or != null)
                                    {
                                        or.isok = "Y";
                                        CallOther.Instance.UpdateOutboundReturn(or);
                                        //new OutboundReturnSqlBll().UpdateOutboundReturn(or);
                                    }
                                    //查询这个载具是否在出库任务里
                                    outboundsingletask ost = new OutboundSingleTaskSqlBll().QueryOutboundSingleTaskExp(new outboundsingletask { carriercodes = trs.carriercode }).FirstOrDefault();
                                    //如果存在，将需要出库的usn集合与count一起添加到手动出库任务表里，
                                    ost.tlist += "," + or.tlist; ost.count += or.count;
                                }
                                else
                                {

                                }

                                await new SysOperationLogBll().AddOperationLog(new sysoperationlog
                                {
                                    operationusers = "系统",
                                    operationip = "10.60.209.99",
                                    operationmodel = "CTU逻辑日志",
                                    operating = "[放的结束] 满框任务结束，转移满框数据",
                                    operationlog = $"在{rci.rackcell}位置{trs.robottaskcode}任务结束=>{trs.carriercode}",//并修改状态数量{update_endpoint_i}",
                                    result = "成功",
                                    operatingtime = DateTime.UtcNow
                                });
                                //更新当前货架仓位状态
                                CallOther.Instance.UpdateRackCell(rci);
                                //new RackCellSqlBll().UpdateRackCell(rci);

                                #endregion
                            }
                            #endregion
                            break;
                        #endregion

                        #region 补空框模板
                        case "ctuleave3":
                            //box离开当前货架仓位，禁用box对象，避免其他任务对box动作
                            brc.isok = false; BRCSB.UpdateBoxRackCell(brc);

                            Dictionary<string, object> ctuleave3task = new Dictionary<string, object>();
                            ctuleave3task.Add("taskstatus", "正在执行");
                            TRSB.UpdateTaskRelationshipObj(ctuleave3task, "robottaskcode", rcs.robotTaskCode);
                            break;
                        case "ctudone3":
                            if (brc != null)
                            {
                                //将该料框编号原本rackcell仓位对应的己身数据清空
                                brc.box = ""; brc.time = ""; brc.isok = true; BRCSB.UpdateBoxRackCell(brc);
                            }

                            //将该rackcell仓位的料框box编号，更新为本单号任务所带的box
                            Dictionary<string, object> ctudone3box = new Dictionary<string, object>();
                            ctudone3box.Add("box", trs.carriercode);
                            ctudone3box.Add("time", "");
                            ctudone3box.Add("isok", true);
                            BRCSB.UpdateBoxRackCellObj(ctudone3box, "rackcell", rci.rackcell);

                            ////将料框编号里所有的usn信息，上抛WMS
                            //List<boxcellusn> ctudone3bcus = BCUSB.QueryBoxCellUsnExp(new boxcellusn { box = trs.carriercode });
                            //await CallOther.Instance.AccessWMStoObtainLocation(ctudone3bcus);

                            //更新任务表里的任务状态记录
                            Dictionary<string, object> ctudone3task = new Dictionary<string, object>();
                            ctudone3task.Add("taskstatus", "任务已结束");
                            ctudone3task.Add("isdone", "已完成");
                            TRSB.UpdateTaskRelationshipObj(ctudone3task, "robottaskcode", rcs.robotTaskCode);

                            //解除rackcell占用
                            Dictionary<string, object> ctudone3rack = new Dictionary<string, object>();
                            ctudone3rack.Add("occupy", 2);
                            RCSB.UpdateRackCellObj(ctudone3rack, "rackcell", rci0.rackcell);
                            RCSB.UpdateRackCellObj(ctudone3rack, "rackcell", rci.rackcell);

                            break;
                        #endregion
                        #region OOB的任务模板
                        case "oobleave":
                            //box离开当前货架仓位，禁用box对象，避免其他任务对box动作
                            brc.isok = false; new BoxRackCellSqlBll().UpdateBoxRackCell(brc);

                            Dictionary<string, object> oobleavetask = new Dictionary<string, object>();
                            oobleavetask.Add("taskstatus", "正在执行");
                            new TaskRelationshipSqlBll().UpdateTaskRelationshipObj(oobleavetask, "robottaskcode", rcs.robotTaskCode);
                            break;
                        case "oobdone":
                            if (brc != null)
                            {
                                //将该料框编号原本rackcell仓位对应的己身数据清空
                                brc.box = ""; brc.time = ""; brc.isok = true; new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
                            }
                            //将该rackcell仓位的料框box编号，更新为本单号任务所带的box
                            Dictionary<string, object> oobdonebox = new Dictionary<string, object>();
                            oobdonebox.Add("box", trs.carriercode);
                            oobdonebox.Add("time", "");
                            oobdonebox.Add("isok", true);
                            new BoxRackCellSqlBll().UpdateBoxRackCellObj(oobdonebox, "rackcell", rci.rackcell);

                            //将料框编号里所有的usn信息，上抛SFCS
                            List<boxcellusn> bculist = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = trs.carriercode });

                            await CallOther.Instance.AccessSFCStoObtainLocation(bculist);

                            ////更新任务表里的任务状态记录
                            //Dictionary<string, object> oobdonetask = new Dictionary<string, object>();
                            //oobdonetask.Add("taskstatus", "任务已结束");
                            //oobdonetask.Add("isdone", "已完成");
                            //new TaskRelationshipSqlBll().UpdateTaskRelationshipObj(oobdonetask, "robottaskcode", rcs.robotTaskCode);

                            //解除rackcell占用
                            Dictionary<string, object> oobdonerack = new Dictionary<string, object>();
                            oobdonerack.Add("occupy", 2);
                            RCSB.UpdateRackCellObj(oobdonerack, "rackcell", rci.rackcell);
                            RCSB.UpdateRackCellObj(oobdonerack, "rackcell", rci0.rackcell);
                            break;
                        case "oobdone1":
                            if (brc != null)
                            {
                                //将该料框编号原本rackcell仓位对应的己身数据清空
                                brc.box = ""; brc.time = ""; brc.isok = true; new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
                            }
                            //将该rackcell仓位的料框box编号，更新为本单号任务所带的box
                            Dictionary<string, object> oobdone1box = new Dictionary<string, object>();
                            oobdone1box.Add("box", rcs.extra.values.carrierCode);
                            oobdone1box.Add("time", "");
                            oobdone1box.Add("isok", true);
                            new BoxRackCellSqlBll().UpdateBoxRackCellObj(oobdone1box, "rackcell", rci.rackcell);

                            //更新任务表里的任务状态记录
                            Dictionary<string, object> oobdone1task = new Dictionary<string, object>();
                            oobdone1task.Add("taskstatus", "任务已结束");
                            oobdone1task.Add("isdone", "已完成");
                            new TaskRelationshipSqlBll().UpdateTaskRelationshipObj(oobdone1task, "robottaskcode", rcs.robotTaskCode);

                            //解除rackcell占用
                            Dictionary<string, object> oobdone1rack = new Dictionary<string, object>();
                            oobdone1rack.Add("occupy", 2);
                            RCSB.UpdateRackCellObj(oobdone1rack, "rackcell", rci.rackcell);
                            RCSB.UpdateRackCellObj(oobdone1rack, "rackcell", rci0.rackcell);
                            break;
                        #endregion
                        #region MoveRack的任务模板
                        case "moveleave":
                            //box离开当前货架仓位，禁用box对象，避免其他任务对box动作
                            brc.isok = false; new BoxRackCellSqlBll().UpdateBoxRackCell(brc);

                            Dictionary<string, object> moveleave = new Dictionary<string, object>();
                            moveleave.Add("taskstatus", "正在执行");
                            new TaskRelationshipSqlBll().UpdateTaskRelationshipObj(moveleave, "robottaskcode", rcs.robotTaskCode);
                            break;
                        case "movedone":
                            if (brc != null)
                            {
                                //将该料框编号原本rackcell仓位对应的己身数据清空
                                brc.box = ""; brc.time = ""; brc.isok = true; new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
                            }
                            //将该rackcell仓位的料框box编号，更新为本单号任务所带的box
                            Dictionary<string, object> movedonebox = new Dictionary<string, object>();
                            movedonebox.Add("box", trs.carriercode);
                            movedonebox.Add("time", "");
                            movedonebox.Add("isok", true);
                            int i = new BoxRackCellSqlBll().UpdateBoxRackCellObj(movedonebox, "rackcell", rci.rackcell);

                            pointinfo moverackpoint = new pointinfo();
                            //将料框编号里所有的usn信息，上抛WMS，MoveRack
                            List<boxcellusn> moverackbcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = trs.carriercode });
                            List<rackcellinfo> rrList = new List<rackcellinfo>();
                            if (rcs.extra.values.slotName.Contains("R"))
                            {
                                rrList = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = rcs.extra.values.slotName });
                                moverackpoint = new PointSqlBll().QueryPointExp(new pointinfo { rack = rrList.FirstOrDefault().rack }).FirstOrDefault();
                            }
                            else
                            {
                                moverackpoint = new PointSqlBll().QueryPointExp(new pointinfo { usercallcode = rcs.extra.values.slotName }).FirstOrDefault();
                                //if (moverackpoint == null)
                                //{
                                //    break;
                                //}
                            }
                            string area = string.Empty;
                            if (moverackpoint == null)
                            {
                                foreach (var item in rrList)
                                {
                                    if (!string.IsNullOrEmpty(item.area))
                                    {
                                        area = item.area;
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                area = moverackpoint.area;
                            }
                            rackcellinfo rr = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = trs.startpoint }).FirstOrDefault();
                            await CallOther.Instance.AccessWMStoMoveRack(moverackbcus, rr.area, area, trs.ittasktype);

                            #region 判定理货任务-手臂挑选部分是否触发（查询表里的料框是否全部到位）
                            var rrrr = new OutWarehouseSqlBll().QueryOutWarehouseFuzzy(new outwarehouse { tlist = trs.carriercode });
                            if (rrrr.Count() > 0)         //此料框理货任务存在
                            {
                                rrrr.FirstOrDefault().count = rrrr.FirstOrDefault().count - 1;
                                new OutWarehouseSqlBll().UpdateOutWarehouse(rrrr.FirstOrDefault());
                                if (rrrr.FirstOrDefault().count == 0)
                                {
                                    string[] sArray = rrrr.FirstOrDefault().tlist.Split(',');
                                    List<string> boxList = sArray.ToList();

                                    //List<boxcellusn> bbs = new List<boxcellusn>();
                                    //foreach (var item in boxList)
                                    //{
                                    //    List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = item });
                                    //    bbs.AddRange(bcus);
                                    //}
                                    //bbs.Select(o => !string.IsNullOrEmpty(o.usn)).ToList();
                                    //await new OutWarehouseSqlBll().AddOutWarehouse(new outwarehouse { robottaskcode = "理货任务", tlist = string.Join(",", bbs.Select(o => !string.IsNullOrEmpty(o.usn)).ToList()), count = bbs.Count(), isdone = "N" });

                                    //List<string> boxList = new List<string>() { "K00198", "K00030", "K00021", "K00266" };

                                    configip tallyip = ciList.Where(o => o.ipname == "Tally").FirstOrDefault();
                                    if (tallyip == null) { tallyip = new configip(); tallyip.ip = "127.0.0.1"; tallyip.port = 1111; }

                                    //List<TallyResult> trList = await CallOther.Instance.Tally(boxList);
                                    List<TallyResult> trList = new InventoryOptimizer().OptimizeBoxes(boxList);
                                    foreach (var item in trList)
                                    {
                                        string oldcell = item.oldboxcell.Substring(item.oldboxcell.Length - 2);
                                        string newcell = item.newboxcell.Substring(item.newboxcell.Length - 2);
                                        await CallOther.Instance.SendArmWindows(
                                            "通知理货",
                                            tallyip.ip,
                                            $"tally|{item.usn}|{item.oldrackcell}|{oldcell}|{item.newrackcell}|{newcell}"
                                            );
                                        //await CallOther.Instance.SendArmWindowsTally(
                                        //    System.Configuration.ConfigurationManager.AppSettings["Tally"],
                                        //    $"tally|{item.usn}|{item.oldrackcell}|{oldcell}|{item.newrackcell}|{newcell}"
                                        //    );
                                    }
                                    string strdata = string.Join(",", trList.Select(o => o.usn).ToList());
                                    //将理货usn转移的数据暂存起来
                                    await new OutWarehouseSqlBll().AddOutWarehouse(new outwarehouse { robottaskcode = "理货usn转移", tlist = strdata, count = trList.Count(), isdone = "N" });
                                    int q = new OutWarehouseSqlBll().DeleteOutWarehouse(rrrr.FirstOrDefault());
                                }
                                else
                                {

                                }
                            }
                            #endregion

                            var usnlist = moverackbcus.Select(o => o.usn).ToList();
                            //更新出库任务完成表（用以判断是否返回料架/料框）
                            //await new OutWarehouseSqlBll().AddOutWarehouse(new outwarehouse { robottaskcode = rcs.robotTaskCode, usnlist = string.Join(",", usnlist), count = usnlist.Count(), isdone = "未完成" });

                            ////更新任务表里的任务状态记录
                            //Dictionary<string, object> movedonetask = new Dictionary<string, object>();
                            //movedonetask.Add("taskstatus", "任务已结束");
                            //movedonetask.Add("isdone", "已完成");
                            //new TaskRelationshipSqlBll().UpdateTaskRelationshipObj(movedonetask, "robottaskcode", rcs.robotTaskCode);

                            //解除rackcell占用
                            Dictionary<string, object> movedonerack = new Dictionary<string, object>();
                            movedonerack.Add("status", 1);
                            movedonerack.Add("occupy", 2);
                            RCSB.UpdateRackCellObj(movedonerack, "rackcell", rci.rackcell);
                            //RCSB.UpdateRackCellObj(movedonerack, "rackcell", rci0.rackcell);
                            break;
                        #endregion
                        case "movedone1":
                            if (true)
                            {
                                if (brc != null)
                                {
                                    //将该料框编号原本rackcell仓位对应的己身数据清空
                                    brc.box = ""; brc.time = ""; brc.isok = true; new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
                                }
                                //将该rackcell仓位的料框box编号，更新为本单号任务所带的box
                                Dictionary<string, object> movedone1box = new Dictionary<string, object>();
                                movedone1box.Add("box", rcs.extra.values.carrierCode);
                                movedone1box.Add("time", "");
                                movedone1box.Add("isok", true);
                                new BoxRackCellSqlBll().UpdateBoxRackCellObj(movedone1box, "rackcell", rci.rackcell);

                                //更新任务表里的任务状态记录
                                Dictionary<string, object> movedonetask = new Dictionary<string, object>();
                                movedonetask.Add("taskstatus", "任务已结束");
                                movedonetask.Add("isdone", "已完成");
                                new TaskRelationshipSqlBll().UpdateTaskRelationshipObj(movedonetask, "robottaskcode", rcs.robotTaskCode);

                                //解除rackcell占用
                                Dictionary<string, object> movedone1rack = new Dictionary<string, object>();
                                movedone1rack.Add("occupy", 2);
                                RCSB.UpdateRackCellObj(movedone1rack, "rackcell", rci.rackcell);
                                RCSB.UpdateRackCellObj(movedone1rack, "rackcell", rci0.rackcell);
                            }
                            break;
                    }
                }
                else
                {
                    #region [2025.10.20 夜班更新] RCS新模板空框的取放
                    //通过RCS返回的站点别名，查询rackcell表里对应的货架rackcell仓位。
                    rackcellinfo rci = RCSB.QueryRackCellExp(new rackcellinfo { usercallcode = rcs.extra.values.slotName }).FirstOrDefault();
                    //当前rackcell对应的box对象
                    boxrackcell tbrc = new boxrackcell();

                    switch (rcs.extra.values.method)
                    {
                        case "rcsemptyboxstart":
                            #region 取空框【已完成，2025.10.22测试】
                            if (true)
                            {
                                #region 更换料框
                                boxrackcell brc = BRCSB.QueryBoxRackCellExp(new boxrackcell { box = rcs.extra.values.carrierCode }).FirstOrDefault();
                                if (brc != null)
                                {
                                    //将该料框编号原本rackcell仓位对应的己身数据清空
                                    brc.box = ""; brc.time = ""; brc.isok = true; CallOther.Instance.UpdateBoxRackCell(brc);
                                }
                                #endregion

                                #region 普通任务搬运模板，调用CTU，返回ctuleave
                                //更新当前货架仓位状态
                                rci.status = 2; rci.occupy = 1;
                                CallOther.Instance.UpdateRackCell(rci);
                                //new RackCellSqlBll().UpdateRackCell(rci);
                                #endregion

                                //2025.10.22.20:18 updat 管控CTU,加 ctutask空框任务
                                await CallOther.Instance.AddCtuTask(new ctutask
                                {
                                    ctu = rcs.singleRobotCode,
                                    taskcode = rcs.robotTaskCode,
                                    property = "K",
                                    carriercode = rcs.extra.values.carrierCode,
                                    line = "",
                                    isok = "已开始"
                                });

                                await CallOther.Instance.AddOperationLog(new sysoperationlog
                                {
                                    operationusers = "系统",
                                    operationip = "10.60.209.99",
                                    operationmodel = "CTU逻辑日志",
                                    operating = "空框任务开始，转移(清掉)box数据",
                                    operationlog = $"在{rci.rackcell}位置{rcs.robotTaskCode}任务开始=>{rcs.extra.values.carrierCode}",
                                    result = "成功",
                                    operatingtime = DateTime.UtcNow
                                });
                            }
                            #endregion
                            break;
                        case "rcsemptyboxend":
                            #region 放空框【已完成，2025.10.22测试】
                            if (true)
                            {
                                string log = string.Empty;
                                //补空任务，只解除rackcell的任务占用
                                rci.occupy = 2;
                                //同时认为这里是没东西的，可以继续放的
                                rci.status = 2;
                                //更新当前货架仓位状态
                                CallOther.Instance.UpdateRackCell(rci);
                                //int update_startpoint_i = new RackCellSqlBll().UpdateRackCell(rci);

                                #region 更换料框
                                //获取该料框编号对应的对象数据
                                boxrackcell brc = BRCSB.QueryBoxRackCellExp(new boxrackcell { box = rcs.extra.values.carrierCode }).FirstOrDefault();
                                if (brc != null)
                                {
                                    //将该料框编号原本rackcell仓位对应的己身数据清空
                                    brc.box = ""; brc.time = ""; brc.isok = true; CallOther.Instance.UpdateBoxRackCell(brc);
                                }
                                tbrc = BRCSB.QueryBoxRackCellExp(new boxrackcell { rackcell = rci.rackcell }).FirstOrDefault();
                                if (tbrc != null)
                                {
                                    //将该rackcell仓位的料框box编号，更新为本单号任务所带的box
                                    tbrc.box = rcs.extra.values.carrierCode;
                                    tbrc.isok = true;
                                    tbrc.time = "";
                                    CallOther.Instance.UpdateBoxRackCell(tbrc);
                                    log = $",将{tbrc.rackcell}与{tbrc.box}绑定一起";
                                }
                                else
                                {
                                    log = $",货架仓位{rci.rackcell}找不到boxrackcell对象,无法完成绑定";
                                }
                                #endregion

                                //2025.10.22.20:18 updat 删除CTUtask空框,管控CTU任务
                                try
                                {
                                    ctutask ctutask = new CtuTaskSqlBll().QueryCtuTaskExp(new ctutask { carriercode = rcs.extra.values.carrierCode }).FirstOrDefault();
                                    if (ctutask != null) { new CtuTaskSqlBll().DeleteCtuTask(ctutask); }
                                }
                                catch { }

                                await CallOther.Instance.AddOperationLog(new sysoperationlog
                                {
                                    operationusers = "系统",
                                    operationip = "10.60.209.99",
                                    operationmodel = "CTU逻辑日志",
                                    operating = "空框任务结束，绑定空框和货架仓位的位置",
                                    operationlog = $"在{rci.rackcell}位置{rcs.robotTaskCode}任务结束=>{rcs.extra.values.carrierCode}{log}",//并修改状态数量为{update_startpoint_i}",
                                    result = "成功",
                                    operatingtime = DateTime.UtcNow
                                });
                            }
                            #endregion
                            break;
                        default:
                            code = "0"; message += $"数据库里无此笔任务单号信息";
                            break;
                    }
                    #endregion
                }

                sif.result = "成功";
                sif.responsecontent = Json(new { code = code, message = message, result = result }).Data.ToString();
            }
            catch (Exception e)
            {
                sif.result = "失败";
                sif.responsecontent = $"错误信息为：{e.Message}";
                await CallOther.Instance.AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                //await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            }
            finally
            {
                sw.Stop();
                sif.timeconsuming = sw.ElapsedMilliseconds.ToString();
                await CallOther.Instance.AddInterface(sif);
                //await new SysInterfaceBll().AddInterface(sif);
            }
            return Json(new
            {
                code = code,
                message = message,
                result = result
            }, JsonRequestBehavior.AllowGet);
        }

        public async Task<string> ContinueTask(List<ctutask> ctList, taskrelationship trs, rackcellinfo rci, Random random, ctutask previousCtuTask)
        {
            ctutask randomItem = NewCtuTask(ctList, random, ref previousCtuTask);
            AGVRequestEntity are = new AGVRequestEntity();
            are.triggerType = "TASK";
            are.triggerCode = randomItem.taskcode;
            are.extra = new Model.Extra();
            are.extra.values = new ContinueData();
            are.extra.values.materialCode = rci.usercallcode;
            TaskCode tc = new TaskCode { };
            AGVResEntity res = await new RCSBll().ContinueTaskNew(are);
            if (res.errorCode == "0")
            {
                await CallOther.Instance.AddOperationLog(new sysoperationlog
                {
                    operationusers = "系统",
                    operationip = "10.60.209.99",
                    operationmodel = "CTU逻辑日志",
                    operating = "[取得结束] 满框任务开始，继续空框任务",
                    operationlog = $"在{rci.rackcell}位置{trs.robottaskcode}任务开始=>{trs.carriercode}，触发{randomItem.taskcode}继续任务=>{trs.startpoint},box为{randomItem.carriercode}",
                    result = "成功",
                    operatingtime = DateTime.UtcNow
                });
                //await new SysOperationLogBll().AddOperationLog(new sysoperationlog
                //{
                //    operationusers = "系统",
                //    operationip = "10.60.209.99",
                //    operationmodel = "CTU逻辑日志",
                //    operating = "[取得结束] 满框任务开始，继续空框任务",
                //    operationlog = $"在{rci.rackcell}位置{trs.robottaskcode}任务开始=>{trs.carriercode}，触发{randomItem.taskcode}继续任务=>{trs.startpoint},box为{randomItem.carriercode}",
                //    result = "成功",
                //    operatingtime = DateTime.UtcNow
                //});
            }
            else
            {
                await ContinueTask(ctList, trs, rci, random, previousCtuTask);
            }
            return "";
        }

        /// <summary>
        /// 选择一个新的CtuTask，要求不同于上一个CtuTask
        /// </summary>
        /// <param name="ctList"></param>
        /// <param name="random"></param>
        /// <param name="previousCtuTask"></param>
        /// <returns></returns>
        public ctutask NewCtuTask(List<ctutask> ctList, Random random, ref ctutask previousCtuTask)
        {
            // 随机选择一个对象
            ctutask randomItem = GetRandomItem<ctutask>(ctList, random);

            if (previousCtuTask == randomItem)
            {
                randomItem = NewCtuTask(ctList, random, ref previousCtuTask);
            }
            previousCtuTask = randomItem;
            return randomItem;
        }

        /// <summary>
        /// 随机从对象集合里获取一个对象
        /// </summary>
        /// <param name="list"></param>
        /// <param name="random"></param>
        /// <returns></returns>
        public static T GetRandomItem<T>(List<T> list, Random random)
        {
            if (list == null || list.Count == 0)
            {
                throw new ArgumentException("List is null or empty.");
            }

            // 生成随机索引
            int randomIndex = random.Next(list.Count);

            // 返回对应索引的元素
            return list[randomIndex];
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

    public class RCStoForest
    {
        public string robotTaskCode { get; set; }
        public string singleRobotCode { get; set; }
        public int currentSeq { get; set; }
        public Extra extra { get; set; }
    }
    public class Extra
    {
        public string async { get; set; }
        public Value values { get; set; }

    }
    public class Value
    {
        /// <summary>
        /// 地图编号
        /// </summary>
        public string mapCode { get; set; }
        /// <summary>
        /// 任务执行过程中消息上报的方法名
        /// 默认使用方式：
        /// start：任务开始
        /// outbin：走出储位
        /// end：任务完成
        /// </summary>
        public string method { get; set; }
        /// <summary>
        /// 允许外部修改判定
        /// </summary>
        public string updat { get; set; }
        /// <summary>
        /// 当前站点编号
        /// </summary>
        public string slotCode { get; set; }
        /// <summary>
        /// 站点别名
        /// 1、走出储位：起点
        /// 2、任务完成：目标点
        /// </summary>
        public string slotName { get; set; }
        /// <summary>
        /// 存储类型，枚举值
        /// BIN
        /// 仓位
        /// SITE
        /// 站点
        /// </summary>
        public string slotCategory { get; set; }
        /// <summary>
        /// 机器人当前位置x坐标
        /// </summary>
        public string x { get; set; }
        /// <summary>
        /// 机器人当前位置y坐标
        /// </summary>
        public string y { get; set; }
        /// <summary>
        /// 载具编号（需先在RCS系统绑定）
        /// </summary>
        public string carrierCode { get; set; }
        /// <summary>
        /// 载具名称
        /// </summary>
        public string carrierName { get; set; }
        /// <summary>
        /// 载具类型
        /// </summary>
        public string carrierType { get; set; }
        /// <summary>
        /// 载具种类
        /// </summary>
        public string carrierCategory { get; set; }
        /// <summary>
        /// 载具角度
        /// </summary>
        public string carrierDir { get; set; }
        public string pileCount { get; set; }
        public string orgCode { get; set; }
        /// <summary>
        /// 机器人种类
        /// </summary>
        public string amrCategory { get; set; }
        /// <summary>
        /// 机器人类型
        /// </summary>
        public string amrType { get; set; }
        public string amrCode { get; set; }
        public string layerNo { get; set; }
    }


    public class ToSFCSData
    {
        public string requestId { get; set; }
        public string plant { get; set; }
        public string url { get; set; }
        public List<UsnsLocationInfo> usnsLocationInfo { get; set; }
    }
    public class UsnsLocationInfo
    {
        public string usn { get; set; }
        public string boxCell { get; set; }
        public string box { get; set; }
        public string rackCell { get; set; }
        public string rack { get; set; }
    }
}