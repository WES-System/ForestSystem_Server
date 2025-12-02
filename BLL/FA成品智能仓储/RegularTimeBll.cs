using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Globalization;
using SqlSugar;
using System.Security.Principal;
using System.Security.Cryptography;

namespace BLL
{
    /// <summary>
    /// 定时
    /// </summary>
    public class RegularTimeBll
    {
        public static RegularTimeBll Instance = new RegularTimeBll();

        private static readonly SemaphoreSlim _car_semaphore = new SemaphoreSlim(1, 1); // 1 表示最大允许同时执行的线程数

        public void DingShiTask()
        {
            Task.Run(async () =>
            {
                //int count = 0;
                long aas = 0;
                while (true)
                {
                    Thread.Sleep(3 * 60 * 1000);//线程3min刷新读取

                    string functions = string.Empty;
                    try
                    {
                        await TimeoutCloseBox();
                        if (!string.IsNullOrEmpty(functions)) functions += ",";
                        functions += "TimeoutCloseBox";
                    }
                    catch (Exception e) { }

                    try
                    {
                        if (aas > 5000)
                        {
                            int sa = 0;
                            List<sysoperationlog> lo = new SysOperationLogBll().QueryOperationLogExp(new sysoperationlog { operationmodel = "定时器执行日志" }, ref sa, ref sa);
                            new SysOperationLogBll().DeleteOperationLogList(lo);
                            aas = 0;
                        }
                        else
                        {
                            await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "定时器执行日志", operating = "定时器执行日志", operationlog = $"定时执行Func:{functions}", result = "成功", operatingtime = DateTime.UtcNow });
                        }
                    }
                    catch (Exception e) { }
                }
            });
        }

        /// <summary>
        /// 出库定时 自动出库区二级缓存新逻辑：CTU任务先下发，AGV任务不以缓存点做触发
        /// 20250821-13:43 updat 
        /// 20250822-19:19 updat AutoPacking2
        /// 20250826-16:30 updat ManualPacking brack
        /// 20250902-16:11 updat AutoPacking
        /// 20250910-10:11 updat AutoPacking任务卡关
        /// 20250911-18:30 updat 出库CTU顶格满四发车
        /// 20250912-13:30 updat CTU任务优先发已经下发码板任务
        /// 20250917-13:30 updat 区域单车执行任务+双夹爪发送上位机
        /// 20250920-17:43 updat by区域停止启用
        /// 20251008-17:43 updat 分离呼叫任务与下发任务
        /// </summary>
        public void AutoPackingTask_New20251008()
        {
            Task.Run(() =>
            {
                long aas = 0;
                while (true)
                {
                    Thread.Sleep(6 * 1000);//线程6s刷新读取
                    try
                    {
                        List<setconfig> configs = new SetConfigSqlBll().QuerySetConfig();
                        if (configs == null || configs.Count <= 0) { continue; }
                        int WriteSQLRes = 0;
                        foreach (setconfig config in configs)//按照区域处理
                        {
                            try
                            {
                                if (config.isallstop || string.IsNullOrEmpty(config.outarea)) { continue; }
                                string area = config.outarea;

                                //码板点   获取区域为AutoPacking1的点位数据（重点观察货架搬运）
                                List<pointinfo> pisss = new PointSqlBll().QueryPointExp(new pointinfo { area = area });
                                //缓存点
                                List<pointinfo> pointAutoPackingBuffer = new List<pointinfo>();
                                try { pointAutoPackingBuffer = pisss.Where(o => o.device == "buffer").ToList(); } catch { }
                                pisss.RemoveAll(p => p.device == "buffer");//缓存点
                                pisss.RemoveAll(p => p.device.Contains("FixedShelf"));//固定CTU货架
                                                                                      //码板空闲点
                                List<pointinfo> pisssFreePoint = new List<pointinfo>();
                                try { pisssFreePoint = pisss.Where(o => o.status == 2 && o.occupy == 2).ToList(); } catch { }
                                //码板非空闲点
                                List<pointinfo> pisssUsedPoint = new List<pointinfo>();
                                try { pisssUsedPoint = pisss.Where(o => !string.IsNullOrEmpty(o.rack) && o.status == 1 || o.occupy == 1).ToList(); } catch { }

                                //队列中的任务
                                List<taskqueues> taskqueue = new TaskQueuesSqlBll().QueryTaskQueuesExp(new taskqueues { cfd = area });
                                //队列中AGV任务
                                List<taskqueues> taskqueuesByagv = new List<taskqueues>();
                                try { taskqueuesByagv = taskqueue.Where(o => o.tasktype.Contains("MOVEAGV") && o.isarrive == "N").ToList(); } catch { }
                                //队列中CTU任务
                                List<taskqueues> taskqueuesByctu = new List<taskqueues>();
                                try { taskqueuesByctu = taskqueue.Where(o => o.tasktype.Contains("FACTU") && o.isarrive == "N").ToList(); } catch { }

                                ///自动码板
                                if (area.Contains("AutoPacking"))
                                {
                                    //新CTU任务逻辑处理 顶格满四发车 单巷道(区域)单车执行 20250917
                                    if (taskqueuesByctu != null && taskqueuesByctu.Count > 0)
                                    {
                                        List<taskqueues> taskqueuesByctuout = new List<taskqueues>();
                                        try { taskqueuesByctuout = taskqueue.Where(o => o.tasktype.Contains("FACTU") && o.isarrive == "NY").ToList(); } catch { }
                                        if (taskqueuesByctuout.Count < 4)//已经发车任务小于4，即CTU搬运已经放了一个
                                        {
                                            //码板固定点货架仓位
                                            List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExpFuzzy(new rackcellinfo { area = area, device = "FixedShelf" });
                                            bool boo = CallOther.Instance.CreatCTUTaskNew(rcis, taskqueuesByctu).Result;
                                        }
                                    }

                                    //AGV任务逻辑处理 & 缓存点逻辑处理
                                    foreach (pointinfo AutoPackingBufferinfo in pointAutoPackingBuffer)
                                    {
                                        //缓存点为空，
                                        //先判断作业点是否有任务存在，并判断队列中是否做作业点相同出库任务，
                                        //作业点均无任务：判断队列中任务下发，队列无任务则获取LMS出库任务并下发
                                        //作业点均有任务&任务相同：CTU直接搬出，AGV先判断作业点是否有空闲，无则搬运到缓存点，有则搬运到作业点，
                                        //作业点有任务&任务不同：CTU任务不搬出，AGV任务搬运到缓存点
                                        if (AutoPackingBufferinfo.status == 2 && AutoPackingBufferinfo.occupy == 2)
                                        {
                                            //队列有agv任务
                                            if (taskqueuesByagv != null && taskqueuesByagv.Count > 0)
                                            {
                                                //先判断队列中是不是有相同It任务
                                                List<outboundreturn> outbondreturn = new List<outboundreturn>();
                                                //看已使用码板点的任务在队列中是否有同IT任务
                                                foreach (pointinfo point in pisssUsedPoint)
                                                {
                                                    outboundreturn outbondreturn1 = new OutboundReturnSqlBll().QueryOutboundReturnExp(new outboundreturn { carriercode = point.rack }).FirstOrDefault();
                                                    if (outbondreturn1 != null)
                                                        outbondreturn.Add(outbondreturn1);
                                                }
                                                ///码板点有空点，队列任务到码板点
                                                if (pisssFreePoint.Count > 0)
                                                {
                                                    List<taskqueues> taskfa = new List<taskqueues>();
                                                    //有相同It任务，先搬运;没有相同任务则先搬运已经发送码板机的任务,若无发送码板机任务则队列随便搬运
                                                    if (outbondreturn.Count > 0)
                                                    {
                                                        try { taskfa = taskqueuesByagv.Where(o => o.ittaskcode == outbondreturn.First().ittaskcode).ToList(); } catch { }
                                                    }
                                                    if (taskfa.Count <= 0)
                                                    {
                                                        try { taskfa = taskqueuesByagv.Where(o => o.issendmb == "Y").ToList(); } catch { }
                                                    }
                                                    if (taskfa.Count <= 0)
                                                    {
                                                        taskfa = taskqueuesByagv;
                                                    }

                                                    foreach (taskqueues task in taskfa)
                                                    {
                                                        if (task.isarrive != "N") { continue; }
                                                        List<string> rackcells = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rack = task.carriercode }).Where(o => o.occupy == 1).Select(o => o.rackcell).ToList();
                                                        if (rackcells.Count > 0)
                                                        {
                                                            #region 检测货架仓位被任务占用是否属实
                                                            List<rackcellinfo> rs = new List<rackcellinfo>();
                                                            List<taskrelationship> trsList = new TaskRelationshipSqlBll().QueryTaskRelationshipExp(new taskrelationship { isdone = "未完成" });
                                                            List<taskqueues> tqList = new TaskQueuesSqlBll().QueryTaskQueues();
                                                            //查询点位有机台的的点位
                                                            List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExpList(rackcells);
                                                            foreach (var rci in rcis)
                                                            {
                                                                int count = trsList.Where(o => o.isdone == "未完成" && o.startpoint == rci.usercallcode || o.isdone == "未完成" && o.endpoint == rci.usercallcode).Count();
                                                                if (count > 0)
                                                                {
                                                                    //RCS任务里存在未完成任务
                                                                }
                                                                else
                                                                {
                                                                    int cc = tqList.Where(o => o.startpoint == rci.usercallcode || o.endpoint == rci.usercallcode).Count();
                                                                    if (cc > 0)
                                                                    {
                                                                        //任务队列里存在未完成任务
                                                                    }
                                                                    else
                                                                    {
                                                                        rci.occupy = 2;
                                                                        rs.Add(rci);
                                                                    }
                                                                }
                                                            }
                                                            int i = new RackCellSqlBll().UpdateRackCellList(rs);
                                                            #endregion
                                                            WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"货架{task.carriercode}出库任务触发失败：{string.Join(",", rackcells)}被其他任务占用，不允许出库", result = "成功", operatingtime = DateTime.UtcNow }).Result;
                                                        }
                                                        else
                                                        {
                                                            pointinfo endpoint = pisssFreePoint.Where(o => string.IsNullOrEmpty(o.rack) && o.status == 2 && o.occupy == 2).FirstOrDefault();
                                                            pointinfo startpoint = new PointSqlBll().QueryPointExp(new pointinfo { rack = task.carriercode }).FirstOrDefault();
                                                            //卡料框货架位置，已经出库不允许出 出库只允许从库区搬运
                                                            if (startpoint == null)
                                                            {
                                                                WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"货架{task.carriercode}出库任务触发失败：未找到货架所在点位", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                                                                continue;
                                                            }
                                                            else if ((startpoint.area != "LCSSpecial" && startpoint.area != "LCSPallet" && startpoint.area != "LCSCarton") && task.outflag != "Y")
                                                            {
                                                                WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"货架{task.carriercode}出库任务触发失败：货架不在库区，在区域{startpoint.area}", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                                                                continue;
                                                            }
                                                            //码板点有空点位，搬运到码板点
                                                            if (endpoint != null)
                                                            {
                                                                AGVRequestEntity are = new AGVRequestEntity();
                                                                are.taskType = "MOVEAGV";
                                                                are.targetRoute = new List<PositionCodePathNew>();
                                                                PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "SITE", code = startpoint.usercallcode };
                                                                PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "SITE", code = endpoint.usercallcode };
                                                                are.targetRoute.Add(pcpn0);
                                                                are.targetRoute.Add(pcpn1);
                                                                are.extra = new Model.Extra();
                                                                are.extra.carrierInfo = new List<CarrierInfo>();
                                                                CarrierInfo ci = new CarrierInfo { carrierCode = task.carriercode };
                                                                are.extra.carrierInfo.Add(ci);

                                                                TaskCode tc = new TaskCode { };
                                                                AGVResEntity res = new RCSBll().CreateTaskNew(are).Result;
                                                                tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                                                                if (res.errorCode == "0")
                                                                {
                                                                    //int re = new TaskQueuesSqlBll().DeleteTaskQueues(task);
                                                                    task.isarrive = "NY";
                                                                    CallOther.Instance.UpdateTaskQueues(task);
                                                                    Dictionary<string, object> dic = new Dictionary<string, object>(); dic.Add("occupy", 1); int j = new PointSqlBll().UpdatePointObj(dic, "usercallcode", endpoint.usercallcode);
                                                                    pisssFreePoint.Remove(endpoint);
                                                                    endpoint.occupy = 1;
                                                                    CallOther.Instance.UpdatePoint(endpoint);
                                                                    outtaskinfo taskinfo = new OutTaskSqlBll().QueryOutTaskExp(new outtaskinfo { ittaskcode = task.ittaskcode, carriercode = task.carriercode }).FirstOrDefault();
                                                                    if (taskinfo != null && !string.IsNullOrEmpty(taskinfo.ittaskcode))
                                                                    {
                                                                        taskinfo.orderstarttime = DateTime.UtcNow.AddHours(8);
                                                                        new OutTaskSqlBll().UpdateOutTask(taskinfo);
                                                                    }
                                                                    WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"货架{task.carriercode}: 从{pcpn0.code}搬运到{pcpn1.code},任务单号为:{tc.robotTaskCode}", result = "成功", operatingtime = DateTime.UtcNow }).Result;
                                                                    WriteSQLRes = new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = task.ittaskcode, ittasktype = (task.ittaskcode != "MOVE" ? "PalletPacking" : task.ittaskcode), tasktype = are.taskType, startpoint = pcpn0.code, endpoint = pcpn1.code, isreturn = "N", taskstatus = "任务已创建", isdone = "未完成", carriertype = "rack", carriercode = task.carriercode, starttime = DateTime.UtcNow }).Result;
                                                                }
                                                                else
                                                                {
                                                                    WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"货架{task.carriercode}出库任务触发失败：在区域{endpoint.area}的任务, {res.message}", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                                ///码板点无空点,队列任务到缓存点
                                                else
                                                {
                                                    //队列下发任务到缓存点
                                                    taskqueues taskfa = new taskqueues();
                                                    //有相同It任务，先搬运
                                                    if (outbondreturn.Count > 0)
                                                    {
                                                        try { taskfa = taskqueuesByagv.Where(o => o.ittaskcode == outbondreturn.First().ittaskcode && o.isarrive == "N").FirstOrDefault(); } catch { }
                                                    }
                                                    //没有相同It任务，先搬已经发送码板 还未到码板点 的任务
                                                    if (taskfa == null || string.IsNullOrEmpty(taskfa.taskcode))
                                                    {
                                                        taskfa = taskqueuesByagv.Where(o => o.issendmb == "Y" && o.isarrive == "N").FirstOrDefault();
                                                    }
                                                    //若还没有任务，则搬还未到码板点 的任务
                                                    if (taskfa == null || string.IsNullOrEmpty(taskfa.taskcode))
                                                    {
                                                        taskfa = taskqueuesByagv.Where(o => o.isarrive == "N").FirstOrDefault();
                                                    }
                                                    if (taskfa == null || string.IsNullOrEmpty(taskfa.taskcode))
                                                    {
                                                        break;
                                                    }

                                                    List<string> rackcells = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rack = taskfa.carriercode }).Where(o => o.occupy == 1).Select(o => o.rackcell).ToList();
                                                    if (rackcells.Count > 0)
                                                    {
                                                        #region 检测货架仓位被任务占用是否属实
                                                        List<rackcellinfo> rs = new List<rackcellinfo>();
                                                        List<taskrelationship> trsList = new TaskRelationshipSqlBll().QueryTaskRelationshipExp(new taskrelationship { isdone = "未完成" });
                                                        List<taskqueues> tqList = new TaskQueuesSqlBll().QueryTaskQueues();
                                                        //查询点位有机台的的点位
                                                        List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExpList(rackcells);
                                                        foreach (var rci in rcis)
                                                        {
                                                            int count = trsList.Where(o => o.isdone == "未完成" && o.startpoint == rci.usercallcode || o.isdone == "未完成" && o.endpoint == rci.usercallcode).Count();
                                                            if (count > 0)
                                                            {
                                                                //RCS任务里存在未完成任务
                                                            }
                                                            else
                                                            {
                                                                int cc = tqList.Where(o => o.startpoint == rci.usercallcode || o.endpoint == rci.usercallcode).Count();
                                                                if (cc > 0)
                                                                {
                                                                    //任务队列里存在未完成任务
                                                                }
                                                                else
                                                                {
                                                                    rci.occupy = 2;
                                                                    rs.Add(rci);
                                                                }
                                                            }
                                                        }
                                                        int i = new RackCellSqlBll().UpdateRackCellList(rs);
                                                        #endregion
                                                        WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"货架{taskfa.carriercode}出库任务触发失败：{string.Join(",", rackcells)}被其他任务占用，不允许出库", result = "成功", operatingtime = DateTime.UtcNow }).Result;
                                                    }
                                                    else
                                                    {
                                                        pointinfo startpoint = new PointSqlBll().QueryPointExp(new pointinfo { rack = taskfa.carriercode }).FirstOrDefault();
                                                        //卡料框货架位置，已经出库不允许出 出库只允许从库区搬运
                                                        if (startpoint == null)
                                                        {
                                                            WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"货架{taskfa.carriercode}出库任务触发失败：未找到货架所在点位", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                                                            continue;
                                                        }
                                                        else if ((startpoint.area != "LCSSpecial" && startpoint.area != "LCSPallet" && startpoint.area != "LCSCarton") && taskfa.outflag != "Y")
                                                        {
                                                            WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"货架{taskfa.carriercode}出库任务触发失败：货架不在库区，在区域{startpoint.area}", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                                                            continue;
                                                        }
                                                        pointinfo pointAutoBuffer = new PointSqlBll().QueryPointExp(new pointinfo { usercallcode = AutoPackingBufferinfo.usercallcode }).FirstOrDefault();
                                                        if (pointAutoBuffer == null || pointAutoBuffer.occupy == 1 || pointAutoBuffer.status == 1) break;

                                                        AGVRequestEntity are = new AGVRequestEntity();
                                                        are.taskType = "MOVEAGV";
                                                        are.targetRoute = new List<PositionCodePathNew>();
                                                        PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "SITE", code = startpoint.usercallcode };
                                                        PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "SITE", code = AutoPackingBufferinfo.usercallcode };
                                                        are.targetRoute.Add(pcpn0);
                                                        are.targetRoute.Add(pcpn1);
                                                        are.extra = new Model.Extra();
                                                        are.extra.carrierInfo = new List<CarrierInfo>();
                                                        CarrierInfo ci = new CarrierInfo { carrierCode = taskfa.carriercode };
                                                        are.extra.carrierInfo.Add(ci);

                                                        TaskCode tc = new TaskCode { };
                                                        AGVResEntity res = new RCSBll().CreateTaskNew(are).Result;
                                                        tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                                                        if (res.errorCode == "0")
                                                        {
                                                            pointAutoBuffer.occupy = 1;
                                                            CallOther.Instance.UpdatePoint(pointAutoBuffer);
                                                            Dictionary<string, object> dic = new Dictionary<string, object>(); dic.Add("occupy", 1); int j = new PointSqlBll().UpdatePointObj(dic, "usercallcode", AutoPackingBufferinfo.usercallcode);

                                                            outtaskinfo taskinfo = new OutTaskSqlBll().QueryOutTaskExp(new outtaskinfo { ittaskcode = taskfa.ittaskcode, carriercode = taskfa.carriercode }).FirstOrDefault();
                                                            if (taskinfo != null && !string.IsNullOrEmpty(taskinfo.ittaskcode))
                                                            {
                                                                taskinfo.orderstarttime = DateTime.UtcNow.AddHours(8);
                                                                new OutTaskSqlBll().UpdateOutTask(taskinfo);
                                                            }

                                                            WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"货架{taskfa.carriercode}: 从{pcpn0.code}搬运到{pcpn1.code},任务单号为:{tc.robotTaskCode}", result = "成功", operatingtime = DateTime.UtcNow }).Result;
                                                            WriteSQLRes = new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = taskfa.ittaskcode, ittasktype = "MOVE", tasktype = are.taskType, startpoint = pcpn0.code, endpoint = pcpn1.code, isreturn = "N", taskstatus = "任务已创建", isdone = "未完成", carriertype = "rack", carriercode = taskfa.carriercode, starttime = DateTime.UtcNow }).Result;
                                                        }
                                                        else
                                                        {
                                                            WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"货架{taskfa.carriercode}出库任务触发失败：在区域{AutoPackingBufferinfo.area}的任务, {res.message}", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        //缓存点有任务.
                                        else if (AutoPackingBufferinfo.occupy == 1)
                                        {
                                            //当前：缓存点有任务不做任何动作
                                            //TODO:优化此部分逻辑有利于效率提升
                                        }
                                        //缓存点有货架且无任务
                                        //先判断作业点是否有任务存在，并判断队列中是否做作业点相同出库任务，
                                        //作业点无任务：将缓存点货架搬运到作业点，并判断队列任务，有相同先下发，不同则判断AGV搬运到缓存点/CTU不搬，无任务则call LMS
                                        //作业点均有任务&任务相同：等待
                                        //作业点部分有任务&任务相同：将货架搬运到空作业点
                                        //作业点有任务&任务不同：等待
                                        else
                                        {
                                            if (string.IsNullOrEmpty(AutoPackingBufferinfo.rack)) { continue; }
                                            //获取缓存点任务
                                            taskqueues Buffertaskqueue = new taskqueues();
                                            try { Buffertaskqueue = taskqueue.Where(o => o.cfd == area && o.carriercode == AutoPackingBufferinfo.rack).FirstOrDefault(); } catch { }
                                            //taskqueues Buffertaskqueue = new TaskQueuesSqlBll().QueryTaskQueuesExp(new taskqueues { cfd = area, carriercode = AutoPackingBufferinfo.rack }).FirstOrDefault();
                                            //1.当前码板有空点,缓存点搬运到码板点
                                            if (pisssFreePoint.Count > 0 && Buffertaskqueue?.isarrive == "N")
                                            {
                                                pointinfo endpoint = pisssFreePoint.FirstOrDefault();
                                                pointinfo startpoint = new PointSqlBll().QueryPointExp(new pointinfo { rack = Buffertaskqueue.carriercode }).FirstOrDefault();
                                                //码板点有空点位，搬运到码板点
                                                if (endpoint != null)
                                                {
                                                    AGVRequestEntity are = new AGVRequestEntity();
                                                    are.taskType = "MOVEAGV";
                                                    are.targetRoute = new List<PositionCodePathNew>();
                                                    PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "SITE", code = startpoint.usercallcode };
                                                    PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "SITE", code = endpoint.usercallcode };
                                                    are.targetRoute.Add(pcpn0);
                                                    are.targetRoute.Add(pcpn1);
                                                    are.extra = new Model.Extra();
                                                    are.extra.carrierInfo = new List<CarrierInfo>();
                                                    CarrierInfo ci = new CarrierInfo { carrierCode = Buffertaskqueue.carriercode };
                                                    are.extra.carrierInfo.Add(ci);

                                                    TaskCode tc = new TaskCode { };
                                                    AGVResEntity res = new RCSBll().CreateTaskNew(are).Result;
                                                    tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                                                    if (res.errorCode == "0")
                                                    {
                                                        Buffertaskqueue.isarrive = "NY";
                                                        CallOther.Instance.UpdateTaskQueues(Buffertaskqueue);
                                                        Dictionary<string, object> dic = new Dictionary<string, object>(); dic.Add("occupy", 1); int j = new PointSqlBll().UpdatePointObj(dic, "usercallcode", endpoint.usercallcode);
                                                        Dictionary<string, object> dic1 = new Dictionary<string, object>(); dic1.Add("occupy", 1); int j1 = new PointSqlBll().UpdatePointObj(dic, "usercallcode", startpoint.usercallcode);
                                                        pisssFreePoint.Remove(endpoint);
                                                        endpoint.occupy = 1;
                                                        CallOther.Instance.UpdatePoint(endpoint);
                                                        WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"货架{Buffertaskqueue.carriercode}: 从{pcpn0.code}搬运到{pcpn1.code},任务单号为:{tc.robotTaskCode}", result = "成功", operatingtime = DateTime.UtcNow }).Result;
                                                        WriteSQLRes = new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = Buffertaskqueue.ittaskcode, ittasktype = (Buffertaskqueue.ittaskcode != "MOVE" ? "PalletPacking" : Buffertaskqueue.ittaskcode), tasktype = are.taskType, startpoint = pcpn0.code, endpoint = pcpn1.code, isreturn = "N", taskstatus = "任务已创建", isdone = "未完成", carriertype = "rack", carriercode = Buffertaskqueue.carriercode, starttime = DateTime.UtcNow }).Result;
                                                    }
                                                    else
                                                    {
                                                        WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"货架{Buffertaskqueue.carriercode}出库任务触发失败：在区域{endpoint.area}的任务, {res.message}", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                                                    }
                                                }
                                            }
                                            //2.当前码板无空点，return
                                            else
                                            {
                                                continue;
                                            }
                                        }
                                    }


                                    //新逻辑，判断码板点位货架，将任务下发给码板机及上位机
                                    List<outboundreturn> outboundres = new OutboundReturnSqlBll().QueryOutboundReturnExp(new outboundreturn { cfd = area });
                                    //已经到达的任务
                                    List<taskqueues> taskqueuelist = new TaskQueuesSqlBll().QueryTaskQueuesExp(new taskqueues { cfd = area, isarrive = "Y" });
                                    //已经到达并且同IT任务已经在做
                                    List<taskqueues> taskqueues = new List<taskqueues>();
                                    try { taskqueues = taskqueue.Where(o => o.issendmb == "Y").ToList(); } catch { }
                                    taskqueues taskqueuefa = new taskqueues();
                                    //已发送码板机IT任务还未做完//防止已经发送码板的任务比没有发送码板的任务 后到码板点情况
                                    if ((outboundres == null || outboundres.Count <= 0) && (taskqueues != null && taskqueues.Count > 0))
                                    {
                                        try { taskqueuefa = taskqueues.Where(o => o.isarrive == "Y").FirstOrDefault(); } catch { continue; }
                                    }
                                    //已发送码板机IT任务已经做完
                                    else if ((outboundres == null || outboundres.Count <= 0) && (taskqueuelist != null && taskqueuelist.Count > 0))
                                    {
                                        string ittask = taskqueuelist.FirstOrDefault()?.ittaskcode;
                                        try { taskqueuefa = taskqueuelist.Where(o => o.ittaskcode == ittask).FirstOrDefault(); } catch { }
                                        if (taskqueuefa == null || string.IsNullOrEmpty(taskqueuefa.issendmb)) { continue; }
                                        //发送码板机，area区分
                                        if (taskqueuefa.issendmb == "N")
                                        {
                                            int totalNumber = 0, totalPage = 0;
                                            sysinterface logdata = new SysInterfaceBll().QueryInterfaceExpFuzzy(new sysinterface { provider = "LMS", responsecontent = ittask, result = "成功" }, ref totalNumber, ref totalPage).FirstOrDefault();
                                            if (logdata != null && !string.IsNullOrEmpty(logdata.responsecontent))
                                            {
                                                //根据area下发不同码板机
                                                bool bo = CallOther.Instance.CallCodeBoardMachine_NEW(logdata.responsecontent, area).Result;
                                            }
                                            else
                                            {
                                                WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库任务", operating = "出库任务触发", operationlog = $"自动码板任务·{ittask}·未找到数据,未发码板机", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                                            }
                                        }
                                    }
                                    if (taskqueuefa == null || string.IsNullOrEmpty(taskqueuefa.issendmb)) { continue; }
                                    //增加出库任务
                                    #region 出库任务回库判定-信息准备
                                    WriteSQLRes = new OutboundReturnSqlBll().AddOutboundReturn(new outboundreturn
                                    {
                                        carriertype = taskqueuefa.tasktype.Contains("MOVEAGV") ? "rack" : "box",
                                        carriercode = taskqueuefa.carriercode,
                                        isok = "Y",
                                        tlist = taskqueuefa.usns,
                                        count = taskqueuefa.usnscount,
                                        tlistlog = "",
                                        isdone = "N",
                                        ittaskcode = taskqueuefa.ittaskcode,
                                        taskcode = taskqueuefa.taskcode,
                                        cfd = taskqueuefa.cfd
                                    }).Result;
                                    #endregion
                                    int re = new TaskQueuesSqlBll().DeleteTaskQueues(taskqueuefa);

                                    //任务下发模块 发送上位机
                                    if (config.deliverymethod.Contains("SOCKET"))
                                    {
                                        //配置文件里的IP
                                        List<configip> ciList = new ConfigIPSqlBll().QueryConfigIP();
                                        if (area == "AutoPacking1")
                                        {
                                            //发送上位机  1=单夹爪，2=双夹爪
                                            if (config.gripper == "1")
                                            {
                                                string[] sArray = taskqueuefa.usns.Split(',');
                                                List<string> usns = sArray.ToList();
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

                                                    configip outip = ciList.Where(o => o.ipname == area).FirstOrDefault();
                                                    if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                                    CallOther.Instance.SendArmWindows1(
                                                        "通知出库",
                                                        outip,
                                                        $"#out1|{item.usn}|{oldrackcell}|{oldcell}|0|0|#"
                                                        ).Wait();
                                                }
                                            }
                                            else if (config.gripper == "2")
                                            {
                                                #region 双夹爪发送上位机
                                                string reData = CallOther.Instance.BuildOutSendData(taskqueuefa.carriercode, taskqueuefa.usns);
                                                if (string.IsNullOrEmpty(reData))
                                                {
                                                    WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库任务", operating = "出库任务下发", operationlog = $"构建上位机数据失败·任务·{taskqueuefa.ittaskcode},载具{taskqueuefa.carriercode}", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                                                    continue;
                                                }
                                                configip outip = ciList.Where(o => o.ipname == area).FirstOrDefault();
                                                if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                                CallOther.Instance.SendDoubleArmWindows("码板1通知出库", outip, reData).Wait();
                                                #endregion
                                            }
                                            else
                                            {
                                                int ua = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库配置", operationlog = $"当前区域{config.outarea},未配置夹爪模式", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                                            }
                                        }
                                        else if (area == "AutoPacking2")
                                        {
                                            //发送上位机 1=单夹爪，2=双夹爪
                                            if (config.gripper == "1")
                                            {
                                                #region 单夹爪发送上位机
                                                string[] sArray = taskqueuefa.usns.Split(',');
                                                List<string> usns = sArray.ToList();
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

                                                    configip outip = ciList.Where(o => o.ipname == area).FirstOrDefault();
                                                    if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                                    CallOther.Instance.SendArmWindows1(
                                                        "通知出库",
                                                        outip,
                                                        $"#out1|{item.usn}|{oldrackcell}|{oldcell}|0|0|#"
                                                        ).Wait();
                                                }
                                                #endregion
                                            }
                                            else if (config.gripper == "2")
                                            {
                                                #region 双夹爪发送上位机
                                                string reData = CallOther.Instance.BuildOutSendData(taskqueuefa.carriercode, taskqueuefa.usns);
                                                if (string.IsNullOrEmpty(reData))
                                                {
                                                    WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库任务", operating = "出库任务下发", operationlog = $"构建上位机数据失败·任务·{taskqueuefa.ittaskcode},载具{taskqueuefa.carriercode}", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                                                    continue;
                                                }
                                                configip outip = ciList.Where(o => o.ipname == area).FirstOrDefault();
                                                if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                                CallOther.Instance.SendDoubleArmWindows("码板2通知出库", outip, reData).Wait();
                                                #endregion
                                            }
                                            else
                                            {
                                                int ua = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库配置", operationlog = $"当前区域{config.outarea},未配置夹爪模式", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                                            }
                                        }
                                    }
                                }
                                ///手动码板
                                else if (area.Contains("ManualPackingAndTicket"))
                                {
                                    if (config.isautostop) { continue; }
                                    //新CTU任务逻辑处理 顶格满四发车 单巷道(区域)单车执行 20250917
                                    if (taskqueuesByctu != null && taskqueuesByctu.Count > 0)
                                    {
                                        List<taskqueues> taskqueuesByctuout = new List<taskqueues>();
                                        try { taskqueuesByctuout = taskqueue.Where(o => o.tasktype.Contains("FACTU") && o.isarrive == "NY").ToList(); } catch { }
                                        if (taskqueuesByctuout.Count < 4)
                                        {
                                            //码板固定点货架仓位
                                            List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExpFuzzy(new rackcellinfo { area = area, device = "FixedShelf" });
                                            bool boo = CallOther.Instance.CreatCTUTaskNew(rcis, taskqueuesByctu).Result;
                                        }
                                    }

                                    //队列有AGV任务 码板点有空点
                                    if (taskqueuesByagv != null && taskqueuesByagv.Count > 0 && pisssFreePoint.Count > 0)
                                    {
                                        List<taskqueues> taskfa = new List<taskqueues>();
                                        //先判断队列中是不是有相同It任务
                                        List<outboundreturn> outbondreturn = new List<outboundreturn>();
                                        //看已使用码板点的任务在队列中是否有同IT任务
                                        foreach (pointinfo point in pisssUsedPoint)
                                        {
                                            outboundreturn outbondreturn1 = new OutboundReturnSqlBll().QueryOutboundReturnExp(new outboundreturn { cfd = area, carriercode = point.rack }).FirstOrDefault();
                                            if (outbondreturn1 != null)
                                                outbondreturn.Add(outbondreturn1);
                                        }
                                        //有相同It任务，先搬运;没有相同任务则队列随便搬运
                                        if (outbondreturn.Count > 0)
                                        {
                                            try { taskfa = taskqueuesByagv.Where(o => o.ittaskcode == outbondreturn.First().ittaskcode).ToList(); } catch { }
                                        }
                                        if (taskfa == null || taskfa.Count <= 0)
                                        {
                                            taskfa = taskqueuesByagv;
                                        }

                                        foreach (taskqueues task in taskfa)
                                        {
                                            if (task.isarrive != "N") { continue; }
                                            List<string> rackcells = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rack = task.carriercode }).Where(o => o.occupy == 1).Select(o => o.rackcell).ToList();
                                            if (rackcells.Count > 0)
                                            {
                                                #region 检测货架仓位被任务占用是否属实
                                                List<rackcellinfo> rs = new List<rackcellinfo>();
                                                List<taskrelationship> trsList = new TaskRelationshipSqlBll().QueryTaskRelationshipExp(new taskrelationship { isdone = "未完成" });
                                                List<taskqueues> tqList = new TaskQueuesSqlBll().QueryTaskQueues();
                                                //查询点位有机台的的点位
                                                List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExpList(rackcells);
                                                foreach (var rci in rcis)
                                                {
                                                    int count = trsList.Where(o => o.isdone == "未完成" && o.startpoint == rci.usercallcode || o.isdone == "未完成" && o.endpoint == rci.usercallcode).Count();
                                                    if (count > 0)
                                                    {
                                                        //RCS任务里存在未完成任务
                                                    }
                                                    else
                                                    {
                                                        int cc = tqList.Where(o => o.startpoint == rci.usercallcode || o.endpoint == rci.usercallcode).Count();
                                                        if (cc > 0)
                                                        {
                                                            //任务队列里存在未完成任务
                                                        }
                                                        else
                                                        {
                                                            rci.occupy = 2;
                                                            rs.Add(rci);
                                                        }
                                                    }
                                                }
                                                int i = new RackCellSqlBll().UpdateRackCellList(rs);
                                                #endregion
                                                WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"货架{task.carriercode}出库任务触发失败：{string.Join(",", rackcells)}被其他任务占用，不允许出库", result = "成功", operatingtime = DateTime.UtcNow }).Result;
                                            }
                                            else
                                            {
                                                pointinfo endpoint = pisssFreePoint.Where(o => string.IsNullOrEmpty(o.rack) && o.status == 2 && o.occupy == 2).FirstOrDefault();
                                                pointinfo startpoint = new PointSqlBll().QueryPointExp(new pointinfo { rack = task.carriercode }).FirstOrDefault();
                                                //卡料框货架位置，已经出库不允许出 出库料框只允许从库区搬运
                                                if (startpoint == null)
                                                {
                                                    WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"货架{task.carriercode}出库任务触发失败：未找到货架所在点位", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                                                    continue;
                                                }
                                                else if (startpoint.area != "LCSSpecial" && startpoint.area != "LCSPallet" && startpoint.area != "LCSCarton" && task.outflag != "Y")
                                                {
                                                    WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"货架{task.carriercode}出库任务触发失败：货架不在库区，在区域{startpoint.area}", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                                                    continue;
                                                }
                                                //码板点有空点位，搬运到码板点
                                                if (endpoint != null)
                                                {
                                                    AGVRequestEntity are = new AGVRequestEntity();
                                                    are.taskType = "MOVEAGV";
                                                    are.targetRoute = new List<PositionCodePathNew>();
                                                    PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "SITE", code = startpoint.usercallcode };
                                                    PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "SITE", code = endpoint.usercallcode };
                                                    are.targetRoute.Add(pcpn0);
                                                    are.targetRoute.Add(pcpn1);
                                                    are.extra = new Model.Extra();
                                                    are.extra.carrierInfo = new List<CarrierInfo>();
                                                    CarrierInfo ci = new CarrierInfo { carrierCode = task.carriercode };
                                                    are.extra.carrierInfo.Add(ci);

                                                    TaskCode tc = new TaskCode { };
                                                    AGVResEntity res = new RCSBll().CreateTaskNew(are).Result;
                                                    tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                                                    if (res.errorCode == "0")
                                                    {
                                                        //int re = new TaskQueuesSqlBll().DeleteTaskQueues(task);
                                                        task.isarrive = "NY";
                                                        CallOther.Instance.UpdateTaskQueues(task);
                                                        Dictionary<string, object> dic = new Dictionary<string, object>(); dic.Add("occupy", 1); int j = new PointSqlBll().UpdatePointObj(dic, "usercallcode", endpoint.usercallcode);
                                                        pisssFreePoint.Remove(endpoint);
                                                        endpoint.occupy = 1;
                                                        CallOther.Instance.UpdatePoint(endpoint);

                                                        outtaskinfo taskinfo = new OutTaskSqlBll().QueryOutTaskExp(new outtaskinfo { ittaskcode = task.ittaskcode, carriercode = task.carriercode }).FirstOrDefault();
                                                        if (taskinfo != null && !string.IsNullOrEmpty(taskinfo.ittaskcode))
                                                        {
                                                            taskinfo.orderstarttime = DateTime.UtcNow.AddHours(8);
                                                            new OutTaskSqlBll().UpdateOutTask(taskinfo);
                                                        }

                                                        WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"货架{task.carriercode}: 从{pcpn0.code}搬运到{pcpn1.code},任务单号为:{tc.robotTaskCode}", result = "成功", operatingtime = DateTime.UtcNow }).Result;
                                                        WriteSQLRes = new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = task.ittaskcode, ittasktype = task.ittasktype, tasktype = are.taskType, startpoint = pcpn0.code, endpoint = pcpn1.code, isreturn = "N", taskstatus = "任务已创建", isdone = "未完成", carriertype = "rack", carriercode = task.carriercode, starttime = DateTime.UtcNow }).Result;
                                                    }
                                                    else
                                                    {
                                                        WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"货架{task.carriercode}出库任务触发失败：在区域{endpoint.area}的任务, {res.message}", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                                                    }
                                                }
                                            }
                                        }
                                    }

                                    #region old逻辑 20250915废弃
                                    ////新逻辑，判断码板点位货架，将任务下发给码板机及上位机
                                    //List<outboundreturn> outboundres = new OutboundReturnSqlBll().QueryOutboundReturnExp(new outboundreturn { cfd = area });
                                    ////已经到达的任务
                                    //List<taskqueues> taskqueuelist = new TaskQueuesSqlBll().QueryTaskQueuesExp(new taskqueues { cfd = area, isarrive = "Y" });
                                    ////已经到达并且同IT任务已经在做
                                    //List<taskqueues> taskqueues = new List<taskqueues>();
                                    //try { taskqueues = taskqueue.Where(o => o.issendmb == "Y").ToList(); } catch { }
                                    //taskqueues taskqueuefa = new taskqueues();
                                    //string newflag = "1";
                                    ////同IT任务还未做完
                                    //if ((outboundres == null || outboundres.Count <= 0) && (taskqueues != null && taskqueues.Count > 0))
                                    //{
                                    //    try { taskqueuefa = taskqueues.Where(o => o.isarrive == "Y").FirstOrDefault(); } catch { }
                                    //    newflag = "0";
                                    //}
                                    ////同IT任务已经做完
                                    //else if ((outboundres == null || outboundres.Count <= 0) && (taskqueuelist != null && taskqueuelist.Count > 0))
                                    //{
                                    //    string ittask = taskqueuelist.FirstOrDefault()?.ittaskcode;
                                    //    try { taskqueuefa = taskqueuelist.Where(o => o.ittaskcode == ittask).FirstOrDefault(); } catch { }

                                    //    //修改队列任务
                                    //    List<taskqueues> TaskQs = new TaskQueuesSqlBll().QueryTaskQueuesExp(new taskqueues { ittaskcode = ittask }).ToList();
                                    //    foreach (taskqueues task in TaskQs)
                                    //    {
                                    //        task.issendmb = "Y";
                                    //        CallOther.Instance.UpdateTaskQueues(task);
                                    //    }
                                    //}
                                    #endregion

                                    //新逻辑，判断码板点位货架，将任务下发给码板机及上位机
                                    List<outboundreturn> outboundres = new OutboundReturnSqlBll().QueryOutboundReturnExp(new outboundreturn { cfd = area });
                                    //已经到达的任务
                                    List<taskqueues> taskqueuelist = new TaskQueuesSqlBll().QueryTaskQueuesExp(new taskqueues { cfd = area, isarrive = "Y" });
                                    taskqueues taskqueuefa = new taskqueues();
                                    string newflag = "1";
                                    if ((outboundres == null || outboundres.Count <= 0) && (taskqueuelist != null && taskqueuelist.Count > 0))
                                    {
                                        try { taskqueuefa = taskqueuelist.FirstOrDefault(); } catch { }
                                    }

                                    if (taskqueuefa == null || string.IsNullOrEmpty(taskqueuefa.issendmb)) { continue; }
                                    //增加出库任务
                                    #region 出库任务回库判定-信息准备
                                    WriteSQLRes = new OutboundReturnSqlBll().AddOutboundReturn(new outboundreturn
                                    {
                                        carriertype = taskqueuefa.tasktype.Contains("MOVEAGV") ? "rack" : "box",
                                        carriercode = taskqueuefa.carriercode,
                                        isok = "Y",
                                        tlist = taskqueuefa.usns,
                                        count = taskqueuefa.usnscount,
                                        tlistlog = "",
                                        isdone = "N",
                                        ittaskcode = taskqueuefa.ittaskcode,
                                        taskcode = taskqueuefa.taskcode,
                                        cfd = taskqueuefa.cfd
                                    }).Result;
                                    #endregion
                                    int re = new TaskQueuesSqlBll().DeleteTaskQueues(taskqueuefa);

                                    //任务下发模块 发送上位机
                                    if (config.deliverymethod.Contains("SOCKET"))
                                    {
                                        //配置文件里的IP
                                        List<configip> ciList = new ConfigIPSqlBll().QueryConfigIP();
                                        //发送上位机  1=单夹爪，2=双夹爪
                                        if (config.gripper == "1")
                                        {
                                            string[] sArray = taskqueuefa.usns.Split(',');
                                            List<string> usns = sArray.ToList();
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

                                                CallOther.Instance.SendArmWindows1(
                                                    "通知出库",
                                                    outip,
                                                    $"#out2|{item.usn}|{oldrackcell}|{oldcell}|0|0" + "|" + newflag + "#"
                                                    ).Wait();
                                            }
                                        }
                                        else if (config.gripper == "2")
                                        {
                                            #region 双夹爪发送上位机
                                            string reData = CallOther.Instance.BuildOutSendData(taskqueuefa.carriercode, taskqueuefa.usns);
                                            if (string.IsNullOrEmpty(reData))
                                            {
                                                WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库任务", operating = "出库任务下发", operationlog = $"构建上位机数据失败·任务·{taskqueuefa.ittaskcode},载具{taskqueuefa.carriercode}", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                                                continue;
                                            }
                                            configip outip = ciList.Where(o => o.ipname == area).FirstOrDefault();
                                            if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                            CallOther.Instance.SendDoubleArmWindows("手动码板通知出库", outip, reData).Wait();
                                            #endregion
                                        }
                                        else
                                        {
                                            int ua = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库配置", operationlog = $"当前区域{config.outarea},未配置夹爪模式", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                                        }
                                    }
                                }
                                ///手动出库
                                else
                                {
                                    if (config.isautostop) { continue; }
                                    foreach (taskqueues task in taskqueuesByagv)
                                    {
                                        if (task == null || string.IsNullOrEmpty(task.taskcode)) { continue; }
                                        if (task.isarrive != "N") { continue; }
                                        List<string> rackcells = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rack = task.carriercode }).Where(o => o.occupy == 1).Select(o => o.rackcell).ToList();
                                        if (rackcells.Count > 0)
                                        {
                                            #region 检测货架仓位被任务占用是否属实
                                            List<rackcellinfo> rs = new List<rackcellinfo>();
                                            List<taskrelationship> trsList = new TaskRelationshipSqlBll().QueryTaskRelationshipExp(new taskrelationship { isdone = "未完成" });
                                            List<taskqueues> tqList = new TaskQueuesSqlBll().QueryTaskQueues();
                                            //查询点位有机台的的点位
                                            List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExpList(rackcells);
                                            foreach (var rci in rcis)
                                            {
                                                int count = trsList.Where(o => o.isdone == "未完成" && o.startpoint == rci.usercallcode || o.isdone == "未完成" && o.endpoint == rci.usercallcode).Count();
                                                if (count > 0)
                                                {
                                                    //RCS任务里存在未完成任务
                                                }
                                                else
                                                {
                                                    int cc = tqList.Where(o => o.startpoint == rci.usercallcode || o.endpoint == rci.usercallcode).Count();
                                                    if (cc > 0)
                                                    {
                                                        //任务队列里存在未完成任务
                                                    }
                                                    else
                                                    {
                                                        rci.occupy = 2;
                                                        rs.Add(rci);
                                                    }
                                                }
                                            }
                                            int i = new RackCellSqlBll().UpdateRackCellList(rs);
                                            #endregion
                                            WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"货架{task.carriercode}出库任务触发失败：{string.Join(",", rackcells)}被其他任务占用，不允许出库", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                                        }
                                        else
                                        {
                                            pointinfo endpoint = pisssFreePoint.Where(o => string.IsNullOrEmpty(o.rack) && o.status == 2 && o.occupy == 2).FirstOrDefault();
                                            pointinfo startpoint = new PointSqlBll().QueryPointExp(new pointinfo { rack = task.carriercode }).FirstOrDefault();
                                            //卡料框货架位置，已经出库不允许出 出库料框只允许从库区搬运
                                            if (startpoint == null || (startpoint.area != "LCSSpecial" && startpoint.area != "LCSPallet" && startpoint.area != "LCSCarton" && task.outflag != "Y"))
                                            {
                                                WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"货架{task.carriercode}出库任务触发失败：货架不在库区，在区域{startpoint.area}", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                                                continue;
                                            }
                                            //码板点有空点位，搬运到码板点
                                            if (endpoint != null)
                                            {
                                                AGVRequestEntity are = new AGVRequestEntity();
                                                are.taskType = "MOVEAGV";
                                                are.targetRoute = new List<PositionCodePathNew>();
                                                PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "SITE", code = startpoint.usercallcode };
                                                PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "SITE", code = endpoint.usercallcode };
                                                are.targetRoute.Add(pcpn0);
                                                are.targetRoute.Add(pcpn1);
                                                are.extra = new Model.Extra();
                                                are.extra.carrierInfo = new List<CarrierInfo>();
                                                CarrierInfo ci = new CarrierInfo { carrierCode = task.carriercode };
                                                are.extra.carrierInfo.Add(ci);

                                                TaskCode tc = new TaskCode { };
                                                AGVResEntity res = new RCSBll().CreateTaskNew(are).Result;
                                                tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                                                if (res.errorCode == "0")
                                                {
                                                    Dictionary<string, object> dic = new Dictionary<string, object>(); dic.Add("occupy", 1); int j = new PointSqlBll().UpdatePointObj(dic, "usercallcode", endpoint.usercallcode);
                                                    pisssFreePoint.Remove(endpoint);
                                                    endpoint.occupy = 1;
                                                    CallOther.Instance.UpdatePoint(endpoint);
                                                    task.isarrive = "NY";
                                                    CallOther.Instance.UpdateTaskQueues(task);

                                                    outtaskinfo taskinfo = new OutTaskSqlBll().QueryOutTaskExp(new outtaskinfo { ittaskcode = task.ittaskcode, carriercode = task.carriercode }).FirstOrDefault();
                                                    if (taskinfo != null && !string.IsNullOrEmpty(taskinfo.ittaskcode))
                                                    {
                                                        taskinfo.orderstarttime = DateTime.UtcNow.AddHours(8);
                                                        new OutTaskSqlBll().UpdateOutTask(taskinfo);
                                                    }

                                                    WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"货架{task.carriercode}: 从{pcpn0.code}搬运到{pcpn1.code},任务单号为:{tc.robotTaskCode}", result = "成功", operatingtime = DateTime.UtcNow }).Result;
                                                    WriteSQLRes = new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = task.ittaskcode, ittasktype = task.ittasktype, tasktype = are.taskType, startpoint = pcpn0.code, endpoint = pcpn1.code, isreturn = "N", taskstatus = "任务已创建", isdone = "未完成", carriertype = "rack", carriercode = task.carriercode, starttime = DateTime.UtcNow }).Result;
                                                }
                                                else
                                                {
                                                    WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"货架{task.carriercode}出库任务触发失败：在区域{endpoint.area}的任务, {res.message}", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                                                }
                                            }
                                        }
                                    }

                                    List<outboundreturn> outboundres = new OutboundReturnSqlBll().QueryOutboundReturnExp(new outboundreturn { cfd = area });
                                    //已经到达的任务
                                    List<taskqueues> taskqueuelist = new TaskQueuesSqlBll().QueryTaskQueuesExp(new taskqueues { cfd = area, isarrive = "Y" });
                                    foreach (taskqueues taskqueuefa in taskqueuelist)
                                    {
                                        if (taskqueuefa != null && !string.IsNullOrEmpty(taskqueuefa.usns))
                                        {
                                            //发送上位机并增加出库任务
                                            #region 出库任务回库判定-信息准备
                                            WriteSQLRes = new OutboundReturnSqlBll().AddOutboundReturn(new outboundreturn
                                            {
                                                carriertype = taskqueuefa.tasktype.Contains("MOVEAGV") ? "rack" : "box",
                                                carriercode = taskqueuefa.carriercode,
                                                isok = "Y",
                                                tlist = taskqueuefa.usns,
                                                count = taskqueuefa.usnscount,
                                                tlistlog = "",
                                                isdone = "N",
                                                ittaskcode = taskqueuefa.ittaskcode,
                                                taskcode = taskqueuefa.taskcode,
                                                cfd = taskqueuefa.cfd
                                            }).Result;
                                            #endregion
                                            int re = new TaskQueuesSqlBll().DeleteTaskQueues(taskqueuefa);
                                        }
                                    }
                                }
                            }
                            catch { }
                        }
                    }
                    catch (Exception e)
                    {
                        int re = new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") }).Result;
                    }

                    //日志清除
                    try
                    {
                        if (aas > 5000)//大概8个小时一清
                        {
                            int sa = 0;
                            List<sysoperationlog> lo = new SysOperationLogBll().QueryOperationLogExp(new sysoperationlog { operationmodel = "出库定时", operating = "出库任务下发" }, ref sa, ref sa);
                            new SysOperationLogBll().DeleteOperationLogList(lo);
                            //List<sysoperationlog> lo1 = new SysOperationLogBll().QueryOperationLogExp(new sysoperationlog { operationmodel = "出库", operating = "出库任务触发",result = "失败" }, ref sa, ref sa);
                            //new SysOperationLogBll().DeleteOperationLogList(lo1);
                            aas = 0;
                        }
                        else
                        {
                            int ua = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库定时", operating = "出库任务下发", operationlog = $"任务下发线程当前第{aas++}次运行", result = "成功", operatingtime = DateTime.UtcNow }).Result;
                        }
                    }
                    catch { }

                }
            });
        }

        /// <summary>
        /// 出库定时 呼叫任务
        /// 20251008-17:43 updat 分离呼叫任务与下发任务
        /// </summary>
        public void CallAutoPackingTask_New20251008()
        {
            Task.Run(() =>
            {
                long aas = 0;
                int ThreadSleepTime = 0;

                while (true)
                {
                    Thread.Sleep(60000);//线程1min刷新读取
                    try
                    {
                        List<setconfig> configs = new SetConfigSqlBll().QuerySetConfig();
                        if (configs == null || configs.Count <= 0) { continue; }
                        foreach (setconfig config in configs)//按照区域处理
                        {
                            try
                            {
                                if (config.isallstop || string.IsNullOrEmpty(config.outarea)) { continue; }
                                string area = config.outarea;

                                //码板点   获取区域为AutoPacking1的点位数据（重点观察货架搬运）
                                List<pointinfo> pisss = new PointSqlBll().QueryPointExp(new pointinfo { area = area });
                                //缓存点
                                List<pointinfo> pointAutoPackingBuffer = new List<pointinfo>();
                                try { pointAutoPackingBuffer = pisss.Where(o => o.device == "buffer").ToList(); } catch { }
                                pisss.RemoveAll(p => p.device == "buffer");//缓存点
                                pisss.RemoveAll(p => p.device.Contains("FixedShelf"));//固定CTU货架
                                //队列中的任务
                                List<taskqueues> taskqueue = new TaskQueuesSqlBll().QueryTaskQueuesExp(new taskqueues { cfd = area });
                                int ittaskcount = 0;
                                try
                                {
                                    // 按ittaskcode分组
                                    var groupedTasks = taskqueue
                                        .GroupBy(t => t.ittaskcode)
                                        .ToDictionary(g => g.Key, g => g.ToList());
                                    ittaskcount = groupedTasks.Count;
                                }
                                catch { }

                                ///自动码板
                                if (area.Contains("AutoPacking"))
                                {
                                    //AGV任务逻辑处理 & 缓存点逻辑处理
                                    foreach (pointinfo AutoPackingBufferinfo in pointAutoPackingBuffer)
                                    {
                                        //队列无agv任务(缓存点为空),并且it任务不超过2个,新Call任务
                                        if (AutoPackingBufferinfo.status == 2 && AutoPackingBufferinfo.occupy == 2 && !config.isautostop && ittaskcount <= 2)
                                        {
                                            Thread.Sleep(ThreadSleepTime * 60000);/*延时min*/
                                            if (ThreadSleepTime > 4)
                                            { ThreadSleepTime = 1; }
                                            //获取LMS码板任务
                                            string data = CallOther.Instance.ObtainLMSOutboundTasks_NEW("PLT", area).Result;
                                            if (!string.IsNullOrEmpty(data))
                                            {
                                                ThreadSleepTime = 0;
                                            }
                                            else { ThreadSleepTime++; }
                                        }
                                    }
                                }
                            }
                            catch { }
                        }
                    }
                    catch (Exception e)
                    {
                        int re = new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") }).Result;
                    }

                    //日志清除
                    try
                    {
                        if (aas > 600)//大概10个小时一清
                        {
                            int sa = 0;
                            List<sysoperationlog> lo = new SysOperationLogBll().QueryOperationLogExp(new sysoperationlog { operationmodel = "出库定时", operating = "出库任务呼叫" }, ref sa, ref sa);
                            new SysOperationLogBll().DeleteOperationLogList(lo);
                            aas = 0;
                        }
                        else
                        {
                            int ua = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库定时", operating = "出库任务呼叫", operationlog = $"任务呼叫线程当前第{aas++}次运行", result = "成功", operatingtime = DateTime.UtcNow }).Result;
                        }
                    }
                    catch { }

                }
            });
        }


        /// <summary>
        /// 超时close，将需要close的料框存起来，一起做close，减少对库区货架的占用
        /// 20251104-10:22 updat 进close列表
        /// </summary>
        public async Task TimeoutCloseBox()
        {
            try
            {
                //获取当前时间
                DateTime now = DateTime.Now;
                DateTime recordTime = new DateTime();
                //List<boxrackcell> withinTenMinutes = new List<boxrackcell>();
                List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCellByTime();
                foreach (var brc in brcList)//brcList为数据库boxrackcell数据
                {
                    if (brc.isok)
                    {
                        rackcellinfo rrci = new rackcellinfo();
                        if (
                            DateTime.TryParseExact(brc.time, "yyyy-MM-dd HH:mm:ss.f", CultureInfo.InvariantCulture, DateTimeStyles.None, out recordTime)
                            ||
                            DateTime.TryParseExact(brc.time, "yyyy-MM-dd HH:mm:ss.ff", CultureInfo.InvariantCulture, DateTimeStyles.None, out recordTime)
                            ||
                            DateTime.TryParseExact(brc.time, "yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture, DateTimeStyles.None, out recordTime)
                            ||
                            DateTime.TryParseExact(brc.time, "yyyy-MM-dd HH:mm:ss.ffff", CultureInfo.InvariantCulture, DateTimeStyles.None, out recordTime)
                            ||
                            DateTime.TryParseExact(brc.time, "yyyy-MM-dd HH:mm:ss.fffff", CultureInfo.InvariantCulture, DateTimeStyles.None, out recordTime)
                            ||
                            DateTime.TryParseExact(brc.time, "yyyy-MM-dd HH:mm:ss.ffffff", CultureInfo.InvariantCulture, DateTimeStyles.None, out recordTime)
                            ||
                            DateTime.TryParseExact(brc.time, "yyyy-MM-dd HH:mm:ss.fffffff", CultureInfo.InvariantCulture, DateTimeStyles.None, out recordTime)
                            )
                        {
                            // 计算时间差
                            TimeSpan difference = now - recordTime;

                            // 检查是否大于0，大于0，即满足超时条件
                            if (difference.TotalMinutes > 0)
                            {
                                //查询对应box里的所有boxcell数据
                                List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = brc.box });

                                rrci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell }).FirstOrDefault();
                                if (bcus.Count() > 0)
                                {
                                    #region  [不清空，只跳过] 查找usn不为空，且未到位的usn数据，并将其清空
                                    List<string> usns = bcus.Where(o => !string.IsNullOrEmpty(o.usn) && o.isok == false).Select(o => o.usn).ToList();
                                    if (usns.Count > 0)
                                    {
                                        continue;
                                    }
                                    #endregion

                                    //bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = item.box });
                                    //usninfo ui = new USNSqlBll().QueryUSNExp(new usninfo { usn = bcuList.FirstOrDefault().usn }).FirstOrDefault();
                                    boxcellusn bcu = bcus.Where(o => !string.IsNullOrEmpty(o.usn)).FirstOrDefault();
                                    if (bcu != null)
                                    {
                                        usninfo ui = new USNSqlBll().QueryUSNExp(new usninfo { usn = bcu.usn }).FirstOrDefault();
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
                                                    log.operationlog = $"OOB任务当前box: {brc.box} 无对应的rackcell, 请检查"; log.result = "失败";
                                                }
                                                else if (rci0 == null)
                                                {
                                                    log.operationlog = $"OOB任务当前box: {brc.box} 对应的rackcell: {brc.rackcell}被任务占用, 请检查"; log.result = "失败";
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
                                                    //2025.11.3

                                                    List<boxcellusn> bbs = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = brc.box });
                                                    string usnNames = string.Join(",", bbs.Select(p => p.usn));
                                                    await CallOther.Instance.SaveCloseBoxQueues("NewCtuTask_OOB", "OOB", brc.box, 1, usnNames, bbs.Where(o => !String.IsNullOrEmpty(o.usn)).ToList().Count, JsonConvert.SerializeObject(bbs));
                                                    //await CreatePairedTasks(rci0, rci, "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), "OOBCTU", box0, box1, brc);
                                                    log.operationlog = $"OOB任务构建执行完成"; log.result = "成功";
                                                }

                                                await new SysOperationLogBll().AddOperationLog(log);
                                            }
                                            else
                                            {
                                                //超时close
                                                string line = rrci != null ? rrci.device : "";
                                                List<boxcellusn> bbs = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = brc.box });
                                                string usnNames = string.Join(",", bbs.Select(p => p.usn));
                                                await CallOther.Instance.SaveCloseBoxQueues("NewCtuTask_In", line, brc.box, 1, usnNames, bbs.Where(o => !String.IsNullOrEmpty(o.usn)).ToList().Count, JsonConvert.SerializeObject(bbs));
                                                #region [旧逻辑] [close结果进任务队列] 2025.11.3废弃旧逻辑
                                                //await CallOther.Instance.AccessWMStoObtainLocation(bcus, brc, line: line);
                                                #endregion
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new Model.sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            }
        }

        /// <summary>
        /// 自动close料框，将结果存入任务队列里
        /// 20250901 已转移小程序
        /// </summary>
        /// <returns></returns>
        public async Task CloseBoxQueuesToTaskQueues()
        {
            //try
            //{
            //    //List<closeboxqueues> cbqList = new CloseBoxQueuesSqlBll().QueryCloseBoxQueues();
            //    List<closeboxqueues> cbqList = new CloseBoxQueuesSqlBll().QueryCloseBoxQueuesExp(new closeboxqueues { flag = "N" });
            //    var cbqss = cbqList.Select(o => new closeboxqueues
            //    {
            //        id = o.id,
            //        box = o.box,
            //        line = o.line,
            //        flag = "Y"
            //    }).ToList();
            //    foreach (var cbq in cbqList)
            //    {
            //        rackcellinfo rrci = new rackcellinfo();
            //        boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = cbq.box }).FirstOrDefault();
            //        if (brc != null)
            //        {
            //            rrci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell }).FirstOrDefault();
            //            //查询对应box里的所有boxcell数据
            //            List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = brc.box });
            //            if (bcus.Count() > 0)
            //            {
            //                #region  [不清空，只跳过] 查找usn不为空，且未到位的usn数据，并将其清空
            //                List<string> usns = bcus.Where(o => !string.IsNullOrEmpty(o.usn) && o.isok == false).Select(o => o.usn).ToList();
            //                if (usns.Count > 0)
            //                {
            //                    continue;
            //                }
            //                #endregion

            //                //bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = item.box });
            //                //usninfo ui = new USNSqlBll().QueryUSNExp(new usninfo { usn = bcuList.FirstOrDefault().usn }).FirstOrDefault();
            //                boxcellusn bcu = bcus.Where(o => !string.IsNullOrEmpty(o.usn)).FirstOrDefault();
            //                if (bcu != null)
            //                {
            //                    usninfo ui = new USNSqlBll().QueryUSNExp(new usninfo { usn = bcu.usn }).FirstOrDefault();
            //                    if (ui != null)
            //                    {
            //                        if (ui.area.Contains("OOB"))
            //                        {
            //                            sysoperationlog log = new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "构建OOB成对任务", operatingtime = DateTime.UtcNow };
            //                            //初始点位
            //                            rackcellinfo rci0 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell, occupy = 2 }).FirstOrDefault();
            //                            //目标点位
            //                            rackcellinfo rci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { area = ui.area, status = 2, occupy = 2 }).FirstOrDefault();
            //                            //起点料框
            //                            string box0 = brc.box;
            //                            //目标料框
            //                            string box1 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci.rackcell }).Select(o => o.box).FirstOrDefault();
            //                            if (string.IsNullOrEmpty(box0))
            //                            {
            //                                log.operationlog = $"OOB任务当前box: {brc.box} 无对应的rackcell, 请检查"; log.result = "失败";
            //                            }
            //                            else if (rci0 == null)
            //                            {
            //                                log.operationlog = $"OOB任务当前box: {brc.box} 对应的rackcell: {brc.rackcell}被任务占用, 请检查"; log.result = "失败";
            //                            }
            //                            else if (rci == null)
            //                            {
            //                                log.operationlog = $"OOB任务目标点位为空，可能rackcell: {ui.area} 无空闲且安全的点位"; log.result = "失败";
            //                            }
            //                            else if (string.IsNullOrEmpty(box1))
            //                            {
            //                                log.operationlog = $"OOB任务请检查初始化数据: {rci.rackcell}货架仓位对应的box料框编号为空"; log.result = "失败";
            //                            }
            //                            else
            //                            {
            //                                Dictionary<string, object> dict = new Dictionary<string, object>();
            //                                dict.Add("occupy", 1);
            //                                new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci.rackcell);
            //                                new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci0.rackcell);

            //                                //await CallOther.Instance.CreateSingleTasks(rci0, rci, "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), box0, box1, brc, "OOBCTU");
            //                                //log.operationlog = $"任务构建（单任务）执行完成"; log.result = "成功";

            //                                await new TaskQueuesSqlBll().AddTaskQueues(new taskqueues
            //                                {
            //                                    taskcode = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
            //                                    tasktype = "FACTUPufAde",
            //                                    usercallcodepath = JsonConvert.SerializeObject(new List<PositionCodePathNew>()),
            //                                    startpoint = rci0.usercallcode,
            //                                    endpoint = rci.usercallcode,
            //                                    cfd = "NewCtuTask_OOB",
            //                                    line = "",
            //                                    carriercode = brc.box,
            //                                    ittaskcode = "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
            //                                    ittasktype = "OOBCTU",
            //                                    flag = "N",
            //                                    priority = 1,
            //                                    starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
            //                                });
            //                                //await CreatePairedTasks(rci0, rci, "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), "OOBCTU", box0, box1, brc);
            //                                log.operationlog = $"OOB任务构建执行完成"; log.result = "成功";
            //                            }

            //                            await new SysOperationLogBll().AddOperationLog(log);
            //                        }
            //                        else
            //                        {
            //                            #region [旧逻辑] [CTU旧调度]
            //                            string line = rrci != null ? rrci.device : "";
            //                            //超时close
            //                            bool boo = await CallOther.Instance.AccessWMStoObtainLocation(bcus, brc, line: line);
            //                            if (boo)
            //                            {
            //                                int i = new CloseBoxQueuesSqlBll().DeleteCloseBoxQueues(cbq);
            //                            }
            //                            else
            //                            {
            //                                cbq.flag = "N";
            //                                new CloseBoxQueuesSqlBll().UpdateCloseBoxQueues(cbq);
            //                            }
            //                            #endregion
            //                        }
            //                    }
            //                }
            //                else
            //                {
            //                    int i = new CloseBoxQueuesSqlBll().DeleteCloseBoxQueues(cbq);
            //                }
            //            }
            //        }
            //        else
            //        {

            //            int i = new CloseBoxQueuesSqlBll().DeleteCloseBoxQueues(cbq);
            //        }
            //    }
            //}
            //catch (Exception e)
            //{

            //}

        }

        /// <summary>
        /// 自动发车
        /// 20250901 已转移小程序
        /// </summary>
        public async Task TimeTaskQueues()
        {
            try
            {
                List<ctuinfo> ctus = new List<ctuinfo>();

                List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCell();
                List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();
                List<taskqueues> tqs = new TaskQueuesSqlBll().QueryTaskQueuesFuzzy(new taskqueues { cfd = "NewCtuTask_In", flag = "N" });
                var tqgroups = tqs.GroupBy(o => new { o.cfd, o.line });
                //按不同触发点分组
                foreach (var tqgroup in tqgroups)
                {
                    List<ctutask> cts = new CtuTaskSqlBll().QueryCtuTaskExp(new ctutask { line = tqgroup.Key.line, isok = "未完成" });
                    if (cts.Count() > 0) continue;
                    List<taskqueues> thtq = new List<taskqueues>();
                    if (tqgroup.Count() >= 4 || tqgroup.Key.cfd.Contains("Out") || tqgroup.Key.cfd.Contains("Tally"))
                    {
                        List<taskqueues> tqtarget = tqgroup.Take(4).Select(o => new taskqueues
                        {
                            id = o.id,
                            taskcode = o.taskcode,
                            tasktype = o.tasktype,
                            usercallcodepath = o.usercallcodepath,
                            startpoint = o.startpoint,
                            endpoint = o.endpoint,
                            cfd = o.cfd,
                            line = o.line,
                            carriercode = o.carriercode,
                            ittaskcode = o.ittaskcode,
                            ittasktype = o.ittasktype,
                            priority = o.priority,
                            starttime = o.starttime,
                            isdone = o.isdone,
                            flag = "Y"
                        }).ToList();
                        new TaskQueuesSqlBll().UpdateTaskQueuesList(tqtarget);

                        await _car_semaphore.WaitAsync(); // 异步等待获取信号量
                                                          //寻找空闲CTU
                        ctuinfo ctu = QueryIdleCTU(tqgroup.Key.cfd, tqgroup.Key.line);
                        try
                        {
                            if (ctu != null && !string.IsNullOrEmpty(ctu.ctu))
                            {
                                //将同一触发点的任务循环执行
                                foreach (var tq in tqtarget)
                                {
                                    //队列里有明确终点
                                    if (!string.IsNullOrEmpty(tq.endpoint))
                                    {
                                        var rci0 = rciList.Where(o => o.usercallcode == tq.startpoint).FirstOrDefault();
                                        var rci1 = rciList.Where(o => o.usercallcode == tq.endpoint).FirstOrDefault();
                                        var brc = brcList.Where(o => o.box == tq.carriercode).FirstOrDefault();
                                        bool boo = await CallOther.Instance.CreateTasksNew(rci0, rci1, tq.ittaskcode, tq.ittasktype, brc, ctucode: ctu.ctu, line: tq.line);
                                        if (boo)
                                        {
                                            new TaskQueuesSqlBll().DeleteTaskQueues(tq);
                                        }
                                        else
                                        {
                                            tq.flag = "N";
                                            thtq.Add(tq);
                                        }
                                    }
                                    //队列里无明确终点，需要重新计算终点坐标
                                    else
                                    {
                                        if (tq.ittasktype.Contains("Tally"))
                                        {
                                            var rci0 = rciList.Where(o => o.usercallcode == tq.startpoint).FirstOrDefault();
                                            var rci1 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { area = "Tally", status = 2, occupy = 2 }).FirstOrDefault();
                                            var brc = brcList.Where(o => o.box == tq.carriercode).FirstOrDefault();
                                            if (rci1 != null)
                                            {
                                                rci1.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci1);

                                                bool boo = await CallOther.Instance.CreateTasksNew(rci0, rci1, tq.ittaskcode, tq.ittasktype, brc, ctucode: ctu.ctu, line: tq.line);
                                                if (boo)
                                                {
                                                    new TaskQueuesSqlBll().DeleteTaskQueues(tq);
                                                }
                                                else
                                                {
                                                    tq.flag = "N";
                                                    thtq.Add(tq);
                                                }
                                            }
                                            else
                                            {
                                                tq.flag = "N";
                                                thtq.Add(tq);
                                            }
                                        }
                                        else if (tq.line.Contains("Pack"))
                                        {
                                            var rci0 = rciList.Where(o => o.usercallcode == tq.startpoint).FirstOrDefault();
                                            var rci1 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { area = tq.line, status = 2, occupy = 2 }).FirstOrDefault();
                                            var brc = brcList.Where(o => o.box == tq.carriercode).FirstOrDefault();
                                            if (rci1 != null)
                                            {
                                                rci1.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci1);

                                                bool boo = await CallOther.Instance.CreateTasksNew(rci0, rci1, tq.ittaskcode, tq.ittasktype, brc, ctucode: ctu.ctu, line: tq.line);
                                                if (boo)
                                                {
                                                    new TaskQueuesSqlBll().DeleteTaskQueues(tq);
                                                }
                                                else
                                                {
                                                    tq.flag = "N";
                                                    thtq.Add(tq);
                                                }
                                            }
                                            else
                                            {
                                                tq.flag = "N";
                                                thtq.Add(tq);
                                            }
                                        }
                                    }
                                }

                                //new TaskQueuesSqlBll().UpdateTaskQueuesList(thtq);
                            }
                            else
                            {
                                thtq = tqtarget.Select(o => new taskqueues
                                {
                                    id = o.id,
                                    taskcode = o.taskcode,
                                    tasktype = o.tasktype,
                                    usercallcodepath = o.usercallcodepath,
                                    startpoint = o.startpoint,
                                    endpoint = o.endpoint,
                                    cfd = o.cfd,
                                    line = o.line,
                                    carriercode = o.carriercode,
                                    ittaskcode = o.ittaskcode,
                                    ittasktype = o.ittasktype,
                                    priority = o.priority,
                                    starttime = o.starttime,
                                    isdone = o.isdone,
                                    flag = "N"
                                }).ToList();
                                //new TaskQueuesSqlBll().UpdateTaskQueuesList(thtq);
                            }

                        }
                        catch (Exception e)
                        {

                        }
                        finally
                        {
                            new TaskQueuesSqlBll().UpdateTaskQueuesList(thtq);
                            ctu.flag = "N";
                            new CtuInfoSqlBll().UpdateCtuInfo(ctu);
                            _car_semaphore.Release(); // 释放信号量
                        }
                    }
                }
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            }
        }

        /// <summary>
        /// 自动更正货架仓位的机台有无状态
        /// 20250901 已转移小程序
        /// </summary>
        /// <returns></returns>
        public async Task UpdateRackCellStatus()
        {
            await Task.Run(() =>
            {
                try
                {
                    List<rackcellinfo> rs = new List<rackcellinfo>();

                    List<boxcellusn> bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsn();
                    List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();
                    //查询点位有机台的的点位
                    List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExpFuzzy(new rackcellinfo { status = 1 });
                    foreach (var rci in rcis)
                    {
                        List<boxrackcell> brcs = brcList.Where(o => o.rackcell == rci.rackcell).ToList();
                        foreach (var brc in brcs)
                        {
                            List<boxcellusn> bcus = bcuList.Where(o => o.box == brc.box).Where(o => !string.IsNullOrEmpty(o.usn)).ToList();
                            if (bcus.Count() == 0)
                            {
                                if (rci.status == 1)
                                {
                                    rci.status = 2;
                                    rs.Add(rci);
                                }
                            }
                            else
                            {
                                if (rci.status == 2)
                                {
                                    rci.status = 1;
                                    rs.Add(rci);
                                }
                            }
                        }
                    }

                    int i = new RackCellSqlBll().UpdateRackCellList(rs);
                }
                catch (Exception e)
                {
                    int i = new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") }).Result;
                }
            });
        }

        /// <summary>
        /// 寻找空闲CTU
        /// 20250901 已转移小程序
        /// </summary>
        /// <param name="scene">对应的使用场景</param>
        /// <param name="MultipleOrSingle">多次还是单次，默认多次</param>
        /// <returns></returns>
        public ctuinfo QueryIdleCTU(string scene, string line, bool MultipleOrSingle = true)
        {
            ctuinfo ctu = new ctuinfo();
            #region 查询符合要求的空闲CTU
            //List<ctuinfo> ctus = new CtuInfoSqlBll().QueryCtuInfoExp(new ctuinfo { scene = scene, line = line, flag = "N" });
            List<ctuinfo> ctus = new CtuInfoSqlBll().QueryCtuInfoExp(new ctuinfo { flag = "N" });
            List<string> ctucodes = ctus.Select(o => o.ctu).ToList();
            //查询空框任务数量
            List<ctutask> ctList = new CtuTaskSqlBll().QueryCtuTaskExpListCtu(ctucodes);
            var ctGroup = ctList.GroupBy(o => o.ctu).Select(o => new
            {
                Key = o.Key,
                KCount = o.Where(c => c.property == "K").Count(),
                Count = o.Count()
            });

            //多次执行任务，需要查找任务数量<5的CTU，单次执行任务则可以查找任务数量<8的CTU
            int taskcount = MultipleOrSingle ? 5 : 8;

            //选出空框数量==4的CTU编号，且ctu整体任务数，指定该CTU编号触发任务
            List<string> ctucodess = ctGroup.Where(o => o.KCount == 4).Where(o => o.Count < 8).Select(o => o.Key).ToList();
            foreach (var ctucode in ctucodess)
            {
                int ctutaskcount = ctList.Where(o => o.ctu == ctucode).Count();
                if (ctutaskcount < taskcount)
                {
                    ctu = ctus.Where(o => o.ctu == ctucode).FirstOrDefault();
                    ctu.flag = "Y";
                    new CtuInfoSqlBll().UpdateCtuInfo(ctu);
                    return ctu;
                }
            }

            return ctu;
            #endregion
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bcuList"></param>
        /// <param name="carea">初始区域</param>
        /// <param name="tarea">目标区域</param>
        /// <param name="MoveFor">ITtasktype</param>
        /// <param name="MoveBy">CTU搬运还是AGV搬运</param>
        /// <param name="CommandType">如果是从其他地方入到理货区则是：AGVCarryIn, 其他都是AGVCarryOut</param>
        /// <returns></returns>
        public async Task ToZDDDJ(string url, string content = "")
        {
            sysinterface sif1 = new sysinterface(); sif1.operationip = "10.60.209.99"; sif1.caller = "Forest"; sif1.provider = "码板机"; sif1.interfacename = url; sif1.methodparameters = content; sif1.starttime = DateTime.UtcNow;
            try
            {
                string result = await new HTTPClientBll().HttpSend(url, content);

                sif1.responsecontent = result; sif1.result = "成功";
            }
            catch (Exception e)
            {
                sif1.responsecontent = $"未返回：{e.Message}"; sif1.result = "失败";
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            }
            finally
            {
                await new SysInterfaceBll().AddInterface(sif1);
            }
        }

        /// <summary>
        /// 构建成对任务，并计入日志
        /// </summary>
        /// <param name="rci0">起点信息</param>
        /// <param name="rci">终点信息</param>
        /// <param name="ittaskcode">IT的任务id</param>
        /// <param name="ittasktype">IT的任务类型</param>
        /// <param name="carriercode0">载具编号（起点）（料框编号）</param>
        /// <param name="carriercode1">载具编号（终点）（料框编号）</param>
        /// <param name="brc">close的料框对象（起点料框）</param>
        /// <param name="tasktype">任务类型</param>
        /// <returns></returns>
        public async Task<bool> CreatePairedTasks(rackcellinfo rci0, rackcellinfo rci, string ittaskcode, string ittasktype, string carriercode0, string carriercode1, boxrackcell brc0, string tasktype = "FACTU1", string isreturn = "N", string robottaskcode = "")
        {
            carriercode0 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci0.rackcell }).FirstOrDefault().box;
            carriercode1 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci.rackcell }).FirstOrDefault().box;
            AGVRequestEntity are = new AGVRequestEntity();
            if (!string.IsNullOrEmpty(robottaskcode)) { are.robotTaskCode = robottaskcode; }
            are.taskType = tasktype;
            are.targetRoute = new List<PositionCodePathNew>();
            PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "STORAGE", code = rci0.usercallcode };
            PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "STORAGE", code = rci.usercallcode };
            are.targetRoute.Add(pcpn0);
            are.targetRoute.Add(pcpn1);
            are.extra = new Model.Extra();
            are.extra.carrierInfo = new List<CarrierInfo>();
            CarrierInfo ci = new CarrierInfo { carrierCode = rci.rack };
            are.extra.carrierInfo.Add(ci);
            TaskCode tc = new TaskCode { };
            AGVResEntity res = await new RCSBll().CreateTaskNew(are);
            if (res.errorCode == "0")
            {
                //成功
                tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = ittaskcode, ittasktype = ittasktype, tasktype = are.taskType, startpoint = rci0.usercallcode, endpoint = rci.usercallcode, isreturn = isreturn, taskstatus = "任务已创建", isdone = "未完成", carriertype = "box", carriercode = carriercode0, starttime = DateTime.UtcNow });
                await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "CTU正式任务", operationlog = $"料框{carriercode0}: 从{rci0.rackcell}搬运到{rci.rackcell},CTU码为{rci0.usercallcode}=>{rci.usercallcode},任务单号为:{tc.robotTaskCode}", result = "成功", operatingtime = DateTime.UtcNow });
            }
            else
            {
                //失败
                await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "CTU正式任务", operationlog = $"料框{carriercode0}: 从{rci0.rackcell}搬运到{rci.rackcell},CTU码为{rci0.usercallcode}=>{rci.usercallcode},任务单号为:{tc.robotTaskCode},错误信息:{res.message}", result = "失败", operatingtime = DateTime.UtcNow });

                brc0.isok = true; new BoxRackCellSqlBll().UpdateBoxRackCell(brc0);

                Dictionary<string, object> dict = new Dictionary<string, object>();
                dict.Add("occupy", 2);
                new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci.rackcell);
                new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci0.rackcell);

                //
                return false;
            }

            are.robotTaskCode = string.Empty;
            are.taskType = tasktype;
            are.targetRoute = new List<PositionCodePathNew>();
            pcpn0 = new PositionCodePathNew { seq = 1, type = "STORAGE", code = rci0.usercallcode };
            pcpn1 = new PositionCodePathNew { seq = 0, type = "STORAGE", code = rci.usercallcode };
            are.targetRoute.Add(pcpn1);
            are.targetRoute.Add(pcpn0);
            res = await new RCSBll().CreateTaskNew(are);
            if (res.errorCode == "0")
            {
                //成功
                tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = ittaskcode, ittasktype = "return", tasktype = are.taskType, startpoint = rci.usercallcode, endpoint = rci0.usercallcode, isreturn = isreturn, taskstatus = "任务已创建", isdone = "未完成", carriertype = "box", carriercode = carriercode1, starttime = DateTime.UtcNow });
                await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "CTU补空任务", operationlog = $"料框{carriercode1}: 从{rci.rackcell}搬运到{rci0.rackcell},CTU码为{rci.usercallcode}=>{rci0.usercallcode},任务单号为:{tc.robotTaskCode}", result = "成功", operatingtime = DateTime.UtcNow });
                return true;
            }
            else
            {
                //失败
                await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "CTU补空任务", operationlog = $"料框{carriercode1}: 从{rci.rackcell}搬运到{rci0.rackcell},CTU码为{rci.usercallcode}=>{rci0.usercallcode},任务单号为:{tc.robotTaskCode},错误信息:{res.message}", result = "失败", operatingtime = DateTime.UtcNow });

                brc0.isok = true; new BoxRackCellSqlBll().UpdateBoxRackCell(brc0);

                Dictionary<string, object> dict = new Dictionary<string, object>();
                dict.Add("occupy", 2);
                new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci.rackcell);
                new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci0.rackcell);
                sysoperationlog asl = new sysoperationlog()
                {
                    operationusers = "forest",
                    operationip = "10.60.209.51",
                    operationmodel = "取消RCS任务",
                    operating = "补空任务生成失败取消另一半任务",
                    operatingtime = DateTime.UtcNow
                };
                //将前面生成的任务取消掉
                AGVRequestEntity are0 = new AGVRequestEntity();
                are0.robotTaskCode = tc.robotTaskCode;
                are0.cancelType = "DROP";
                try
                {
                    AGVResEntity res0 = await new RCSBll().CancelTaskNew(are0);
                    if (res0.code == "SUCCESS")
                    {
                        asl.operationlog = $"料框{carriercode0}: 从{rci0.rackcell}搬运到{rci.rackcell},CTU码为{rci0.usercallcode}=>{rci.usercallcode},任务单号为:{are0.robotTaskCode}";
                        asl.result = "成功";
                    }
                    else
                    {
                        asl.operationlog = $"料框{carriercode0}: 从{rci0.rackcell}搬运到{rci.rackcell},CTU码为{rci0.usercallcode}=>{rci.usercallcode},任务单号为:{are0.robotTaskCode},错误信息:{res0.message}";
                        asl.result = "失败";
                    }
                }
                catch (Exception e)
                {
                    asl.operationlog = $"料框{carriercode0}: 从{rci0.rackcell}搬运到{rci.rackcell},CTU码为{rci0.usercallcode}=>{rci.usercallcode},任务单号为:{are0.robotTaskCode},错误信息:{e.Message}";
                    asl.result = "失败";
                    await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                }
                finally
                {
                    await new SysOperationLogBll().AddOperationLog(asl);
                }
                return false;
            }
        }

    }

    public class TaskCode
    {
        public string robotTaskCode { get; set; }
    }

    public class ForestToLMS
    {
        /// <summary>
        /// 厂别
        /// </summary>
        public string Plant { get; set; }
        /// <summary>
        /// 打包方式（PLT/CTN）
        /// </summary>
        public string PackMethod { get; set; }
    }

    /// <summary>
    /// LMS计算完出库任务后，通知森林系统搬运机台出库的任务集合
    /// </summary>
    public class MoveOutTaskInfo
    {
        /// <summary>
        /// 呼叫的流水号
        /// </summary>
        public string MessageID { get; set; }
        /// <summary>
        /// 厂别
        /// </summary>
        public string Plant { get; set; }
        /// <summary>
        /// 出库类型
        /// 1:有DN满板(byDN)----自动码板区
        /// 2:有DN满层----自动码板区
        /// 3:有DN散箱(CTN打包出库)----CTN打包区
        /// 4:有DN CTN打包出库(无)
        /// 5:无DN满板(by料号)----自动码板区
        /// 6.自动码板(无)
        /// 7.手动码板(无)
        /// 8.手工出库----by workstation自选
        /// </summary>
        public int MoveOutType { get; set; }
        /// <summary>
        /// DN订单
        /// </summary>
        public string DN { get; set; }
        /// <summary>
        /// 料号
        /// </summary>
        public string PN { get; set; }
        /// <summary>
        /// 手动出库目的地
        /// </summary>
        public string DestinationCode { get; set; }
        /// <summary>
        /// 满板/满层的栈板数量(例如20个满板，20个满层)
        /// </summary>
        public int PalletQty { get; set; }
        /// <summary>
        /// 满板时放单个栈板的层数
        /// 满层时放整个栈板的层数
        /// </summary>
        public int Layer { get; set; }
        /// <summary>
        /// 单层的机台数
        /// </summary>
        public int QtyPerLayer { get; set; }
        /// <summary>
        /// SN总数量
        /// </summary>
        public int SnQty { get; set; }
        /// <summary>
        /// 任务信息包含所有的USN
        /// </summary>
        public List<SNInfo> SnInfos { get; set; }
        /// <summary>
        /// 栈板类型
        /// </summary>
        public string PalletType { get; set; }
        /// <summary>
        /// 整体实际尺寸
        /// </summary>
        public string PalletSize { get; set; }
        /// <summary>
        /// 堆叠图编号
        /// </summary>
        public string Diagram { get; set; }
        /// <summary>
        /// 填充物料号
        /// </summary>
        public string FillerPN { get; set; }
        /// <summary>
        /// 机台尺寸
        /// </summary>
        public string CartonSize { get; set; }
        /// <summary>
        /// 填充物尺寸
        /// </summary>
        public string FillerSize { get; set; }
        /// <summary>
        /// MoveType=3/4时有值(有DN)
        /// Overpack Carton的详情:
        /// 如
        /// "4in1CartonQty": "2",
        /// "4in1CartonPN": "41PN.0001",
        /// 意为
        /// 有2个4和1 Carton，
        /// 4和1 Carton的外箱料号是41PN.0001
        /// </summary>
        public CTNData CTNData { get; set; }
        /// <summary>
        /// 返回结果判断
        /// Y/N
        /// </summary>
        public string Result { get; set; }
        /// <summary>
        /// 对Result的详细说明
        /// </summary>
        public string Message { get; set; }
    }
    public class SNInfo
    {
        /// <summary>
        /// LMS出库任务ID
        /// </summary>
        public string SubTaskID { get; set; }
        /// <summary>
        /// 出库任务优先级
        /// </summary>
        public int Priority { get; set; }
        /// <summary>
        /// LMS出库任务机台USN
        /// </summary>
        public List<SubTaskInfo> SubTaskInfo { get; set; }
    }
    public class SubTaskInfo
    {
        /// <summary>
        /// 机台USN
        /// </summary>
        public string USN { get; set; }
        /// <summary>
        /// 任务优先级
        /// </summary>
        public int Priority { get; set; }
        /// <summary>
        /// 外箱料号
        /// </summary>
        public string UPN { get; set; }
        /// <summary>
        /// 料框储位
        /// </summary>
        public string BoxCell { get; set; }//BOXID { get; set; }
        /// <summary>
        /// 料框编号
        /// </summary>
        public string Box { get; set; }
        /// <summary>
        /// 货架储位
        /// </summary>
        public string RackCell { get; set; }//RackID { get; set; }
        /// <summary>
        /// 货架编号
        /// </summary>
        public string Rack { get; set; }
        /// <summary>
        /// SO订单号
        /// </summary>
        public string So { get; set; }
        /// <summary>
        /// 搬运方式
        /// </summary>
        public string MoveBy { get; set; }
    }
    /// <summary>
    /// MoveType=3/4时有值(有DN)
    /// Overpack Carton的详情:
    /// 如
    /// "4in1CartonQty": "2",
    /// "4in1CartonPN": "41PN.0001",
    /// 意为
    /// 有2个4和1 Carton，
    /// 4和1 Carton的外箱料号是41PN.0001
    /// </summary>
    public class CTNData
    {
        /// <summary>
        /// 4in1CartonQty (4合1的个数)
        /// </summary>
        public int FourInOneCartonQty { get; set; }
        /// <summary>
        /// 4in1CartonPN (4合1的外箱料号)
        /// </summary>
        public string FourInOneCartonPN { get; set; }
        /// <summary>
        /// 3in1CartonQty (3合1的个数)
        /// </summary>
        public int ThreeInOneCartonQty { get; set; }
        /// <summary>
        /// 3in1CartonPN (3合1的外箱料号)
        /// </summary>
        public string ThreeInOneCartonPN { get; set; }
        /// <summary>
        /// 2in1CartonQty (2合1的个数)
        /// </summary>
        public int TwoInOneCartonQty { get; set; }
        /// <summary>
        /// 2in1CartonPN (2合1的外箱料号)
        /// </summary>
        public string TwoInOneCartonPN { get; set; }
        /// <summary>
        /// 1in1CartonQty (1合1的个数)
        /// </summary>
        public int OneInOneCartonQty { get; set; }
        /// <summary>
        /// 1in1CartonQty (1合1的外箱料号)
        /// </summary>
        public string OneInOneCartonPN { get; set; }
    }

}
