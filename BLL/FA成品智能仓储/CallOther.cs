using BLL;
using Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using static TCPCommunication.TCPSocketHelper;

namespace BLL
{
    /// <summary>
    /// 抛给WMS、SFCS、LMS
    /// </summary>
    public class CallOther
    {
        // 类加载时立即初始化
        private static readonly CallOther _instance = new CallOther();
        private CallOther() { }
        public static CallOther Instance => _instance;
        // 异步锁
        private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1); // 1 表示最大允许同时执行的线程数

        //private ServiceReference.WebServiceSoapClient soapClient = new ServiceReference.WebServiceSoapClient();

        public Dictionary<string, Socket> clients = new Dictionary<string, Socket>();
        ///// <summary>
        ///// 访问SFCS的service获取站别
        ///// </summary>
        ///// <param name="usn">当前USN</param>
        ///// <param name="stagecode">下一个站别:当前站别EC，但是要传入下一个站别SN</param>
        ///// <returns></returns>
        //public async Task<string> CheckRoute(string usn, string stagecode = "SN")
        //{
        //    string checkResult = soapClient.CheckRoute(usn.ToUpper(), stagecode);

        //    return checkResult;
        //}

        public async Task<string> HttpSendWMS(string Url, string json)
        {

            try
            {
                string result = await new HTTPClientBll().HttpSend(Url, json);
                ToForestData tfd = JsonConvert.DeserializeObject<ToForestData>(result);
                if (tfd == null)
                {
                    Thread.Sleep(500);
                    return await HttpSendWMS(Url, json);
                }
                else if (tfd.message.Contains("unique constraint (WMS.PK_WMSINVENTORY)"))//2个料框在同一秒内请求store in ，不符合WMS label ID 规则，森林系统重抛
                {
                    Thread.Sleep(500);
                    return await HttpSendWMS(Url, json);
                }
                return result;
            }
            catch (Exception e)
            {
                Thread.Sleep(500);
                return await HttpSendWMS(Url, json);
            }
        }
        /// <summary>
        /// 访问WMS获取LCS区域
        /// 2025.10.30 updat 任务统计outtask
        /// </summary>
        /// <param name="bcuList"></param>
        /// <param name="box"></param>
        /// <returns></returns>
        public async Task<bool> AccessWMStoObtainLocation(List<boxcellusn> bcuList, boxrackcell brc, string cfd = "NewCtuTask_In", string line = "", string tasktype = "FACTUPufAde")
        {
            //if (!brc.disable)
            //{
            //if (brc.isok)
            //{
            //brc.isok = false;
            //UpdateBoxRackCell(brc);

            //new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
            List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCell();

            ToWMSData twd = new ToWMSData();
            twd.AGVGroup = "LCS";
            twd.TaskId = "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
            twd.CommandType = "AGVCarryIn";
            twd.TaskType = "AllocateRack";
            List<AllocationBox> abList = new List<AllocationBox>();
            foreach (var bb in bcuList)
            {
                List<usninfo> uiList = new USNSqlBll().QueryUSNObj("usn", bb.usn);
                foreach (var ui in uiList)
                {
                    if (!string.IsNullOrEmpty(ui.usn))
                    {
                        AllocationBox ab = new AllocationBox();
                        ab.PackingSlipFlag = ui.packingslip == "Y" ? true : false;
                        ab.Plant = ui.plant;
                        ab.Area = ui.area;
                        ab.Warehouse = ui.storeloc;
                        ab.Box = brc.box;
                        ab.BoxCell = ui.boxcell;
                        ab.USN = ui.usn;
                        ab.USNExtendInfos = JsonConvert.DeserializeObject<object>(ui.forwms);
                        abList.Add(ab);
                    }
                }
            }
            twd.data = abList;
            if (abList.Count == 0)
            {
                //brc.isok = true;
                //UpdateBoxRackCell(brc);
                return false;
            }
            sysinterface sif1 = new sysinterface(); sif1.operationip = "10.60.209.51"; sif1.caller = "Forest"; sif1.provider = "WMS"; sif1.interfacename = "/AGVTask/FeedbackToWMS/AllocateRack"; sif1.methodparameters = JsonConvert.SerializeObject(twd); sif1.starttime = DateTime.UtcNow;
            var sw = new Stopwatch();
            ToForestData tfd = new ToForestData();
            try
            {
                sw.Start();
                string Url = "https://wms20-wcq.wcq-sat-prd-01.k8s.wistron.com/wms/wmexternal/AGVTask/FeedbackToWMS";

                string result = await HttpSendWMS(Url, JsonConvert.SerializeObject(twd));
                tfd = JsonConvert.DeserializeObject<ToForestData>(result);

                sw?.Stop();
                sif1.timeconsuming = sw.ElapsedMilliseconds.ToString();

                if (tfd.result == null)
                {
                    sif1.responsecontent = result; sif1.result = "失败";
                    if (tfd.message.Contains("USN already store in") || tfd.message.Contains("USN or Box already allocated"))
                    {
                        int i = new CloseBoxQueuesSqlBll().DeleteCloseBoxQueuesObj("box", brc.box);
                    }
                    else
                    {
                        //brc.isok = true;
                        //UpdateBoxRackCell(brc);

                        //int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
                    }
                    return false;
                }
                else
                {
                    if (tfd.flag == true) sif1.result = "成功";
                    else
                    {
                        sif1.result = "失败";
                        if (tfd.message.Contains("USN already store in") || tfd.message.Contains("USN or Box already allocated"))
                        {
                            int i = new CloseBoxQueuesSqlBll().DeleteCloseBoxQueuesObj("box", brc.box);
                            //new CloseBoxQueuesSqlBll().DeleteCloseBoxQueuesObj("box", brc.box);
                        }
                    }
                    sif1.responsecontent = result;
                }
            }
            catch (Exception e)
            {
                //brc.isok = true;
                //UpdateBoxRackCell(brc);

                //int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
                sif1.responsecontent = $"{e.Message}"; sif1.result = "失败";
                sysexceptionrecord ex = new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") };
                await AddException(ex);
                //await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                return false;
            }
            finally
            {
                await AddInterface(sif1);
                //await new SysInterfaceBll().AddInterface(sif1);
            }

            await _semaphore.WaitAsync(); // 异步等待获取信号量

            List<ResultAllocationBox> rabList = new List<ResultAllocationBox>();
            sysoperationlog log = new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "Close料框", operating = "进入队列", operatingtime = DateTime.UtcNow };
            rackcellinfo rci0 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell, occupy = 2 }).FirstOrDefault();

            try
            {
                if (rci0 == null)
                {
                    log.operationlog = $"当前box: {brc.box} 对应的rackcell: {brc.rackcell}被任务占用, 请检查"; log.result = "失败";

                    //brc.isok = true;
                    //UpdateBoxRackCell(brc);

                    //int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);

                    //正式任务触发失败，通知WMS取消分配信息
                    await CancelAllocationOfLocation(brc.box);
                    await AddOperationLog(log);
                    return false;
                }
                rabList = JsonConvert.DeserializeObject<List<ResultAllocationBox>>(tfd.result.ToString());
                foreach (var item in rabList)
                {
                    if (item.Area.Contains("LCS"))
                    {
                        List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExpList(item.RackCellScope.ToList());
                        rackcellinfo rci = rcis.Where(o => o.status == 2 && o.occupy == 2).FirstOrDefault();

                        if (rci != null)
                        {
                            bool boo = false;

                            List<taskrelationship> trss = new TaskRelationshipSqlBll().QueryTaskRelationshipExp(new taskrelationship { endpoint = rci.usercallcode });
                            if (trss.Any(t => t.ittasktype != "CTU背空框" && t.isdone == "未完成"))
                            {
                                boo = true;
                            }

                            List<taskqueues> tqs = new TaskQueuesSqlBll().QueryTaskQueuesExp(new taskqueues { endpoint = rci.usercallcode });
                            if (tqs.Count() > 0)
                            {
                                boo = true;
                            }

                            if (boo)
                            {
                                rci.occupy = 1;
                                UpdateRackCell(rci);
                                rci = null;
                            }
                        }

                        if (rci == null)
                        {
                            log.operationlog = $"WMS为box: {brc.box} 分配的范围中{string.Join(",", item.RackCellScope.ToList())}均无空闲且安全的点位"; log.result = "失败";

                            //brc.isok = true;
                            //UpdateBoxRackCell(brc);

                            //int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);

                            #region 修正有无机台状态
                            List<rackcellinfo> rs = new List<rackcellinfo>();
                            //查询点位有机台的的点位
                            foreach (var rr in rcis)
                            {
                                List<boxrackcell> brcs = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rr.rackcell }).ToList();
                                foreach (var bb in brcs)
                                {
                                    List<boxcellusn> bcus = bcuList.Where(o => o.box == bb.box).Where(o => !string.IsNullOrEmpty(o.usn)).ToList();
                                    if (bcus.Count() == 0)
                                    {
                                        if (rr.status == 1)
                                        {
                                            rr.status = 2;
                                            rs.Add(rr);
                                        }
                                    }
                                    else
                                    {
                                        if (rr.status == 2)
                                        {
                                            rr.status = 1;
                                            rs.Add(rr);
                                        }
                                    }
                                }
                            }
                            int i = new RackCellSqlBll().UpdateRackCellList(rs);
                            #endregion
                            //正式任务触发失败，通知WMS取消分配信息
                            await CancelAllocationOfLocation(brc.box);
                            await AddOperationLog(log);
                            return false;
                        }
                        else
                        {
                            rci.occupy = 1;
                            UpdateRackCell(rci);
                            //查询当前目标点位所在货架是否存在出库任务
                            long count = new OutboundReturnSqlBll().QueryOutboundReturnFuzzy(new outboundreturn { carriercode = rci.rack }).Count();
                            if (count > 0)
                            {
                                log.operationlog = $"WMS为box: {brc.box} 分配的范围中{string.Join(",", item.RackCellScope.ToList())}, 货架被出库任务占用"; log.result = "失败";

                                //brc.isok = true;
                                //UpdateBoxRackCell(brc);

                                //int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);

                                rci.occupy = 2;
                                UpdateRackCell(rci);
                                //目标点位所在货架存在出库任务，通知WMS取消分配信息
                                await CancelAllocationOfLocation(brc.box);
                                await AddOperationLog(log);
                                return false;
                            }
                            //查询当前目标点位所在货架是否存在出库任务
                            long count1 = new TaskQueuesSqlBll().QueryTaskQueuesFuzzy(new taskqueues { carriercode = rci.rack }).Count();
                            if (count1 > 0)
                            {
                                log.operationlog = $"WMS为box: {brc.box} 分配的范围中{string.Join(",", item.RackCellScope.ToList())}, 货架被出库任务占用"; log.result = "失败";

                                //brc.isok = true;
                                //UpdateBoxRackCell(brc);

                                //int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);

                                rci.occupy = 2;
                                UpdateRackCell(rci);
                                //目标点位所在货架存在出库任务，通知WMS取消分配信息
                                await CancelAllocationOfLocation(brc.box);
                                await AddOperationLog(log);
                                return false;
                            }
                        }
                        if (!rci.area.Contains("LCS"))
                        {
                            log.operationlog = $"WMS为box: {brc.box} 分配的范围中{string.Join(",", item.RackCellScope.ToList())},均不在库区"; log.result = "失败";

                            //brc.isok = true;
                            //UpdateBoxRackCell(brc);

                            //int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);

                            rci.occupy = 2;
                            UpdateRackCell(rci);
                            //正式任务触发失败，通知WMS取消分配信息
                            await CancelAllocationOfLocation(brc.box);
                            await AddOperationLog(log);
                            return false;
                        }
                        string box1 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci.rackcell }).Select(o => o.box).FirstOrDefault();
                        if (box1 == null)
                        {
                            log.operationlog = $"请检查初始化数据: {rci.rackcell}货架仓位对应的box料框编号为空"; log.result = "失败";

                            //brc.isok = true;
                            //UpdateBoxRackCell(brc);

                            //int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);

                            rci.occupy = 2;
                            UpdateRackCell(rci);
                            //正式任务触发失败，通知WMS取消分配信息
                            await CancelAllocationOfLocation(brc.box);
                            await AddOperationLog(log);
                            return false;
                        }

                        List<rackcellinfo> rss = new List<rackcellinfo>();
                        rci0.occupy = 1; rss.Add(rci0);
                        rci.occupy = 1; rss.Add(rci);
                        UpdateRackCellList(rss);
                        //new RackCellSqlBll().UpdateRackCellList(rss);

                        //brc.isok = false;
                        //UpdateBoxRackCell(brc);

                        #region [新] 2025/07/26 更新新逻辑，不直接呼叫CTU执行任务，存入队列中，满4发车
                        string taskcodea = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                        await AddTaskQueues(new taskqueues
                        {
                            taskcode = taskcodea,
                            tasktype = "FACTUPufAde",
                            usercallcodepath = JsonConvert.SerializeObject(new List<PositionCodePathNew>()),
                            startpoint = rci0.usercallcode,
                            endpoint = rci.usercallcode,
                            cfd = cfd,
                            line = line,
                            carriercode = brc.box,
                            ittaskcode = twd.TaskId,
                            ittasktype = twd.TaskType,
                            flag = "N",
                            priority = 1,
                            starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                        });
                        //task任务统计处理
                        try
                        {
                            List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = brc.box });
                            int usncount = bcus.Where(o => !string.IsNullOrEmpty(o.usn)).Count();

                            outtaskinfo taskinfo = new OutTaskSqlBll().QueryOutTaskExp(new outtaskinfo { ittaskcode = "00", carriercode = brc.box }).FirstOrDefault();
                            if (taskinfo != null && !string.IsNullOrEmpty(taskinfo.carriercode))
                            {
                                taskinfo.subtaskid = taskcodea;
                                taskinfo.ittaskcode = twd.TaskId;
                                taskinfo.tasktype = "IN";
                                taskinfo.ittasktype = twd.TaskType;
                                taskinfo.line = line;
                                taskinfo.starttime = DateTime.UtcNow.AddHours(8);
                                taskinfo.usncount = usncount.ToString();
                                new OutTaskSqlBll().UpdateOutTask(taskinfo);
                            }
                            else
                            {
                                await AddOutTask(new outtaskinfo
                                {
                                    subtaskid = taskcodea,
                                    ittaskcode = twd.TaskId,
                                    tasktype = "IN",
                                    ittasktype = twd.TaskType,
                                    carriertype = "box",
                                    carriercode = brc.box,
                                    line = line,
                                    closetime = DateTime.UtcNow.AddHours(8),
                                    starttime = DateTime.UtcNow.AddHours(8),
                                    system = "WMS",
                                    taskusninfo = "",
                                    usnscount = 0,
                                    priority = 1,
                                    subtaskinfo = "",
                                    usncount = usncount.ToString()
                                });
                            }
                        }
                        catch { }

                        #endregion
                        log.operationlog = $"当前box: {brc.box} : {twd.TaskType}任务已进入队列:{rci0.rackcell}=>{rci.rackcell},CTU码为:{rci0.usercallcode}=>{rci.usercallcode}"; log.result = "成功";
                        await AddOperationLog(log);
                        return true;
                    }
                    else if (item.Area.Contains("Tally"))
                    {
                        List<string> boxs = item.BOX.ToList();

                        List<string> rackcellList = new BoxRackCellSqlBll().QueryBoxRackCellExpList(boxs).Select(o => o.rackcell).ToList();

                        List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExpList(rackcellList);
                        foreach (var i1 in rcis)
                        {
                            if (i1.area == "Tally")
                            {
                                continue;
                            }
                            rackcellinfo rci = rciList.Where(o => o.area == "Tally" && o.status == 2 && o.occupy == 2).FirstOrDefault();
                            boxrackcell bb = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = i1.rackcell }).FirstOrDefault();


                            if (rci != null)
                            {
                                bool boo = false;

                                List<taskrelationship> trss = new TaskRelationshipSqlBll().QueryTaskRelationshipExp(new taskrelationship { endpoint = rci.usercallcode });
                                if (trss.Any(t => t.ittasktype != "CTU背空框" && t.isdone == "未完成"))
                                {
                                    boo = true;
                                }

                                List<taskqueues> tqs = new TaskQueuesSqlBll().QueryTaskQueuesExp(new taskqueues { endpoint = rci.usercallcode });
                                if (tqs.Count() > 0)
                                {
                                    boo = true;
                                }

                                if (boo)
                                {
                                    rci.occupy = 1;
                                    UpdateRackCell(rci);
                                    rci = null;
                                }
                            }

                            if (rci == null)
                            {
                                log.operationlog = $"当前box: {bb.box} : 理货区的范围中均无空闲且安全的点位, 已添加到队列中"; log.result = "失败";

                                #region 修正有无机台状态
                                //List<rackcellinfo> rciss = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { area = "Tally"});
                                //List<rackcellinfo> rs = new List<rackcellinfo>();
                                ////查询点位有机台的的点位
                                //foreach (var rr in rciss)
                                //{
                                //    List<boxrackcell> brcs = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rr.rackcell }).ToList();
                                //    foreach (var bb1 in brcs)
                                //    {
                                //        List<boxcellusn> bcus = bcuList.Where(o => o.box == bb1.box).Where(o => !string.IsNullOrEmpty(o.usn)).ToList();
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
                                i1.occupy = 1;
                                UpdateRackCell(i1);
                                //new RackCellSqlBll().UpdateRackCell(i1);
                                string taskcodea = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                                await AddTaskQueues(new taskqueues
                                {
                                    taskcode = taskcodea,
                                    tasktype = "FACTUPufAde",
                                    //usercallcodepath = JsonConvert.SerializeObject(are.targetRoute),
                                    startpoint = i1.usercallcode,
                                    endpoint = "",
                                    cfd = "NewCtuTask_Tally",
                                    line = "",
                                    carriercode = bb.box,
                                    ittaskcode = twd.TaskId,
                                    ittasktype = "Tally",
                                    flag = "N",
                                    priority = 1,
                                    starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                                });
                                //task任务统计处理
                                try
                                {
                                    List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = bb.box });
                                    int usncount = bcus.Where(o => !string.IsNullOrEmpty(o.usn)).Count();

                                    outtaskinfo taskinfo = new OutTaskSqlBll().QueryOutTaskExp(new outtaskinfo { ittaskcode = "00", carriercode = bb.box }).FirstOrDefault();
                                    if (taskinfo != null && !string.IsNullOrEmpty(taskinfo.carriercode))
                                    {
                                        taskinfo.subtaskid = taskcodea;
                                        taskinfo.ittaskcode = twd.TaskId;
                                        taskinfo.tasktype = "TALLY";
                                        taskinfo.ittasktype = "Tally";
                                        taskinfo.line = line;
                                        taskinfo.starttime = DateTime.UtcNow.AddHours(8);
                                        taskinfo.usncount = usncount.ToString();
                                        new OutTaskSqlBll().UpdateOutTask(taskinfo);
                                    }
                                    else
                                    {
                                        await AddOutTask(new outtaskinfo
                                        {
                                            subtaskid = taskcodea,
                                            ittaskcode = twd.TaskId,
                                            tasktype = "TALLY",
                                            ittasktype = "Tally",
                                            carriertype = "box",
                                            carriercode = bb.box,
                                            line = line,
                                            taskusninfo = "",
                                            usnscount = 0,
                                            priority = 1,
                                            subtaskinfo = "",
                                            closetime = DateTime.UtcNow.AddHours(8),
                                            starttime = DateTime.UtcNow.AddHours(8),
                                            system = "WMS",
                                            usncount = usncount.ToString()
                                        });
                                    }
                                }
                                catch { }

                                log.operationlog = $"当前box: {bb.box} : Tally任务已进入队列:无终点可用，待执行时重选终点{i1.rackcell}=>xxx,CTU码为:{i1.usercallcode}=>xxx"; log.result = "成功";
                                await AddOperationLog(log);

                                //理货任务进队列，不清除掉自身的任务占用
                                //await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库任务", operating = "出库任务触发", operationlog = $"货架{i2.rack}出库任务触发失败：在区域{pi.area}的任务, {res.message}", result = "失败", operatingtime = DateTime.UtcNow });
                                //Dictionary<string, object> d = new Dictionary<string, object>(); d.Add("occupy", 2); new PointSqlBll().UpdatePointObj(d, "usercallcode", pi.usercallcode);

                                //理货任务进队列，无需解除掉料框状态
                                //brc.isok = true;
                                //int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
                                //return false;
                            }
                            else
                            {
                                rci.occupy = 1;
                                UpdateRackCell(rci);
                                string box1 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci.rackcell }).Select(o => o.box).FirstOrDefault();
                                if (box1 == null)
                                {
                                    log.operationlog = $"当前box: {bb.box} : Tally: 请检查初始化数据: {rci.rackcell}货架仓位对应的box料框编号为空"; log.result = "失败";

                                    //brc.isok = true;
                                    //UpdateBoxRackCell(brc);

                                    //int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
                                    rci.occupy = 2;
                                    UpdateRackCell(rci);
                                    await AddOperationLog(log);
                                    return false;
                                }
                                List<rackcellinfo> rss = new List<rackcellinfo>();
                                i1.occupy = 1; rss.Add(i1);
                                rci.occupy = 1; rss.Add(rci);
                                UpdateRackCellList(rss);
                                //new RackCellSqlBll().UpdateRackCellList(rss);

                                //brc.isok = false;
                                //UpdateBoxRackCell(brc);

                                //new BoxRackCellSqlBll().UpdateBoxRackCell(brc);

                                #region [新] 2025/07/26 更新新逻辑，不直接呼叫CTU执行任务，存入队列中，满4发车
                                string taskcodea = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                                await AddTaskQueues(new taskqueues
                                {
                                    taskcode = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                                    tasktype = "FACTUPufAde",
                                    usercallcodepath = JsonConvert.SerializeObject(new List<PositionCodePathNew>()),
                                    startpoint = i1.usercallcode,
                                    endpoint = rci.usercallcode,
                                    cfd = "NewCtuTask_Tally",
                                    line = rci.device,
                                    carriercode = bb.box,
                                    ittaskcode = twd.TaskId,
                                    ittasktype = "Tally",
                                    flag = "N",
                                    priority = 1,
                                    starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                                });
                                //task任务统计处理
                                try
                                {
                                    List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = bb.box });
                                    int usncount = bcus.Where(o => !string.IsNullOrEmpty(o.usn)).Count();

                                    outtaskinfo taskinfo = new OutTaskSqlBll().QueryOutTaskExp(new outtaskinfo { ittaskcode = "00", carriercode = bb.box }).FirstOrDefault();
                                    if (taskinfo != null && !string.IsNullOrEmpty(taskinfo.carriercode))
                                    {
                                        taskinfo.subtaskid = taskcodea;
                                        taskinfo.ittaskcode = twd.TaskId;
                                        taskinfo.tasktype = "TALLY";
                                        taskinfo.ittasktype = "Tally";
                                        taskinfo.line = line;
                                        taskinfo.starttime = DateTime.UtcNow.AddHours(8);
                                        taskinfo.usncount = usncount.ToString();
                                        new OutTaskSqlBll().UpdateOutTask(taskinfo);
                                    }
                                    else
                                    {
                                        await AddOutTask(new outtaskinfo
                                        {
                                            subtaskid = taskcodea,
                                            ittaskcode = twd.TaskId,
                                            tasktype = "TALLY",
                                            ittasktype = "Tally",
                                            carriertype = "box",
                                            carriercode = bb.box,
                                            line = line,
                                            taskusninfo = "",
                                            usnscount = 0,
                                            priority = 1,
                                            subtaskinfo = "",
                                            closetime = DateTime.UtcNow.AddHours(8),
                                            starttime = DateTime.UtcNow.AddHours(8),
                                            system = "WMS",
                                            usncount = usncount.ToString()
                                        });
                                    }
                                }
                                catch { }
                                #endregion
                                log.operationlog = $"当前box: {bb.box} : Tally任务已进入队列:{i1.rackcell}=>{rci.rackcell},CTU码为:{i1.usercallcode}=>{rci.usercallcode}"; log.result = "成功";
                                await AddOperationLog(log);
                            }
                        }

                        string area = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell }).Select(o => o.area).FirstOrDefault();
                        if (area == "Tally")
                        {
                            //任务执行后，将机台理货的料框信息，存入表里，以供查询（完成任务时查询表里料框是否到位完成，若到位完成，开始理货）
                            await AddOutWarehouse(new outwarehouse { robottaskcode = "理货任务", tlist = string.Join(",", boxs), count = boxs.Count() - 1, isdone = "未完成" + "," + brc.box });
                            //await new OutWarehouseSqlBll().AddOutWarehouse(new outwarehouse { robottaskcode = "理货任务", tlist = string.Join(",", boxs), count = boxs.Count() - 1, isdone = "未完成" + "," + brc.box });
                        }
                        else
                        {
                            //任务执行后，将机台理货的料框信息，存入表里，以供查询（完成任务时查询表里料框是否到位完成，若到位完成，开始理货）
                            await AddOutWarehouse(new outwarehouse { robottaskcode = "理货任务", tlist = string.Join(",", boxs), count = boxs.Count(), isdone = "未完成" });
                            //await new OutWarehouseSqlBll().AddOutWarehouse(new outwarehouse { robottaskcode = "理货任务", tlist = string.Join(",", boxs), count = boxs.Count(), isdone = "未完成" });
                        }
                        return true;
                    }
                    else
                    {
                        //close料框结果不在LCS区域，通知WMS取消分配信息
                        await CancelAllocationOfLocation(brc.box);
                    }
                    return true;
                }

                //brc.isok = true;
                //UpdateBoxRackCell(brc);
                return false;
            }
            catch (Exception e)
            {
                //brc.isok = true;
                //UpdateBoxRackCell(brc);

                //int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);

                //正式任务触发失败，通知WMS取消分配信息
                await CancelAllocationOfLocation(brc.box);

                log.operationlog = $"任务构建失败：{e.Message}"; log.result = "失败";
                await AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                //await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                await AddOperationLog(log);
                return false;
            }
            finally
            {
                //await AddOperationLog(log);
                //await new SysOperationLogBll().AddOperationLog(log);
                _semaphore.Release(); // 释放信号量
            }
            //}
            //else
            //{
            //    await AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "Close料框", operating = "料框不可用", operationlog = $"当前料框{brc.box}的状态不可用已停止继续申请", result = "失败", operatingtime = DateTime.UtcNow });
            //    return false;
            //}
            //}
            //else
            //{
            //    await AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "禁用料框的禁用", operating = "访问WMS接口AllocateRack", operationlog = $"当前料框{brc.box}的 修改状态 被禁用，不允许修改料框自身状态，请等待下一个循环", result = "成功", operatingtime = DateTime.UtcNow });
            //    //await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "禁用料框的禁用", operating = "访问WMS接口AllocateRack", operationlog = $"当前料框{brc.box}的 修改状态 被禁用，不允许修改料框自身状态，请等待下一个循环", result = "成功", operatingtime = DateTime.UtcNow });
            //    return false;
            //}
        }
        public async Task<bool> AccessWMStoObtainLocationNew(List<boxcellusn> bcuList, boxrackcell brc, string cfd = "NewCtuTask_In", string line = "", string tasktype = "FACTUPufAde")
        {
            List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCell();
            ToWMSData twd = new ToWMSData();
            twd.AGVGroup = "LCS";
            twd.TaskId = "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
            twd.CommandType = "AGVCarryIn";
            twd.TaskType = "AllocateRack";
            List<AllocationBox> abList = new List<AllocationBox>();
            foreach (var bb in bcuList)
            {
                List<usninfo> uiList = new USNSqlBll().QueryUSNObj("usn", bb.usn);
                foreach (var ui in uiList)
                {
                    if (!string.IsNullOrEmpty(ui.usn))
                    {
                        AllocationBox ab = new AllocationBox();
                        ab.PackingSlipFlag = ui.packingslip == "Y" ? true : false;
                        ab.Plant = ui.plant;
                        ab.Area = ui.area;
                        ab.Warehouse = ui.storeloc;
                        ab.Box = brc.box;
                        ab.BoxCell = ui.boxcell;
                        ab.USN = ui.usn;
                        ab.USNExtendInfos = JsonConvert.DeserializeObject<object>(ui.forwms);
                        abList.Add(ab);
                    }
                }
            }
            twd.data = abList;
            if (abList.Count == 0) return false;

            sysinterface sif1 = new sysinterface(); sif1.operationip = "10.60.209.51"; sif1.caller = "Forest"; sif1.provider = "WMS"; sif1.interfacename = "/AGVTask/FeedbackToWMS/AllocateRack"; sif1.methodparameters = JsonConvert.SerializeObject(twd); sif1.starttime = DateTime.UtcNow;
            var sw = new Stopwatch();
            ToForestData tfd = new ToForestData();
            try
            {
                sw.Start();
                string Url = "https://wms20-wcq.wcq-sat-prd-01.k8s.wistron.com/wms/wmexternal/AGVTask/FeedbackToWMS";

                string result = await HttpSendWMS(Url, JsonConvert.SerializeObject(twd));
                tfd = JsonConvert.DeserializeObject<ToForestData>(result);

                sw?.Stop();
                sif1.timeconsuming = sw.ElapsedMilliseconds.ToString();

                if (tfd.result == null)
                {
                    sif1.responsecontent = result; sif1.result = "失败";
                    if (tfd.message.Contains("USN already store in") || tfd.message.Contains("USN or Box already allocated"))
                    {
                        int i = new CloseBoxQueuesSqlBll().DeleteCloseBoxQueuesObj("box", brc.box);
                    }
                    return false;
                }
                else
                {
                    if (tfd.flag == true) sif1.result = "成功";
                    else
                    {
                        sif1.result = "失败";
                        if (tfd.message.Contains("USN already store in") || tfd.message.Contains("USN or Box already allocated"))
                        {
                            int i = new CloseBoxQueuesSqlBll().DeleteCloseBoxQueuesObj("box", brc.box);
                        }
                    }
                    sif1.responsecontent = result;
                }
            }
            catch (Exception e)
            {
                sif1.responsecontent = $"{e.Message}"; sif1.result = "失败";
                sysexceptionrecord ex = new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") };
                await AddException(ex);
                return false;
            }
            finally
            {
                await AddInterface(sif1);
            }

            await _semaphore.WaitAsync(); // 异步等待获取信号量

            List<ResultAllocationBox> rabList = new List<ResultAllocationBox>();
            sysoperationlog log = new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "Close料框", operating = "进入队列", operatingtime = DateTime.UtcNow };
            rackcellinfo rci0 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell, occupy = 2 }).FirstOrDefault();
            try
            {
                if (rci0 == null)
                {
                    log.operationlog = $"当前box: {brc.box} 对应的rackcell: {brc.rackcell}被任务占用, 请检查"; log.result = "失败";

                    //正式任务触发失败，通知WMS取消分配信息
                    await CancelAllocationOfLocation(brc.box);
                    await AddOperationLog(log);
                    return false;
                }
                rabList = JsonConvert.DeserializeObject<List<ResultAllocationBox>>(tfd.result.ToString());
                foreach (var item in rabList)
                {
                    if (item.Area.Contains("LCS"))
                    {
                        List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExpList(item.RackCellScope.ToList());
                        rackcellinfo rci = rcis.Where(o => o.status == 2 && o.occupy == 2).FirstOrDefault();

                        if (rci != null)
                        {
                            bool boo = false;

                            List<taskrelationship> trss = new TaskRelationshipSqlBll().QueryTaskRelationshipExp(new taskrelationship { endpoint = rci.usercallcode });
                            if (trss.Any(t => t.ittasktype != "CTU背空框" && t.isdone == "未完成"))
                            {
                                boo = true;
                            }

                            List<taskqueues> tqs = new TaskQueuesSqlBll().QueryTaskQueuesExp(new taskqueues { endpoint = rci.usercallcode });
                            if (tqs.Count() > 0)
                            {
                                boo = true;
                            }

                            if (boo)
                            {
                                rci.occupy = 1;
                                UpdateRackCell(rci);
                                rci = null;
                            }
                        }

                        if (rci == null)
                        {
                            log.operationlog = $"WMS为box: {brc.box} 分配的范围中{string.Join(",", item.RackCellScope.ToList())}均无空闲且安全的点位"; log.result = "失败";

                            #region 修正有无机台状态
                            List<rackcellinfo> rs = new List<rackcellinfo>();
                            //查询点位有机台的的点位
                            foreach (var rr in rcis)
                            {
                                List<boxrackcell> brcs = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rr.rackcell }).ToList();
                                foreach (var bb in brcs)
                                {
                                    List<boxcellusn> bcus = bcuList.Where(o => o.box == bb.box).Where(o => !string.IsNullOrEmpty(o.usn)).ToList();
                                    if (bcus.Count() == 0)
                                    {
                                        if (rr.status == 1)
                                        {
                                            rr.status = 2;
                                            rs.Add(rr);
                                        }
                                    }
                                    else
                                    {
                                        if (rr.status == 2)
                                        {
                                            rr.status = 1;
                                            rs.Add(rr);
                                        }
                                    }
                                }
                            }
                            int i = new RackCellSqlBll().UpdateRackCellList(rs);
                            #endregion
                            //正式任务触发失败，通知WMS取消分配信息
                            await CancelAllocationOfLocation(brc.box);
                            await AddOperationLog(log);
                            return false;
                        }
                        else
                        {
                            rci.occupy = 1;
                            UpdateRackCell(rci);
                            //查询当前目标点位所在货架是否存在出库任务
                            long count = new OutboundReturnSqlBll().QueryOutboundReturnFuzzy(new outboundreturn { carriercode = rci.rack }).Count();
                            if (count > 0)
                            {
                                log.operationlog = $"WMS为box: {brc.box} 分配的范围中{string.Join(",", item.RackCellScope.ToList())}, 货架被出库任务占用"; log.result = "失败";

                                rci.occupy = 2;
                                UpdateRackCell(rci);
                                //目标点位所在货架存在出库任务，通知WMS取消分配信息
                                await CancelAllocationOfLocation(brc.box);
                                await AddOperationLog(log);
                                return false;
                            }
                            //查询当前目标点位所在货架是否存在出库任务
                            long count1 = new TaskQueuesSqlBll().QueryTaskQueuesFuzzy(new taskqueues { carriercode = rci.rack }).Count();
                            if (count1 > 0)
                            {
                                log.operationlog = $"WMS为box: {brc.box} 分配的范围中{string.Join(",", item.RackCellScope.ToList())}, 货架被出库任务占用"; log.result = "失败";

                                rci.occupy = 2;
                                UpdateRackCell(rci);
                                //目标点位所在货架存在出库任务，通知WMS取消分配信息
                                await CancelAllocationOfLocation(brc.box);
                                await AddOperationLog(log);
                                return false;
                            }
                        }
                        if (!rci.area.Contains("LCS"))
                        {
                            log.operationlog = $"WMS为box: {brc.box} 分配的范围中{string.Join(",", item.RackCellScope.ToList())},均不在库区"; log.result = "失败";

                            rci.occupy = 2;
                            UpdateRackCell(rci);
                            //正式任务触发失败，通知WMS取消分配信息
                            await CancelAllocationOfLocation(brc.box);
                            await AddOperationLog(log);
                            return false;
                        }
                        string box1 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci.rackcell }).Select(o => o.box).FirstOrDefault();
                        if (box1 == null)
                        {
                            log.operationlog = $"请检查初始化数据: {rci.rackcell}货架仓位对应的box料框编号为空"; log.result = "失败";

                            rci.occupy = 2;
                            UpdateRackCell(rci);
                            //正式任务触发失败，通知WMS取消分配信息
                            await CancelAllocationOfLocation(brc.box);
                            await AddOperationLog(log);
                            return false;
                        }

                        List<rackcellinfo> rss = new List<rackcellinfo>();
                        rci0.occupy = 1; rss.Add(rci0);
                        rci.occupy = 1; rss.Add(rci);
                        UpdateRackCellList(rss);

                        #region [新] 2025/07/26 更新新逻辑，不直接呼叫CTU执行任务，存入队列中，满4发车
                        string taskcodea = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                        await AddTaskQueues(new taskqueues
                        {
                            taskcode = taskcodea,
                            tasktype = "FACTUPufAde",
                            usercallcodepath = JsonConvert.SerializeObject(new List<PositionCodePathNew>()),
                            startpoint = rci0.usercallcode,
                            endpoint = rci.usercallcode,
                            cfd = cfd,
                            line = line,
                            carriercode = brc.box,
                            ittaskcode = twd.TaskId,
                            ittasktype = twd.TaskType,
                            flag = "N",
                            priority = 1,
                            starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                        });
                        //task任务统计处理
                        try
                        {
                            List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = brc.box });
                            int usncount = bcus.Where(o => !string.IsNullOrEmpty(o.usn)).Count();

                            outtaskinfo taskinfo = new OutTaskSqlBll().QueryOutTaskExp(new outtaskinfo { ittaskcode = "00", carriercode = brc.box }).FirstOrDefault();
                            if (taskinfo != null && !string.IsNullOrEmpty(taskinfo.carriercode))
                            {
                                taskinfo.subtaskid = taskcodea;
                                taskinfo.ittaskcode = twd.TaskId;
                                taskinfo.tasktype = "IN";
                                taskinfo.ittasktype = twd.TaskType;
                                taskinfo.line = line;
                                taskinfo.starttime = DateTime.UtcNow.AddHours(8);
                                taskinfo.usncount = usncount.ToString();
                                new OutTaskSqlBll().UpdateOutTask(taskinfo);
                            }
                            else
                            {
                                await AddOutTask(new outtaskinfo
                                {
                                    subtaskid = taskcodea,
                                    ittaskcode = twd.TaskId,
                                    tasktype = "IN",
                                    ittasktype = twd.TaskType,
                                    carriertype = "box",
                                    carriercode = brc.box,
                                    line = line,
                                    closetime = DateTime.UtcNow.AddHours(8),
                                    starttime = DateTime.UtcNow.AddHours(8),
                                    system = "WMS",
                                    taskusninfo = "",
                                    usnscount = 0,
                                    priority = 1,
                                    subtaskinfo = "",
                                    usncount = usncount.ToString()
                                });
                            }
                        }
                        catch { }

                        #endregion
                        log.operationlog = $"当前box: {brc.box} : {twd.TaskType}任务已进入队列:{rci0.rackcell}=>{rci.rackcell},CTU码为:{rci0.usercallcode}=>{rci.usercallcode}"; log.result = "成功";
                        await AddOperationLog(log);
                        return true;
                    }
                    else if (item.Area.Contains("Tally"))
                    {
                        List<string> boxs = item.BOX.ToList();

                        foreach (var box in boxs)
                        {
                            List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = box });
                            if (bcus.Count() > 0)
                            {
                                await CallOther.Instance.SaveCloseBoxQueues("NewCtuTask_Tally", line, box, 1, string.Join(",", bcus.Where(o => !string.IsNullOrEmpty(o.usn)).Select(o => o.usn).ToList()), bcus.Where(o => !string.IsNullOrEmpty(o.usn)).ToList().Count, JsonConvert.SerializeObject(bcus));
                            }
                        }
                        #region 原版逻辑（暂时屏蔽）
                        //List<string> rackcellList = new BoxRackCellSqlBll().QueryBoxRackCellExpList(boxs).Select(o => o.rackcell).ToList();

                        //List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExpList(rackcellList);
                        //foreach (var i1 in rcis)
                        //{
                        //    if (i1.area == "Tally")
                        //    {
                        //        continue;
                        //    }
                        //    rackcellinfo rci = rciList.Where(o => o.area == "Tally" && o.status == 2 && o.occupy == 2).FirstOrDefault();
                        //    boxrackcell bb = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = i1.rackcell }).FirstOrDefault();


                        //    if (rci != null)
                        //    {
                        //        bool boo = false;

                        //        List<taskrelationship> trss = new TaskRelationshipSqlBll().QueryTaskRelationshipExp(new taskrelationship { endpoint = rci.usercallcode });
                        //        if (trss.Any(t => t.ittasktype != "CTU背空框" && t.isdone == "未完成"))
                        //        {
                        //            boo = true;
                        //        }

                        //        List<taskqueues> tqs = new TaskQueuesSqlBll().QueryTaskQueuesExp(new taskqueues { endpoint = rci.usercallcode });
                        //        if (tqs.Count() > 0)
                        //        {
                        //            boo = true;
                        //        }

                        //        if (boo)
                        //        {
                        //            rci.occupy = 1;
                        //            UpdateRackCell(rci);
                        //            rci = null;
                        //        }
                        //    }

                        //    if (rci == null)
                        //    {
                        //        log.operationlog = $"当前box: {bb.box} : 理货区的范围中均无空闲且安全的点位, 已添加到队列中"; log.result = "失败";

                        //        //任务进队列，点位以任务占用，以免被其他任务叫走了。
                        //        i1.occupy = 1;
                        //        UpdateRackCell(i1);
                        //        //new RackCellSqlBll().UpdateRackCell(i1);
                        //        string taskcodea = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                        //        await AddTaskQueues(new taskqueues
                        //        {
                        //            taskcode = taskcodea,
                        //            tasktype = "FACTUPufAde",
                        //            startpoint = i1.usercallcode,
                        //            endpoint = "",
                        //            cfd = "NewCtuTask_Tally",
                        //            line = "",
                        //            carriercode = bb.box,
                        //            ittaskcode = twd.TaskId,
                        //            ittasktype = "Tally",
                        //            flag = "N",
                        //            priority = 1,
                        //            starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                        //        });
                        //        //task任务统计处理
                        //        try
                        //        {
                        //            List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = bb.box });
                        //            int usncount = bcus.Where(o => !string.IsNullOrEmpty(o.usn)).Count();

                        //            outtaskinfo taskinfo = new OutTaskSqlBll().QueryOutTaskExp(new outtaskinfo { ittaskcode = "00", carriercode = bb.box }).FirstOrDefault();
                        //            if (taskinfo != null && !string.IsNullOrEmpty(taskinfo.carriercode))
                        //            {
                        //                taskinfo.subtaskid = taskcodea;
                        //                taskinfo.ittaskcode = twd.TaskId;
                        //                taskinfo.tasktype = "TALLY";
                        //                taskinfo.ittasktype = "Tally";
                        //                taskinfo.line = line;
                        //                taskinfo.starttime = DateTime.UtcNow.AddHours(8);
                        //                taskinfo.usncount = usncount.ToString();
                        //                new OutTaskSqlBll().UpdateOutTask(taskinfo);
                        //            }
                        //            else
                        //            {
                        //                await AddOutTask(new outtaskinfo
                        //                {
                        //                    subtaskid = taskcodea,
                        //                    ittaskcode = twd.TaskId,
                        //                    tasktype = "TALLY",
                        //                    ittasktype = "Tally",
                        //                    carriertype = "box",
                        //                    carriercode = bb.box,
                        //                    line = line,
                        //                    taskusninfo = "",
                        //                    usnscount = 0,
                        //                    priority = 1,
                        //                    subtaskinfo = "",
                        //                    closetime = DateTime.UtcNow.AddHours(8),
                        //                    starttime = DateTime.UtcNow.AddHours(8),
                        //                    system = "WMS",
                        //                    usncount = usncount.ToString()
                        //                });
                        //            }
                        //        }
                        //        catch { }

                        //        log.operationlog = $"当前box: {bb.box} : Tally任务已进入队列:无终点可用，待执行时重选终点{i1.rackcell}=>xxx,CTU码为:{i1.usercallcode}=>xxx"; log.result = "成功";
                        //        await AddOperationLog(log);

                        //        //理货任务进队列，不清除掉自身的任务占用
                        //        //await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库任务", operating = "出库任务触发", operationlog = $"货架{i2.rack}出库任务触发失败：在区域{pi.area}的任务, {res.message}", result = "失败", operatingtime = DateTime.UtcNow });
                        //        //Dictionary<string, object> d = new Dictionary<string, object>(); d.Add("occupy", 2); new PointSqlBll().UpdatePointObj(d, "usercallcode", pi.usercallcode);

                        //        //理货任务进队列，无需解除掉料框状态
                        //        //brc.isok = true;
                        //        //int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
                        //        //return false;
                        //    }
                        //    else
                        //    {
                        //        rci.occupy = 1;
                        //        UpdateRackCell(rci);
                        //        string box1 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci.rackcell }).Select(o => o.box).FirstOrDefault();
                        //        if (box1 == null)
                        //        {
                        //            log.operationlog = $"当前box: {bb.box} : Tally: 请检查初始化数据: {rci.rackcell}货架仓位对应的box料框编号为空"; log.result = "失败";

                        //            //brc.isok = true;
                        //            //UpdateBoxRackCell(brc);

                        //            //int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
                        //            rci.occupy = 2;
                        //            UpdateRackCell(rci);
                        //            await AddOperationLog(log);
                        //            return false;
                        //        }
                        //        List<rackcellinfo> rss = new List<rackcellinfo>();
                        //        i1.occupy = 1; rss.Add(i1);
                        //        rci.occupy = 1; rss.Add(rci);
                        //        UpdateRackCellList(rss);
                        //        //new RackCellSqlBll().UpdateRackCellList(rss);

                        //        //brc.isok = false;
                        //        //UpdateBoxRackCell(brc);

                        //        //new BoxRackCellSqlBll().UpdateBoxRackCell(brc);

                        //        #region [新] 2025/07/26 更新新逻辑，不直接呼叫CTU执行任务，存入队列中，满4发车
                        //        string taskcodea = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                        //        await AddTaskQueues(new taskqueues
                        //        {
                        //            taskcode = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                        //            tasktype = "FACTUPufAde",
                        //            usercallcodepath = JsonConvert.SerializeObject(new List<PositionCodePathNew>()),
                        //            startpoint = i1.usercallcode,
                        //            endpoint = rci.usercallcode,
                        //            cfd = "NewCtuTask_Tally",
                        //            line = rci.device,
                        //            carriercode = bb.box,
                        //            ittaskcode = twd.TaskId,
                        //            ittasktype = "Tally",
                        //            flag = "N",
                        //            priority = 1,
                        //            starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                        //        });
                        //        //task任务统计处理
                        //        try
                        //        {
                        //            List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = bb.box });
                        //            int usncount = bcus.Where(o => !string.IsNullOrEmpty(o.usn)).Count();

                        //            outtaskinfo taskinfo = new OutTaskSqlBll().QueryOutTaskExp(new outtaskinfo { ittaskcode = "00", carriercode = bb.box }).FirstOrDefault();
                        //            if (taskinfo != null && !string.IsNullOrEmpty(taskinfo.carriercode))
                        //            {
                        //                taskinfo.subtaskid = taskcodea;
                        //                taskinfo.ittaskcode = twd.TaskId;
                        //                taskinfo.tasktype = "TALLY";
                        //                taskinfo.ittasktype = "Tally";
                        //                taskinfo.line = line;
                        //                taskinfo.starttime = DateTime.UtcNow.AddHours(8);
                        //                taskinfo.usncount = usncount.ToString();
                        //                new OutTaskSqlBll().UpdateOutTask(taskinfo);
                        //            }
                        //            else
                        //            {
                        //                await AddOutTask(new outtaskinfo
                        //                {
                        //                    subtaskid = taskcodea,
                        //                    ittaskcode = twd.TaskId,
                        //                    tasktype = "TALLY",
                        //                    ittasktype = "Tally",
                        //                    carriertype = "box",
                        //                    carriercode = bb.box,
                        //                    line = line,
                        //                    taskusninfo = "",
                        //                    usnscount = 0,
                        //                    priority = 1,
                        //                    subtaskinfo = "",
                        //                    closetime = DateTime.UtcNow.AddHours(8),
                        //                    starttime = DateTime.UtcNow.AddHours(8),
                        //                    system = "WMS",
                        //                    usncount = usncount.ToString()
                        //                });
                        //            }
                        //        }
                        //        catch { }
                        //        #endregion
                        //        log.operationlog = $"当前box: {bb.box} : Tally任务已进入队列:{i1.rackcell}=>{rci.rackcell},CTU码为:{i1.usercallcode}=>{rci.usercallcode}"; log.result = "成功";
                        //        await AddOperationLog(log);
                        //    }
                        //}

                        //string area = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell }).Select(o => o.area).FirstOrDefault();
                        //if (area == "Tally")
                        //{
                        //    //任务执行后，将机台理货的料框信息，存入表里，以供查询（完成任务时查询表里料框是否到位完成，若到位完成，开始理货）
                        //    await AddOutWarehouse(new outwarehouse { robottaskcode = "理货任务", tlist = string.Join(",", boxs), count = boxs.Count() - 1, isdone = "未完成" + "," + brc.box });
                        //    //await new OutWarehouseSqlBll().AddOutWarehouse(new outwarehouse { robottaskcode = "理货任务", tlist = string.Join(",", boxs), count = boxs.Count() - 1, isdone = "未完成" + "," + brc.box });
                        //}
                        //else
                        //{
                        //    //任务执行后，将机台理货的料框信息，存入表里，以供查询（完成任务时查询表里料框是否到位完成，若到位完成，开始理货）
                        //    await AddOutWarehouse(new outwarehouse { robottaskcode = "理货任务", tlist = string.Join(",", boxs), count = boxs.Count(), isdone = "未完成" });
                        //    //await new OutWarehouseSqlBll().AddOutWarehouse(new outwarehouse { robottaskcode = "理货任务", tlist = string.Join(",", boxs), count = boxs.Count(), isdone = "未完成" });
                        //}
                        //return true;
                        #endregion
                        return false;
                    }
                    else
                    {
                        //close料框结果不在LCS区域，通知WMS取消分配信息
                        await CancelAllocationOfLocation(brc.box);
                        return false;
                    }
                }
                return false;
            }
            catch (Exception e)
            {
                //正式任务触发失败，通知WMS取消分配信息
                await CancelAllocationOfLocation(brc.box);

                log.operationlog = $"任务构建失败：{e.Message}"; log.result = "失败";
                await AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                await AddOperationLog(log);
                return false;
            }
            finally
            {
                _semaphore.Release(); // 释放信号量
            }
        }


        #region [新逻辑] 访问WMS获取LCS区域 及 呼叫任务
        ///// <summary>
        ///// 访问WMS获取LCS区域
        ///// </summary>
        ///// <param name="bcuList"></param>
        ///// <param name="box"></param>
        ///// <returns></returns>
        //public async Task<bool> AccessWMStoCloseBox(List<boxcellusn> bcuList, boxrackcell brc, bool isreturn = false, string tasktype = "FACTUPufAde", string ctucode = "")
        //{
        //    brc.isok = false; new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
        //    List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCell();

        //    if (!isreturn)  //回库判定，无需判断是否到位
        //    {
        //        long count = bcuList.Where(o => !string.IsNullOrEmpty(o.usn) && !o.isok).Count();
        //        if (count > 0)
        //        {
        //            brc.isok = true; new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
        //            return false;
        //        }
        //    }
        //    //box信息
        //    //boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = box }).FirstOrDefault();

        //    ToWMSData twd = new ToWMSData();
        //    twd.AGVGroup = "LCS";
        //    twd.TaskId = "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
        //    twd.CommandType = "AGVCarryIn";
        //    twd.TaskType = "AllocateRack";
        //    List<AllocationBox> abList = new List<AllocationBox>();
        //    foreach (var bb in bcuList)
        //    {
        //        List<usninfo> uiList = new USNSqlBll().QueryUSNObj("usn", bb.usn);
        //        foreach (var ui in uiList)
        //        {
        //            if (!string.IsNullOrEmpty(ui.usn))
        //            {
        //                AllocationBox ab = new AllocationBox();
        //                ab.PackingSlipFlag = ui.packingslip == "Y" ? true : false;
        //                ab.Plant = ui.plant;
        //                ab.Area = ui.area;
        //                ab.Warehouse = ui.storeloc;
        //                ab.Box = brc.box;
        //                ab.BoxCell = ui.boxcell;
        //                ab.USN = ui.usn;
        //                ab.USNExtendInfos = JsonConvert.DeserializeObject<object>(ui.forwms);
        //                abList.Add(ab);
        //            }
        //        }
        //    }
        //    twd.data = abList;
        //    if (abList.Count == 0)
        //    {
        //        return false;
        //    }
        //    sysinterface sif1 = new sysinterface(); sif1.operationip = "10.60.209.51"; sif1.caller = "Forest"; sif1.provider = "WMS"; sif1.interfacename = "/AGVTask/FeedbackToWMS/AllocateRack"; sif1.methodparameters = JsonConvert.SerializeObject(twd); sif1.starttime = DateTime.UtcNow;
        //    var sw = new Stopwatch();
        //    ToForestData tfd = new ToForestData();
        //    try
        //    {
        //        sw.Start();
        //        string Url = "https://wms20-wcq.wcq-sat-prd-01.k8s.wistron.com/wms/wmexternal/AGVTask/FeedbackToWMS";

        //        string result = await HttpSendWMS(Url, JsonConvert.SerializeObject(twd));
        //        tfd = JsonConvert.DeserializeObject<ToForestData>(result);

        //        sw?.Stop();
        //        sif1.timeconsuming = sw.ElapsedMilliseconds.ToString();

        //        if (tfd.result == null)
        //        {
        //            sif1.responsecontent = result; sif1.result = "失败";

        //            brc.isok = true;
        //            int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
        //            return false;
        //        }
        //        else
        //        {
        //            if (tfd.flag == true) sif1.result = "成功";
        //            else
        //            {
        //                sif1.result = "失败";
        //                if (tfd.message.Contains("USN already store in") || tfd.message.Contains("USN or Box already allocated"))
        //                {
        //                    new CloseBoxQueuesSqlBll().DeleteCloseBoxQueuesObj("box", brc.box);
        //                }
        //            }
        //            sif1.responsecontent = result;
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        brc.isok = true;
        //        int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
        //        sif1.responsecontent = $"{e.Message}"; sif1.result = "失败";
        //        await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
        //        return false;
        //    }
        //    finally
        //    {
        //        await new SysInterfaceBll().AddInterface(sif1);
        //    }


        //    //await _semaphore.WaitAsync(); // 异步等待获取信号量

        //    List<ResultAllocationBox> rabList = new List<ResultAllocationBox>();
        //    sysoperationlog log = new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "构建成对任务", operatingtime = DateTime.UtcNow };
        //    rackcellinfo rci0 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell, occupy = 2 }).FirstOrDefault();

        //    try
        //    {
        //        if (rci0 == null)
        //        {
        //            log.operationlog = $"当前box: {brc.box} 对应的rackcell: {brc.rackcell}被任务占用, 请检查"; log.result = "失败";
        //            brc.isok = true;
        //            int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);


        //            //正式任务触发失败，通知WMS取消分配信息
        //            await CancelAllocationOfLocation(brc.box);

        //            return false;
        //        }
        //        rabList = JsonConvert.DeserializeObject<List<ResultAllocationBox>>(tfd.result.ToString());
        //        foreach (var item in rabList)
        //        {
        //            if (item.Area.Contains("LCS"))
        //            {
        //                List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExpList(item.RackCellScope.ToList());
        //                rackcellinfo rci = rcis.Where(o => o.status == 2 && o.occupy == 2).FirstOrDefault();

        //                if (rci == null)
        //                {
        //                    log.operationlog = $"WMS为box: {brc.box} 分配的范围中{string.Join(",", item.RackCellScope.ToList())}均无空闲且安全的点位"; log.result = "失败";
        //                    brc.isok = true;
        //                    int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);

        //                    #region 修正有无机台状态
        //                    List<rackcellinfo> rs = new List<rackcellinfo>();
        //                    //查询点位有机台的的点位
        //                    foreach (var rr in rcis)
        //                    {
        //                        List<boxrackcell> brcs = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rr.rackcell }).ToList();
        //                        foreach (var bb in brcs)
        //                        {
        //                            List<boxcellusn> bcus = bcuList.Where(o => o.box == bb.box).Where(o => !string.IsNullOrEmpty(o.usn)).ToList();
        //                            if (bcus.Count() == 0)
        //                            {
        //                                if (rr.status == 1)
        //                                {
        //                                    rr.status = 2;
        //                                    rs.Add(rr);
        //                                }
        //                            }
        //                            else
        //                            {
        //                                if (rr.status == 2)
        //                                {
        //                                    rr.status = 1;
        //                                    rs.Add(rr);
        //                                }
        //                            }
        //                        }
        //                    }
        //                    int ii = new RackCellSqlBll().UpdateRackCellList(rs);
        //                    #endregion

        //                    //正式任务触发失败，通知WMS取消分配信息
        //                    await CancelAllocationOfLocation(brc.box);
        //                    return false;
        //                }
        //                else
        //                {
        //                    //查询当前目标点位所在货架是否存在出库任务
        //                    long count = new OutboundReturnSqlBll().QueryOutboundReturnFuzzy(new outboundreturn { carriercode = rci.rack }).Count();
        //                    if (count > 0)
        //                    {
        //                        log.operationlog = $"WMS为box: {brc.box} 分配的范围中{string.Join(",", item.RackCellScope.ToList())}, 货架被出库任务占用"; log.result = "失败";
        //                        brc.isok = true;
        //                        int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);

        //                        //目标点位所在货架存在出库任务，通知WMS取消分配信息
        //                        await CancelAllocationOfLocation(brc.box);
        //                        return false;
        //                    }
        //                }
        //                if (!rci.area.Contains("LCS"))
        //                {
        //                    log.operationlog = $"WMS为box: {brc.box} 分配的范围中{string.Join(",", item.RackCellScope.ToList())},均不在库区"; log.result = "失败";
        //                    brc.isok = true;
        //                    int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);

        //                    //正式任务触发失败，通知WMS取消分配信息
        //                    await CancelAllocationOfLocation(brc.box);
        //                    return false;
        //                }
        //                string box1 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci.rackcell }).Select(o => o.box).FirstOrDefault();
        //                if (box1 == null)
        //                {
        //                    log.operationlog = $"请检查初始化数据: {rci.rackcell}货架仓位对应的box料框编号为空"; log.result = "失败";
        //                    brc.isok = true;
        //                    int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);

        //                    //正式任务触发失败，通知WMS取消分配信息
        //                    await CancelAllocationOfLocation(brc.box);
        //                    return false;
        //                }
        //                List<rackcellinfo> rss = new List<rackcellinfo>();
        //                rci0.occupy = 1; rss.Add(rci0);
        //                rci.occupy = 1; rss.Add(rci);
        //                new RackCellSqlBll().UpdateRackCellList(rss);

        //                brc.isok = false;
        //                new BoxRackCellSqlBll().UpdateBoxRackCell(brc);

        //                bool boo = await CreateTasksNew(rci0, rci, twd.TaskId, twd.TaskType, brc, ctucode, tasktype: tasktype);
        //                if (boo)
        //                {
        //                    log.operationlog = $"任务构建执行完成"; log.result = "成功";
        //                }
        //                else
        //                {
        //                    log.operationlog = $"任务构建执行失败"; log.result = "失败";
        //                    //正式任务触发失败，通知WMS取消分配信息
        //                    await CancelAllocationOfLocation(brc.box);
        //                    return false;
        //                }
        //                return true;
        //            }
        //            else if (item.Area.Contains("Tally"))
        //            {
        //                List<string> boxs = item.BOX.ToList();

        //                List<string> rackcellList = new BoxRackCellSqlBll().QueryBoxRackCellExpList(boxs).Select(o => o.rackcell).ToList();

        //                List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExpList(rackcellList);
        //                foreach (var i1 in rcis)
        //                {
        //                    if (i1.area == "Tally")
        //                    {
        //                        continue;
        //                    }
        //                    rackcellinfo rci = rciList.Where(o => o.area == "Tally" && o.status == 2 && o.occupy == 2).FirstOrDefault();
        //                    boxrackcell bb = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = i1.rackcell }).FirstOrDefault();
        //                    if (rci == null)
        //                    {
        //                        log.operationlog = $"理货区的范围中均无空闲且安全的点位, 已添加到队列中"; log.result = "失败";

        //                        #region 修正有无机台状态
        //                        //List<rackcellinfo> rciss = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { area = "Tally"});
        //                        //List<rackcellinfo> rs = new List<rackcellinfo>();
        //                        ////查询点位有机台的的点位
        //                        //foreach (var rr in rciss)
        //                        //{
        //                        //    List<boxrackcell> brcs = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rr.rackcell }).ToList();
        //                        //    foreach (var bb1 in brcs)
        //                        //    {
        //                        //        List<boxcellusn> bcus = bcuList.Where(o => o.box == bb1.box).Where(o => !string.IsNullOrEmpty(o.usn)).ToList();
        //                        //        if (bcus.Count() == 0)
        //                        //        {
        //                        //            rr.status = 2;
        //                        //            rs.Add(rr);
        //                        //        }
        //                        //        else
        //                        //        {
        //                        //            rr.status = 1;
        //                        //            rs.Add(rr);
        //                        //        }
        //                        //    }
        //                        //}
        //                        //int i = new RackCellSqlBll().UpdateRackCellList(rs);
        //                        #endregion

        //                        //任务进队列，点位以任务占用，以免被其他任务叫走了。
        //                        i1.occupy = 1; new RackCellSqlBll().UpdateRackCell(i1);

        //                        await new TaskQueuesSqlBll().AddTaskQueues(new taskqueues
        //                        {
        //                            taskcode = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
        //                            tasktype = "FACTUPufAde",
        //                            usercallcodepath = JsonConvert.SerializeObject(new List<PositionCodePathNew>()),
        //                            startpoint = i1.usercallcode,
        //                            endpoint = "",
        //                            cfd = "Tally",
        //                            carriercode = bb.box,
        //                            ittaskcode = twd.TaskId,
        //                            ittasktype = "Tally",
        //                            flag = "N",
        //                            priority = 1,
        //                            starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
        //                        });
        //                    }
        //                    else
        //                    {
        //                        string box1 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci.rackcell }).Select(o => o.box).FirstOrDefault();
        //                        if (box1 == null)
        //                        {
        //                            log.operationlog = $"Tally: 请检查初始化数据: {rci.rackcell}货架仓位对应的box料框编号为空"; log.result = "失败";
        //                            brc.isok = true;
        //                            int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
        //                            return false;
        //                        }

        //                        List<rackcellinfo> rss = new List<rackcellinfo>();
        //                        i1.occupy = 1; rss.Add(i1);
        //                        rci.occupy = 1; rss.Add(rci);
        //                        new RackCellSqlBll().UpdateRackCellList(rss);

        //                        brc.isok = false; new BoxRackCellSqlBll().UpdateBoxRackCell(brc);

        //                        bool boo = await CreateTasksNew(i1, rci, twd.TaskId, "Tally", brc, ctucode, tasktype: "FACTUPufAde");
        //                        if (boo)
        //                        {
        //                            log.operationlog = $"任务构建执行完成"; log.result = "成功";
        //                        }
        //                        else
        //                        {
        //                            //任务进队列，点位以任务占用，以免被其他任务叫走了。
        //                            i1.occupy = 1; new RackCellSqlBll().UpdateRackCell(i1);

        //                            await new TaskQueuesSqlBll().AddTaskQueues(new taskqueues
        //                            {
        //                                taskcode = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
        //                                tasktype = "FACTUPufAde",
        //                                usercallcodepath = JsonConvert.SerializeObject(new List<PositionCodePathNew>()),
        //                                startpoint = i1.usercallcode,
        //                                endpoint = "",
        //                                cfd = "Tally",
        //                                carriercode = bb.box,
        //                                ittaskcode = twd.TaskId,
        //                                ittasktype = "Tally",
        //                                flag = "N",
        //                                priority = 1,
        //                                starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
        //                            });
        //                            log.operationlog = $"任务构建执行失败, 已添加进队列"; log.result = "失败";


        //                        }
        //                    }
        //                }

        //                string area = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell }).Select(o => o.area).FirstOrDefault();
        //                if (area == "Tally")
        //                {
        //                    //任务执行后，将机台理货的料框信息，存入表里，以供查询（完成任务时查询表里料框是否到位完成，若到位完成，开始理货）
        //                    await new OutWarehouseSqlBll().AddOutWarehouse(new outwarehouse { robottaskcode = "理货任务", tlist = string.Join(",", boxs), count = boxs.Count() - 1, isdone = "未完成" + "," + brc.box });
        //                }
        //                else
        //                {
        //                    //任务执行后，将机台理货的料框信息，存入表里，以供查询（完成任务时查询表里料框是否到位完成，若到位完成，开始理货）
        //                    await new OutWarehouseSqlBll().AddOutWarehouse(new outwarehouse { robottaskcode = "理货任务", tlist = string.Join(",", boxs), count = boxs.Count(), isdone = "未完成" });
        //                }
        //                return true;
        //            }
        //            else
        //            {
        //                //close料框结果不在LCS区域，通知WMS取消分配信息
        //                await CancelAllocationOfLocation(brc.box);
        //            }
        //            return true;
        //        }
        //        return false;
        //    }
        //    catch (Exception e)
        //    {
        //        brc.isok = true;
        //        int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);

        //        //正式任务触发失败，通知WMS取消分配信息
        //        await CancelAllocationOfLocation(brc.box);

        //        log.operationlog = $"任务构建失败：{e.Message}"; log.result = "失败";
        //        await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
        //        return false;
        //    }
        //    finally
        //    {
        //        await new SysOperationLogBll().AddOperationLog(log);
        //        //_semaphore.Release(); // 释放信号量
        //    }
        //}

        /// <summary>
        /// 构建成对任务，并计入日志
        /// </summary>
        /// <param name="rci0">起点信息</param>
        /// <param name="rci">终点信息</param>
        /// <param name="ittaskcode">IT的任务id</param>
        /// <param name="ittasktype">IT的任务类型</param>
        /// <param name="brc0">close的料框对象（起点料框）</param>
        /// <param name="tasktype">任务类型  FACTUPufAde  FACTU30  </param>
        /// <returns></returns>
        public async Task<bool> CreateTasksNew(rackcellinfo rci0, rackcellinfo rci, string ittaskcode, string ittasktype, boxrackcell brc0, string ctucode, string tasktype = "FACTUPufAde", string isreturn = "N", string robottaskcode = "", string line = "")
        {
            string carriercode0 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci0.rackcell }).FirstOrDefault().box;
            //string carriercode1 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci.rackcell }).FirstOrDefault().box;
            AGVRequestEntity are = new AGVRequestEntity();
            if (!string.IsNullOrEmpty(robottaskcode)) { are.robotTaskCode = robottaskcode; }
            if (!string.IsNullOrEmpty(ctucode))
            {
                are.robotCode = new string[] {
                    ctucode
                };
                are.robotType = "ROBOTS";
            }
            are.taskType = tasktype;
            are.targetRoute = new List<PositionCodePathNew>();
            PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "STORAGE", code = rci0.usercallcode };
            PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "STORAGE", code = rci.usercallcode };
            are.targetRoute.Add(pcpn0);
            are.targetRoute.Add(pcpn1);
            are.extra = new Model.Extra();
            are.extra.carrierInfo = new List<CarrierInfo>();
            CarrierInfo ci = new CarrierInfo { carrierCode = carriercode0 };
            are.extra.carrierInfo.Add(ci);
            TaskCode tc = new TaskCode { };
            AGVResEntity res = await new RCSBll().CreateTaskNew(are);
            if (res.errorCode == "0")
            {
                //成功
                tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                await AddCtuTask(new ctutask
                {
                    ctu = ctucode,
                    taskcode = tc.robotTaskCode,
                    property = "M",
                    carriercode = carriercode0,
                    line = line,
                    isok = "未完成"
                });
                //await new CtuTaskSqlBll().AddCtuTask(new ctutask
                //{
                //    ctu = ctucode,
                //    taskcode = tc.robotTaskCode,
                //    property = "M",
                //    carriercode = carriercode0,
                //    isok = "未完成"
                //});
                await AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = ittaskcode, ittasktype = ittasktype, tasktype = are.taskType, startpoint = rci0.usercallcode, endpoint = rci.usercallcode, isreturn = isreturn, taskstatus = "任务已创建", isdone = "未完成", carriertype = "box", carriercode = carriercode0, starttime = DateTime.UtcNow });
                //await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = ittaskcode, ittasktype = ittasktype, tasktype = are.taskType, startpoint = rci0.usercallcode, endpoint = rci.usercallcode, isreturn = isreturn, taskstatus = "任务已创建", isdone = "未完成", carriertype = "box", carriercode = carriercode0, starttime = DateTime.UtcNow });
                await AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.51", operationmodel = "触发RCS任务", operating = "满框搬运任务", operationlog = $"料框{carriercode0}: 从{rci0.rackcell}搬运到{rci.rackcell},CTU码为{rci0.usercallcode}=>{rci.usercallcode},任务单号为:{tc.robotTaskCode},CTU编号指定为:{ctucode}", result = "成功", operatingtime = DateTime.UtcNow });
                //await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.51", operationmodel = "触发RCS任务", operating = "满框搬运任务", operationlog = $"料框{carriercode0}: 从{rci0.rackcell}搬运到{rci.rackcell},CTU码为{rci0.usercallcode}=>{rci.usercallcode},任务单号为:{tc.robotTaskCode},CTU编号指定为:{ctucode}", result = "成功", operatingtime = DateTime.UtcNow });
                return true;
            }
            else
            {
                //失败
                await AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.51", operationmodel = "触发RCS任务", operating = "满框搬运任务", operationlog = $"料框{carriercode0}: 从{rci0.rackcell}搬运到{rci.rackcell},CTU码为{rci0.usercallcode}=>{rci.usercallcode},任务单号为:{tc.robotTaskCode},CTU编号指定为:{ctucode},错误信息:{res.message}", result = "失败", operatingtime = DateTime.UtcNow });
                //await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.51", operationmodel = "触发RCS任务", operating = "满框搬运任务", operationlog = $"料框{carriercode0}: 从{rci0.rackcell}搬运到{rci.rackcell},CTU码为{rci0.usercallcode}=>{rci.usercallcode},任务单号为:{tc.robotTaskCode},CTU编号指定为:{ctucode},错误信息:{res.message}", result = "失败", operatingtime = DateTime.UtcNow });

                brc0.isok = true;
                UpdateBoxRackCell(brc0);
                //new BoxRackCellSqlBll().UpdateBoxRackCell(brc0);

                Dictionary<string, object> dict = new Dictionary<string, object>();
                dict.Add("occupy", 2);
                UpdateRackCellObj(dict, "rackcell", rci.rackcell);
                //new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci.rackcell);
                UpdateRackCellObj(dict, "rackcell", rci0.rackcell);
                //new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci0.rackcell);

                return false;
            }
        }
        #endregion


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
                await AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = ittaskcode, ittasktype = ittasktype, tasktype = are.taskType, startpoint = rci0.usercallcode, endpoint = rci.usercallcode, isreturn = isreturn, taskstatus = "任务已创建", isdone = "未完成", carriertype = "box", carriercode = carriercode0, starttime = DateTime.UtcNow });
                //await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = ittaskcode, ittasktype = ittasktype, tasktype = are.taskType, startpoint = rci0.usercallcode, endpoint = rci.usercallcode, isreturn = isreturn, taskstatus = "任务已创建", isdone = "未完成", carriertype = "box", carriercode = carriercode0, starttime = DateTime.UtcNow });
                await AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "CTU正式任务", operationlog = $"料框{carriercode0}: 从{rci0.rackcell}搬运到{rci.rackcell},CTU码为{rci0.usercallcode}=>{rci.usercallcode},任务单号为:{tc.robotTaskCode}", result = "成功", operatingtime = DateTime.UtcNow });
                //await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "CTU正式任务", operationlog = $"料框{carriercode0}: 从{rci0.rackcell}搬运到{rci.rackcell},CTU码为{rci0.usercallcode}=>{rci.usercallcode},任务单号为:{tc.robotTaskCode}", result = "成功", operatingtime = DateTime.UtcNow });
            }
            else
            {
                //失败
                await AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "CTU正式任务", operationlog = $"料框{carriercode0}: 从{rci0.rackcell}搬运到{rci.rackcell},CTU码为{rci0.usercallcode}=>{rci.usercallcode},任务单号为:{tc.robotTaskCode},错误信息:{res.message}", result = "失败", operatingtime = DateTime.UtcNow });
                //await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "CTU正式任务", operationlog = $"料框{carriercode0}: 从{rci0.rackcell}搬运到{rci.rackcell},CTU码为{rci0.usercallcode}=>{rci.usercallcode},任务单号为:{tc.robotTaskCode},错误信息:{res.message}", result = "失败", operatingtime = DateTime.UtcNow });

                brc0.isok = true; new BoxRackCellSqlBll().UpdateBoxRackCell(brc0);

                Dictionary<string, object> dict = new Dictionary<string, object>();
                dict.Add("occupy", 2);
                UpdateRackCellObj(dict, "rackcell", rci.rackcell);
                //new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci.rackcell);
                UpdateRackCellObj(dict, "rackcell", rci0.rackcell);
                //new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci0.rackcell);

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
                await AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = ittaskcode, ittasktype = "return", tasktype = are.taskType, startpoint = rci.usercallcode, endpoint = rci0.usercallcode, isreturn = isreturn, taskstatus = "任务已创建", isdone = "未完成", carriertype = "box", carriercode = carriercode1, starttime = DateTime.UtcNow });
                //await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = ittaskcode, ittasktype = "return", tasktype = are.taskType, startpoint = rci.usercallcode, endpoint = rci0.usercallcode, isreturn = isreturn, taskstatus = "任务已创建", isdone = "未完成", carriertype = "box", carriercode = carriercode1, starttime = DateTime.UtcNow });
                await AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "CTU补空任务", operationlog = $"料框{carriercode1}: 从{rci.rackcell}搬运到{rci0.rackcell},CTU码为{rci.usercallcode}=>{rci0.usercallcode},任务单号为:{tc.robotTaskCode}", result = "成功", operatingtime = DateTime.UtcNow });
                //await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "CTU补空任务", operationlog = $"料框{carriercode1}: 从{rci.rackcell}搬运到{rci0.rackcell},CTU码为{rci.usercallcode}=>{rci0.usercallcode},任务单号为:{tc.robotTaskCode}", result = "成功", operatingtime = DateTime.UtcNow });
                return true;
            }
            else
            {
                //失败
                await AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "CTU补空任务", operationlog = $"料框{carriercode1}: 从{rci.rackcell}搬运到{rci0.rackcell},CTU码为{rci.usercallcode}=>{rci0.usercallcode},任务单号为:{tc.robotTaskCode},错误信息:{res.message}", result = "失败", operatingtime = DateTime.UtcNow });
                //await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "CTU补空任务", operationlog = $"料框{carriercode1}: 从{rci.rackcell}搬运到{rci0.rackcell},CTU码为{rci.usercallcode}=>{rci0.usercallcode},任务单号为:{tc.robotTaskCode},错误信息:{res.message}", result = "失败", operatingtime = DateTime.UtcNow });

                brc0.isok = true;
                UpdateBoxRackCell(brc0);
                //new BoxRackCellSqlBll().UpdateBoxRackCell(brc0);

                Dictionary<string, object> dict = new Dictionary<string, object>();
                dict.Add("occupy", 2);
                UpdateRackCellObj(dict, "rackcell", rci.rackcell);
                //new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci.rackcell);
                UpdateRackCellObj(dict, "rackcell", rci0.rackcell);
                //new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci0.rackcell);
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
                    await AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                    //await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                }
                finally
                {
                    await AddOperationLog(asl);
                    //await new SysOperationLogBll().AddOperationLog(asl);
                }
                return false;
            }
        }

        /// <summary>
        /// 构建（单任务）成对任务，并计入日志
        /// </summary>
        /// <param name="rci0">起点信息</param>
        /// <param name="rci">终点信息</param>
        /// <param name="ittaskcode">IT的任务id</param>
        /// <param name="carriercode0">载具编号（起点）（料框编号）</param>
        /// <param name="carriercode1">载具编号（终点）（料框编号）</param>
        /// <param name="brc">close的料框对象（起点料框）</param>
        /// <param name="tasktype">任务类型</param>
        /// <returns></returns>
        public async Task<string> CreateSingleTasks(rackcellinfo rci0, rackcellinfo rci, string ittaskcode, string carriercode0, string carriercode1, boxrackcell brc, string tasktype = "STOREINCTU", string isreturn = "N")
        {
            AGVRequestEntity are = new AGVRequestEntity();
            are.taskType = tasktype;
            are.targetRoute = new List<PositionCodePathNew>();
            PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "STORAGE", code = rci0.usercallcode };
            PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "STORAGE", code = rci.usercallcode };
            PositionCodePathNew pcpn2 = new PositionCodePathNew { seq = 2, type = "STORAGE", code = rci.usercallcode };
            PositionCodePathNew pcpn3 = new PositionCodePathNew { seq = 3, type = "STORAGE", code = rci0.usercallcode };
            are.targetRoute.Add(pcpn0);
            are.targetRoute.Add(pcpn1);
            are.targetRoute.Add(pcpn2);
            are.targetRoute.Add(pcpn3);
            are.extra = new Model.Extra();
            are.extra.carrierInfo = new List<CarrierInfo>();
            CarrierInfo ci = new CarrierInfo { carrierCode = rci.rack };
            are.extra.carrierInfo.Add(ci);
            TaskCode tc = new TaskCode { };
            AGVResEntity res = await new RCSBll().CreateTaskNew(are);
            tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
            if (res.errorCode == "0")
            {
                //成功
                await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = ittaskcode, tasktype = are.taskType, startpoint = rci0.usercallcode, endpoint = rci.usercallcode, isreturn = isreturn, taskstatus = "任务已创建", isdone = "未完成", carriertype = "box", carriercode = carriercode0, starttime = DateTime.UtcNow });
                await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "CTU双任务任务", operationlog = $"料框{carriercode0}: 从{rci0.rackcell}搬运到{rci.rackcell},CTU码为{rci0.usercallcode}=>{rci.usercallcode},任务单号为:{tc.robotTaskCode}", result = "成功", operatingtime = DateTime.UtcNow });
                return tc.robotTaskCode;
            }
            else
            {
                //失败
                await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "CTU双任务任务", operationlog = $"料框{carriercode0}: 从{rci0.rackcell}搬运到{rci.rackcell},CTU码为{rci0.usercallcode}=>{rci.usercallcode},任务单号为:{tc.robotTaskCode},错误信息:{res.message}", result = "失败", operatingtime = DateTime.UtcNow });

                //brc.isok = true; new BoxRackCellSqlBll().UpdateBoxRackCell(brc);

                Dictionary<string, object> dict = new Dictionary<string, object>();
                dict.Add("occupy", 2);
                new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci.rackcell);
                new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci0.rackcell);

                //
                return "";
            }

        }

        /// <summary>
        /// 工单回库后通知 WMS 入库
        /// </summary>
        /// <param name="bcuList"></param>
        /// <returns></returns>
        public async Task AccessWMStoObtainLocation(List<boxcellusn> bcuList)
        {
            ToWMSData twd = new ToWMSData();
            twd.AGVGroup = "LCS";
            twd.TaskId = "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
            twd.CommandType = "AGVCarryIn";
            twd.TaskType = "AGV_MOStoreIn";
            List<ConfirmStore> csList = new List<ConfirmStore>();
            foreach (var bb in bcuList)
            {
                boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = bb.box }).FirstOrDefault();
                List<usninfo> uiList = new USNSqlBll().QueryUSNObj("usn", bb.usn);
                foreach (var ui in uiList)
                {
                    if (!string.IsNullOrEmpty(ui.usn))
                    {
                        ConfirmStore cs = new ConfirmStore();
                        cs.Plant = ui.plant;
                        cs.Area = ui.area;
                        cs.MultiPack = ui.packingtype == "M" ? true : false;
                        cs.USN = ui.usn;
                        cs.CartonId = ui.cartonid;
                        cs.Rack = brc.rackcell.Substring(0, 6);
                        cs.RackCell = brc.rackcell;
                        cs.Box = bb.box;
                        cs.BoxCell = bb.boxcell;
                        csList.Add(cs);
                    }
                }
            }
            twd.data = csList;
            if (csList.Count == 0)
            {
                return;
            }
            sysinterface sif1 = new sysinterface(); sif1.operationip = "10.60.209.51"; sif1.caller = "Forest"; sif1.provider = "WMS"; sif1.interfacename = "/AGVTask/FeedbackToWMS/AGV_MOStoreIn"; sif1.methodparameters = JsonConvert.SerializeObject(twd); sif1.starttime = DateTime.UtcNow;
            try
            {
                string Url = "https://wms20-wcq.wcq-sat-prd-01.k8s.wistron.com/wms/wmexternal/AGVTask/FeedbackToWMS";

                string result = await HttpSendWMS(Url, JsonConvert.SerializeObject(twd));
                //string result = await new HTTPClientBll().HttpSend(Url, JsonConvert.SerializeObject(twd));

                var tfd = JsonConvert.DeserializeObject<ToForestData>(result);
                if (tfd.flag == true) sif1.result = "成功";
                else sif1.result = "失败";
                sif1.responsecontent = result;
            }
            catch (Exception e)
            {
                sif1.responsecontent = $"{e.Message}"; sif1.result = "失败";
                await AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                //await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                //throw;
            }
            finally
            {
                await AddInterface(sif1);
                //await new SysInterfaceBll().AddInterface(sif1);
            }
        }

        /// <summary>
        /// 取消WMS分配的位置
        /// </summary>
        /// <param name="box"></param>
        /// <returns></returns>
        public async Task CancelAllocationOfLocation(string box)
        {
            ToWMSData twd = new ToWMSData();
            twd.AGVGroup = "LCS";
            twd.TaskId = "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
            twd.CommandType = "AGVCarryIn";
            twd.TaskType = "AGVUnBindBookBatch";
            List<USN_BOX> ubList = new List<USN_BOX>();

            List<boxcellusn> bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = box });
            foreach (var bcu in bcuList)
            {
                if (string.IsNullOrEmpty(bcu.usn))
                {
                    continue;
                }
                USN_BOX ub = new USN_BOX();
                ub.usn = bcu.usn;
                ub.box = bcu.box;
                ubList.Add(ub);
            }
            twd.data = ubList;
            if (ubList.Count == 0)
            {
                return;
            }
            sysinterface sif1 = new sysinterface(); sif1.operationip = "10.60.209.51"; sif1.caller = "Forest"; sif1.provider = "WMS"; sif1.interfacename = "/AGVTask/FeedbackToWMS/AGVUnBindBookBatch"; sif1.methodparameters = JsonConvert.SerializeObject(twd); sif1.starttime = DateTime.UtcNow;
            try
            {
                string Url = "https://wms20-wcq.wcq-sat-prd-01.k8s.wistron.com/wms/wmexternal/AGVTask/FeedbackToWMS";
                string result = await HttpSendWMS(Url, JsonConvert.SerializeObject(twd));
                //string result = await new HTTPClientBll().HttpSend(Url, JsonConvert.SerializeObject(twd));

                var tfd = JsonConvert.DeserializeObject<ToForestData>(result);
                if (tfd.flag == true) sif1.result = "成功";
                else sif1.result = "失败";
                sif1.responsecontent = result;
            }
            catch (Exception e)
            {
                sif1.responsecontent = $"{e.Message}"; sif1.result = "失败";
                await AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                //await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                //throw;
            }
            finally
            {
                await AddInterface(sif1);
                //await new SysInterfaceBll().AddInterface(sif1);
            }
        }

        /// <summary>
        /// 手动工单出库时，森林系统下发任务给RCS成功，但执行失败时，通知WMS解锁货架
        /// </summary>
        /// <param name="box"></param>
        /// <returns></returns>
        public async Task AGVReleaseGIRack(string rack)
        {
            ToWMSData twd = new ToWMSData();
            twd.AGVGroup = "LCS";
            twd.TaskId = "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
            twd.CommandType = "AGVCarryIn";
            twd.TaskType = "AGVReleaseGIRack";

            var rci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rack = rack }).FirstOrDefault();
            var brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci.rackcell }).FirstOrDefault();
            var bcu = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = brc.box }).FirstOrDefault();
            var ui = new USNSqlBll().QueryUSNExp(new usninfo { usn = bcu.usn }).FirstOrDefault();
            var res = new
            {
                Plant = ui.plant,
                Rack = rack
            };
            twd.data = res;
            sysinterface sif1 = new sysinterface(); sif1.operationip = "10.60.209.51"; sif1.caller = "Forest"; sif1.provider = "WMS"; sif1.interfacename = "/AGVTask/FeedbackToWMS/AGVReleaseGIRack"; sif1.methodparameters = JsonConvert.SerializeObject(twd); sif1.starttime = DateTime.UtcNow;
            try
            {
                string Url = "https://wms20-wcq.wcq-sat-prd-01.k8s.wistron.com/wms/wmexternal/AGVTask/FeedbackToWMS";
                string result = await HttpSendWMS(Url, JsonConvert.SerializeObject(twd));
                //string result = await new HTTPClientBll().HttpSend(Url, JsonConvert.SerializeObject(twd));

                var tfd = JsonConvert.DeserializeObject<ToForestData>(result);
                if (tfd.flag == true) sif1.result = "成功";
                else sif1.result = "失败";
                sif1.responsecontent = result;
            }
            catch (Exception e)
            {
                sif1.responsecontent = $"{e.Message}"; sif1.result = "失败";
                await AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                //await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                //throw;
            }
            finally
            {
                await AddInterface(sif1);
                //await new SysInterfaceBll().AddInterface(sif1);
            }
        }

        /// <summary>
        /// [批量] 出库时通知WMSusn和码板机编号
        /// </summary>
        /// <param name="usn">出库的usn</param>
        /// <param name="PackMachineNo">码板机编号，CTN时可为空</param>
        /// <returns></returns>
        public async Task<bool> AGVTransferOutForPack(List<string> usns, string PackMachineNo = "")
        {
            ToWMSData twd = new ToWMSData();
            twd.AGVGroup = "LCS";
            twd.TaskId = "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
            twd.CommandType = "AGVCarryOut";
            twd.TaskType = "AGVTransferOutForPack";

            sysinterface sif1 = new sysinterface();
            try
            {
                List<object> objList = new List<object>();
                foreach (var usn in usns)
                {
                    var ui = new USNSqlBll().QueryUSNExp(new usninfo { usn = usn }).FirstOrDefault();
                    var res = new
                    {
                        Plant = ui.plant,
                        USN = usn,
                        PackMachineNo = PackMachineNo
                    };
                    objList.Add(res);
                }
                twd.data = objList;
                sif1.operationip = "10.60.209.51"; sif1.caller = "Forest"; sif1.provider = "WMS"; sif1.interfacename = "/AGVTask/FeedbackToWMS/AGVTransferOutForPack"; sif1.methodparameters = JsonConvert.SerializeObject(twd); sif1.starttime = DateTime.UtcNow;

                string Url = "https://wms20-wcq.wcq-sat-prd-01.k8s.wistron.com/wms/wmexternal/AGVTask/FeedbackToWMS";
                string result = await HttpSendWMS(Url, JsonConvert.SerializeObject(twd));
                //string result = await new HTTPClientBll().HttpSend(Url, JsonConvert.SerializeObject(twd));

                var tfd = JsonConvert.DeserializeObject<ToForestData>(result);
                if (tfd.flag == true) sif1.result = "成功";
                else sif1.result = "失败";
                sif1.responsecontent = result;
                return true;
            }
            catch (Exception e)
            {
                sif1.responsecontent = $"{e.Message}"; sif1.result = "失败";
                await AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                //await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                return false;
            }
            finally
            {
                await AddInterface(sif1);
                //await new SysInterfaceBll().AddInterface(sif1);
            }
        }

        /// <summary>
        /// [单台] 出库时通知WMSusn和码板机编号
        /// </summary>
        /// <param name="taskid">出库的任务单号</param>
        /// <param name="usns">出库的usn</param>
        /// <param name="area">出库的作业区域</param>
        /// <param name="PackMachineNo">码板机编号，CTN时可为空</param>
        /// <returns></returns>
        public async Task<bool> AGVTransferOutForPackAndTicketGI(string taskid, List<string> usns, string area, string PackMachineNo = "")
        {
            ToWMSData twd = new ToWMSData();
            twd.AGVGroup = "LCS";
            twd.TaskId = taskid;
            twd.CommandType = "AGVCarryOut";
            twd.TaskType = "AGVTransferOutForPackAndTicketGI";

            sysinterface sif1 = new sysinterface();
            try
            {
                List<object> objList = new List<object>();
                foreach (var usn in usns)
                {
                    var ui = new USNSqlBll().QueryUSNExp(new usninfo { usn = usn }).FirstOrDefault();
                    var res = new
                    {
                        Area = area,//作业区域
                        Plant = ui.plant,
                        USN = usn,
                        PackMachineNo = PackMachineNo
                    };
                    objList.Add(res);
                }
                twd.data = objList;
                sif1.operationip = "10.60.209.51"; sif1.caller = "Forest"; sif1.provider = "WMS"; sif1.interfacename = "/AGVTask/FeedbackToWMS/AGVTransferOutForPackAndTicketGI"; sif1.methodparameters = JsonConvert.SerializeObject(twd); sif1.starttime = DateTime.UtcNow;

                string Url = "https://wms20-wcq.wcq-sat-prd-01.k8s.wistron.com/wms/wmexternal/AGVTask/FeedbackToWMS";
                string result = await HttpSendWMS(Url, JsonConvert.SerializeObject(twd));
                //string result = await new HTTPClientBll().HttpSend(Url, JsonConvert.SerializeObject(twd));

                var tfd = JsonConvert.DeserializeObject<ToForestData>(result);
                if (tfd.flag == true) sif1.result = "成功";
                else sif1.result = "失败";
                sif1.responsecontent = result;
                return true;
            }
            catch (Exception e)
            {
                sif1.responsecontent = $"{e.Message}"; sif1.result = "失败";
                await AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                //await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                return false;
            }
            finally
            {
                await AddInterface(sif1);
                //await new SysInterfaceBll().AddInterface(sif1);
            }
        }

        /// <summary>
        /// OOB回库后通知 SFCS 入库
        /// </summary>
        /// <param name="bcuList"></param>
        /// <returns></returns>
        public async Task AccessSFCStoObtainLocation(List<boxcellusn> bcuList)
        {
            usninfo ui = new USNSqlBll().QueryUSNExp(new usninfo { usn = bcuList.FirstOrDefault().usn }).FirstOrDefault();
            boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = bcuList.FirstOrDefault().box }).FirstOrDefault();
            if (ui == null)
            {
                return;
            }
            ToSFCSData tsd = new ToSFCSData();
            tsd.requestId = "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
            tsd.plant = ui.plant;
            tsd.url = "";
            tsd.usnsLocationInfo = new List<UsnsLocationInfo>();
            foreach (var i1 in bcuList)
            {
                if (string.IsNullOrEmpty(i1.usn))
                {
                    break;
                }
                UsnsLocationInfo uli = new UsnsLocationInfo();
                uli.usn = i1.usn;
                uli.boxCell = i1.boxcell;
                uli.box = i1.box;
                uli.rackCell = brc.rackcell;
                uli.rack = brc.rackcell.Substring(0, 6);
                tsd.usnsLocationInfo.Add(uli);
            }
            sysinterface sif1 = new sysinterface(); sif1.operationip = "10.60.209.51"; sif1.caller = "Forest"; sif1.provider = "SFCS"; sif1.interfacename = "/SmartOOBLocAPI/SyncOOBLocationInfo/"; sif1.methodparameters = JsonConvert.SerializeObject(tsd); sif1.starttime = DateTime.UtcNow;
            try
            {
                //string ip = System.Configuration.ConfigurationManager.AppSettings["SFCSUrl"];
                //string api = System.Configuration.ConfigurationManager.AppSettings["SFCSAPI"];
                //string Url = ip + api;// "http://10.60.23.108/SmartOOBLocAPI/SyncOOBLocationInfo/";
                string Url = "http://172.30.10.108/SmartOOBLocAPI/SyncOOBLocationInfo/";
                string token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJjaW1kZXYiLCJqdGkiOiI0MDY2NDExYi1kMWU4LTQ3ODEtYTdiZi1hZDhlOWQxMmQxMDYiLCJyb2xlcyI6IlVzZXJzIiwibmJmIjoxNzQzMDQ0ODU5LCJleHAiOjQwNzgyNjM5MDgsImlzcyI6IldpTUVTLlV0aWxpdGllcyIsImF1ZCI6IioifQ.69mYA-8M-eaigjRuFkNV1KVGtYtWjqWeWvi_iKLt_vk";
                string wimes = "eyAgICAidXNlcklkIjogImNpbWRldiIsICAgICJhcElkIjogIkNvbW1vbkFQSSIsICAgICJ2ZXJzaW9uIjogIjEuMC4wIiwgICAgImxhbmd1YWdlIjogInpoLUNOIiwgICAgInRyYWNlSWQiOiAiOWViZDBjNDMtNDIwZS00OTc1LTljMWQtODA3ZGE3NjdkOGIyIiwgICAgInJlcXVlc3RUaW1lIjogIjk5OTktMTItMzFUMjM6NTk6NTkuOTk5WiIgIH0=";
                string result = await new HTTPClientBll().HttpSend(Url, JsonConvert.SerializeObject(tsd), token, wimes);

                sif1.responsecontent = result; sif1.result = "成功";
            }
            catch (Exception e)
            {
                sif1.responsecontent = $"{e.Message}"; sif1.result = "失败";
                await AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                //await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            }
            finally
            {
                await AddInterface(sif1);
                //await new SysInterfaceBll().AddInterface(sif1);
            }
        }

        /// <summary>
        /// / <summary>
        /// 位置变更，给 WMS 讯息
        /// </summary>
        /// <param name="bcuList"></param>
        /// <param name="carea">初始区域</param>
        /// <param name="tarea">目标区域</param>
        /// <param name="MoveFor">ITtasktype</param>
        /// <param name="MoveBy">CTU搬运还是AGV搬运</param>
        /// <param name="CommandType">如果是从其他地方入到理货区则是：AGVCarryIn, 其他都是AGVCarryOut</param>
        /// <returns></returns>
        public async Task<bool> AccessWMStoMoveRack1(List<boxcellusn> bcuList, string carea = "", string tarea = "", string MoveFor = "", string MoveBy = "CTU", string CommandType = "AGVCarryOut")
        {
            ToWMSData twd = new ToWMSData();
            twd.AGVGroup = "LCS";
            twd.TaskId = "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
            //twd.CommandType = area == "Tally" ? "AGVCarryIn" : "AGVCarryOut";
            twd.CommandType = carea.Contains("LCS") ? "AGVCarryOut" :
                carea == "Tally" && tarea == "Tally" ? "NONE" :
                tarea == "Tally" ? "AGVCarryIn" :
                tarea.Contains("LCS") ? "AGVCarryIn" : "NONE";

            //"Tally" ? "AGVCarryIn" : "AGVCarryOut";
            twd.TaskType = "AGVMoveRack";
            List<ConfirmMoveRack> cmrList = new List<ConfirmMoveRack>();
            string rackcode = string.Empty;
            foreach (var bb in bcuList)
            {
                boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = bb.box }).FirstOrDefault();
                if (brc != null && !string.IsNullOrEmpty(brc.rackcell))
                {
                    rackcode = brc.rackcell.Substring(0, 6);
                }
                List<usninfo> uiList = new USNSqlBll().QueryUSNObj("usn", bb.usn);
                var uis = uiList.Select(item => new usninfo
                {
                    id = item.id,
                    usn = item.usn,
                    so = item.so,
                    motype = item.motype,
                    storeloc = item.storeloc,
                    upn = item.upn,
                    batchid = item.batchid,
                    mcid = item.mcid,
                    area = tarea,//item.area,
                    key = item.key,
                    lastusnflag = item.lastusnflag,
                    onlyoneusnflag = item.onlyoneusnflag,
                    packingslip = item.packingslip,
                    packingtype = item.packingtype,
                    cartonid = item.cartonid,
                    usnqtybycarton = item.usnqtybycarton,
                    qtyper = item.qtyper,
                    specialupnflag = item.specialupnflag,
                    line = item.line,
                    mo = item.mo,
                    modelfamily = item.modelfamily,
                    plant = item.plant,
                    forwms = item.forwms,
                    boxcell = item.boxcell,
                }).ToList();
                //int i = new USNSqlBll().UpdateUSNList(uis);
                foreach (var ui in uis)
                {
                    if (!string.IsNullOrEmpty(ui.usn))
                    {
                        ConfirmMoveRack cmr = new ConfirmMoveRack();
                        cmr.MoveFor = MoveFor;
                        cmr.MoveBy = MoveBy;
                        cmr.Plant = ui.plant;
                        cmr.Area = ui.area;
                        cmr.MultiPack = ui.packingtype == "M" ? true : false;
                        cmr.Rack = brc.rackcell.Substring(0, 6);
                        cmr.RackCell = brc.rackcell;
                        cmr.Box = bb.box;
                        cmr.BoxCell = bb.boxcell;
                        cmr.USN = ui.usn;
                        cmr.CartonId = ui.cartonid;
                        cmrList.Add(cmr);
                    }
                }
            }

            twd.data = cmrList;
            if (cmrList.Count == 0)
            {
                return false;
            }
            sysinterface sif1 = new sysinterface(); sif1.operationip = "10.60.209.51"; sif1.caller = "Forest"; sif1.provider = "WMS"; sif1.interfacename = "/AGVTask/FeedbackToWMS/AGVMoveRack"; sif1.methodparameters = JsonConvert.SerializeObject(twd); sif1.starttime = DateTime.UtcNow;
            try
            {
                string Url = "https://wms20-wcq.wcq-sat-prd-01.k8s.wistron.com/wms/wmexternal/AGVTask/FeedbackToWMS";
                string result = await HttpSendWMS(Url, JsonConvert.SerializeObject(twd));
                //string result = await new HTTPClientBll().HttpSend(Url, JsonConvert.SerializeObject(twd));

                var tfd = JsonConvert.DeserializeObject<ToForestData>(result);
                sif1.responsecontent = result;
                if (tfd.flag == true)
                {
                    sif1.result = "成功";
                    return true;
                }
                else
                {
                    sif1.result = "失败";
                    return false;
                }
            }
            catch (Exception e)
            {
                sif1.responsecontent = $"{e.Message}"; sif1.result = "失败";
                await AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                //await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                return false;
            }
            finally
            {
                await AddInterface(sif1);
                //await new SysInterfaceBll().AddInterface(sif1);
            }
        }
        /// <summary>
        /// 位置变更，给 WMS 讯息 20250927
        /// </summary>
        /// <param name="bcuList"></param>
        /// <param name="carea">初始区域</param>
        /// <param name="tarea">目标区域</param>
        /// <param name="MoveFor">ITtasktype</param>
        /// <param name="MoveBy">CTU搬运还是AGV搬运</param>
        /// <param name="CommandType">如果是从其他地方入到理货区则是：AGVCarryIn, 其他都是AGVCarryOut</param>
        /// <returns></returns>
        public async Task<bool> AccessWMStoMoveRack(List<boxcellusn> bcuList, string carea = "", string tarea = "", string MoveFor = "", string MoveBy = "CTU", string CommandType = "AGVCarryOut", string ctu = "")
        {
            ToWMSData twd = new ToWMSData();
            twd.AGVGroup = "LCS";
            twd.TaskId = "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
            //twd.CommandType = area == "Tally" ? "AGVCarryIn" : "AGVCarryOut";
            twd.CommandType =
                carea.Contains("LCS") ? "AGVCarryOut" :
                carea == "Tally" && tarea == "Tally" ? "NONE" :
                tarea == "Tally" ? "AGVCarryIn" :
                tarea.Contains("LCS") ? "AGVCarryIn" :
                "NONE";

            //"Tally" ? "AGVCarryIn" : "AGVCarryOut";
            twd.TaskType = "AGVMoveRack";
            List<ConfirmMoveRack> cmrList = new List<ConfirmMoveRack>();
            string rackcode = string.Empty;
            foreach (var bb in bcuList)
            {
                boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = bb.box }).FirstOrDefault();
                if (brc != null && !string.IsNullOrEmpty(brc.rackcell))
                {
                    rackcode = brc.rackcell.Substring(0, 6);
                }
                List<usninfo> uiList = new USNSqlBll().QueryUSNObj("usn", bb.usn);
                var uis = uiList.Select(item => new usninfo
                {
                    id = item.id,
                    usn = item.usn,
                    so = item.so,
                    motype = item.motype,
                    storeloc = item.storeloc,
                    upn = item.upn,
                    batchid = item.batchid,
                    mcid = item.mcid,
                    area = tarea,//item.area,
                    key = item.key,
                    lastusnflag = item.lastusnflag,
                    onlyoneusnflag = item.onlyoneusnflag,
                    packingslip = item.packingslip,
                    packingtype = item.packingtype,
                    cartonid = item.cartonid,
                    usnqtybycarton = item.usnqtybycarton,
                    qtyper = item.qtyper,
                    specialupnflag = item.specialupnflag,
                    line = item.line,
                    mo = item.mo,
                    modelfamily = item.modelfamily,
                    plant = item.plant,
                    forwms = item.forwms,
                    boxcell = item.boxcell,
                }).ToList();
                //int i = new USNSqlBll().UpdateUSNList(uis);
                foreach (var ui in uis)
                {
                    if (!string.IsNullOrEmpty(ui.usn))
                    {
                        ConfirmMoveRack cmr = new ConfirmMoveRack();
                        cmr.MoveFor = MoveFor;
                        cmr.MoveBy = MoveBy;
                        cmr.Plant = ui.plant;
                        cmr.Area = MoveFor == "CTUTemp" ? "CTUTemp" : ui.area;
                        cmr.MultiPack = ui.packingtype == "M" ? true : false;
                        cmr.Rack = MoveFor == "CTUTemp" ? ctu : rackcode;
                        cmr.RackCell = MoveFor == "CTUTemp" ? "" : brc.rackcell;
                        cmr.Box = bb.box;
                        cmr.BoxCell = bb.boxcell;
                        cmr.USN = ui.usn;
                        cmr.CartonId = ui.cartonid;
                        cmrList.Add(cmr);
                    }
                }
            }

            twd.data = cmrList;

            if (cmrList.Count == 0)
            {
                if (MoveBy == "AGV")
                {
                    twd.AGVGroup = "LCS";
                    twd.TaskId = "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                    twd.CommandType = "NONE";
                    twd.TaskType = "AGVEnableEmptyRack";
                    //Plant目前固定未F716
                    twd.data = new
                    {
                        Plant = "F716",
                        Rack = new string[] { rackcode }
                    };
                }
                else
                {
                    return false;
                }
            }
            sysinterface sif1 = new sysinterface(); sif1.operationip = "10.60.209.51"; sif1.caller = "Forest"; sif1.provider = "WMS"; sif1.interfacename = $"/AGVTask/FeedbackToWMS/{twd.TaskType}"; sif1.methodparameters = JsonConvert.SerializeObject(twd); sif1.starttime = DateTime.UtcNow;
            try
            {
                string Url = "https://wms20-wcq.wcq-sat-prd-01.k8s.wistron.com/wms/wmexternal/AGVTask/FeedbackToWMS";
                string result = await HttpSendWMS(Url, JsonConvert.SerializeObject(twd));
                //string result = await new HTTPClientBll().HttpSend(Url, JsonConvert.SerializeObject(twd));

                var tfd = JsonConvert.DeserializeObject<ToForestData>(result);
                sif1.responsecontent = result;
                if (tfd.flag == true)
                {
                    sif1.result = "成功";
                    return true;
                }
                else
                {
                    sif1.result = "失败";
                    return false;
                }
            }
            catch (Exception e)
            {
                sif1.responsecontent = $"{e.Message}"; sif1.result = "失败";
                await AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                //await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                return false;
            }
            finally
            {
                await AddInterface(sif1);
                //await new SysInterfaceBll().AddInterface(sif1);
            }
        }

        #region 出库部分
        /// <summary>
        /// 获取出库任务，任务存队列
        /// 20250822-19:19 updat 新增传入区域
        /// 20250925-19:19 updat 新增传入是否屏蔽红机台
        /// 20251010-12:00 updat 改逻辑
        /// 20251016-12:19 updat 
        /// </summary>
        /// <returns></returns>
        public async Task<string> ObtainLMSOutboundTasks_NEW(string PackMethod = "PLT", string targetArea = "", bool filterout = false)
        {
            ForestToLMS ftl = new ForestToLMS();
            ftl.Plant = "F716";
            ftl.PackMethod = PackMethod;

            sysinterface sif1 = new sysinterface(); sif1.operationip = "10.60.209.62"; sif1.caller = "Forest"; sif1.provider = "LMS"; sif1.interfacename = "/Forest/PackMoveOutTask"; sif1.methodparameters = JsonConvert.SerializeObject(ftl); sif1.starttime = DateTime.UtcNow;
            List<MoveOutTaskInfo> motiList = new List<MoveOutTaskInfo>();
            string result = string.Empty;
            try
            {
                string Url = "http://10.60.206.31:1234/api/Forest/PackMoveOutTask";
                result = await new HTTPClientBll().HttpSend(Url, JsonConvert.SerializeObject(ftl));
                sif1.responsecontent = result; sif1.result = "成功";
            }
            catch (Exception e)
            {
                sif1.responsecontent = $"未返回：{e.Message}"; sif1.result = "失败";
                await AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            }
            finally
            {
                await AddInterface(sif1);
                //await new SysInterfaceBll().AddInterface(sif1);
            }
            if (string.IsNullOrEmpty(result) || result == "[]")
            {
                return null;
            }

            try
            {
                motiList = JsonConvert.DeserializeObject<List<MoveOutTaskInfo>>(result);
                foreach (var moti in motiList)
                {
                    string ittasktype = string.Empty;
                    string device = string.Empty;
                    if (moti.MoveOutType == 1 || moti.MoveOutType == 2 || moti.MoveOutType == 5)
                    {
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
                        targetArea = moti.DestinationCode;
                        ittasktype = "PalletPacking";
                        device = "MP1FixedShelf";
                    }
                    else
                    {
                        ittasktype = "";
                        device = "";
                    }
                    try
                    {
                        await AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务获取", operationlog = $"收到LMS任务:{moti.MessageID}", result = "成功", operatingtime = DateTime.UtcNow });
                    }
                    catch { }
                    if (moti.Result == "Y")
                    {
                        List<outtaskinfo> otiList = new List<outtaskinfo>();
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
                                        string taskcodea = "AutoTaskAGV" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                                        await AddTaskQueues(new taskqueues
                                        {
                                            taskcode = taskcodea,
                                            tasktype = are.taskType,
                                            usercallcodepath = JsonConvert.SerializeObject(are.targetRoute),
                                            startpoint = pcpn0?.code,
                                            endpoint = "",
                                            cfd = targetArea,
                                            carriercode = i2.rack,
                                            issendmb = "N",
                                            isarrive = "N",
                                            usns = string.Join(",", i2.Usns),
                                            usnscount = i2.Usns.Count(),
                                            ittaskcode = moti.MessageID,
                                            ittasktype = ittasktype,
                                            flag = "N",
                                            outflag = "N",
                                            priority = 1,
                                            starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                                        });
                                        await AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务获取", operationlog = $"货架{i2.rack}出库任务：IT任务号{moti.MessageID}, 已添加到任务队列", result = "成功", operatingtime = DateTime.UtcNow });

                                        await AddOutTask(new outtaskinfo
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
                                        #endregion
                                    }
                                }
                                else if (i1.MoveBy == "CTU")
                                {
                                    foreach (var i2 in i1.BoxInfos)
                                    {
                                        #region 存入任务队列
                                        boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = i2.box })?.FirstOrDefault();
                                        //起点
                                        rackcellinfo rci0 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc?.rackcell })?.FirstOrDefault();
                                        string taskcodea = "AutoTaskCTU" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                                        await AddTaskQueues(new taskqueues
                                        {
                                            taskcode = taskcodea,
                                            tasktype = "FACTUPufAde",
                                            startpoint = rci0?.usercallcode,
                                            endpoint = "",
                                            cfd = targetArea,
                                            carriercode = i2.box,
                                            issendmb = "N",
                                            isarrive = "N",
                                            usns = string.Join(",", i2.Usns),
                                            usnscount = i2.Usns.Count(),
                                            ittaskcode = moti.MessageID,
                                            ittasktype = ittasktype,
                                            flag = "N",
                                            outflag = "N",
                                            priority = 1,
                                            starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                                        });
                                        await AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务获取", operationlog = $"料框{i2.box}出库任务：IT任务号{moti.MessageID}, 已添加到任务队列", result = "成功", operatingtime = DateTime.UtcNow });

                                        await AddOutTask(new outtaskinfo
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
                                        #endregion
                                    }
                                }
                            }
                        }
                        //await AddOutTaskList(otiList);
                    }
                    else
                    {
                        await AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务获取", operationlog = $"LMS返回任务结果:N", result = "成功", operatingtime = DateTime.UtcNow });
                        return null;
                    }
                }
                return "成功";
            }
            catch (Exception e)
            {
                await AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务获取", operationlog = $"任务处理发生异常：{e.Message}", result = "失败", operatingtime = DateTime.UtcNow });
                return null;
            }
        }

        /// <summary>
        /// LMS有任务我们没有任务，异常处理方式
        /// 20250822-12:19 updat 
        /// 20251016-12:19 updat 
        /// </summary>
        /// <returns></returns>
        public async Task<string> ObtainLMSOutboundTasks_NEWTest(string data = "", bool newtask = true)
        {
            ForestToLMS ftl = new ForestToLMS();
            ftl.Plant = "F716";
            ftl.PackMethod = "PLT";

            sysinterface sif1 = new sysinterface(); sif1.operationip = "10.60.209.62"; sif1.caller = "Forest"; sif1.provider = "LMS"; sif1.interfacename = "/Forest/PackMoveOutTask"; sif1.methodparameters = JsonConvert.SerializeObject(ftl); sif1.starttime = DateTime.UtcNow;
            List<MoveOutTaskInfo> motiList = new List<MoveOutTaskInfo>();
            try
            {
                string result = data;
                sif1.responsecontent = result; sif1.result = "成功";
                if (newtask)
                {
                    motiList = JsonConvert.DeserializeObject<List<MoveOutTaskInfo>>(result);
                    foreach (var moti in motiList)
                    {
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
                            targetArea = "ManualPackingAndTicket";
                            ittasktype = "PalletPacking";
                            device = "MP1FixedShelf";
                        }
                        else
                        {
                            targetArea = "";
                            ittasktype = "";
                            device = "";
                        }
                        try
                        {
                            await AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务获取", operationlog = $"收到LMS任务:{moti.MessageID}", result = "成功", operatingtime = DateTime.UtcNow });
                        }
                        catch { }
                        if (moti.Result == "Y")
                        {
                            List<outtaskinfo> otiList = new List<outtaskinfo>();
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
                                            string taskcodea = "AutoTaskAGV" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                                            await AddTaskQueues(new taskqueues
                                            {
                                                taskcode = taskcodea,
                                                tasktype = are.taskType,
                                                usercallcodepath = JsonConvert.SerializeObject(are.targetRoute),
                                                startpoint = pcpn0.code,
                                                endpoint = "",
                                                cfd = targetArea,
                                                carriercode = i2.rack,
                                                issendmb = "N",
                                                isarrive = "N",
                                                usns = string.Join(",", i2.Usns),
                                                usnscount = i2.Usns.Count(),
                                                ittaskcode = moti.MessageID,
                                                ittasktype = "PalletPacking",
                                                flag = "N",
                                                outflag = "N",
                                                priority = 1,
                                                starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                                            });
                                            await AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务获取", operationlog = $"货架{i2.rack}出库任务：IT任务号{moti.MessageID}, 已添加到任务队列", result = "成功", operatingtime = DateTime.UtcNow });

                                            await AddOutTask(new outtaskinfo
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
                                            #endregion
                                        }
                                    }
                                    else if (i1.MoveBy == "CTU")
                                    {
                                        foreach (var i2 in i1.BoxInfos)
                                        {
                                            #region 存入任务队列
                                            boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = i2.box })?.FirstOrDefault();
                                            //起点
                                            rackcellinfo rci0 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc?.rackcell })?.FirstOrDefault();
                                            string taskcodea = "AutoTaskCTU" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                                            await AddTaskQueues(new taskqueues
                                            {
                                                taskcode = taskcodea,
                                                tasktype = "FACTUPufAde",
                                                startpoint = rci0?.usercallcode,
                                                endpoint = "",
                                                cfd = targetArea,
                                                carriercode = i2.box,
                                                issendmb = "N",
                                                isarrive = "N",
                                                usns = string.Join(",", i2.Usns),
                                                usnscount = i2.Usns.Count(),
                                                ittaskcode = moti.MessageID,
                                                ittasktype = ittasktype,
                                                flag = "N",
                                                outflag = "N",
                                                priority = 1,
                                                starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                                            });
                                            await AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务获取", operationlog = $"料框{i2.box}出库任务：IT任务号{moti.MessageID}, 已添加到任务队列", result = "成功", operatingtime = DateTime.UtcNow });
                                            await AddOutTask(new outtaskinfo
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
                                            #endregion
                                        }
                                    }
                                }
                            }

                        }
                        else
                        {
                            await AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务获取", operationlog = $"LMS返回任务为空", result = "成功", operatingtime = DateTime.UtcNow });
                            return null;
                        }
                    }
                }
                return "成功";
            }
            catch (Exception e)
            {
                sif1.responsecontent = $"未返回：{e.Message}"; sif1.result = "失败";
                await AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                //await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                return null;
            }
            finally
            {
                await AddInterface(sif1);
                //await new SysInterfaceBll().AddInterface(sif1);
            }

        }

        /// <summary>
        /// 消息发码板机
        /// </summary>
        /// <param name="Data">LMS返回数据</param>
        /// <returns></returns>
        public async Task<bool> CallCodeBoardMachine_NEW(string Data = "", string area = "")
        {
            try
            {
                List<MoveOutTaskInfo> motiList = new List<MoveOutTaskInfo>();
                motiList = JsonConvert.DeserializeObject<List<MoveOutTaskInfo>>(Data);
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
                    PalletSize = item.PalletSize,
                    Diagram = item.Diagram,
                    FillerPN = item.FillerPN,
                    CartonSize = item.CartonSize,
                    FillerSize = item.FillerSize
                });
                string str = JsonConvert.SerializeObject(motis);
                if (motis.Count() > 0)
                {

                    //配置文件里的IP
                    List<configip> ciList = new ConfigIPSqlBll().QueryConfigIP();
                    configip AutoPacking1ip = ciList.Where(o => o.ipname == "ZDDDJ1").FirstOrDefault();
                    if (AutoPacking1ip == null) { AutoPacking1ip = new configip(); AutoPacking1ip.ip = "127.0.0.1"; AutoPacking1ip.port = 1111; }
                    configip AutoPacking2ip = ciList.Where(o => o.ipname == "ZDDDJ2").FirstOrDefault();
                    if (AutoPacking2ip == null) { AutoPacking2ip = new configip(); AutoPacking2ip.ip = "127.0.0.1"; AutoPacking2ip.port = 1111; }


                    string url = "http://172.30.110.35:2222/API/StackingTask/";
                    switch (area)
                    {
                        case "AutoPacking1": url = "http://" + AutoPacking1ip.ip + ":" + AutoPacking1ip.port + "/API/StackingTask/"; break;
                        case "AutoPacking2": url = "http://" + AutoPacking2ip.ip + ":" + AutoPacking2ip.port + "/API/StackingTask/"; break;
                    }
                    await CallOther.Instance.ToZDDDJ(url, str);
                    //修改队列任务已发送码板机
                    List<taskqueues> TaskQs = new TaskQueuesSqlBll().QueryTaskQueuesExp(new taskqueues { ittaskcode = motiList.First().MessageID }).ToList();
                    foreach (taskqueues task in TaskQs)
                    {
                        task.issendmb = "Y";
                        UpdateTaskQueues(task);
                        //new TaskQueuesSqlBll().UpdateTaskQueues(task);
                    }
                }
                return true;
            }
            catch (Exception e)
            {
                await AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "消息发往码板机", operationlog = $"消息发往码板机失败: {e.Message}", result = "失败", operatingtime = DateTime.UtcNow });
                //await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "post", operating = "消息发往码板机", operationlog = $"消息发往码板机失败: {e.Message}", result = "失败", operatingtime = DateTime.UtcNow });
                await AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                //await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                return false;
            }

        }

        /// <summary>
        /// 出库任务创建CTU搬运任务，
        /// 20250911-17:11 updat 顶格满四发车
        /// 20250917-11:11 updat 优化触发五个任务
        /// 202501027-11:11 updat 增加记录下发任务时间
        /// </summary>
        /// <param name="rcis"></param>
        /// <param name="tasks"></param>
        /// <returns></returns>
        public async Task<bool> CreatCTUTaskNew(List<rackcellinfo> rcis, List<taskqueues> tasks)
        {
            await _semaphore.WaitAsync(); // 异步等待获取信号量
            try
            {
                int Count = tasks.Count > 3 ? 4 : tasks.Count;
                List<taskqueues> taskfa = new List<taskqueues>();
                for (int i = 0; i < Count; i++)
                {
                    taskfa.Add(tasks[i]);
                }
                ctuinfo ctu = QueryIdleCTU("NewCtuTask_Out", "", taskfa.Count);
                try
                {
                    if (ctu == null || string.IsNullOrEmpty(ctu.ctu))
                        return false;
                    List<boxrackcell> brclist = new BoxRackCellSqlBll().QueryBoxRackCell();
                    List<rackcellinfo> rcilist = new RackCellSqlBll().QueryRackCell();
                    List<pointinfo> pointlist = new PointSqlBll().QueryPoint();

                    foreach (taskqueues task in taskfa)
                    {
                        //根据任务料框查任务起点
                        boxrackcell brc0 = brclist.Where(o => o.box == task.carriercode).FirstOrDefault();
                        rackcellinfo rci0 = rcilist.Where(o => o.rackcell == brc0?.rackcell).FirstOrDefault();
                        if (brc0 == null || rci0 == null || string.IsNullOrEmpty(brc0.box) || string.IsNullOrEmpty(rci0.rack))
                        {
                            await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"料框{task.carriercode}出库任务触发失败：料框不存在或未找到料框所在储位{brc0?.rackcell}", result = "失败", operatingtime = DateTime.UtcNow });
                            continue;
                        }
                        pointinfo point0 = pointlist.Where(o => o.rack == rci0.rack).FirstOrDefault();
                        //卡料框货架位置，已经出库不允许出 出库料框只允许从库区搬运
                        if (point0 == null)
                        {
                            await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"料框{task.carriercode}出库任务触发失败：未找到料框位置/点位", result = "失败", operatingtime = DateTime.UtcNow });
                            continue;
                        }
                        if (point0.area != "LCSSpecial" && point0.area != "LCSPallet" && point0.area != "LCSCarton" && task.outflag != "Y")
                        {
                            await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"料框{task.carriercode}出库任务触发失败：料框不在库区，在区域{point0.area}", result = "失败", operatingtime = DateTime.UtcNow });
                            continue;
                        }
                        //根据任务终点查任务料框
                        rackcellinfo rci1 = rcis.Where(o => o.status == 2 && o.occupy == 2).FirstOrDefault();
                        //终点货架没有位置返回
                        if (rci1 == null || string.IsNullOrEmpty(rci1.rackcell)) break;
                        rci1.occupy = 1;
                        bool boo = await CallOther.Instance.CreateTasksNew(rci0, rci1, task.ittaskcode, task.ittasktype, brc0, ctu.ctu, line: task.line);
                        if (boo)
                        {
                            outtaskinfo taskinfo = new OutTaskSqlBll().QueryOutTaskExp(new outtaskinfo { ittaskcode = task.ittaskcode, carriercode = task.carriercode }).FirstOrDefault();
                            if (taskinfo != null && !string.IsNullOrEmpty(taskinfo.ittaskcode))
                            {
                                taskinfo.orderstarttime = DateTime.UtcNow.AddHours(8);
                                new OutTaskSqlBll().UpdateOutTask(taskinfo);
                            }
                            UpdateRackCell(rci1);
                            rcis.Remove(rci1);
                            //更改在途
                            task.isarrive = "NY";
                            CallOther.Instance.UpdateTaskQueues(task);
                        }
                        else
                        {
                            rci1.occupy = 2;
                        }
                    }
                }
                catch (Exception e)
                {

                }
                finally
                {
                    ctu.flag = "N";
                    new CtuInfoSqlBll().UpdateCtuInfo(ctu);
                }
                return true;
            }
            catch
            {
                await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库", operating = "出库任务触发", operationlog = $"CTU出库任务触发失败,异常", result = "失败", operatingtime = DateTime.UtcNow });
                return false;
            }
            finally
            {
                _semaphore.Release(); // 释放信号量
            }
        }
        /// <summary>
        /// 抓符合要求的CTU
        /// 20250821-10:14 updat
        /// 20250918-10:30 updat 改传任务数，判别CTU
        /// </summary>
        /// <param name="scene">使用场景,出库NewCtuTask_Out /入库 NewCtuTask_In/理货NewCtuTask_Tally</param>
        /// <param name="line">线别，不选线别则传空值</param>
        /// <param name="taskcount">本次任务数</param>
        /// <returns></returns>
        public ctuinfo QueryIdleCTU(string scene, string line, int taskcount = 0)
        {
            try
            {
                ctuinfo ctu = new ctuinfo();
                List<ctuinfo> ctus = new CtuInfoSqlBll().QueryCtuInfoExp(new ctuinfo { scene = scene, line = line, flag = "N" });
                //List<ctuinfo> ctus = new CtuInfoSqlBll().QueryCtuInfoExp(new ctuinfo { scene = scene, flag = "N" });
                List<string> ctucodes = ctus.Select(o => o.ctu).ToList();
                //查询空框任务数量
                List<ctutask> ctList = new CtuTaskSqlBll().QueryCtuTaskExpListCtu(ctucodes);
                var ctGroup = ctList.GroupBy(o => o.ctu).Select(o => new
                {
                    Key = o.Key,
                    KCount = o.Where(c => c.property == "K").Count(),
                    MCount = o.Where(c => c.property == "M").Count(),
                    Count = o.Count()
                });

                //选出空框数量==4的CTU编号，且ctu整体任务数<8，指定该CTU编号触发任务
                List<string> ctucodess = ctGroup.Where(o => o.KCount == 4).Where(o => o.MCount <= 4 - taskcount).Where(o => o.Count < 8).Select(o => o.Key).ToList();
                foreach (var ctucode in ctucodess)
                {
                    int ctutaskcount = ctList.Where(o => o.ctu == ctucode).Count();
                    if (ctutaskcount + taskcount <= 8)
                    {
                        ctuinfo ci = new CtuInfoSqlBll().QueryCtuInfoExp(new ctuinfo { ctu = ctucode }).FirstOrDefault();
                        if (ci != null || !string.IsNullOrEmpty(ci.ctu))
                        {
                            if (ci.flag == "N")
                            {
                                ctu = ctus.Where(o => o.ctu == ctucode).FirstOrDefault();
                                ctu.flag = "Y";
                                new CtuInfoSqlBll().UpdateCtuInfo(ctu);
                                return ctu;
                            }
                        }
                    }
                }
                return ctu;
            }
            catch { return null; }
        }

        /// <summary>
        /// 构建交互虚拟货架
        /// </summary>
        /// <param name="pi"></param>
        /// <param name="oldrack"></param>
        /// <returns></returns>
        public string VirtualRack(pointinfo pi, string oldrack)
        {
            string rack = string.Empty;
            if (pi != null)
            {
                if (pi.usercallcode == "LCS0148" || pi.usercallcode == "LCS0138" || pi.usercallcode == "LCS0143")
                {
                    // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                    rack = "P00011";
                }
                else if (pi.usercallcode == "LCS0146" || pi.usercallcode == "LCS0139" || pi.usercallcode == "LCS0144")//右侧位置
                {
                    // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                    rack = "P00012";
                }
                else
                {
                    //LCS0145是固定货架位置
                    rack = oldrack;
                }
            }
            return rack;
        }
        /// <summary>
        /// 构建出入库交互储位
        /// </summary>
        /// <param name="pi"></param>
        /// <param name="oldrackcell"></param>
        /// <returns></returns>
        public string VirtualRackcell(pointinfo pi, string oldrackcell)
        {
            string rackcell = string.Empty;
            if (pi != null)
            {
                if (pi.usercallcode == "LCS0148" || pi.usercallcode == "LCS0138" || pi.usercallcode == "LCS0143")
                {
                    // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                    rackcell = string.Concat("P00011P6", oldrackcell.Substring(8));
                }
                else if (pi.usercallcode == "LCS0146" || pi.usercallcode == "LCS0139" || pi.usercallcode == "LCS0144")//右侧位置
                {
                    // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                    rackcell = string.Concat("P00012P6", oldrackcell.Substring(8));
                }
                else
                {
                    //LCS0145是固定货架位置
                    rackcell = oldrackcell;
                }
            }
            return rackcell;
        }
        /// <summary>
        /// 构建发送上位机数据
        /// </summary>
        /// <param name="carriercode"></param>
        /// <param name="usns"></param>
        /// <returns></returns>
        public string BuildOutSendData(string carriercode, string usns)
        {
            try
            {
                string data = "";
                string[] sArray = usns.Split(',');
                if (carriercode.Contains("H"))
                {
                    string rackcode = carriercode;
                    List<string> rackcelllist = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rack = rackcode }).Select(o => o.rackcell).ToList();
                    List<boxrackcell> brcs = new BoxRackCellSqlBll().QueryBoxRackCellExpListr(rackcelllist).OrderBy(o => o.rackcell).ToList();

                    RackDataModel rdm = new RackDataModel();
                    pointinfo pi = new PointSqlBll().QueryPointExp(new pointinfo { rack = rackcode }).FirstOrDefault();
                    rdm.rack = VirtualRack(pi, rackcode);
                    //rdm.rack = rack;
                    List<RackCell> rcs = new List<RackCell>();
                    foreach (var brc in brcs)
                    {
                        RackCell rc = new RackCell();
                        rc.rackcell = VirtualRackcell(pi, brc.rackcell);
                        Box box = new Box();
                        box.box = brc.box;
                        List<BoxCell> bcs = new List<BoxCell>();
                        List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = brc.box }).OrderBy(o => o.boxcell).ToList();
                        bool adda = false;
                        foreach (var bcu in bcus)
                        {
                            BoxCell bc = new BoxCell();
                            bc.boxcell = bcu.boxcell;
                            if (sArray.Contains(bcu.usn))
                            {
                                bc.usn = bcu.usn;
                                adda = true;
                            }
                            else { bc.usn = ""; adda = adda || false; }
                            bcs.Add(bc);
                        }
                        if (adda)
                        {
                            box.boxcells = bcs;
                            rc.box = box;
                            rcs.Add(rc);
                        }
                    }
                    rdm.rackcells = rcs;
                    rdm.sendtime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff");
                    data = JsonConvert.SerializeObject(rdm);
                }
                else if (carriercode.Contains("K"))
                {
                    string boxcode = carriercode;
                    List<boxrackcell> brcs = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = boxcode });
                    if (brcs.Count() > 0)
                    {
                        if (!string.IsNullOrEmpty(brcs.First().rackcell))
                        {
                            string rack = brcs.First().rackcell.Substring(0, 6);

                            RackDataModel rdm = new RackDataModel();
                            pointinfo pi = new PointSqlBll().QueryPointExp(new pointinfo { rack = rack }).FirstOrDefault();
                            rdm.rack = VirtualRack(pi, rack);
                            List<RackCell> rcs = new List<RackCell>();
                            foreach (var brc in brcs)
                            {
                                RackCell rc = new RackCell();
                                rc.rackcell = VirtualRackcell(pi, brc.rackcell);
                                Box box = new Box();
                                box.box = brc.box;
                                List<BoxCell> bcs = new List<BoxCell>();
                                List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = brc.box }).OrderBy(o => o.boxcell).ToList();
                                foreach (var bcu in bcus)
                                {

                                    BoxCell bc = new BoxCell();
                                    bc.boxcell = bcu.boxcell;
                                    if (sArray.Contains(bcu.usn))
                                    {
                                        bc.usn = bcu.usn;
                                    }
                                    else { bc.usn = ""; }
                                    bcs.Add(bc);
                                }

                                box.boxcells = bcs;
                                rc.box = box;
                                rcs.Add(rc);

                            }
                            rdm.rackcells = rcs;
                            rdm.sendtime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff");
                            data = JsonConvert.SerializeObject(rdm);
                        }
                    }
                }
                //int WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "出库任务", operating = "出库任务下发", operationlog = $"载具{carriercode},构建上位机数据:{data}", result = "成功", operatingtime = DateTime.UtcNow }).Result;
                return data;
            }
            catch { return null; }
        }

        /// <summary>
        /// [出库挑usn]
        /// </summary>
        /// <param name="usnList"></param>
        /// <returns></returns>
        public async Task<List<TallyResult>> Outbound(List<string> usnList)
        {
            List<TallyResult> trList = new List<TallyResult>();

            // 根据传入的usn编号，查询料框内部的机台USN
            List<boxcellusn> bcuList = new List<boxcellusn>();
            foreach (var item in usnList)
            {
                List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = item });
                bcuList.AddRange(bcus);
            }

            foreach (var item in bcuList)
            {
                TallyResult tr = new TallyResult();
                //Debug.WriteLine($"{targetUsn.usn}要从{targetUsn.box}的{targetUsn.boxcell}转移到{sourceItem.box}的{sourceItem.boxcell}里去");
                var oldrackcell = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = item.box });
                tr.usn = item.usn;
                tr.oldbox = item.box;
                tr.oldboxcell = item.boxcell;
                tr.oldrack = oldrackcell.FirstOrDefault().rackcell.Substring(0, 6);
                tr.oldrackcell = oldrackcell.FirstOrDefault().rackcell;
                tr.newbox = "";
                tr.newboxcell = "";
                tr.newrack = "";
                tr.newrackcell = "";
                trList.Add(tr);
            }
            return trList;
        }

        public async Task SendArmWindows(string operating = "通知理货", string armip = "", string content = "", string extra = "", string armport = "")
        {
            armport = "1111";
            sysoperationlog sotl = new sysoperationlog
            {
                operationusers = "系统",
                operationip = "服务器",
                operationmodel = "机台信息",
                operating = operating,//"通知理货",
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

        /// <summary>
        /// 双夹爪，短链接，通知上位机
        /// </summary>
        /// <param name="operating"></param>
        /// <param name="ci"></param>
        /// <param name="content"></param>
        /// <param name="extra"></param>
        /// <returns></returns>
        public async Task SendDoubleArmWindows(string operating, configip ci, string content = "", string extra = "")
        {
            sysoperationlog sotl = new sysoperationlog();
            try
            {
                sotl.operationusers = "系统";
                sotl.operationip = "服务器";
                sotl.operationmodel = "出库";
                sotl.operating = operating;//"",
                sotl.operationlog = $"{extra}往{ci.ip}:{ci.port}里发送数据: {content}";
                sotl.operatingtime = DateTime.UtcNow;
            }
            catch { }
            try
            {
                string res = string.Empty;
                TCPCommunication.TCPSocketHelper winTcp = new TCPCommunication.TCPSocketHelper((NetBehavior)Enum.Parse(typeof(NetBehavior), "Client"), ci.ip, ci.port, Encoding.UTF8);
                try
                {
                    Thread.Sleep(100);
                    winTcp.IniTCPParaAndStartControlStream();
                    Thread.Sleep(100);
                    winTcp.SendMessage(content, out res);
                    Thread.Sleep(100);
                    if (res.Contains("Send Msg success"))
                    { winTcp.DisConnected(); }
                    else
                    {
                        winTcp.SendMessage(content, out res);
                        Thread.Sleep(100);
                        winTcp.DisConnected();
                    }
                    sotl.operationlog += $"。resultMsg:{res}";
                    sotl.result = "成功";
                }
                catch (IOException ioe)
                {
                    winTcp.DisConnected();
                    // 处理异常，例如重连逻辑或记录错误信息
                    sotl.result = $"失败！通信异常:{ioe.Message}";
                }
            }
            catch (Exception e)
            {
                sotl.result = $"失败: {e.Message}";
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            }
            await new SysOperationLogBll().AddOperationLog(sotl);
        }
        public async Task SendArmWindows1(string operating, configip ci, string content = "", string extra = "")
        {
            sysoperationlog sotl = new sysoperationlog();
            try
            {
                sotl.operationusers = "系统";
                sotl.operationip = "服务器";
                sotl.operationmodel = "机台信息";
                sotl.operating = operating;//"",
                sotl.operationlog = $"{extra}往{ci.ip}:{ci.port}里发送数据: {content}";
                sotl.operatingtime = DateTime.UtcNow;
            }
            catch { }
            try
            {
                //Socket_Client1.Send(armip, int.Parse(armport), content);
                string res = bb(ci, content);
                sotl.operationlog += $"。收到返回:{res}";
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

        public string bb(configip ci, string content)
        {
            Socket clientSocket = null; string res = string.Empty;
            try
            {
                clientSocket = CallOther.Instance.clients[ci.ip + ":" + ci.port];
            }
            catch (Exception e)
            {
                string ip = ci.ip;
                int port = ci.port;

                clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                clientSocket.Connect(ip, port);
                CallOther.Instance.clients[ip + ":" + port] = clientSocket;
            }
            finally
            {
                int i = 0;
                res = Socket_Client1.Send(ci, clientSocket, content);
                if (string.IsNullOrEmpty(res) || !res.ToUpper().Contains("OK"))
                {
                    while (i < 5 && (string.IsNullOrEmpty(res) || !res.ToUpper().Contains("OK")))
                    {
                        i++;
                        res = Socket_Client1.Send(ci, clientSocket, content);
                    }
                    if (string.IsNullOrEmpty(res) || !res.ToUpper().Contains("OK"))
                    {
                        try
                        {
                            int WriteSQLRes = new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "上位机交互", operating = "Socket数据发送", operationlog = $"{i}次给上位机{ci.ip}:{ci.port}发送数据:{content} 返回{res}", result = "失败", operatingtime = DateTime.UtcNow }).Result;
                        }
                        catch { }
                    }
                }
            }
            return res;
        }
        #endregion
        /// <summary>
        /// 将需要close的box存入待close列表里
        /// 2025.11.4 updat 任务信息增加
        /// </summary>
        /// <param name="cfd">场景</param>
        /// <param name="line">线别</param>
        /// <param name="box">料框</param>
        /// <param name="priority">优先级</param>
        /// <param name="taskusninfo">usn</param>
        /// <param name="usncount">任务usn数量</param>
        /// <param name="subinfo">usn具体信息</param>
        /// <returns></returns>
        public async Task SaveCloseBoxQueues(string cfd, string line, string box, int priority = 1, string taskusninfo = "", int usnscount = 0, string subinfo = "")
        {
            boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = box }).FirstOrDefault();
            if (!brc.disable)
            {
                if (brc != null && brc.isok)
                {
                    brc.isok = false;
                    UpdateBoxRackCell(brc);

                    List<closeboxqueues> cbqss = new CloseBoxQueuesSqlBll().QueryCloseBoxQueuesExp(new closeboxqueues { box = box });
                    List<taskqueues> tqs = new TaskQueuesSqlBll().QueryTaskQueuesExp(new taskqueues { carriercode = box });
                    if (cbqss.Count > 0)
                    {
                    }
                    else if (tqs.Count() > 0)
                    {
                    }
                    else
                    {
                        List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = brc.box });
                        int usncount = bcus.Where(o => !string.IsNullOrEmpty(o.usn)).Count();
                        //存入数据库里
                        await AddCloseBoxQueues(new closeboxqueues
                        {
                            box = box,
                            cfd = cfd,
                            line = line,
                            priority = priority,
                            flag = "N"
                        });
                        await AddOutTask(new outtaskinfo
                        {
                            subtaskid = "00",
                            ittaskcode = "00",
                            tasktype = "00",
                            ittasktype = "00",
                            carriertype = "box",
                            carriercode = box,
                            line = line,
                            closetime = DateTime.UtcNow.AddHours(8),
                            system = "Forest",
                            taskusninfo = taskusninfo,
                            usnscount = usnscount,
                            priority = priority,
                            subtaskinfo = subinfo,
                            usncount = usncount.ToString()
                        });
                    }
                }
                else
                {
                    await AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "Close料框", operating = "料框不可用", operationlog = $"当前料框{brc.box}的状态不可用已停止继续申请", result = "失败", operatingtime = DateTime.UtcNow });
                    //return false;
                }
            }
            else
            {
                await AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "禁用料框的禁用", operating = "访问WMS接口AllocateRack", operationlog = $"当前料框{brc.box}的 修改状态 被禁用，不允许修改料框自身状态，请等待下一个循环", result = "成功", operatingtime = DateTime.UtcNow });
                //await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "禁用料框的禁用", operating = "访问WMS接口AllocateRack", operationlog = $"当前料框{brc.box}的 修改状态 被禁用，不允许修改料框自身状态，请等待下一个循环", result = "成功", operatingtime = DateTime.UtcNow });
                //return false;
            }
        }

        /// <summary>
        /// [CloseBoxQueuesSqlBll().DeleteCloseBoxQueuesObj(key, val)] 持续删除，直至成功
        /// </summary>
        /// <param name="key"></param>
        /// <param name="val"></param>
        public async Task AddCloseBoxQueues(closeboxqueues cbq)
        {
            try
            {
                int i = await new CloseBoxQueuesSqlBll().AddCloseBoxQueues(cbq);
                if (i == 0)
                {
                    await AddCloseBoxQueues(cbq);
                }
            }
            catch { }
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
            sysinterface sif1 = new sysinterface(); sif1.operationip = "10.60.209.51"; sif1.caller = "Forest"; sif1.provider = "码板机"; sif1.interfacename = url; sif1.methodparameters = content; sif1.starttime = DateTime.UtcNow;
            try
            {
                string result = await new HTTPClientBll().HttpSend(url, content);

                sif1.responsecontent = result; sif1.result = "成功";
            }
            catch (Exception e)
            {
                sif1.responsecontent = $"{e.Message}"; sif1.result = "失败";
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            }
            finally
            {
                await new SysInterfaceBll().AddInterface(sif1);
            }
        }

        /// <summary>
        /// 理货寻找坐标
        /// </summary>
        /// <param name="boxList"></param>
        /// <returns></returns>
        public async Task<List<TallyResult>> Tally(List<string> boxList)
        {
            List<TallyResult> trList = new List<TallyResult>();

            // 根据传入的料框编号，查询料框内部的机台USN
            List<boxcellusn> bcuList = new List<boxcellusn>();
            foreach (var item in boxList)
            {
                List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = item });
                bcuList.AddRange(bcus);
            }

            var groupedResults = bcuList
                .GroupBy(item => item.box) //按box分组[^2]
                .Select(group => new
                {
                    Box = group.Key, //分组键
                    NonEmptyUsnCount = group.Count(x => !string.IsNullOrEmpty(x.usn)), //统计非空usn数量[^3]
                    Usns = group.Where(x => !string.IsNullOrEmpty(x.usn)),
                    EmptyUsnBoxCells = group.Where(x => string.IsNullOrEmpty(x.usn)) //提取usn为空的boxcell[^4]
                });

            // 对料框尾数框进行一个数量排序，从大到小
            var sortedGroups = groupedResults.OrderByDescending(g => g.NonEmptyUsnCount).ToList();

            while (sortedGroups.Count != 1 && sortedGroups.Count != 0)
            {
                if (sortedGroups.Count == 1)
                {
                    //break;
                }

                // 将小料框的USN分配到大料框里去。确定转移方向：从最小组转移1条到最大组
                var source = sortedGroups.First();      //要放入的区域
                var target = sortedGroups.Last();       //要处理的目标
                if (target.Usns.Count() > source.EmptyUsnBoxCells.Count())
                {
                    var modifiableUsns = target.Usns.ToList();  // 将 IEnumerable 转换为 List
                    //本次分配完，换第二个分配(理论上不会出现这种情况)
                    foreach (var pair in source.EmptyUsnBoxCells.Zip(target.Usns, (s, t) => (s, t)))
                    {
                        var sourceItem = pair.s;
                        var targetUsn = pair.t; // 自动按顺序配对

                        TallyResult tr = new TallyResult();
                        //Debug.WriteLine($"{targetUsn.usn}要从{targetUsn.box}的{targetUsn.boxcell}转移到{sourceItem.box}的{sourceItem.boxcell}里去");
                        var oldrackcell = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = targetUsn.box });
                        var newrackcell = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = sourceItem.box });
                        tr.usn = targetUsn.usn;
                        tr.oldbox = targetUsn.box;
                        tr.oldboxcell = targetUsn.boxcell;
                        tr.oldrack = "M00008";
                        tr.oldrackcell = oldrackcell.FirstOrDefault().rackcell;
                        tr.newbox = sourceItem.box;
                        tr.newboxcell = sourceItem.boxcell;
                        tr.newrack = "M00008";
                        tr.newrackcell = newrackcell.FirstOrDefault().rackcell;
                        trList.Add(tr);

                        if (modifiableUsns.Count > 0)               // 确保集合不为空
                        {
                            modifiableUsns.RemoveAt(0);             // 删除第一个元素
                            if (modifiableUsns.Count == 0)
                            {
                                //删掉最后一个
                                sortedGroups.RemoveAt(sortedGroups.Count() - 1);
                            }
                        }


                        sourceItem.usn = targetUsn.usn;
                        UpdateBoxCellUsn(sourceItem);
                        //int i = new BoxCellUsnSqlBll().UpdateBoxCellUsn(sourceItem);
                        targetUsn.usn = "";
                        UpdateBoxCellUsn(targetUsn);
                        //int j = new BoxCellUsnSqlBll().UpdateBoxCellUsn(targetUsn);

                        Dictionary<string, object> dict = new Dictionary<string, object>();
                        dict.Add("boxcell", sourceItem.boxcell);
                        int l = new USNSqlBll().UpdateUSNObj(dict, "usn", sourceItem.usn);
                    }
                    if (modifiableUsns.Count > 0)
                    {
                        // 根据传入的料框编号，查询料框内部的机台USN
                        List<boxcellusn> bcuList1 = new List<boxcellusn>();
                        foreach (var item in boxList)
                        {
                            List<boxcellusn> bbbs = new List<boxcellusn>();
                            List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = item });
                            foreach (var bbb in bcus)
                            {
                                var tr = trList.Where(o => o.usn == bbb.usn).FirstOrDefault();
                                if (tr != null)
                                {
                                    bbbs.Add(new boxcellusn { usn = tr.usn, box = tr.newbox, boxcell = tr.newboxcell });
                                }
                                else
                                {
                                    bbbs.Add(bbb);
                                }
                            }
                            bcuList1.AddRange(bbbs);
                        }

                        var groupedResults1 = bcuList1
                            .GroupBy(item => item.box) //按box分组[^2]
                            .Select(group => new
                            {
                                Box = group.Key, //分组键
                                NonEmptyUsnCount = group.Count(x => !string.IsNullOrEmpty(x.usn)), //统计非空usn数量[^3]
                                Usns = group.Where(x => !string.IsNullOrEmpty(x.usn)),
                                EmptyUsnBoxCells = group.Where(x => string.IsNullOrEmpty(x.usn)) //提取usn为空的boxcell[^4]
                            });
                        // 对料框尾数框进行一个数量排序，从大到小
                        var sortedGroups1 = groupedResults1.OrderByDescending(g => g.NonEmptyUsnCount).Where(o => o.Usns.Count() != 4).ToList();
                        if (sortedGroups.Count() > sortedGroups1.Count())
                        {
                            //删掉第一个
                            sortedGroups.RemoveAt(0);
                        }
                        if (sortedGroups1.Count == 1)
                        {
                            //break;
                        }

                        // 将小料框的USN分配到大料框里去。确定转移方向：从最小组转移1条到最大组
                        var source1 = sortedGroups1.First();      //要放入的区域
                        var target1 = sortedGroups1.Last();       //要处理的目标
                        if (true)//(target1.Usns.Count() >= source1.EmptyUsnBoxCells.Count())
                        {
                            //本次分配完，换第二个分配(理论上不会出现这种情况)
                            foreach (var pair in source1.EmptyUsnBoxCells.Zip(target1.Usns, (s, t) => (s, t)))
                            {
                                var sourceItem = pair.s;
                                var targetUsn = pair.t; // 自动按顺序配对

                                TallyResult tr = new TallyResult();
                                //Debug.WriteLine($"{targetUsn.usn}要从{targetUsn.box}的{targetUsn.boxcell}转移到{sourceItem.box}的{sourceItem.boxcell}里去");
                                var oldrackcell = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = targetUsn.box });
                                var newrackcell = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = sourceItem.box });
                                tr.usn = targetUsn.usn;
                                tr.oldbox = targetUsn.box;
                                tr.oldboxcell = targetUsn.boxcell;
                                tr.oldrack = "M00008";
                                tr.oldrackcell = oldrackcell.FirstOrDefault().rackcell;
                                tr.newbox = sourceItem.box;
                                tr.newboxcell = sourceItem.boxcell;
                                tr.newrack = "M00008";
                                tr.newrackcell = newrackcell.FirstOrDefault().rackcell;
                                trList.Add(tr);

                                if (modifiableUsns.Count > 0)               // 确保集合不为空
                                {
                                    modifiableUsns.RemoveAt(0);             // 删除第一个元素
                                    if (modifiableUsns.Count == 0)
                                    {
                                        //删掉最后一个
                                        sortedGroups.RemoveAt(sortedGroups.Count() - 1);
                                    }
                                }



                                sourceItem.usn = targetUsn.usn;
                                int i = new BoxCellUsnSqlBll().UpdateBoxCellUsn(sourceItem);
                                targetUsn.usn = "";
                                int j = new BoxCellUsnSqlBll().UpdateBoxCellUsn(targetUsn);

                                Dictionary<string, object> dict = new Dictionary<string, object>();
                                dict.Add("boxcell", sourceItem.boxcell);
                                int l = new USNSqlBll().UpdateUSNObj(dict, "usn", sourceItem.usn);
                            }
                        }

                    }
                }
                else if (target.Usns.Count() <= source.EmptyUsnBoxCells.Count())
                {
                    var modifiableUsns = target.Usns.ToList();  // 将 IEnumerable 转换为 List
                    //目标usn分配完，结束本次分配
                    foreach (var pair in target.Usns.Zip(source.EmptyUsnBoxCells, (t, s) => (t, s)))
                    {
                        var sourceItem = pair.s;
                        var targetUsn = pair.t; // 自动按顺序配对

                        TallyResult tr = new TallyResult();
                        //Debug.WriteLine($"{targetUsn.usn}要从{targetUsn.box}的{targetUsn.boxcell}转移到{sourceItem.box}的{sourceItem.boxcell}里去");
                        var oldrackcell = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = targetUsn.box }).FirstOrDefault().rackcell;
                        var newrackcell = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = sourceItem.box }).FirstOrDefault().rackcell;
                        tr.usn = targetUsn.usn;
                        tr.oldbox = targetUsn.box;
                        tr.oldboxcell = targetUsn.boxcell;
                        tr.oldrack = oldrackcell.Substring(0, 6);
                        tr.oldrackcell = oldrackcell;
                        tr.newbox = sourceItem.box;
                        tr.newboxcell = sourceItem.boxcell;
                        tr.newrack = newrackcell.Substring(0, 6);
                        tr.newrackcell = newrackcell;
                        trList.Add(tr);


                        if (modifiableUsns.Count > 0)               // 确保集合不为空
                        {
                            modifiableUsns.RemoveAt(0);             // 删除第一个元素
                            if (modifiableUsns.Count == 0)
                            {
                                //删掉最后一个
                                sortedGroups.RemoveAt(sortedGroups.Count() - 1);
                            }
                        }
                        sourceItem.usn = targetUsn.usn;
                        int i = new BoxCellUsnSqlBll().UpdateBoxCellUsn(sourceItem);
                        targetUsn.usn = "";
                        int j = new BoxCellUsnSqlBll().UpdateBoxCellUsn(targetUsn);

                        Dictionary<string, object> dict = new Dictionary<string, object>();
                        dict.Add("boxcell", sourceItem.boxcell);
                        int l = new USNSqlBll().UpdateUSNObj(dict, "usn", sourceItem.usn);
                    }
                    //sortedGroups.RemoveAt(sortedGroups.Count() - 1);

                    if (sortedGroups.Count > 1)
                    {
                        // 根据传入的料框编号，查询料框内部的机台USN
                        List<boxcellusn> bcuList1 = new List<boxcellusn>();
                        foreach (var item in boxList)
                        {
                            List<boxcellusn> bbbs = new List<boxcellusn>();
                            List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = item });
                            foreach (var tr in trList)
                            {
                                foreach (var bbb in bcus)
                                {
                                    if (tr.usn == bbb.usn)
                                    {
                                        bbbs.Add(new boxcellusn { usn = tr.usn, box = tr.newbox, boxcell = tr.newboxcell });
                                    }
                                    else if (tr.newboxcell == bbb.boxcell)
                                    {
                                        bbbs.Add(new boxcellusn { usn = tr.usn, box = tr.newbox, boxcell = tr.newboxcell });
                                    }
                                    else
                                    {
                                        bbbs.Add(bbb);
                                    }
                                }
                                bcuList1.AddRange(bbbs);
                            }
                        }

                        var groupedResults1 = bcuList1
                            .GroupBy(item => item.box) //按box分组[^2]
                            .Select(group => new
                            {
                                Box = group.Key, //分组键
                                NonEmptyUsnCount = group.Count(x => !string.IsNullOrEmpty(x.usn)), //统计非空usn数量[^3]
                                Usns = group.Where(x => !string.IsNullOrEmpty(x.usn)),
                                EmptyUsnBoxCells = group.Where(x => string.IsNullOrEmpty(x.usn)) //提取usn为空的boxcell[^4]
                            });
                        // 对料框尾数框进行一个数量排序，从大到小
                        var sortedGroups1 = groupedResults1.OrderByDescending(g => g.NonEmptyUsnCount).Where(o => o.Usns.Count() != 4).ToList();
                        if (sortedGroups.Count() > sortedGroups1.Count())
                        {
                            //删掉第一个
                            sortedGroups.RemoveAt(0);
                        }
                        if (sortedGroups1.Last().Usns.Count() == 0)
                        {
                            sortedGroups1.RemoveAt(sortedGroups1.Count() - 1);
                        }

                        // 将小料框的USN分配到大料框里去。确定转移方向：从最小组转移1条到最大组
                        var source1 = sortedGroups1.First();      //要放入的区域
                        var target1 = sortedGroups1.Last();       //要处理的目标
                        if (true)//(target1.Usns.Count() >= source1.EmptyUsnBoxCells.Count())
                        {
                            modifiableUsns = target1.Usns.ToList();  // 将 IEnumerable 转换为 List
                            foreach (var pair in source1.EmptyUsnBoxCells.Zip(target1.Usns, (s, t) => (s, t)))
                            {
                                var sourceItem = pair.s;
                                var targetUsn = pair.t; // 自动按顺序配对

                                TallyResult tr = new TallyResult();
                                //Debug.WriteLine($"{targetUsn.usn}要从{targetUsn.box}的{targetUsn.boxcell}转移到{sourceItem.box}的{sourceItem.boxcell}里去");
                                var oldrackcell = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = targetUsn.box });
                                var newrackcell = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = sourceItem.box });
                                tr.usn = targetUsn.usn;
                                tr.oldbox = targetUsn.box;
                                tr.oldboxcell = targetUsn.boxcell;
                                tr.oldrack = "M00008";
                                tr.oldrackcell = oldrackcell.FirstOrDefault().rackcell;
                                tr.newbox = sourceItem.box;
                                tr.newboxcell = sourceItem.boxcell;
                                tr.newrack = "M00008";
                                tr.newrackcell = newrackcell.FirstOrDefault().rackcell;
                                trList.Add(tr);

                                if (modifiableUsns.Count > 0)               // 确保集合不为空
                                {
                                    modifiableUsns.RemoveAt(0);             // 删除第一个元素
                                    if (modifiableUsns.Count == 0)
                                    {
                                        //删掉最后一个
                                        sortedGroups.RemoveAt(sortedGroups.Count() - 1);
                                    }
                                }


                                sourceItem.usn = targetUsn.usn;
                                int i = new BoxCellUsnSqlBll().UpdateBoxCellUsn(sourceItem);
                                targetUsn.usn = "";
                                int j = new BoxCellUsnSqlBll().UpdateBoxCellUsn(targetUsn);

                                Dictionary<string, object> dict = new Dictionary<string, object>();
                                dict.Add("boxcell", sourceItem.boxcell);
                                int l = new USNSqlBll().UpdateUSNObj(dict, "usn", sourceItem.usn);
                            }
                        }

                    }
                    //sortedGroups.RemoveAt(0);
                }
            }
            ////var entriesToTransfer = source.Entries.Take(1).ToList();
            //Tallyer(sortedGroups);

            List<tallyresult> trs = new List<tallyresult>();
            foreach (var tr in trList)
            {
                trs.Add(tr.ToSQLtallyresult());
            }
            int count = await new TallyResultSqlBll().AddTallyResultList(trs);

            // 将变动的数据，做成对应关系return出去。
            return trList;
        }


        /// <summary>
        /// 存储对象和搬运对象的绑定和解绑
        /// </summary>
        /// <param name="MoveBy">搬运方式</param>
        /// <param name="slotCode">存储对象编号</param>
        /// <param name="carrierCode">搬运对象编号</param>
        /// <param name="invoke">BIND:绑定;UNBIND:解绑</param>
        /// <returns></returns>
        public async Task<AGVResEntity> BindStorageHandNew(string MoveBy, string slotCode, string carrierCode, string invoke = "UNBIND")
        {
            AGVRequestEntity are = new AGVRequestEntity(); AGVResEntity res = new AGVResEntity();
            try
            {
                are.slotCategory = MoveBy == "AGV" ? "SITE" : "BIN";
                are.slotCode = slotCode;
                are.carrierCategoty = MoveBy == "AGV" ? "POD" : "BOX";
                are.carrierCode = carrierCode;
                are.invoke = invoke;
                are.temporary = 0;  //是临时载具，否
                res = await new RCSBll().BindStorageHandNew(are);
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            }
            return res;
        }


        #region 数据库强制执行
        //BoxCellUsnSqlBll
        //BoxRackCellSqlBll
        //RackCellSqlBll
        //RackCellSqlBll
        //RackCellSqlBll
        //CloseBoxQueuesSqlBll
        //TaskQueuesSqlBll
        //TaskQueuesSqlBll
        //CtuTaskSqlBll
        //OutWarehouseSqlBll
        //OutboundReturnSqlBll
        //OutTaskSqlBll
        //TaskRelationshipSqlBll

        /// <summary>
        /// [BoxCellUsnSqlBll().UpdateBoxCellUsn(bcu)] 持续修改，直至成功为止
        /// </summary>
        /// <param name="brc"></param>
        public void UpdateBoxCellUsn(boxcellusn bcu)
        {
            int i = new BoxCellUsnSqlBll().UpdateBoxCellUsn(bcu);
            if (i == 0)
            {
                UpdateBoxCellUsn(bcu);
            }
        }

        /// <summary>
        /// [BoxRackCellSqlBll().UpdateBoxRackCell(brc)] 持续修改，直至成功为止
        /// </summary>
        /// <param name="brc"></param>
        public void UpdateBoxRackCell(boxrackcell brc)
        {
            int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
            if (i == 0)
            {
                UpdateBoxRackCell(brc);
            }
        }

        /// <summary>
        /// [RackCellSqlBll().UpdateRackCell(rci)] 持续修改，直至成功为止
        /// </summary>
        /// <param name="rci"></param>
        public void UpdateRackCell(rackcellinfo rci)
        {
            int i = new RackCellSqlBll().UpdateRackCell(rci);
            if (i == 0)
            {
                UpdateRackCell(rci);
            }
        }
        /// <summary>
        /// [PointSqlBll().UpdatePoint(pot)] 持续修改，直至成功为止
        /// </summary>
        /// <param name="rci"></param>
        public void UpdatePoint(pointinfo pot)
        {
            int i = new PointSqlBll().UpdatePoint(pot);
            if (i == 0)
            {
                UpdatePoint(pot);
            }
        }

        /// <summary>
        /// [RackCellSqlBll().UpdateRackCellObj(dict, key, obj)] 持续修改，直至成功为止
        /// </summary>
        /// <param name="dict"></param>
        /// <param name="key"></param>
        /// <param name="obj"></param>
        public void UpdateRackCellObj(Dictionary<string, object> dict, string key, object obj)
        {
            int i = new RackCellSqlBll().UpdateRackCellObj(dict, key, obj);
            if (i == 0)
            {
                UpdateRackCellObj(dict, key, obj);
            }
        }

        /// <summary>
        /// [RackCellSqlBll().UpdateRackCellList(rss)] 持续修改，直至成功为止
        /// </summary>
        /// <param name="rss"></param>
        public void UpdateRackCellList(List<rackcellinfo> rss)
        {
            int i = new RackCellSqlBll().UpdateRackCellList(rss);
            if (i == 0)
            {
                UpdateRackCellList(rss);
            }
        }

        /// <summary>
        /// [CloseBoxQueuesSqlBll().DeleteCloseBoxQueuesObj(key, val)] 持续删除，直至成功
        /// </summary>
        /// <param name="key"></param>
        /// <param name="val"></param>
        public void DeleteCloseBoxQueuesObj(string key, object val)
        {
            int i = new CloseBoxQueuesSqlBll().DeleteCloseBoxQueuesObj(key, val);
            if (i == 0)
            {
                DeleteCloseBoxQueuesObj(key, val);
            }
        }

        /// <summary>
        /// [TaskQueuesSqlBll().AddTaskQueues(tq)] 持续添加，直至成功为止
        /// </summary>
        /// <param name="tq"></param>
        /// <returns></returns>
        public async Task AddTaskQueues(taskqueues tq)
        {
            int i = await new TaskQueuesSqlBll().AddTaskQueues(tq);
            if (i == 0)
            {
                await AddTaskQueues(tq);
            }
        }

        /// <summary>
        /// [TaskQueuesSqlBll().UpdateTaskQueues(task)] 持续修改，直至成功为止
        /// </summary>
        /// <param name="rci"></param>
        public void UpdateTaskQueues(taskqueues task)
        {
            int i = new TaskQueuesSqlBll().UpdateTaskQueues(task);
            if (i == 0)
            {
                UpdateTaskQueues(task);
            }
        }

        /// <summary>
        /// [CtuTaskSqlBll().AddCtuTask(ct)] 持续添加，直至成功为止
        /// </summary>
        /// <param name="ct"></param>
        /// <returns></returns>
        public async Task AddCtuTask(ctutask ct)
        {
            int i = await new CtuTaskSqlBll().AddCtuTask(ct);
            if (i == 0)
            {
                await AddCtuTask(ct);
            }
        }

        /// <summary>
        /// [OutWarehouseSqlBll().AddOutWarehouse(ow)] 持续添加，直至成功为止
        /// </summary>
        /// <param name="ow"></param>
        /// <returns></returns>
        public async Task AddOutWarehouse(outwarehouse ow)
        {
            int i = await new OutWarehouseSqlBll().AddOutWarehouse(ow);
            if (i == 0)
            {
                await AddOutWarehouse(ow);
            }
        }

        /// <summary>
        /// [TallyResultSqlBll().AddTallyResultList(trs)] 持续修改，直至成功为止
        /// </summary>
        /// <param name="ow"></param>
        /// <returns></returns>
        public async Task AddTallyResultList(List<tallyresult> trs)
        {
            int i = await new TallyResultSqlBll().AddTallyResultList(trs);
            if (i == 0)
            {
                await AddTallyResultList(trs);
            }
        }

        /// <summary>
        /// [OutboundReturnSqlBll().AddOutboundReturn(or)] 持续添加，直至成功为止
        /// </summary>
        /// <param name="or"></param>
        /// <returns></returns>
        public async Task AddOutboundReturn(outboundreturn or)
        {
            int i = await new OutboundReturnSqlBll().AddOutboundReturn(or);
            if (i == 0)
            {
                await AddOutboundReturn(or);
            }
        }

        /// <summary>
        /// [OutTaskSqlBll().AddOutTaskList(otiList)] 持续添加，直至成功为止
        /// </summary>
        /// <param name="otiList"></param>
        /// <returns></returns>
        public async Task AddOutTask(outtaskinfo otask)
        {
            try
            {
                int i = await new OutTaskSqlBll().AddOutTask(otask);
                if (i == 0)
                {
                    await AddOutTask(otask);
                }
            }
            catch (Exception ex) { }
        }

        /// <summary>
        /// [TaskRelationshipSqlBll().AddTaskRelationship(trs)] 持续添加，直至成功为止
        /// </summary>
        /// <param name="trs"></param>
        /// <returns></returns>
        public async Task AddTaskRelationship(taskrelationship trs)
        {
            int i = await new TaskRelationshipSqlBll().AddTaskRelationship(trs);
            if (i == 0)
            {
                await AddTaskRelationship(trs);
            }
        }

        /// <summary>
        /// [SysOperationLogBll().AddOperationLog(log)] 持续添加，直至成功为止
        /// </summary>
        /// <param name="tq"></param>
        /// <returns></returns>
        public async Task AddOperationLog(sysoperationlog log)
        {
            int i = await new SysOperationLogBll().AddOperationLog(log);
            if (i == 0)
            {
                await AddOperationLog(log);
            }
        }

        /// <summary>
        /// [SysInterfaceBll().AddInterface(sif)] 持续添加，直至成功为止
        /// </summary>
        /// <param name="sif"></param>
        /// <returns></returns>
        public async Task AddInterface(sysinterface sif)
        {
            int i = await new SysInterfaceBll().AddInterface(sif);
            if (i == 0)
            {
                await AddInterface(sif);
            }
        }

        /// <summary>
        /// [SysExceptionBll().AddException(ex)] 持续添加，直至成功为止
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
        public async Task AddException(sysexceptionrecord ex)
        {
            int i = await new SysExceptionBll().AddException(ex);
            if (i == 0)
            {
                await AddException(ex);
            }
        }
        #endregion


        ///// <summary>
        ///// 获取调用方IP
        ///// </summary>
        ///// <returns></returns>
        //public string GetCallerIP()
        //{
        //    string ipAddress;
        //    if (System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null)
        //    {
        //        ipAddress = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
        //    }
        //    else if (System.Web.HttpContext.Current.Request.UserHostAddress.Length > 0)
        //    {
        //        ipAddress = System.Web.HttpContext.Current.Request.UserHostAddress;
        //    }
        //    else
        //    {
        //        ipAddress = "无法获取";
        //    }

        //    return ipAddress;
        //}
    }


    /// <summary>
    /// 理货结果
    /// </summary>
    public class TallyResult
    {
        /// <summary>
        /// 需要搬运的机台序列号
        /// </summary>
        public string usn;
        /// <summary>
        /// 理货前所在的box料框编号
        /// </summary>
        public string oldbox;
        /// <summary>
        /// 理货前所在的boxcell料框储位
        /// </summary>
        public string oldboxcell;
        /// <summary>
        /// 理货前所在的rack货架编号
        /// </summary>
        public string oldrack;
        /// <summary>
        /// 理货前所在的rackcell货架仓位
        /// </summary>
        public string oldrackcell;
        /// <summary>
        /// 理货后所在的box料框编号
        /// </summary>
        public string newbox;
        /// <summary>
        /// 理货后所在的boxcell料框储位
        /// </summary>
        public string newboxcell;
        /// <summary>
        /// 理货后所在的rack货架编号
        /// </summary>
        public string newrack;
        /// <summary>
        /// 理货后所在的rackcell货架仓位
        /// </summary>
        public string newrackcell;

        public object Usn { get; internal set; }

        public tallyresult ToSQLtallyresult()
        {
            tallyresult tr = new tallyresult();
            tr.usn = this.usn;
            tr.oldbox = this.oldbox;
            tr.oldboxcell = this.oldboxcell;
            tr.oldrack = this.oldrack;
            tr.oldrackcell = this.oldrackcell;
            tr.newbox = this.newbox;
            tr.newboxcell = this.newboxcell;
            tr.newrack = this.newrack;
            tr.newrackcell = this.newrackcell;
            return tr;
        }
    }
    public class InventoryOptimizer
    {
        private readonly WarehouseRepository _repository;

        public InventoryOptimizer()
        {
            _repository = new WarehouseRepository();
        }

        public List<TallyResult> OptimizeBoxes1(List<string> boxList)
        {
            // 1. 获取仓位和储位信息
            var rackCells = _repository.GetBoxRackCells(boxList);
            var allBoxCells = _repository.GetBoxCells(boxList);

            // 2. 按料箱分组并计算填充率
            var boxGroups = allBoxCells
                .GroupBy(c => c.box)
                .Select(g => new
                {
                    Box = g.Key,
                    NonEmptyCount = g.Count(c => !string.IsNullOrEmpty(c.usn)),
                    EmptyCells = g.Where(c => string.IsNullOrEmpty(c.usn)).ToList(),
                    NonEmptyCells = g.Where(c => !string.IsNullOrEmpty(c.usn)).ToList()
                })
                .OrderBy(g => g.NonEmptyCount)  // 按填充率升序排序
                .ToList();

            // 3. 验证是否可腾空
            int totalCapacity = boxGroups.Count() * 4;
            int totalItems = boxGroups.Sum(g => g.NonEmptyCount);
            if (totalItems > totalCapacity - 4)
            {
                //MessageBox.Show("无法腾空料箱：总物品数超过可用容量");
                return new List<TallyResult>();
            }

            // 4. 确定源料箱和目标料箱
            var sourceBox = boxGroups.First();  // 填充最少的料箱
            var targetBox = boxGroups.Last();    // 填充最多的料箱

            // 5. 准备移动记录
            var moveRecords = new List<TallyResult>();
            var sourceRackCell = rackCells.Where(o => o.box == sourceBox.Box).FirstOrDefault();
            var targetRackCell = rackCells.Where(o => o.box == targetBox.Box).FirstOrDefault();

            // 6. 执行移动操作
            foreach (var cell in sourceBox.NonEmptyCells)
            {
                // 查找目标料箱中的空储位
                var targetEmptyCell = targetBox.EmptyCells.FirstOrDefault();
                if (targetEmptyCell == null) break;

                TallyResult tr = new TallyResult();
                tr.usn = cell.usn;
                tr.oldboxcell = cell.boxcell;
                tr.oldrackcell = sourceRackCell.rackcell;
                tr.newboxcell = targetEmptyCell.boxcell;
                tr.newrackcell = targetRackCell.rackcell;
                // 记录移动信息
                moveRecords.Add(tr);

                //// 更新数据库
                //_repository.UpdateBoxCell(cell.boxcell, "", sourceBox.Box); // 清空源储位
                //_repository.UpdateBoxCell(targetEmptyCell.boxcell, cell.usn, targetBox.Box); // 填充目标储位

                //Dictionary<string, object> dict = new Dictionary<string, object>();
                //dict.Add("boxcell", boxcell);
                //int l = new USNSqlBll().UpdateUSNObj(dict, "usn", usn);

                // 更新本地缓存
                targetBox.EmptyCells.Remove(targetEmptyCell);
            }


            return moveRecords;
        }

        public List<TallyResult> OptimizeBoxes(List<string> boxList)
        {
            // 1. 获取仓位和储位信息
            var rackCells = _repository.GetBoxRackCells(boxList);
            var allBoxCells = _repository.GetBoxCells(boxList);

            // 2. 创建料箱分组（使用自定义类）
            var boxGroups = allBoxCells
                .GroupBy(c => c.box)
                .Select(g => new
                {
                    Box = g.Key,
                    EmptyCells = g.Where(c => string.IsNullOrEmpty(c.usn)).ToList(),
                    NonEmptyCells = g.Where(c => !string.IsNullOrEmpty(c.usn)).ToList()
                })
                .ToList();

            // 3. 验证是否可腾空
            int totalItems = boxGroups.Sum(g => g.NonEmptyCells.Count);
            int totalCapacity = boxGroups.Count * 4; // 假设每个料箱4个储位
            if (totalItems > totalCapacity - 4)
            {
                //MessageBox.Show("无法腾空料箱：总物品数超过可用容量");
                return new List<TallyResult>();
            }

            // 4. 创建料箱到仓位的映射字典
            var rackCellDict = rackCells.ToDictionary(rc => rc.box, rc => rc.rackcell);

            // 5. 准备移动记录
            var moveRecords = new List<TallyResult>();

            // 6. 循环移动直到有料箱腾空
            // 6.1 按填充率排序（升序：填充率低的在前）
            var sortedBoxes = boxGroups
                .OrderBy(bg => bg.NonEmptyCells.Count)
                .ToList();
            //while (boxGroups.Any(bg => bg.NonEmptyCells.Count == 0) == false) // 当没有空料箱时继续
            while (sortedBoxes.Count() > 1) // 当没有空料箱时继续
            {
                var sourceBox = sortedBoxes.First();  // 填充率最低
                var targetBox = sortedBoxes.Last();   // 填充率最高

                // 6.2 检查移动条件
                if (sourceBox.NonEmptyCells.Count == 0)
                {
                    if (sortedBoxes.Count() >= 2)
                    {
                        sortedBoxes.Remove(sourceBox);

                        sourceBox = sortedBoxes.First();  // 填充率最低
                    }
                    else
                    {
                        break; // 源料箱已空
                    }
                }
                if (targetBox.EmptyCells.Count == 0)           // 目标料箱已满
                {
                    //MessageBox.Show($"料箱 {targetBox.Box} 已无空储位");

                    if (sortedBoxes.Count() >= 2)
                    {
                        sortedBoxes.Remove(targetBox);

                        sourceBox = sortedBoxes.Last();  // 填充率最低
                    }
                    continue;
                }

                // 6.3 执行移动
                var sourceCell = sourceBox.NonEmptyCells[0];  // 取第一个有物品的储位
                var targetCell = targetBox.EmptyCells[0];     // 取第一个空储位

                // 创建移动记录
                moveRecords.Add(new TallyResult
                {
                    usn = sourceCell.usn,
                    oldbox = sourceCell.boxcell.Substring(0, 6),
                    oldboxcell = sourceCell.boxcell,
                    oldrack = rackCellDict[sourceBox.Box].Substring(0, 6),
                    oldrackcell = rackCellDict[sourceBox.Box],
                    newbox = targetCell.boxcell.Substring(0, 6),
                    newboxcell = targetCell.boxcell,
                    newrack = rackCellDict[targetBox.Box].Substring(0, 6),
                    newrackcell = rackCellDict[targetBox.Box]
                });

                //// 6.4 更新数据库
                //_repository.UpdateBoxCell(sourceCell.boxcell, "", sourceBox.Box);    // 清空源储位
                //_repository.UpdateBoxCell(targetCell.boxcell, sourceCell.usn, targetBox.Box); // 填充目标储位

                // 6.5 更新本地缓存
                // 源料箱：移除物品
                sourceBox.NonEmptyCells.Remove(sourceCell);
                sourceBox.EmptyCells.Add(sourceCell);  // 标记为空储位

                // 目标料箱：添加物品
                targetBox.EmptyCells.Remove(targetCell);
                targetBox.NonEmptyCells.Add(targetCell);
                targetCell.usn = sourceCell.usn;       // 更新USN
                sourceCell.usn = "";                   // 清空源USN

                if (sourceBox.NonEmptyCells.Count == 0)
                {
                    if (sortedBoxes.Count() >= 2)
                    {
                        sortedBoxes.Remove(sourceBox);

                        sourceBox = sortedBoxes.First();  // 填充率最低
                    }
                }
            }
            List<tallyresult> trs = new List<tallyresult>();
            foreach (var tr in moveRecords)
            {
                trs.Add(tr.ToSQLtallyresult());
            }
            CallOther.Instance.AddTallyResultList(trs);
            return moveRecords;
        }

    }

    public class WarehouseRepository
    {
        // 获取料箱仓位信息
        public List<boxrackcell> GetBoxRackCells(List<string> boxs)
        {
            var result = new BoxRackCellSqlBll().QueryBoxRackCellExpList(boxs);
            return result;
        }

        // 获取料箱储位信息
        public List<boxcellusn> GetBoxCells(List<string> boxs)
        {
            var result = new BoxCellUsnSqlBll().QueryBoxCellUsnExpBoxList(boxs);
            return result;
        }

        // 更新储位信息
        public void UpdateBoxCell(string boxcell, string usn, string box)
        {
            Dictionary<string, object> dict = new Dictionary<string, object>();
            dict.Add("usn", usn);
            int i = new BoxCellUsnSqlBll().UpdateBoxCellUsnObj(dict, "boxcell", boxcell);
        }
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


    public class USN_BOX
    {
        public string usn { get; set; }
        public string box { get; set; }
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
}