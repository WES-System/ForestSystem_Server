using BLL;
using Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace LCS.Controllers
{
    public class AGVExternalController : Controller
    {

        /// <summary>
        /// /AGVExternal/ReceiveCommands
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> ReceiveCommands()
        {
            string IP = GetCallerIP();

            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();
            string Result = string.Empty; string Message = string.Empty;

            sysinterface sif = new sysinterface(); sif.operationip = IP; sif.caller = "WMS"; sif.provider = "Forest"; sif.interfacename = "ReceiveCommands"; sif.methodparameters = data; sif.starttime = DateTime.UtcNow;
            var sw = new Stopwatch();
            sw.Start();
            try
            {
                WmsInfo wi = JsonConvert.DeserializeObject<WmsInfo>(data);

                List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCell();
                List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();
                List<boxcellusn> bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsn();
                //List<pointinfo> piList = new PointSqlBll().QueryPoint();

                switch (wi.TaskType)
                {
                    case TaskType.AGVBinInit:                       // 通知森林系统货架初始化
                        ResponseToWMS rtw = new ResponseToWMS();
                        if (wi.Data == null)
                        {
                            rtw.Flag = false;
                            rtw.Message = $"任务失败: 所传Data为空";

                            sif.responsecontent = JsonConvert.SerializeObject(rtw);
                            sif.result = "失败";
                            break;
                        }
                        try
                        {
                            List<pointinfo> piList = new PointSqlBll().QueryPoint();
                            AGVBinInitInfo abii = JsonConvert.DeserializeObject<AGVBinInitInfo>(wi.Data.ToString());

                            if (abii.Area == "Closed")
                            {
                                rtw.Flag = true;
                                rtw.Message = $"线尾码垛初始化：不必呼叫AGV搬运";
                            }
                            else if (abii.Area == "Tally")
                            {
                                Dictionary<string, object> tallydict = new Dictionary<string, object>();
                                tallydict.Add("area", abii.Area);
                                new RackCellSqlBll().UpdateRackCellObj(tallydict, "rack", abii.Rack);
                                rtw.Flag = true;
                                rtw.Message = $"理货区货架初始化：不必呼叫AGV搬运";
                            }
                            else
                            {
                                sysoperationlog log = new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "构建AGV任务", operatingtime = DateTime.UtcNow };
                                Dictionary<string, object> dict = new Dictionary<string, object>();
                                dict.Add("area", abii.Area);
                                int i = new RackCellSqlBll().UpdateRackCellObj(dict, "rack", abii.Rack);

                                pointinfo pi = piList.Where(o => o.area == abii.Area && o.status == 2 && o.occupy == 2).FirstOrDefault();
                                if (pi != null)
                                {
                                    Dictionary<string, object> dic = new Dictionary<string, object>(); dic.Add("occupy", 1); int j = new PointSqlBll().UpdatePointObj(dic, "usercallcode", pi.usercallcode);
                                    AGVRequestEntity are = new AGVRequestEntity();
                                    are.taskType = "AMR";
                                    are.targetRoute = new List<PositionCodePathNew>();
                                    PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "SITE", code = wi.WorkStation };
                                    PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "SITE", code = pi.usercallcode };
                                    are.targetRoute.Add(pcpn0);
                                    are.targetRoute.Add(pcpn1);
                                    are.extra = new Model.Extra();
                                    are.extra.carrierInfo = new List<CarrierInfo>();
                                    CarrierInfo ci = new CarrierInfo { carrierCode = abii.Rack };
                                    are.extra.carrierInfo.Add(ci);

                                    TaskCode tc = new TaskCode { };
                                    AGVResEntity res = await new RCSBll().CreateTaskNew(are);
                                    tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                                    if (res.errorCode == "0")
                                    {
                                        rtw.Flag = true;
                                        rtw.Message = $"{abii.Area}货架初始化任务触发成功：AGV任务编号:{res.data.ToString()}";
                                        log.operationlog = $"货架{abii.Rack}: 从{pcpn0.code}搬运到{pcpn1.code},任务单号为:{tc.robotTaskCode}";
                                        log.result = "成功";
                                        await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = wi.TaskId, ittasktype = wi.TaskType.ToString(), tasktype = are.taskType, startpoint = pcpn0.code, endpoint = pcpn1.code, isreturn = "N", taskstatus = "任务已创建", isdone = "未完成", carriertype = "rack", carriercode = abii.Rack, starttime = DateTime.UtcNow });
                                    }
                                    else
                                    {
                                        rtw.Flag = false;
                                        rtw.Message = $"{abii.Area}货架初始化任务触发失败：在工作台{wi.WorkStation}的任务, {res.message}";
                                        log.operationlog = $"{abii.Area}货架初始化任务触发失败：在工作台{wi.WorkStation}的任务, {res.message}"; log.result = "失败";
                                        Dictionary<string, object> d = new Dictionary<string, object>(); d.Add("occupy", 2); new PointSqlBll().UpdatePointObj(d, "usercallcode", pi.usercallcode);
                                    }
                                }
                                else
                                {
                                    rtw.Flag = false;
                                    rtw.Message = $"货架初始化任务触发失败：没有找到Area为{abii.Area}的空闲点位";
                                    log.operationlog = $"货架初始化任务触发失败：没有找到Area为{abii.Area}的空闲点位"; log.result = "失败";
                                }
                                await new SysOperationLogBll().AddOperationLog(log);
                            }

                            //构建WMS需要的货架初始化信息, 传回给WMS
                            AGVBinInitResult abir = new AGVBinInitResult();
                            abir.Area = abii.Area; abir.Rack = abii.Rack; abir.RackType = abii.RackType; abir.RackDetail = new List<RackDetailInfo>();
                            var rackinfo = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rack = abir.Rack });
                            foreach (var i1 in rackinfo)
                            {
                                var boxinfo = brcList.Where(o => o.rackcell == i1.rackcell);
                                bool MultiPack = false;

                                string RackCell = string.Empty;
                                string Box = string.Empty;
                                string[] BoxCells = Array.Empty<string>();
                                if (boxinfo.Count() > 0)
                                {
                                    RackCell = i1.rackcell;
                                    Box = string.Empty;
                                    foreach (var i2 in boxinfo)
                                    {
                                        var boxcellinfo = bcuList.Where(o => o.box == i2.box);
                                        Box = boxcellinfo.First().box;
                                        BoxCells = boxcellinfo.Select(o => o.boxcell).ToArray();
                                    }
                                }
                                else
                                {
                                    RackCell = i1.rackcell;
                                    Box = "";
                                }

                                var rdi = new RackDetailInfo { MultiPack = MultiPack, RackCell = RackCell, Box = Box, BoxCells = BoxCells };
                                abir.RackDetail.Add(rdi);
                                rtw.Result = abir;
                            }
                        }
                        catch (Exception e)
                        {
                            await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                            rtw.Flag = false;
                            rtw.Message = "货架初始化失败";
                        }
                        sif.responsecontent = JsonConvert.SerializeObject(rtw); sif.result = "成功";
                        return Json(rtw);
                    case TaskType.AGVBinDeInit:                     // 删除没有库存的货架
                        ResponseToWMS rtwde = new ResponseToWMS();
                        if (wi.Data == null)
                        {
                            rtwde.Flag = false;
                            rtwde.Message = $"任务失败: 所传Data为空";

                            sif.responsecontent = JsonConvert.SerializeObject(rtwde);
                            sif.result = "失败";
                            break;
                        }
                        try
                        {
                            AGVBinInitInfo abi = JsonConvert.DeserializeObject<AGVBinInitInfo>(wi.Data.ToString());
                            rtwde.Flag = true;
                            rtwde.Message = "删除成功";
                            AGVBinDeInitResult abdir = new AGVBinDeInitResult();
                            abdir.OK = new string[] { "test1", "test2" };
                            abdir.NG = new string[] { "test3", "test4" };
                            rtwde.Result = abdir;
                        }
                        catch (Exception e)
                        {
                            await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                            rtwde.Flag = false;
                            rtwde.Message = "删除失败";
                        }
                        sif.responsecontent = JsonConvert.SerializeObject(rtwde); sif.result = "成功";
                        return Json(rtwde);
                    case TaskType.AGVEmptyRack:                     // 叫出空货架
                        ResponseToWMS rtwemp = new ResponseToWMS();
                        if (wi.Data == null)
                        {
                            rtwemp.Flag = false;
                            rtwemp.Message = $"任务失败: 所传Data为空";

                            sif.responsecontent = JsonConvert.SerializeObject(rtwemp);
                            sif.result = "失败";
                            break;
                        }
                        try
                        {
                            AGVEmptyInfo aei = JsonConvert.DeserializeObject<AGVEmptyInfo>(wi.Data.ToString());
                            List<string> emptyRack = new List<string>();
                            if (aei.MultiPack)
                            {
                                //多合一, CTN
                            }
                            else
                            {
                                foreach (var item in aei.Rack)
                                {
                                    string ini = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rack = item }).Select(o => o.usercallcode).FirstOrDefault();
                                    string fin = wi.WorkStation;
                                    //呼叫AGV

                                    emptyRack.Add(item);
                                }
                            }

                            rtwemp.Flag = true;
                            rtwemp.Message = "删除成功";
                            rtwemp.Result = emptyRack.ToArray();
                        }
                        catch (Exception e)
                        {
                            await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                            rtwemp.Flag = false;
                            rtwemp.Message = "删除失败";
                        }
                        sif.responsecontent = JsonConvert.SerializeObject(rtwemp); sif.result = "成功";
                        return Json(rtwemp);
                    case TaskType.AGVScan:                          // 通知森林系统把摆放好的货架拉到扫描区
                        ResponseToWMS rtwscan = new ResponseToWMS();
                        if (wi.Data == null)
                        {
                            rtwscan.Flag = false;
                            rtwscan.Message = $"任务失败: 所传Data为空";

                            sif.responsecontent = JsonConvert.SerializeObject(rtwscan);
                            sif.result = "失败";
                            break;
                        }
                        try
                        {
                            string[] strs = JsonConvert.DeserializeObject<string[]>(wi.Data.ToString());
                            foreach (var item in strs)
                            {
                                string ini = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rack = item }).Select(o => o.usercallcode).FirstOrDefault();
                                string fin = wi.WorkStation;
                                //呼叫AGV
                            }

                            rtwscan.Flag = true;
                            rtwscan.Message = "指令接收成功";
                        }
                        catch (Exception e)
                        {
                            await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                            rtwscan.Flag = false;
                            rtwscan.Message = "失败";
                        }
                        sif.responsecontent = JsonConvert.SerializeObject(rtwscan); sif.result = "成功";
                        return Json(rtwscan);
                    case TaskType.AGVBoxReleaseAndBack:                          // 通知森林系统手动出库完成, 清除usn, 释放出来boxcell, 并通知回库
                        ResponseToWMS rtwbrab = new ResponseToWMS();
                        if (wi.Data == null)
                        {
                            rtwbrab.Flag = false;
                            rtwbrab.Message = $"任务失败: 所传Data为空";

                            sif.responsecontent = JsonConvert.SerializeObject(rtwbrab);
                            sif.result = "失败";
                            break;
                        }
                        try
                        {
                            List<BoxReleaseAndBack> brabList = JsonConvert.DeserializeObject<List<BoxReleaseAndBack>>(wi.Data.ToString());
                            //BoxReleaseAndBack brab = JsonConvert.DeserializeObject<BoxReleaseAndBack>(wi.Data.ToString());

                            foreach (var brab in brabList)
                            {
                                #region 手动出库完成, 清除usn, 释放出来boxcell
                                foreach (var item in brab.ReleaseUSN)
                                {
                                    int i = 0; int j = 0;
                                    Dictionary<string, object> dd = new Dictionary<string, object>(); dd.Add("boxcell", "已出");
                                    i = new USNSqlBll().UpdateUSNObj(dd, "usn", item);
                                    List<boxcellusn> bcus = bcuList.Where(o => o.usn == item).ToList();
                                    foreach (var i1 in bcus)
                                    {
                                        i1.usn = "";
                                        i1.isok = false;
                                        j = new BoxCellUsnSqlBll().UpdateBoxCellUsn(i1);
                                    }
                                }
                                #endregion

                                #region 回库
                                foreach (var mb in brab.MoveBackData)
                                {
                                    //当前货架和目标货架相等, 整个货架回库
                                    if (mb.CurrentRack == mb.TargetRack)
                                    {
                                        // 查找包含本货架的最新任务记录, 寻找到此次任务起止点
                                        taskrelationship trs = new TaskRelationshipSqlBll().QueryTaskRelationshipExp(new taskrelationship { carriertype = "rack", carriercode = mb.TargetRack }).FirstOrDefault();
                                        if (trs == null)
                                        {
                                            rtwbrab.Flag = false;
                                            rtwbrab.Message = $"找不到货架{mb.TargetRack}的最近任务，无法回库";
                                            break;
                                        }
                                        // 本次任务起点为任务记录里的终点
                                        string ini = trs.endpoint;
                                        // 本次任务终点为任务记录里的起点
                                        string fin = trs.startpoint;

                                        AGVRequestEntity are = new AGVRequestEntity();
                                        are.taskType = "MOVEAGV";
                                        are.targetRoute = new List<PositionCodePathNew>();
                                        PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "SITE", code = ini };
                                        PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "SITE", code = fin };
                                        are.targetRoute.Add(pcpn0);
                                        are.targetRoute.Add(pcpn1);
                                        are.extra = new Model.Extra();
                                        are.extra.carrierInfo = new List<CarrierInfo>();
                                        CarrierInfo ci = new CarrierInfo { carrierCode = mb.TargetRack };
                                        are.extra.carrierInfo.Add(ci);
                                        TaskCode tc = new TaskCode { };
                                        AGVResEntity res = await new RCSBll().CreateTaskNew(are);
                                        tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                                        if (res.errorCode == "0")
                                        {
                                            rtwbrab.Flag = true;
                                            rtwbrab.Message = $"货架{mb.TargetRack}回库任务触发成功, 任务单号为: {tc.robotTaskCode}";
                                            await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = wi.TaskId, ittasktype = wi.TaskType.ToString(), tasktype = are.taskType, startpoint = pcpn0.code, endpoint = pcpn1.code, isreturn = "N", taskstatus = "任务已创建", isdone = "未完成", carriertype = "rack", carriercode = mb.TargetRack, starttime = DateTime.UtcNow });
                                        }
                                        else
                                        {
                                            rtwbrab.Flag = false;
                                            rtwbrab.Message = $"执行失败:{res.message}";
                                            break;
                                        }
                                    }
                                    //当前货架与目标货架不相等, 判断是否手动作业区, 若是, 则H00039按料框回库
                                    else
                                    {
                                        // H00039货架的指定料框回库
                                        pointinfo pi = new PointSqlBll().QueryPointExp(new pointinfo { rack = mb.CurrentRack }).FirstOrDefault();
                                        if (pi == null)
                                        {
                                            rtwbrab.Flag = false;
                                            rtwbrab.Message = $"未维护的当前货架{mb.CurrentRack}";
                                        }
                                        //if (mb.CurrentRack == "H00039")
                                        if (pi.area == "ManualTicket")
                                        {
                                            List<string> tarboxs = new List<string>();
                                            if (mb.Box != null)
                                            {
                                                if (mb.Area == "Tally")
                                                {
                                                    List<string> boxs = mb.Box.ToList();
                                                    List<string> rackcellList = new BoxRackCellSqlBll().QueryBoxRackCellExpList(boxs).Select(o => o.rackcell).ToList();

                                                    List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExpList(rackcellList);

                                                    foreach (var i1 in rcis)
                                                    {
                                                        boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = i1.rackcell }).FirstOrDefault();

                                                        string area = i1.area;
                                                        if (area == "Tally")
                                                        {
                                                            //任务执行后，将机台理货的料框信息，存入表里，以供查询（完成任务时查询表里料框是否到位完成，若到位完成，开始理货）
                                                            await new OutWarehouseSqlBll().AddOutWarehouse(new outwarehouse { robottaskcode = "理货任务", tlist = string.Join(",", boxs), count = boxs.Count() - 1, isdone = "未完成" + "," + brc.box });
                                                        }
                                                        else
                                                        {
                                                            sysoperationlog log = new sysoperationlog { operationusers = "WMS", operationip = IP, operationmodel = "触发RCS任务", operating = "构建成对任务", operatingtime = DateTime.UtcNow };

                                                            if (i1.area == "Tally")
                                                            {
                                                                continue;
                                                            }
                                                            rackcellinfo rci = rciList.Where(o => o.area == "Tally" && o.status == 2 && o.occupy == 2).FirstOrDefault();
                                                            if (rci == null)
                                                            {
                                                                log.operationlog = $"理货区的范围中均无空闲且安全的点位, 已添加到队列中"; log.result = "失败";
                                                                #region 修正有无机台状态
                                                                //List<rackcellinfo> rciss = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { area = "Tally" });
                                                                //List<rackcellinfo> rs = new List<rackcellinfo>();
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
                                                                //int i = new RackCellSqlBll().UpdateRackCellList(rs);
                                                                #endregion
                                                                //任务进队列，点位以任务占用，以免被其他任务叫走了。
                                                                i1.occupy = 1; new RackCellSqlBll().UpdateRackCell(i1);

                                                                await new TaskQueuesSqlBll().AddTaskQueues(new taskqueues
                                                                {
                                                                    taskcode = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                                                                    tasktype = "FACTUPufAde",
                                                                    startpoint = i1.usercallcode,
                                                                    endpoint = "",
                                                                    cfd = "NewCtuTask_Tally",
                                                                    line = "",
                                                                    carriercode = brc.box,
                                                                    ittaskcode = wi.TaskId,
                                                                    ittasktype = "Tally",
                                                                    flag = "N",
                                                                    priority = 1,
                                                                    starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                                                                });

                                                                tarboxs.Add(brc.box);
                                                            }
                                                            else
                                                            {
                                                                string box1 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci.rackcell }).Select(o => o.box).FirstOrDefault();
                                                                if (box1 == null)
                                                                {
                                                                    log.operationlog = $"请检查初始化数据: {rci.rackcell}货架仓位对应的box料框编号为空"; log.result = "失败";
                                                                    brc.isok = true;
                                                                    int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
                                                                }
                                                                else
                                                                {
                                                                    List<rackcellinfo> rss = new List<rackcellinfo>();
                                                                    i1.occupy = 1; rss.Add(i1);
                                                                    rci.occupy = 1; rss.Add(rci);
                                                                    new RackCellSqlBll().UpdateRackCellList(rss);

                                                                    brc.isok = false; new BoxRackCellSqlBll().UpdateBoxRackCell(brc);

                                                                    await new TaskQueuesSqlBll().AddTaskQueues(new taskqueues
                                                                    {
                                                                        taskcode = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                                                                        tasktype = "FACTUPufAde",
                                                                        startpoint = i1.usercallcode,
                                                                        endpoint = rci.usercallcode,
                                                                        cfd = "NewCtuTask_Tally",
                                                                        line = rci.device,
                                                                        carriercode = brc.box,
                                                                        ittaskcode = wi.TaskId,
                                                                        ittasktype = "Tally",
                                                                        flag = "N",
                                                                        priority = 1,
                                                                        starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                                                                    });

                                                                    #region [新逻辑] [CTU新调度] 存入单据出库表里，一并执行任务
                                                                    //if (string.IsNullOrEmpty(ctu) || ctui == 4)
                                                                    //{

                                                                    //}
                                                                    //else
                                                                    //{
                                                                    //    bool boo = await CallOther.Instance.CreateTasksNew(i1, rci, wi.TaskId, "Tally", brc, ctu);
                                                                    //    if (boo)
                                                                    //    {
                                                                    //        ctui++;
                                                                    //    }
                                                                    //}
                                                                    ////存入数据库里
                                                                    //await new CloseBoxQueuesSqlBll().AddCloseBoxQueues(new closeboxqueues
                                                                    //{
                                                                    //    box = brc.box,
                                                                    //    line = "out0"//单据出库
                                                                    //});
                                                                    #endregion

                                                                    #region [旧逻辑] CTU两两互换逻辑
                                                                    //bool boo = await CallOther.Instance.CreatePairedTasks(i1, rci, wi.TaskId, "Tally", brc.box, box1, brc, tasktype: "FACTUPufAde");
                                                                    //if (boo)
                                                                    //{
                                                                    //    log.operationlog = $"任务构建执行完成"; log.result = "成功";
                                                                    //}
                                                                    //else
                                                                    //{
                                                                    //    brc.isok = true; new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
                                                                    //    log.operationlog = $"任务构建执行失败"; log.result = "失败";
                                                                    //}
                                                                    #endregion

                                                                }
                                                            }
                                                            //任务执行后，将机台理货的料框信息，存入表里，以供查询（完成任务时查询表里料框是否到位完成，若到位完成，开始理货）
                                                            await new OutWarehouseSqlBll().AddOutWarehouse(new outwarehouse { robottaskcode = "理货任务", tlist = string.Join(",", boxs), count = boxs.Count(), isdone = "未完成" });
                                                        }
                                                    }

                                                    #region [新逻辑] [CTU新调度] 按次搬运
                                                    //List<closeboxqueues> cbqs = new CloseBoxQueuesSqlBll().QueryCloseBoxQueuesExp(new closeboxqueues { line = "out0" });
                                                    ////查询空框任务数量
                                                    //List<ctutask> ctList = new CtuTaskSqlBll().QueryCtuTask();
                                                    //var ctGroup = ctList.GroupBy(o => o.ctu).Select(o => new
                                                    //{
                                                    //    Key = o.Key,
                                                    //    KCount = o.Where(c => c.property == "K").Count()
                                                    //});
                                                    ////选出空框数量==4的CTU编号，指定该CTU编号触发任务
                                                    //string ctucode = ctGroup.Where(o => o.KCount == 4).Where(o => o.Count < 8).Select(o => o.Key).FirstOrDefault();
                                                    //if (!string.IsNullOrEmpty(ctucode))
                                                    //{
                                                    //    List<boxcellusn> bcuss = new BoxCellUsnSqlBll().QueryBoxCellUsn();
                                                    //    List<boxrackcell> brcss = new BoxRackCellSqlBll().QueryBoxRackCell();

                                                    //    int i = 0;
                                                    //    //若存在4空框任务的CTU编号，则指定该CTU去触发满4个任务
                                                    //    foreach (var cbq in cbqs)
                                                    //    {
                                                    //        //查询对应box里的所有boxcell数据
                                                    //        List<boxcellusn> boxcellusns = bcuss.Where(o => o.box == cbq.box).ToList();
                                                    //        boxrackcell boxrackcell = brcss.Where(o => o.box == cbq.box).FirstOrDefault();
                                                    //        if (boxrackcell != null)
                                                    //        {
                                                    //            //直接close
                                                    //            //bool boo = await CallOther.Instance.AccessWMStoCloseBox(boxcellusns, boxrackcell, ctucode: ctucode);
                                                    //            bool boo = await CallOther.Instance.CreateTasksNew(i1, rci, wi.TaskId, "Tally", brc.box, box1, brc, tasktype: "FACTUPufAde");
                                                    //            if (boo)
                                                    //            {
                                                    //                i++;
                                                    //                new CloseBoxQueuesSqlBll().DeleteCloseBoxQueues(cbq);
                                                    //            }
                                                    //        }
                                                    //    }
                                                    //}
                                                    #endregion
                                                }
                                                else
                                                {
                                                    #region 查询空框任务数量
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

                                                    //int ctui = 0;
                                                    #endregion
                                                    foreach (var i1 in mb.Box)
                                                    {
                                                        // 确认终点--目标货架里没有任务占用的货架仓位
                                                        rackcellinfo rci1 = rciList.Where(o => mb.RackCellScope.ToList().Contains(o.rackcell) && o.status == 2 && o.occupy == 2).FirstOrDefault();
                                                        //rackcellinfo rci1 = rciList.Where(o => o.rack == mb.TargetRack && o.status == 2 && o.occupy == 2).FirstOrDefault();
                                                        // 目标料框--需要搬运回库的料框
                                                        boxrackcell brc = brcList.Where(o => o.box == i1).FirstOrDefault();
                                                        // 确认起点--需要搬运回库的料框所在的位置
                                                        rackcellinfo rci0 = rciList.Where(o => o.rackcell == brc.rackcell && o.occupy == 2).FirstOrDefault();
                                                        if (rci1 == null)
                                                        {
                                                            rtwbrab.Flag = false;
                                                            rtwbrab.Message = $"WMS为box: {i1} 分配的范围中{string.Join(",", mb.RackCellScope.ToList())}均无空闲且安全的rackcell";
                                                            //rtwbrab.Message = $"目标货架{mb.TargetRack}里, 没有空闲且安全的rackcell";
                                                            break;
                                                        }
                                                        else if (brc == null)
                                                        {
                                                            rtwbrab.Flag = false;
                                                            rtwbrab.Message = $"目标料框{i1}不在rackcell数据库里, 请检查{i1}的行程, 判断是否任务中断未完成";
                                                            break;
                                                        }
                                                        else if (rci0 == null)
                                                        {
                                                            rtwbrab.Flag = false;
                                                            rtwbrab.Message = $"目标料框{i1}所在货架储位{brc.rackcell}暂时不安全, 可能正在任务中, 请等待";
                                                            break;
                                                        }
                                                        else
                                                        {
                                                            string ini = rci0.usercallcode;
                                                            string fin = rci1.usercallcode;
                                                            rci0.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci0);
                                                            rci1.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci1);

                                                            string j1 = brcList.Where(o => o.rackcell == rci1.rackcell).Select(o => o.box).FirstOrDefault();
                                                            //await CallOther.Instance.CreateSingleTasks(rci0, rci1, wi.TaskId, i1, rci1.rackcell + "对应的box", brc, "MOVE_CTU1");
                                                            await new TaskQueuesSqlBll().AddTaskQueues(new taskqueues
                                                            {
                                                                taskcode = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                                                                tasktype = "FACTUPufAde",
                                                                startpoint = rci0.usercallcode,
                                                                endpoint = rci1.usercallcode,
                                                                cfd = "NewCtuTask_Out",
                                                                line = "ManualTicket",
                                                                carriercode = brc.box,
                                                                ittaskcode = wi.TaskId,
                                                                ittasktype = "AGVBoxReleaseAndBack",
                                                                flag = "N",
                                                                priority = 1,
                                                                starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                                                            });
                                                            #region [新逻辑] [CTU新调度] 存入单据出库表里，一并执行任务
                                                            //if (string.IsNullOrEmpty(ctu) || ctui == 4)
                                                            //{

                                                            //}
                                                            //else
                                                            //{
                                                            //    bool boo = await CallOther.Instance.CreateTasksNew(rci0, rci1, wi.TaskId, "AGVBoxReleaseAndBack", brc, ctu);
                                                            //    if (boo)
                                                            //    {
                                                            //        ctui++;
                                                            //    }
                                                            //}
                                                            ////存入数据库里
                                                            //await new CloseBoxQueuesSqlBll().AddCloseBoxQueues(new closeboxqueues
                                                            //{
                                                            //    box = brc.box,
                                                            //    line = "out0"//单据出库
                                                            //});
                                                            #endregion

                                                            #region [旧逻辑] CTU两两互换逻辑
                                                            //await CallOther.Instance.CreatePairedTasks(rci0, rci1, wi.TaskId, "AGVBoxReleaseAndBack", i1, j1, brc);
                                                            #endregion

                                                            tarboxs.Add(i1);

                                                            rtwbrab.Flag = true;
                                                        }
                                                    }
                                                    #region 按次搬运
                                                    //List<closeboxqueues> cbqs = new CloseBoxQueuesSqlBll().QueryCloseBoxQueuesExp(new closeboxqueues { line = "out0" });
                                                    ////查询空框任务数量
                                                    //List<ctutask> ctList = new CtuTaskSqlBll().QueryCtuTask();
                                                    //var ctGroup = ctList.GroupBy(o => o.ctu).Select(o => new
                                                    //{
                                                    //    Key = o.Key,
                                                    //    KCount = o.Where(c => c.property == "K").Count()
                                                    //});
                                                    ////选出空框数量==4的CTU编号，指定该CTU编号触发任务
                                                    //string ctucode = ctGroup.Where(o => o.KCount == 4).Where(o => o.Count < 8).Select(o => o.Key).FirstOrDefault();
                                                    //if (!string.IsNullOrEmpty(ctucode))
                                                    //{
                                                    //    List<boxcellusn> bcuss = new BoxCellUsnSqlBll().QueryBoxCellUsn();
                                                    //    List<boxrackcell> brcss = new BoxRackCellSqlBll().QueryBoxRackCell();

                                                    //    int i = 0;
                                                    //    //若存在4空框任务的CTU编号，则指定该CTU去触发满4个任务
                                                    //    foreach (var cbq in cbqs)
                                                    //    {
                                                    //        //查询对应box里的所有boxcell数据
                                                    //        List<boxcellusn> boxcellusns = bcuss.Where(o => o.box == cbq.box).ToList();
                                                    //        boxrackcell boxrackcell = brcss.Where(o => o.box == cbq.box).FirstOrDefault();
                                                    //        if (boxrackcell != null)
                                                    //        {
                                                    //            //直接close
                                                    //            //await CallOther.Instance.AccessWMStoCloseBox(boxcellusns, boxrackcell, ctucode: ctucode);
                                                    //            bool boo = await CallOther.Instance.CreateTasksNew(rci0, rci1, wi.TaskId, "AGVBoxReleaseAndBack", brc);
                                                    //            bool boo = await CallOther.Instance.CreatePairedTasks(rci0, rci1, wi.TaskId, "AGVBoxReleaseAndBack", i1, j1, brc);
                                                    //            if (boo)
                                                    //            {
                                                    //                i++;
                                                    //                new CloseBoxQueuesSqlBll().DeleteCloseBoxQueues(cbq);
                                                    //            }
                                                    //        }
                                                    //    }
                                                    //}
                                                    #endregion
                                                }
                                                if (tarboxs.Count() > 0)
                                                {
                                                    rtwbrab.Message += $", 料框{string.Join(",", tarboxs)}, 任务已触发";
                                                }
                                                else
                                                {
                                                    rtwbrab.Flag = true;
                                                    rtwbrab.Message = $"接收到指令, 无需回库";
                                                }
                                            }
                                            else
                                            {
                                                rtwbrab.Flag = true;
                                                rtwbrab.Message = $"接收到指令, 无需回库";
                                            }
                                        }
                                        // 另外的货架逻辑待定
                                        else
                                        {
                                            // 另外的货架逻辑待定
                                            rtwbrab.Flag = false;
                                            rtwbrab.Message = $"未指定的目标货架{mb.TargetRack}";
                                        }
                                    }
                                }
                                #endregion
                            }


                            #region 检测单据出库货架机台状态
                            //判断出库货架box没有usn的rackcell，让其状态变为无机台可用状态
                            List<pointinfo> pis = new PointSqlBll().QueryPoint().Where(o => o.area == "ManualPackingAndTicket" || o.area == "AutoPacking1" || o.area == "CTNPacking" || o.area == "ManualTicket").ToList();
                            foreach (var pi in pis)
                            {
                                if (!string.IsNullOrEmpty(pi.rack))
                                {
                                    List<string> rackcells = brcList.Where(o => o.rackcell.Contains(pi.rack)).Select(o => o.rackcell).ToList();
                                    //List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCell();
                                    List<rackcellinfo> rcis = rciList.Where(o => rackcells.Contains(o.rackcell)).ToList();

                                    List<rackcellinfo> rrs = new List<rackcellinfo>();

                                    foreach (var item in rcis)
                                    {
                                        string box = brcList.Where(o => o.rackcell == item.rackcell).Select(o => o.box).FirstOrDefault();
                                        List<boxcellusn> bcusss = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = box });
                                        int count = bcusss.Where(o => !string.IsNullOrEmpty(o.usn)).Count();
                                        if (count == 0)
                                        {
                                            item.status = 2;
                                            rrs.Add(item);
                                        }
                                    }
                                    if (rrs.Count > 0) new RackCellSqlBll().UpdateRackCellList(rrs);
                                }
                            }
                            #endregion
                        }
                        catch (Exception e)
                        {
                            await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                            rtwbrab.Flag = false;
                            rtwbrab.Message = $"指令执行失败: {e.Message}";
                        }
                        sif.responsecontent = JsonConvert.SerializeObject(rtwbrab); sif.result = "成功";
                        return Json(rtwbrab);
                    case TaskType.AGVBoxRelease:                          // 通知森林系统手动出库完成, 清除usn, 释放出来boxcell
                        ResponseToWMS rtwdel = new ResponseToWMS();
                        if (wi.Data == null)
                        {
                            rtwdel.Flag = false;
                            rtwdel.Message = $"任务失败: 所传Data为空";

                            sif.responsecontent = JsonConvert.SerializeObject(rtwdel);
                            sif.result = "失败";
                            break;
                        }
                        try
                        {
                            string[] ssss = JsonConvert.DeserializeObject<string[]>(wi.Data.ToString());
                            foreach (var item in ssss)
                            {
                                int i = 0; int j = 0;
                                #region 清空原分配数据
                                Dictionary<string, object> dd = new Dictionary<string, object>(); dd.Add("boxcell", "已出");
                                i = new USNSqlBll().UpdateUSNObj(dd, "usn", item);
                                List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = item });
                                foreach (var i1 in bcus)
                                {
                                    i1.usn = "";
                                    i1.isok = false;
                                    j = new BoxCellUsnSqlBll().UpdateBoxCellUsn(i1);
                                }
                                //return Json(new { code = 200, msg = $"已清空{i}条usninfo数据和{j}条boxcellusn数据, 可重新分配" });
                                #endregion
                            }
                            rtwdel.Flag = true;
                            rtwdel.Message = "指令接收成功";
                        }
                        catch (Exception e)
                        {
                            await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                            rtwdel.Flag = false;
                            rtwdel.Message = $"指令执行失败: {e.Message}";
                        }
                        sif.responsecontent = JsonConvert.SerializeObject(rtwdel); sif.result = "成功";
                        return Json(rtwdel);
                    case TaskType.AGVMove:                          // 通知森林系统拉走货架,机台到指定区域
                        ResponseToWMS rtwmove = new ResponseToWMS();
                        try
                        {
                            //List<AGVMoveInfo> amiList = JsonConvert.DeserializeObject<List<AGVMoveInfo>>(wi.Data.ToString());
                            //foreach (var i1 in amiList)
                            //{
                            //    // 传入rack为空
                            //    if (string.IsNullOrEmpty(i1.Rack))
                            //    {
                            //        #region [新逻辑] [CTU新调度] 
                            //        ////查询空框任务数量
                            //        //List<ctutask> ctList = new CtuTaskSqlBll().QueryCtuTask();
                            //        //var ctGroup = ctList.GroupBy(o => o.ctu).Select(o => new
                            //        //{
                            //        //    Key = o.Key,
                            //        //    KCount = o.Where(c => c.property == "K").Count(),
                            //        //    Count = o.Count()
                            //        //});

                            //        ////选出空框数量==4的CTU编号，且ctu整体任务数，指定该CTU编号触发任务
                            //        //string ctu = string.Empty;
                            //        //List<string> ctucodes = ctGroup.Where(o => o.KCount == 4).Where(o => o.Count < 8).Select(o => o.Key).ToList();
                            //        //foreach (var ctucode in ctucodes)
                            //        //{
                            //        //    int ctutaskcount = ctList.Where(o => o.ctu == ctucode).Count();
                            //        //    if (ctutaskcount < 5)
                            //        //    {
                            //        //        ctu = ctucode;
                            //        //        break;
                            //        //    }
                            //        //}
                            //        //int ctui = 0;
                            //        #endregion
                            //        foreach (var i2 in i1.Box)
                            //        {

                            //            boxrackcell brc = brcList.Where(o => o.box == i2).FirstOrDefault();
                            //            rackcellinfo rci0 = rciList.Where(o => o.rackcell == brc.rackcell && o.occupy == 2).FirstOrDefault();
                            //            if (rci0.area == "ManualOperation")//是手动工作区
                            //            {
                            //                if (rci0.rack == "H00039")//是H00039的CTU货架, 呼叫CTU搬运
                            //                {
                            //                    // 确认终点
                            //                    rackcellinfo rci1 = rciList.Where(o => o.area == i1.Area && o.status == 2 && o.occupy == 2).FirstOrDefault();
                            //                    if (brc == null)
                            //                    {
                            //                        break;
                            //                    }
                            //                    else if (rci0 == null)
                            //                    {
                            //                        break;
                            //                    }
                            //                    else if (rci1 == null)
                            //                    {
                            //                        break;
                            //                    }
                            //                    else
                            //                    {
                            //                        string ini = rci0.usercallcode;
                            //                        string fin = rci1.usercallcode;
                            //                        rci0.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci0);
                            //                        rci1.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci1);
                            //                        string j2 = brcList.Where(o => o.rackcell == rci1.rackcell).Select(o => o.box).FirstOrDefault();
                            //                        //await CallOther.Instance.CreateSingleTasks(rci0, rci1, wi.TaskId, i2, rci1.rackcell + "对应的box", brc, "MOVE_CTU1");
                            //                        //await CallOther.Instance.CreatePairedTasks(rci0, rci1, wi.TaskId, "AGVMove", i2, j2, brc);


                            //                        if (string.IsNullOrEmpty(ctu) || ctui == 4)
                            //                        {

                            //                            //任务进队列，点位以任务占用，以免被其他任务叫走了。
                            //                            rci0.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci0);
                            //                            await new TaskQueuesSqlBll().AddTaskQueues(new taskqueues
                            //                            {
                            //                                taskcode = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                            //                                tasktype = "FACTUPufAde",
                            //                                startpoint = rci0.usercallcode,
                            //                                endpoint = rci1.usercallcode,
                            //                                cfd = "ManualOperation",
                            //                                carriercode = brc.box,
                            //                                ittaskcode = wi.TaskId,
                            //                                ittasktype = "AGVMove",
                            //flag = "N",
                            //priority = 1,
                            //                                starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                            //                            });
                            //                            await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "AGVMove", operating = "AGVMove任务触发", operationlog = $"料框{brc.box}AGVMove任务触发失败：没有找到Area为 ManualOperation 的空闲且安全的工作站点, 已添加到任务队列", result = "成功", operatingtime = DateTime.UtcNow });
                            //                        }
                            //                        else
                            //                        {
                            //                            bool boo = await CallOther.Instance.CreateTasksNew(rci0, rci1, wi.TaskId, "AGVMove", brc, ctu);
                            //                            if (boo)
                            //                            {
                            //                                ctui++;
                            //                            }
                            //                        }
                            //                    }
                            //                }
                            //                else    //不是H00039的, 直接AGV回库
                            //                {
                            //                    boxrackcell bb = brcList.Where(o => o.box == i2).FirstOrDefault();
                            //                    rackcellinfo rr = rciList.Where(o => o.rackcell == brc.rackcell && o.status == 2 && o.occupy == 2).FirstOrDefault();
                            //                    taskrelationship trs = new TaskRelationshipSqlBll().QueryTaskRelationshipExp(new taskrelationship { carriertype = "rack", carriercode = rr.rack }).FirstOrDefault();
                            //                    string ini = trs.endpoint;
                            //                    string fin = trs.startpoint;


                            //                    AGVRequestEntity are = new AGVRequestEntity();
                            //                    are.taskType = "MOVEAGV";
                            //                    are.targetRoute = new List<PositionCodePathNew>();
                            //                    PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "SITE", code = ini };
                            //                    PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "SITE", code = fin };
                            //                    are.targetRoute.Add(pcpn0);
                            //                    are.targetRoute.Add(pcpn1);
                            //                    are.extra = new Model.Extra();
                            //                    are.extra.carrierInfo = new List<CarrierInfo>();
                            //                    CarrierInfo ci = new CarrierInfo { carrierCode = rr.rack };
                            //                    are.extra.carrierInfo.Add(ci);
                            //                    TaskCode tc = new TaskCode { };
                            //                    AGVResEntity res = await new RCSBll().CreateTaskNew(are);
                            //                    tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                            //                    if (res.errorCode == "0")
                            //                    {
                            //                        rtwmove.Flag = true;
                            //                        rtwmove.Message = "执行成功";
                            //                        await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = wi.TaskId, ittasktype = wi.TaskType.ToString(), tasktype = are.taskType, startpoint = pcpn0.code, endpoint = pcpn1.code, isreturn = "N", taskstatus = "任务已创建", isdone = "未完成", carriertype = "rack", carriercode = rr.rack, starttime = DateTime.UtcNow });

                            //                        //rtw.Flag = true;
                            //                        //rtw.Message = $"{abii.Area}货架初始化任务触发成功：AGV任务编号:{res.data.ToString()}";
                            //                    }
                            //                    else
                            //                    {
                            //                        rtwmove.Flag = false;
                            //                        rtwmove.Message = "执行失败";
                            //                    }
                            //                }
                            //            }
                            //            else
                            //            {
                            //            }

                            //        }
                            //    }
                            //    else // 传入rack有值
                            //    {
                            //        foreach (var i2 in i1.Box)
                            //        {

                            //            boxrackcell brc = brcList.Where(o => o.box == i2).FirstOrDefault();
                            //            rackcellinfo rci0 = rciList.Where(o => o.rackcell == brc.rackcell && o.occupy == 2).FirstOrDefault();
                            //            if (rci0.area == "ManualOperation")//是手动工作区
                            //            {
                            //            }


                            //            if (rci0.rack == "H00039")//是H00039的CTU货架, 呼叫CTU搬运
                            //            {
                            //                // 确认终点
                            //                rackcellinfo rci1 = rciList.Where(o => o.rack == i1.Rack && o.status == 2 && o.occupy == 2).FirstOrDefault();
                            //                if (brc == null)
                            //                {
                            //                    break;
                            //                }
                            //                else if (rci0 == null)
                            //                {
                            //                    break;
                            //                }
                            //                else if (rci1 == null)
                            //                {
                            //                    break;
                            //                }
                            //                else
                            //                {
                            //                    string ini = rci0.usercallcode;
                            //                    string fin = rci1.usercallcode;
                            //                    rci0.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci0);
                            //                    rci1.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci1);

                            //                    string j2 = brcList.Where(o => o.rackcell == rci1.rackcell).Select(o => o.box).FirstOrDefault();
                            //                    //await CallOther.Instance.CreateSingleTasks(rci0, rci1, wi.TaskId, i2, rci1.rackcell + "对应的box", brc, "MOVE_CTU1");
                            //                    await CallOther.Instance.CreatePairedTasks(rci0, rci1, wi.TaskId, "AGVMove", i2, j2, brc);


                            //                    rtwmove.Flag = true;
                            //                    rtwmove.Message = "执行成功";
                            //                }
                            //            }
                            //            //不是H00039的, 直接AGV回库
                            //            else
                            //            {
                            //                boxrackcell bb = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = i2 }).FirstOrDefault();
                            //                rackcellinfo rr = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell, occupy = 2 }).FirstOrDefault();
                            //                taskrelationship trs = new TaskRelationshipSqlBll().QueryTaskRelationshipExp(new taskrelationship { carriertype = "rack", carriercode = rr.rack }).FirstOrDefault();
                            //                string ini = trs.endpoint;
                            //                string fin = trs.startpoint;


                            //                AGVRequestEntity are = new AGVRequestEntity();
                            //                are.taskType = "MOVEAGV";
                            //                are.targetRoute = new List<PositionCodePathNew>();
                            //                PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "SITE", code = ini };
                            //                PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "SITE", code = fin };
                            //                are.targetRoute.Add(pcpn0);
                            //                are.targetRoute.Add(pcpn1);
                            //                are.extra = new Model.Extra();
                            //                are.extra.carrierInfo = new List<CarrierInfo>();
                            //                CarrierInfo ci = new CarrierInfo { carrierCode = rr.rack };
                            //                are.extra.carrierInfo.Add(ci);
                            //                TaskCode tc = new TaskCode { };
                            //                AGVResEntity res = await new RCSBll().CreateTaskNew(are);
                            //                tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                            //                if (res.errorCode == "0")
                            //                {


                            //                    rtwmove.Flag = true;
                            //                    rtwmove.Message = "执行成功";
                            //                    await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = wi.TaskId, ittasktype = wi.TaskType.ToString(), tasktype = are.taskType, startpoint = pcpn0.code, endpoint = pcpn1.code, isreturn = "N", taskstatus = "任务已创建", isdone = "未完成", carriertype = "rack", carriercode = rr.rack, starttime = DateTime.UtcNow });

                            //                    //rtw.Flag = true;
                            //                    //rtw.Message = $"{abii.Area}货架初始化任务触发成功：AGV任务编号:{res.data.ToString()}";
                            //                }
                            //                else
                            //                {

                            //                    rtwmove.Flag = false;
                            //                    rtwmove.Message = $"执行失败:{res.message}";
                            //                }
                            //                break;
                            //            }
                            //        }
                            //    }
                            //}
                        }
                        catch (Exception e)
                        {
                            await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                            rtwmove.Flag = false;
                            rtwmove.Message = $"执行失败:{e.Message}";
                        }

                        sif.responsecontent = JsonConvert.SerializeObject(rtwmove); sif.result = "成功";
                        return Json(rtwmove);

                    #region [2025.10.20 夜班更新] 料框理货逻辑，逻辑部分经过测试环境测试，发车部分新增
                    case TaskType.AGVBinToBinTransfer:              // 通知森林系统产生理货任务
                    case TaskType.AGVRackToRackTransfer:            // 通知森林系统产生料框理货任务
                        ResponseToWMS rtwbin = new ResponseToWMS();
                        if (wi.Data == null)
                        {
                            rtwbin.Flag = false;
                            rtwbin.Message = $"任务失败: 所传Data为空";

                            sif.responsecontent = JsonConvert.SerializeObject(rtwbin);
                            sif.result = "失败";
                            break;
                        }
                        List<ByBoxTally> bbtList = JsonConvert.DeserializeObject<List<ByBoxTally>>(wi.Data.ToString());
                        List<rackcellinfo> rcisss = new List<rackcellinfo>();
                        List<TaskItem> taskItems = new List<TaskItem>(); // 用于存储每个bbt对应的任务数据

                        // 创建字典加速查询（如果rciList很大，这个优化很重要）
                        var rciDict = rciList.ToDictionary(o => o.rackcell);
                        var brcDict = brcList.Where(o => !string.IsNullOrEmpty(o.box)).ToDictionary(o => o.box);

                        bool allAvailable = true;

                        foreach (var bbt in bbtList)
                        {
                            // 从字典中获取仓位信息，避免多次线性查询
                            rciDict.TryGetValue(bbt.FromRackCell, out rackcellinfo rci0);
                            rciDict.TryGetValue(bbt.ToRackCell, out rackcellinfo rci1);

                            // 检查仓位是否可用
                            if (rci0 == null || rci1 == null || rci0.occupy == 1 || rci1.occupy == 1)
                            {
                                allAvailable = false;
                                // 记录不可用的仓位
                                if (rci0 != null && (rci0.occupy == 1 || rci0.status == 1))
                                    rcisss.Add(rci0);
                                if (rci1 != null && (rci1.occupy == 1 || rci1.status == 1))
                                    rcisss.Add(rci1);
                            }

                            // 即使有不可用的仓位，我们也继续收集信息（以便一次性报告所有不可用仓位）
                            // 但是，如果已经有不可用的仓位，我们就不需要为后续任务准备数据（因为不会执行任务），但这里为了记录所有不可用仓位，我们必须继续循环
                            // 注意：如果仓位信息为null，我们可能需要处理，这里假设在不可用处理中已经记录（上面记录的是非null且不可用的情况）

                            // 如果当前仓位都可用，则保存任务所需的数据
                            if (allAvailable) // 注意：这里allAvailable在本次循环中可能被设为false，但本次循环开始是true，所以当前bbt之前都是可用的，但当前bbt可能不可用
                            {
                                // 注意：当遇到第一个不可用仓位时，allAvailable变为false，后面即使可用也不会进入这个分支
                                // 但是我们需要收集所有不可用仓位，所以不能break，继续循环记录不可用仓位
                                brcDict.TryGetValue(bbt.Box, out boxrackcell brc);
                                taskItems.Add(new TaskItem { Bbt = bbt, Rci0 = rci0, Rci1 = rci1, Brc = brc });
                            }
                        }

                        if (rcisss.Count() == 0) // 注意：上面循环中如果遇到不可用，rcisss会添加，且allAvailable=false，但这里我们用rcisss.Count判断
                        {
                            // 注意：由于我们是在循环过程中遇到不可用就设置allAvailable=false，并且记录不可用仓位，所以这里rcisss.Count==0表示全部可用
                            try
                            {
                                // 计算需要的CTU数量
                                int result = (bbtList.Count + 3) / 4;
                                List<ctuinfo> cis = new List<ctuinfo>();
                                for (int icount = 0; icount < result; icount++)
                                {
                                    ctuinfo ctu = CallOther.Instance.QueryIdleCTU("NewCtuTask_Out", null);
                                    cis.Add(ctu);
                                }

                                // 使用资源池管理CTU
                                Stack<ctuinfo> ctuStack = new Stack<ctuinfo>(cis);

                                ctuinfo currentCTU = null;
                                // 遍历taskItems（已经准备好了每个任务的数据）
                                for (int i = 0; i < taskItems.Count; i++)
                                {
                                    var taskItem = taskItems[i];
                                    // 每4个任务使用同一个CTU，每处理完4个任务（或不满4个的最后几个），会释放一个CTU（在下面处理）
                                    if (i % 4 == 0 && ctuStack.Count > 0)
                                    {
                                        // 每开始一组（4个）任务，取出一个CTU
                                        currentCTU = ctuStack.Pop();
                                    }

                                    if (currentCTU != null && !string.IsNullOrEmpty(currentCTU.ctu))
                                    {
                                        List<rackcellinfo> rss = new List<rackcellinfo>();
                                        taskItem.Rci0.occupy = 1; rss.Add(taskItem.Rci0);
                                        taskItem.Rci1.occupy = 1; rss.Add(taskItem.Rci1);
                                        CallOther.Instance.UpdateRackCellList(rss);

                                        // 创建任务
                                        bool boo = await CallOther.Instance.CreateTasksNew(
                                            taskItem.Rci0,
                                            taskItem.Rci1,
                                            wi.TaskId,
                                            "RackToRackTransfer",
                                            taskItem.Brc,
                                            currentCTU.ctu); // 假设currentCTU不为null

                                        // 如果是当前组的最后一个任务（或最后一个任务），则释放当前CTU
                                        if (i % 4 == 3 || i == taskItems.Count - 1)
                                        {
                                            currentCTU.flag = "N";
                                            new CtuInfoSqlBll().UpdateCtuInfo(currentCTU);
                                            // 注意：这里不需要再将currentCTU放回，因为已经使用完毕
                                        }
                                    }
                                    else
                                    {
                                        List<rackcellinfo> rss = new List<rackcellinfo>();
                                        taskItem.Rci0.occupy = 1; rss.Add(taskItem.Rci0);
                                        taskItem.Rci1.occupy = 1; rss.Add(taskItem.Rci1);
                                        CallOther.Instance.UpdateRackCellList(rss);
                                        // 任务进队列
                                        await new TaskQueuesSqlBll().AddTaskQueues(new taskqueues
                                        {
                                            taskcode = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                                            tasktype = "FACTUPufAde",
                                            usercallcodepath = JsonConvert.SerializeObject(new List<PositionCodePathNew>()),
                                            startpoint = taskItem.Rci0.usercallcode,
                                            endpoint = taskItem.Rci1.usercallcode,
                                            cfd = "Tally",
                                            carriercode = taskItem.Brc.box,
                                            ittaskcode = wi.TaskId,
                                            ittasktype = "RackToRackTransfer",
                                            flag = "N",
                                            priority = 1,
                                            starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                                        });
                                    }
                                }
                            }
                            catch (Exception e)
                            {

                            }
                            finally
                            {
                                rtwbin.Flag = true;
                                rtwbin.Message = "理货任务生成成功";
                            }
                        }
                        else
                        {
                            rtwbin.Flag = false;
                            rtwbin.Message = $"理货任务生成失败, 其中仓位{string.Join(",", rcisss.Select(o => o.rackcell).ToList())}不可用";
                        }

                        sif.responsecontent = JsonConvert.SerializeObject(rtwbin); sif.result = "成功";
                        return Json(rtwbin);
                    #endregion

                    case TaskType.AGVCycleCount:                    // 通知森林系统产生盘点任务并盘点
                        ResponseToWMS rtwcyc = new ResponseToWMS();
                        string[] sss = JsonConvert.DeserializeObject<string[]>(wi.Data.ToString());
                        foreach (var i1 in sss)
                        {
                            string fin = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rack = i1 }).Select(o => o.usercallcode).FirstOrDefault();
                            //呼叫盘点任务
                        }

                        rtwcyc.Flag = true;
                        rtwcyc.Message = "产生盘点任务成功";
                        sif.responsecontent = JsonConvert.SerializeObject(rtwcyc); sif.result = "成功";
                        return Json(rtwcyc);
                    case TaskType.AGVGI:                            // 产生手动出库任务,并通知森林系统出到指定工作台
                    case TaskType.AGVTicketGI:                            // 产生手动《单据》出库任务,并通知森林系统出到指定工作台
                        ResponseToWMS rtwgi = new ResponseToWMS();
                        //RespoonseToWMSExtra rtwextra = new RespoonseToWMSExtra();
                        List<string> racks = new List<string>();
                        if (wi.Data == null)
                        {
                            rtwgi.Flag = false;
                            rtwgi.Message = $"手动出库任务失败: 所传Data为空";

                            sif.responsecontent = JsonConvert.SerializeObject(rtwgi); sif.result = "失败";
                            break;
                        }
                        try
                        {

                            List<AGVGIInfo> agi = JsonConvert.DeserializeObject<List<AGVGIInfo>>(wi.Data.ToString());
                            var rackGroups = agi
                                .GroupBy(w => w.Rack) // 按Rack分组
                                .Select(g => new
                                {
                                    rack = g.Key,
                                    rackcellcount = g.Select(w => w.RackCell).Distinct().Count(),
                                    rackcells = g.Select(w => w.RackCell).Distinct().ToList(),
                                    usns = g.Select(w => w.USN).ToList()
                                });

                            //存入手动作业区任务判定表
                            outboundsingletask obst = new outboundsingletask();
                            obst.ittaskcode = wi.TaskId;
                            obst.carriercodes = string.Empty;
                            obst.sendarms = "";
                            obst.tlist = String.Join(",", agi.Select(o => o.USN));
                            obst.count = agi.Count();
                            obst.tlistlog = "";
                            List<outboundreturn> orList = new List<outboundreturn>();
                            foreach (var i1 in rackGroups)
                            {
                                //1个rack里有两个以上的rackcell, 搬运AGV
                                if (i1.rackcellcount > 2)
                                {
                                    #region 出库回库判定表
                                    outboundreturn or = new outboundreturn
                                    {
                                        carriertype = "rack",
                                        carriercode = i1.rack,
                                        isok = "N",
                                        tlist = string.Join(",", i1.usns),
                                        count = i1.usns.Count(),
                                        tlistlog = "",
                                        isdone = "N",
                                        ittaskcode = wi.TaskId
                                    };
                                    orList.Add(or);
                                    #endregion

                                    //手动作业区卡任务判定表
                                    if (!string.IsNullOrEmpty(obst.carriercodes)) obst.carriercodes += ",";
                                    obst.carriercodes += i1.rack;

                                    //rtwextra.MoveBy = "AGV"; rtwextra.Rack = new List<string>();
                                    sysoperationlog log = new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "构建AGV任务", operatingtime = DateTime.UtcNow };
                                    //AGV
                                    pointinfo pi0 = new PointSqlBll().QueryPointExp(new pointinfo { rack = i1.rack }).FirstOrDefault();
                                    pointinfo pi1 = new PointSqlBll().QueryPointExp(new pointinfo { area = wi.WorkStation, occupy = 2, status = 2 }).FirstOrDefault();
                                    //string fin = pi.usercallcode;
                                    if (pi0 == null)
                                    {
                                        rtwgi.Flag = false;
                                        rtwgi.Message = $"{i1.rack}手动出库任务触发失败：没有找到货架{i1.rack}绑定的AGV地码点位";
                                        log.operationlog = $"{i1.rack}手动出库任务触发失败：没有找到货架{i1.rack}绑定的AGV地码点位";
                                        log.result = "失败";
                                    }
                                    else if (pi1 != null)
                                    {
                                        //Dictionary<string, object> dic = new Dictionary<string, object>(); dic.Add("occupy", 1); int j = new PointSqlBll().UpdatePointObj(dic, "usercallcode", pi1.usercallcode);
                                        pi1.occupy = 1; new PointSqlBll().UpdatePoint(pi1);
                                        AGVRequestEntity are = new AGVRequestEntity();
                                        are.taskType = "MOVEAGV";
                                        are.targetRoute = new List<PositionCodePathNew>();
                                        PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "SITE", code = pi0.usercallcode };
                                        PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "SITE", code = pi1.usercallcode };
                                        are.targetRoute.Add(pcpn0);
                                        are.targetRoute.Add(pcpn1);
                                        are.extra = new Model.Extra();
                                        are.extra.carrierInfo = new List<CarrierInfo>();
                                        CarrierInfo ci = new CarrierInfo { carrierCode = i1.rack };
                                        are.extra.carrierInfo.Add(ci);
                                        AGVResEntity res = await new RCSBll().CreateTaskNew(are);

                                        TaskCode tc = new TaskCode { };
                                        tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                                        if (res.errorCode == "0")
                                        {
                                            rtwgi.Flag = true;
                                            rtwgi.Message = $"{i1.rack}手动出库任务触发成功：AGV任务编号:{res.data.ToString()}";
                                            log.operationlog = $"货架{i1.rack}: 从{pcpn0.code}搬运到{pcpn1.code},任务单号为:{tc.robotTaskCode}";
                                            log.result = "成功";
                                            await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = wi.TaskId, ittasktype = wi.TaskType.ToString(), tasktype = are.taskType, startpoint = pi0.usercallcode, endpoint = pi1.usercallcode, isreturn = "Y", taskstatus = "任务已创建", isdone = "未完成", carriertype = "rack", carriercode = i1.rack, starttime = DateTime.UtcNow });
                                            racks.Add(i1.rack);
                                            //rtwextra.Rack.Add(i1.rack);
                                        }
                                        else
                                        {
                                            rtwgi.Flag = false;
                                            rtwgi.Message = $"{i1.rack}手动出库任务触发失败：在工作台{wi.WorkStation}的任务, {res.message}";
                                            log.operationlog = $"{i1.rack}手动出库任务触发失败：在工作台{wi.WorkStation}的任务, {res.message}";
                                            log.result = "失败";
                                            Dictionary<string, object> d = new Dictionary<string, object>(); d.Add("occupy", 2); new PointSqlBll().UpdatePointObj(d, "usercallcode", pi1.usercallcode);
                                        }
                                    }
                                    else
                                    {
                                        rtwgi.Flag = false;
                                        rtwgi.Message = $"{i1.rack}手动出库任务触发失败：没有找到Area为{wi.WorkStation}的工作站点";
                                        log.operationlog = $"{i1.rack}手动出库任务触发失败：没有找到Area为{wi.WorkStation}的工作站点";
                                        log.result = "失败";
                                    }
                                    await new SysOperationLogBll().AddOperationLog(log);
                                }
                                else
                                {
                                    try
                                    {
                                        foreach (var i2 in i1.rackcells)
                                        {
                                            string ini = i2;// i1.rackcells.FirstOrDefault();
                                            rackcellinfo rci0 = rciList.Where(o => o.rackcell == i2).FirstOrDefault();
                                            rackcellinfo rci = rciList.Where(o => o.area == wi.WorkStation && o.status == 2 && o.occupy == 2).FirstOrDefault();

                                            //如果起点区域和终点区域相同，则认为已经到了目的点位，跳过此任务搬运
                                            if (rci0.area == wi.WorkStation)
                                            {
                                                rtwgi.Flag = true;
                                                rtwgi.Message = $"CTU: {i2} 手动出库任务无需触发，已在目标区域";
                                            }
                                            else if (!rci0.area.Contains("LCS"))
                                            {
                                                rtwgi.Flag = false;
                                                rtwgi.Message = $"CTU: {i2} 手动出库任务触发失败，目标不在库区: {rci0.area}";
                                                break;
                                            }
                                            else if (rci == null)
                                            {
                                                boxrackcell brc = brcList.Where(o => o.rackcell == i2).FirstOrDefault();
                                                //任务进队列，点位以任务占用，以免被其他任务叫走了。
                                                rci0.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci0);
                                                await new TaskQueuesSqlBll().AddTaskQueues(new taskqueues
                                                {
                                                    taskcode = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                                                    tasktype = "FACTUPufAde",
                                                    startpoint = rci0.usercallcode,
                                                    endpoint = "",
                                                    cfd = "NewCtuTask_Out",
                                                    line = wi.WorkStation,
                                                    carriercode = brc.box,
                                                    ittaskcode = wi.TaskId,
                                                    ittasktype = "AGVTicketGI",
                                                    flag = "N",
                                                    priority = 1,
                                                    starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                                                });

                                                rtwgi.Flag = true;//是true还是false，还需讨论，目前按true走
                                                rtwgi.Message = $"{i2}手动出库任务触发失败：没有找到Area-device为{wi.WorkStation}的空闲且安全的工作站点, 已添加到任务队列";
                                                break;
                                            }
                                            else
                                            {
                                                //占用起点、终点位
                                                List<rackcellinfo> rss = new List<rackcellinfo>();
                                                rci0.occupy = 1; rss.Add(rci0);
                                                rci.occupy = 1; rss.Add(rci);
                                                new RackCellSqlBll().UpdateRackCellList(rss);

                                                ////占用终点位
                                                //rci.occupy = 1;
                                                //int i = new RackCellSqlBll().UpdateRackCell(rci);

                                                boxrackcell brc = brcList.Where(o => o.rackcell == i2).FirstOrDefault();
                                                boxrackcell brc1 = brcList.Where(o => o.rackcell == rci.rackcell).FirstOrDefault();

                                                outboundreturn or = new outboundreturn
                                                {
                                                    carriertype = "box",
                                                    carriercode = brc.box,
                                                    isok = "N",
                                                    tlist = string.Join(",", i1.usns.Concat(bcuList.Where(o => o.box == brc.box).Select(o => o.usn).ToList()).ToList()),
                                                    count = i1.usns.Count(),
                                                    tlistlog = "",
                                                    isdone = "N",
                                                    ittaskcode = wi.TaskId
                                                };
                                                orList.Add(or);
                                                if (!string.IsNullOrEmpty(obst.carriercodes)) obst.carriercodes += ",";
                                                obst.carriercodes += brc.box;

                                                //触发CTU任务
                                                //await CallOther.Instance.CreateSingleTasks(rci0, rci, "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), brc.box, rci.rackcell + "对应的box", brc, "MOVE_CTU1", "Y");
                                                //await CallOther.Instance.CreatePairedTasks(rci0, rci, "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), "AGVTicketGI", brc.box, brc1.box, brc, "FACTUPufAde");


                                                //if (string.IsNullOrEmpty(ctu) || ctui == 4)
                                                //{
                                                //任务进队列，点位以任务占用，以免被其他任务叫走了。
                                                rci0.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci0);
                                                await new TaskQueuesSqlBll().AddTaskQueues(new taskqueues
                                                {
                                                    taskcode = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                                                    tasktype = "FACTUPufAde",
                                                    startpoint = rci0.usercallcode,
                                                    endpoint = rci.usercallcode,
                                                    cfd = "NewCtuTask_Out",
                                                    line = wi.WorkStation,
                                                    carriercode = brc.box,
                                                    ittaskcode = wi.TaskId,
                                                    ittasktype = "AGVTicketGI",
                                                    flag = "N",
                                                    priority = 1,
                                                    starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                                                });
                                                await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库任务", operating = "出库任务触发", operationlog = $"{i2}手动出库任务已添加到任务队列", result = "成功", operatingtime = DateTime.UtcNow });

                                                rtwgi.Message = $"{i2}手动出库任务已添加到任务队列";
                                                //}
                                                //else
                                                //{
                                                //    bool boo = await CallOther.Instance.CreateTasksNew(rci0, rci, "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), "AGVTicketGI", brc, ctu);
                                                //    if (boo)
                                                //    {
                                                //        ctui++;
                                                //    }
                                                //    //if (ctui == 4) break;
                                                //}

                                                rtwgi.Flag = true;
                                                //rtwgi.Message = $"CTU: {i2} 手动出库任务触发成功";
                                            }
                                        }
                                    }
                                    catch (Exception e)
                                    {
                                        await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                                        rtwgi.Flag = false;
                                        rtwgi.Message = $"CTU{i1.rack}手动出库任务失败: {e.Message}";
                                    }
                                }
                            }



                            if (wi.WorkStation == "ManualPackingAndTicket")
                            {
                                await new OutboundSingleTaskSqlBll().AddOutboundSingleTask(obst);

                                #region 出库任务回库判定-信息准备
                                await new OutboundReturnSqlBll().AddOutboundReturnList(orList);
                                #endregion
                            }
                        }
                        catch (Exception e)
                        {
                            await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                            rtwgi.Flag = false;
                            rtwgi.Message = $"任务失败: {e.Message}";
                            //rtwgi.Result = racks;
                        }
                        rtwgi.Result = racks;
                        sif.responsecontent = JsonConvert.SerializeObject(rtwgi); sif.result = "成功";
                        return Json(rtwgi);
                    case TaskType.AGVCycleCountGI:
                        #region 产生手动《盘点》出库任务,并通知森林系统出到指定工作台
                        //ResponseToWMS rtwgi = new ResponseToWMS();
                        ////RespoonseToWMSExtra rtwextra = new RespoonseToWMSExtra();
                        //List<string> racks = new List<string>();
                        //if (wi.Data == null)
                        //{
                        //    rtwgi.Flag = false;
                        //    rtwgi.Message = $"手动出库任务失败: 所传Data为空";

                        //    sif.responsecontent = JsonConvert.SerializeObject(rtwgi); sif.result = "失败";
                        //    break;
                        //}
                        //try
                        //{
                        //    List<AGVGIInfo> agi = JsonConvert.DeserializeObject<List<AGVGIInfo>>(wi.Data.ToString());
                        //    var rackGroups = agi
                        //        .GroupBy(w => w.Rack) // 按Rack分组
                        //        .Select(g => new
                        //        {
                        //            rack = g.Key,
                        //            rackcellcount = g.Select(w => w.RackCell).Distinct().Count(),
                        //            rackcells = g.Select(w => w.RackCell).Distinct().ToList()
                        //        });
                        //    foreach (var i1 in rackGroups)
                        //    {
                        //        //1个rack里有两个以上的rackcell, 搬运AGV
                        //        if (i1.rackcellcount >= 7)
                        //        {
                        //            //rtwextra.MoveBy = "AGV"; rtwextra.Rack = new List<string>();
                        //            sysoperationlog log = new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "构建AGV任务", operatingtime = DateTime.UtcNow };
                        //            //AGV
                        //            pointinfo pi0 = new PointSqlBll().QueryPointExp(new pointinfo { rack = i1.rack }).FirstOrDefault();
                        //            pointinfo pi1 = new PointSqlBll().QueryPointExp(new pointinfo { area = wi.WorkStation }).FirstOrDefault();
                        //            //string fin = pi.usercallcode;
                        //            if (pi0 == null)
                        //            {
                        //                rtwgi.Flag = false;
                        //                rtwgi.Message = $"{i1.rack}手动出库任务触发失败：没有找到货架{i1.rack}绑定的AGV地码点位";
                        //                log.operationlog = $"{i1.rack}手动出库任务触发失败：没有找到货架{i1.rack}绑定的AGV地码点位";
                        //                log.result = "失败";
                        //            }
                        //            else if (pi1 != null)
                        //            {
                        //                Dictionary<string, object> dic = new Dictionary<string, object>(); dic.Add("occupy", 1); int j = new PointSqlBll().UpdatePointObj(dic, "usercallcode", pi1.usercallcode);
                        //                AGVRequestEntity are = new AGVRequestEntity();
                        //                are.taskType = "MOVEAGV";
                        //                are.targetRoute = new List<PositionCodePathNew>();
                        //                PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "SITE", code = pi0.usercallcode };
                        //                PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "SITE", code = pi1.usercallcode };
                        //                are.targetRoute.Add(pcpn0);
                        //                are.targetRoute.Add(pcpn1);
                        //                are.extra = new Model.Extra();
                        //                are.extra.carrierInfo = new List<CarrierInfo>();
                        //                CarrierInfo ci = new CarrierInfo { carrierCode = i1.rack };
                        //                are.extra.carrierInfo.Add(ci);
                        //                AGVResEntity res = await new RCSBll().CreateTaskNew(are);


                        //                TaskCode tc = new TaskCode { };
                        //                tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                        //                if (res.errorCode == "0")
                        //                {
                        //                    rtwgi.Flag = true;
                        //                    rtwgi.Message = $"{i1.rack}手动出库任务触发成功：AGV任务编号:{res.data.ToString()}";
                        //                    log.operationlog = $"货架{i1.rack}: 从{pcpn0.code}搬运到{pcpn1.code},任务单号为:{tc.robotTaskCode}";
                        //                    log.result = "成功";
                        //                    await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = wi.TaskId, ittasktype = wi.TaskType.ToString(), tasktype = are.taskType, startpoint = pi0.usercallcode, endpoint = pi1.usercallcode, isreturn = "Y", taskstatus = "任务已创建", isdone = "未完成", carriertype = "rack", carriercode = i1.rack, starttime = DateTime.UtcNow });
                        //                    racks.Add(i1.rack);
                        //                    //rtwextra.Rack.Add(i1.rack);
                        //                }
                        //                else
                        //                {
                        //                    rtwgi.Flag = false;
                        //                    rtwgi.Message = $"{i1.rack}手动出库任务触发失败：在工作台{wi.WorkStation}的任务, {res.message}";
                        //                    log.operationlog = $"{i1.rack}手动出库任务触发失败：在工作台{wi.WorkStation}的任务, {res.message}";
                        //                    log.result = "失败";
                        //                    Dictionary<string, object> d = new Dictionary<string, object>(); d.Add("occupy", 2); new PointSqlBll().UpdatePointObj(d, "usercallcode", pi1.usercallcode);
                        //                }
                        //            }
                        //            else
                        //            {
                        //                rtwgi.Flag = false;
                        //                rtwgi.Message = $"{i1.rack}手动出库任务触发失败：没有找到Area为{wi.WorkStation}的工作站点";
                        //                log.operationlog = $"{i1.rack}手动出库任务触发失败：没有找到Area为{wi.WorkStation}的工作站点";
                        //                log.result = "失败";
                        //            }
                        //            await new SysOperationLogBll().AddOperationLog(log);
                        //        }
                        //        else
                        //        {
                        //            //if (rtwextra.MoveBy != "AGV")
                        //            //{
                        //            //    rtwextra.MoveBy = "CTU";
                        //            //}
                        //            //CTU
                        //            try
                        //            {
                        //                foreach (var i2 in i1.rackcells)
                        //                {
                        //                    string ini = i2;// i1.rackcells.FirstOrDefault();
                        //                    rackcellinfo rci0 = rciList.Where(o => o.rackcell == i2).FirstOrDefault();
                        //                    rackcellinfo rci = rciList.Where(o => o.area == wi.WorkStation && o.status == 2 && o.occupy == 2).FirstOrDefault();
                        //                    //占用终点位
                        //                    rci.occupy = 1;
                        //                    int i = new RackCellSqlBll().UpdateRackCell(rci);
                        //                    boxrackcell brc = brcList.Where(o => o.rackcell == i2).FirstOrDefault();
                        //                    boxrackcell brc1 = brcList.Where(o => o.rackcell == rci.rackcell).FirstOrDefault();
                        //                    //触发CTU任务
                        //                    //await CallOther.Instance.CreateSingleTasks(rci0, rci, "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), brc.box, rci.rackcell + "对应的box", brc, "MOVE_CTU1", "Y");
                        //                    await CallOther.Instance.CreatePairedTasks(rci0, rci, "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), "AGVTicketGI", brc.box, brc1.box, brc);

                        //                    rtwgi.Flag = true;
                        //                    rtwgi.Message = $"CTU: {i2} 手动出库任务触发成功";
                        //                }
                        //            }
                        //            catch (Exception e)
                        //            {
                        //                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                        //                rtwgi.Flag = false;
                        //                rtwgi.Message = $"CTU{i1.rack}手动出库任务失败: {e.Message}";
                        //            }
                        //        }
                        //    }
                        //}
                        //catch (Exception e)
                        //{
                        //    await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                        //    rtwgi.Flag = false;
                        //    rtwgi.Message = $"任务失败: {e.Message}";
                        //    //rtwgi.Result = racks;
                        //}
                        //rtwgi.Result = racks;
                        //sif.responsecontent = JsonConvert.SerializeObject(rtwgi); sif.result = "成功";
                        //return Json(rtwgi);
                        #endregion
                        break;

                    case TaskType.ChangeRackArea:
                    case TaskType.AGVChangeRackArea:
                        ResponseToWMS rtwcra = new ResponseToWMS();
                        if (wi.Data == null)
                        {
                            rtwcra.Flag = false;
                            rtwcra.Message = $"货架转区域任务失败: 所传Data为空";

                            sif.responsecontent = JsonConvert.SerializeObject(rtwcra); sif.result = "失败";
                            break;
                        }
                        try
                        {
                            //ChangeRackAreaInfo cra = JsonConvert.DeserializeObject<ChangeRackAreaInfo>(wi.Data.ToString());
                            //pointinfo pi = new PointSqlBll().QueryPointExp(new pointinfo { rack = cra.Rack }).FirstOrDefault();
                            //if (pi != null)
                            //{
                            //    if (pi.area == cra.FromArea)
                            //    {
                            //        pi.area = cra.ToArea;
                            //        new PointSqlBll().UpdatePoint(pi);

                            //        List<rackcellinfo> rciss = new List<rackcellinfo>();
                            //        List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rack = cra.Rack });
                            //        foreach (var rci in rcis)
                            //        {
                            //            rci.area = cra.ToArea;
                            //            rciss.Add(rci);
                            //        }
                            //        new RackCellSqlBll().UpdateRackCellList(rciss);
                            //        rtwcra.Flag = true;
                            //        rtwcra.Message = $"货架区域变更成功";
                            //    }
                            //    else
                            //    {
                            //        rtwcra.Flag = false;
                            //        rtwcra.Message = $"货架区域不在指定位置";
                            //    }
                            //}
                            //else
                            //{
                            //    rtwcra.Flag = false;
                            //    rtwcra.Message = $"货架上有任务";
                            //}

                            List<ChangeRackAreaInfo> cras = JsonConvert.DeserializeObject<List<ChangeRackAreaInfo>>(wi.Data.ToString());
                            foreach (var cra in cras)
                            {
                                pointinfo pi = new PointSqlBll().QueryPointExp(new pointinfo { rack = cra.Rack }).FirstOrDefault();
                                if (pi != null)
                                {
                                    if (pi.area == cra.FromArea)
                                    {
                                        pi.area = cra.ToArea;
                                        new PointSqlBll().UpdatePoint(pi);

                                        List<rackcellinfo> rciss = new List<rackcellinfo>();
                                        List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rack = cra.Rack });
                                        foreach (var rci in rcis)
                                        {
                                            rci.area = cra.ToArea;
                                            rciss.Add(rci);
                                        }
                                        new RackCellSqlBll().UpdateRackCellList(rciss);
                                        rtwcra.Flag = true;
                                        rtwcra.Message = $"货架区域变更成功";
                                    }
                                    else
                                    {
                                        rtwcra.Flag = false;
                                        rtwcra.Message = $"货架区域不在指定位置";
                                    }
                                }
                                else
                                {
                                    rtwcra.Flag = false;
                                    rtwcra.Message = $"货架上有任务";
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                            rtwcra.Flag = false;
                            rtwcra.Message = $"任务失败: {e.Message}";
                        }
                        sif.responsecontent = JsonConvert.SerializeObject(rtwcra); sif.result = "成功";
                        return Json(rtwcra);

                    default:                                        // 其他
                        break;
                }
                var jsonstr = JsonConvert.SerializeObject(wi);
                if (wi != null)
                {
                    Result = "Y";
                    Message = "执行成功";
                }
                else
                {
                    Result = "N";
                    Message = "执行失败";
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
                Result = Result,
                Message = Message
            }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// 获取任务是由AGV搬运还是CTU搬运的
        /// AGV搬运则WMS需锁货架Rack
        /// CTU搬运则WMS需锁料框Box
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> GetAGVData()
        {
            string IP = GetCallerIP();

            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();
            string Result = string.Empty; string Message = string.Empty;

            sysinterface sif = new sysinterface(); sif.operationip = IP; sif.caller = "WMS"; sif.provider = "Forest"; sif.interfacename = "GetAGVData"; sif.methodparameters = data; sif.starttime = DateTime.UtcNow;
            var sw = new Stopwatch();
            sw.Start();

            AGVorCTUres aoc = new AGVorCTUres();
            aoc.DataType = "MoveType";
            MoveTypeRes mtr = new MoveTypeRes();
            List<string> rackList = new List<string>(), boxList = new List<string>();
            try
            {
                AGVorCTUreq aocr = JsonConvert.DeserializeObject<AGVorCTUreq>(data.ToString());
                foreach (var item in aocr.Condition)
                {
                    if (item.Box.Count() > 1)
                    //if (item.Box.Count() > 0)
                    {
                        mtr.Plant = item.Plant;
                        rackList.Add(item.Rack);
                    }
                    else
                    {
                        mtr.Plant = item.Plant;
                        foreach (var i1 in item.Box)
                        {
                            boxList.Add(i1);
                        }
                    }
                }
                mtr.RackMoveByAGV = rackList.ToArray();
                mtr.BoxMoveByCTU = boxList.ToArray();
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            }
            finally
            {
                sw.Stop();
                sif.timeconsuming = sw.ElapsedMilliseconds.ToString();
                aoc.Data = mtr;
                sif.responsecontent = JsonConvert.SerializeObject(aoc); sif.result = "成功";
                await new SysInterfaceBll().AddInterface(sif);
            }

            return Json(aoc);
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



    // 定义TaskItem辅助类
    class TaskItem
    {
        public ByBoxTally Bbt { get; set; }
        public rackcellinfo Rci0 { get; set; }
        public rackcellinfo Rci1 { get; set; }
        public boxrackcell Brc { get; set; }
    }
    public class ByBoxTally
    {
        public string Box { get; set; }
        public string FromRack { get; set; }
        public string FromRackCell { get; set; }
        public string ToRack { get; set; }
        public string ToRackCell { get; set; }
    }

    #region 对WMS发送的消息进行解析与响应
    /// <summary>
    /// WMS发送的消息
    /// </summary>
    public class WmsInfo
    {
        /// <summary>
        /// 厂别
        /// </summary>
        public string Plant { get; set; }
        /// <summary>
        /// 注意AGVGroup、CommandType和TaskType
        /// </summary>
        public string AGVGroup { get; set; }
        /// <summary>
        /// 任务指令
        /// AGVCarryIn      -- 入库
        /// AGVCarryOut     -- 出库
        /// </summary>
        public CommandType CommandType { get; set; }
        /// <summary>
        /// 任务类型
        /// AGVBinInit              -- 通知森林系统货架初始化
        /// AGVBinDeInit            -- 删除没有库存的货架
        /// AGVEmptyRack            -- 叫出空货架
        /// AGVScan                 -- 通知森林系统把摆放好的货架拉到扫描区
        /// AGVMove                 -- 通知森林系统拉走货架,机台到指定区域
        ///                             -- > 1. 手动入库时,重新绑定 USN 和单据的关系,WMS 主动通知森林系统回库区
        ///                             -- > 2. 手动入库时,判断需要理货,主动通知森林系统拉到理货区去理货
        /// AGVBinToBinTransfer     -- 通知森林系统产生理货任务
        ///                             -- > 1. 码垛区、OOB 机台、手动入库前的理货(释放料框)
        ///                             -- > 2. JOB 触发的理货(释放货架)
        /// AGVCycleCount           -- 通知森林系统产生盘点任务并盘点
        /// 
        /// AGVGI                   -- 产生手动出库任务,并通知森林系统出到指定工作台
        /// 
        /// </summary>
        public TaskType TaskType { get; set; }
        /// <summary>
        /// 任务id
        /// </summary>
        public string TaskId { get; set; }
        public string UserId { get; set; }
        /// <summary>
        /// 工作站
        /// </summary>
        public string WorkStation { get; set; }
        /// <summary>
        /// 额外数据
        /// </summary>
        public object Data { get; set; }
    }
    /// <summary>
    /// 反馈WMS的数据
    /// </summary>
    public class ResponseToWMS
    {
        /// <summary>
        /// 是否成功(包含部分成功部分失败回true)
        /// </summary>
        public bool Flag;
        /// <summary>
        /// 对Flag作进一步文字说明
        /// </summary>
        public string Message;
        /// <summary>
        /// 返回具体数据
        /// </summary>
        public object Result;
    }
    public class RespoonseToWMSExtra
    {
        /// <summary>
        /// AGV/CTU
        /// </summary>
        public string MoveBy { get; set; }
        /// <summary>
        /// AGV搬运的Rack
        /// </summary>
        public List<string> Rack { get; set; }
    }

    #region 当 TaskType = AGVBinInit 或 AGVBinDeInit 时
    #region [Request] 当 TaskType=AGVBinInit 或 AGVBinDeInit 时, 对Data的解析
    /// <summary>
    /// 当 TaskType=AGVBinInit 或 AGVBinDeInit 时, 对Data的解析
    /// </summary>
    public class AGVBinInitInfo
    {
        /// <summary>
        /// 区域
        /// </summary>
        public string Area { get; set; }
        /// <summary>
        /// 货架类型？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？
        /// </summary>
        public string RackType { get; set; }
        /// <summary>
        /// 货架编号
        /// </summary>
        public string Rack { get; set; }
    }
    #endregion

    #region [Response] 当 TaskType = AGVBinInit 时, Result 解析为 AGVBinInitResult
    /// <summary>
    /// 初始化返回的具体数据
    /// </summary>
    public class AGVBinInitResult
    {
        /// <summary>
        /// 区域
        /// </summary>
        public string Area { get; set; }
        /// <summary>
        /// 货架编号
        /// </summary>
        public string Rack { get; set; }
        /// <summary>
        /// 货架类型
        /// </summary>
        public string RackType { get; set; }
        /// <summary>
        /// 货架详情
        /// </summary>
        public List<RackDetailInfo> RackDetail { get; set; }
    }
    /// <summary>
    /// 货架详情
    /// </summary>
    public class RackDetailInfo
    {
        /// <summary>
        /// 多合一料框时MultiPack值为true, 普通料框为false
        /// </summary>
        public bool MultiPack { get; set; }
        /// <summary>
        /// 货架仓位
        /// </summary>
        public string RackCell { get; set; }
        /// <summary>
        /// 料框编号
        /// </summary>
        public string Box { get; set; }
        /// <summary>
        /// 料框储位。多合一时, 应该只有一个
        /// </summary>
        public string[] BoxCells { get; set; }
    }
    #endregion

    #region [Response] 当 TaskType = AGVBinDeInit 时, Result 解析为 AGVBinDeInitResult
    public class AGVBinDeInitResult
    {
        /// <summary>
        /// 删除成功的部分
        /// "OK": ["900001", "..."]
        /// </summary>
        public string[] OK { get; set; }
        /// <summary>
        /// 删除失败的部分
        /// "NG": ["900002", "..."]
        /// </summary>
        public string[] NG { get; set; }
    }
    #endregion
    #endregion

    #region 当 TaskType = AGVEmptyRack 时
    #region [Request] 当 TaskType = AGVEmptyRack 时, Data 解析为 AGVEmptyInfo
    /// <summary>
    /// 当 TaskType=AGVEmptyRack 时, Data 解析为 AGVEmptyInfo
    /// </summary>
    public class AGVEmptyInfo
    {
        /// <summary>
        /// (叫出空货架)多合一料框时MultiPack值为true, 普通料框为false
        /// </summary>
        public bool MultiPack { get; set; }
        /// <summary>
        /// 货架编号
        /// </summary>
        public string[] Rack { get; set; }
    }
    #endregion

    #region [Response] 当 TaskType = AGVEmptyRack 时, Result 解析为 {}
    #endregion
    #endregion

    #region 当 TaskType=AGVScan 或 AGVBinToBinTransfer 或 AGVCycleCount 时
    #region [Request] 当 TaskType=AGVScan 或 AGVBinToBinTransfer 或 AGVCycleCount 时, Data 解析为 string[]
    /// <summary>
    /// 当 TaskType=AGVScan 或 AGVBinToBinTransfer 或 AGVCycleCount 时, Data 解析为 string[]
    /// </summary>
    public class AGVScanInfo { }
    #endregion

    #region [Response] 当 TaskType=AGVScan 或 AGVBinToBinTransfer 或 AGVCycleCount 时, Result 解析为 {}
    #endregion
    #endregion

    #region 当 TaskType=AGVMove 时
    #region [Request] 当 TaskType=AGVMove 时, Data 解析为 List<AGVMoveInfo>
    /// <summary>
    /// 当 TaskType=AGVMove 时, 对Data的解析, Data 解析为 List<AGVMoveInfo>
    /// </summary>
    public class AGVMoveInfo
    {
        /// <summary>
        /// 区域
        /// 例如：TRANSFERTEMP  去理货区
        ///       LCS           去LCS库区
        /// </summary>
        public string Area { get; set; }
        /// <summary>
        /// 货架编号
        /// </summary>
        public string Rack { get; set; }
        /// <summary>
        /// 料框编号
        /// </summary>
        public string[] Box { get; set; }
    }
    #endregion

    #region [Response] 当 TaskType=AGVMove 时, Result 解析为 {}
    #endregion
    #endregion

    #region 当 TaskType=AGVGI 时
    #region [Request] 当 TaskType=AGVGI 时, Data 解析为 List<AGVGIInfo>
    /// <summary>
    /// 当 TaskType=AGVGI 时, Data 解析为 List<AGVGIInfo>
    /// </summary>
    public class AGVGIInfo
    {
        /// <summary>
        /// 多合一料框时MultiPack值为true, 普通料框为false
        /// </summary>
        public bool MultiPack { get; set; }
        /// <summary>
        /// 货架编号
        /// </summary>
        public string Rack { get; set; }
        /// <summary>
        /// 货架仓位
        /// </summary>
        public string RackCell { get; set; }
        /// <summary>
        /// 料框
        /// </summary>
        public string BOX { get; set; }
        /// <summary>
        /// 料框储位
        /// </summary>
        public string BoxCell { get; set; }
        /// <summary>
        /// 机台USN
        /// </summary>
        public string USN { get; set; }
        /// <summary>
        /// 卡通ID？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？
        /// </summary>
        public string CartonId { get; set; }
    }
    #endregion

    #region [Response] 当 TaskType=AGVGI 时, Result 解析为 {}
    #endregion
    #endregion

    public class ChangeRackAreaInfo
    {
        public string FromArea { get; set; }
        public string ToArea { get; set; }
        public string Rack { get; set; }
    }

    /// <summary>
    /// 任务指令 
    /// </summary>
    public enum CommandType
    {
        /// <summary>
        /// 0 搬运动作
        /// </summary>
        [Description("搬运")]
        AGVCarry = 0,
        /// <summary>
        /// 1 入库动作
        /// </summary>
        [Description("入库")]
        AGVCarryIn = 1,
        /// <summary>
        /// 2 出库动作
        /// </summary>
        [Description("出库")]
        AGVCarryOut = 2,
        /// <summary>
        /// 3 旋转动作
        /// </summary>
        [Description("旋转")]
        AGVRevolve = 3,
        /// <summary>
        /// 4 回库动作
        /// </summary>
        [Description("回库")]
        AGVBack = 4,
        /// <summary>
        /// 5 获取信息需求
        /// </summary>
        [Description("信息需求")]
        AGVRequirement = 5,
        /// <summary>
        /// 6 通知
        /// </summary>
        [Description("通知")]
        NONE = 6,
        /// <summary>
        /// 7 取消动作
        /// </summary>
        [Description("取消")]
        CANCEL = 7,
    }
    /// <summary>
    /// 任务类型, 按照场景, 获得IT指令后, 根据描述查找AGV模板
    /// </summary>
    public enum TaskType
    {
        /// <summary>
        /// 0 AGV默认Type
        /// </summary>
        [Description("AGV默认Type")]
        AGV = 0,
        /// <summary>
        /// 1 货架初始化入库
        /// </summary>
        [Description("货架初始化入库")]
        AGVBinInit = 1,
        /// <summary>
        /// 2 删除没有库存的货架
        /// </summary>
        [Description("删除没有库存的货架")]
        AGVBinDeInit = 2,
        /// <summary>
        /// 3 叫出空货架
        /// </summary>
        [Description("叫出空货架")]
        AGVEmptyRack = 3,
        /// <summary>
        /// 4 通知森林系统把摆放好的货架拉到扫描区
        /// </summary>
        [Description("通知森林系统把摆放好的货架拉到扫描区")]
        AGVScan = 4,
        /// <summary>
        /// 5 通知森林系统拉走货架,机台到指定区域
        ///       --> 1. 手动入库时,重新绑定 USN 和单据的关系,WMS 主动通知森林系统回库区
        ///       --> 2. 手动入库时,判断需要理货,主动通知森林系统拉到理货区去理货
        /// </summary>
        [Description("通知森林系统拉走货架,机台到指定区域")]
        AGVMove = 5,
        /// <summary>
        /// 6 通知森林系统产生理货任务
        ///       --> 1. 码垛区、OOB 机台、手动入库前的理货(释放料框)
        ///       --> 2. JOB 触发的理货(释放货架)
        /// </summary>
        [Description("通知森林系统产生理货任务")]
        AGVBinToBinTransfer = 6,
        AGVRackToRackTransfer = 16,
        /// <summary>
        /// 7 通知森林系统产生盘点任务并盘点
        /// </summary>
        [Description("通知森林系统产生盘点任务并盘点")]
        AGVCycleCount = 7,
        /// <summary>
        /// 8 产生手动出库任务,并通知森林系统出到指定工作台
        /// </summary>
        [Description("产生手动出库任务")]
        AGVGI = 8,
        /// <summary>
        /// 9.森林系统通知WMS分配货架
        /// </summary>
        AllocateRack = 9,
        /// <summary>
        /// 10 手动单据出库,并通知森林系统出到指定工作台(8的衍生版本)
        /// </summary>
        AGVTicketGI = 10,
        /// <summary>
        /// 11 手动盘点出库,并通知森林系统出到指定工作台(8的衍生版本)
        /// </summary>
        AGVCycleCountGI = 11,
        /// <summary>
        /// 12 出库后通知删除box内的usn, 释放boxcell
        /// </summary>
        AGVBoxRelease = 12,
        /// <summary>
        /// 13 出库后通知删除box内的usn, 释放boxcell, 并通知回库
        /// </summary>
        AGVBoxReleaseAndBack = 13,
        /// <summary>
        /// 14 WMS通知森林系统货架转区域
        /// </summary>
        AGVChangeRackArea = 14,
        ChangeRackArea = 15,
    }
    #endregion

    /// <summary>
    /// 上抛到WMS的数据
    /// </summary>
    public class ToWMSData
    {
        /// <summary>
        /// 注意AGVGroup、CommandType和TaskType
        /// </summary>
        public string AGVGroup { get; set; }
        /// <summary>
        /// 任务ID只包含料框, 一个料框产生一个任务ID
        /// </summary>
        public string TaskId { get; set; }
        /// <summary>
        /// 任务指令
        /// AGVCarryIn      -- 入库
        /// AGVCarryOut     -- 出库
        /// </summary>
        public string CommandType { get; set; }
        /// <summary>
        /// 任务类型
        /// AGVBinInit              -- 通知森林系统货架初始化
        /// AGVBinDeInit            -- 删除没有库存的货架
        /// AGVEmptyRack            -- 叫出空货架
        /// AGVScan                 -- 通知森林系统把摆放好的货架拉到扫描区
        /// AGVMove                 -- 通知森林系统拉走货架,机台到指定区域
        ///                             -- > 1. 手动入库时,重新绑定 USN 和单据的关系,WMS 主动通知森林系统回库区
        ///                             -- > 2. 手动入库时,判断需要理货,主动通知森林系统拉到理货区去理货
        /// AGVBinToBinTransfer     -- 通知森林系统产生理货任务
        ///                             -- > 1. 码垛区、OOB 机台、手动入库前的理货(释放料框)
        ///                             -- > 2. JOB 触发的理货(释放货架)
        /// AGVCycleCount           -- 通知森林系统产生盘点任务并盘点
        /// 
        /// AGVGI                   -- 产生手动出库任务,并通知森林系统出到指定工作台
        /// 
        /// </summary>
        public string TaskType { get; set; }
        /// <summary>
        /// 请求分配料框的具体传参
        /// </summary>
        public object data { get; set; }
    }
    /// <summary>
    /// 接收WMS的返回
    /// </summary>
    public class ToForestData
    {
        /// <summary>
        /// true or false
        /// </summary>
        public bool flag { get; set; }
        /// <summary>
        /// 对Flag的详细描述
        /// </summary>
        public string message { get; set; }
        /// <summary>
        /// 返回具体数据
        /// </summary>
        public object result { get; set; }
    }

    /// <summary>
    /// 请求WMS料框分配货架的具体参数
    /// </summary>
    public class AllocationBox
    {
        /// <summary>
        /// 是否属于PackingSlip
        /// 数据来源于SFCS给的PackingUsnInfo
        /// </summary>
        public bool PackingSlipFlag { get; set; }
        /// <summary>
        /// 厂别
        /// 数据来源于SFCS给的PackingUsnInfo
        /// </summary>
        public string Plant { get; set; }
        /// <summary>
        /// 区域, 比如:"CTN"
        /// 数据来源于SFCS给的PackingUsnInfo
        /// </summary>
        public string Area { get; set; }
        /// <summary>
        /// 仓库
        /// </summary>
        public string Warehouse { get; set; }
        /// <summary>
        /// 料框编号
        /// </summary>
        public string Box { get; set; }
        /// <summary>
        /// 料框储位
        /// 数据来源于SFCS给的PackingUsnInfo
        /// </summary>
        public string BoxCell { get; set; }
        /// <summary>
        /// USN
        /// </summary>
        public string USN { get; set; }
        /// <summary>
        /// USN扩展
        /// </summary>
        public object USNExtendInfos { get; set; }
    }
    /// <summary>
    /// 接收WMS对料框分配的货架
    /// </summary>
    public class ResultAllocationBox
    {
        /// <summary>
        /// 区域
        /// -LCSSpecial	LCS 特殊区
        /// -LCSPallet LCS 栈板区
        /// -LCSCarton LCS Carton区
        /// -ManualPacking 手动码板区
        /// -ManualOperation 手动作业区
        /// -ManualOperationMIT 手动作业暂存区, USN在工作台拿下来, 账会来到此区
        /// -AutoPacking 自动码板区
        /// -CTNPacking Carton打包区
        /// -AutoScan 自动扫描区
        /// -Tally   理货区
        /// </summary>
        public string Area { get; set; }
        /// <summary>
        /// 货架编号
        /// </summary>
        public string Rack { get; set; }
        /// <summary>
        /// 货架仓位
        /// </summary>
        public string[] RackCellScope { get; set; }
        /// <summary>
        /// 料框编号
        /// </summary>
        public string[] BOX { get; set; }
    }

    /// <summary>
    /// 入库完成后上抛WMS入账
    /// </summary>
    public class ConfirmStore
    {
        /// <summary>
        /// 厂别
        /// </summary>
        public string Plant { get; set; }
        /// <summary>
        /// 区域
        /// </summary>
        public string Area { get; set; }
        /// <summary>
        /// 是否多合一包装
        /// </summary>
        public bool MultiPack { get; set; }
        /// <summary>
        /// USN
        /// </summary>
        public string USN { get; set; }
        /// <summary>
        /// carton id
        /// </summary>
        public string CartonId { get; set; }
        /// <summary>
        /// 货架编号
        /// </summary>
        public string Rack { get; set; }
        /// <summary>
        /// 货架仓位
        /// </summary>
        public string RackCell { get; set; }
        /// <summary>
        /// 料框编号
        /// </summary>
        public string Box { get; set; }
        /// <summary>
        /// 料框储位
        /// </summary>
        public string BoxCell { get; set; }
    }

    public class ConfirmMoveRack
    {
        /// <summary>
        /// IT给的任务类型：AGVTicketGI、AGVCycleCountGI、Tally等
        /// </summary>
        public string MoveFor { get; set; }
        /// <summary>
        /// 是CTU搬运还是AGV搬运
        /// AGV需要锁货架，任务失败需要解锁
        /// </summary>
        public string MoveBy { get; set; }
        /// <summary>
        /// 分区
        /// </summary>
        public string Area { get; set; }
        /// <summary>
        /// 厂别
        /// </summary>
        public string Plant { get; set; }
        /// <summary>
        /// 是否多合一包装
        /// </summary>
        public bool MultiPack { get; set; }
        /// <summary>
        /// 货架编号
        /// </summary>
        public string Rack { get; set; }
        /// <summary>
        /// 货架仓位
        /// </summary>
        public string RackCell { get; set; }
        /// <summary>
        /// 料框编号
        /// </summary>
        public string Box { get; set; }
        /// <summary>
        /// 料框储位
        /// </summary>
        public string BoxCell { get; set; }
        /// <summary>
        /// 机台序列号
        /// </summary>
        public string USN { get; set; }
        /// <summary>
        /// CartonID
        /// </summary>
        public string CartonId { get; set; }
    }
    /// <summary>
    /// 接收WMS入账结果
    /// </summary>
    public class ResultConfirmStore
    {
        /// <summary>
        /// 入库过账成功的集合
        /// </summary>
        public string[] OK { get; set; }
        /// <summary>
        /// 入库失败的集合
        /// 重抛+通知site it
        /// </summary>
        public string[] NG { get; set; }
    }

    public class USN_BOX
    {
        public string usn { get; set; }
        public string box { get; set; }
    }

    /// <summary>
    /// 手动出库后, 释放料框储位并回库
    /// </summary>
    public class BoxReleaseAndBack
    {
        /// <summary>
        /// 已经出库的USN
        /// </summary>
        public string[] ReleaseUSN { get; set; }
        /// <summary>
        /// 需要回库的货架/料框信息
        /// </summary>
        public List<MoveBack> MoveBackData { get; set; }
    }
    public class MoveBack
    {
        /// <summary>
        /// 目标区域
        /// </summary>
        public string Area { get; set; }
        /// <summary>
        /// 当前货架
        /// </summary>
        public string CurrentRack { get; set; }
        /// <summary>
        /// 目标货架
        /// 若与当前货架相等, 就是整个货架回库, 从任务记录里抓
        /// </summary>
        public string TargetRack { get; set; }
        /// <summary>
        /// 涉及到的回库料框
        /// </summary>
        public string[] Box { get; set; }
        /// <summary>
        /// Closed料框的结果
        /// </summary>
        public string[] RackCellScope { get; set; }
    }


    public class AGVorCTUreq
    {
        /// <summary>
        /// MoveType
        /// 移动类型
        /// </summary>
        public string DataType { get; set; }
        /// <summary>
        /// 传入料框+货架
        /// </summary>
        public List<Condition> Condition { get; set; }
    }
    public class Condition
    {
        /// <summary>
        /// 厂别
        /// </summary>
        public string Plant { get; set; }
        /// <summary>
        /// 货架编号
        /// </summary>
        public string Rack { get; set; }
        /// <summary>
        /// 料框编号
        /// </summary>
        public string[] Box { get; set; }
    }

    public class AGVorCTUres
    {
        /// <summary>
        /// MoveType
        /// 移动类型
        /// </summary>
        public string DataType { get; set; }
        public object Data { get; set; }
    }
    public class MoveTypeRes
    {
        /// <summary>
        /// 厂别
        /// </summary>
        public string Plant { get; set; }
        /// <summary>
        /// 料框数组
        /// </summary>
        public string[] BoxMoveByCTU { get; set; }
        /// <summary>
        /// 货架数组
        /// </summary>
        public string[] RackMoveByAGV { get; set; }
    }
}