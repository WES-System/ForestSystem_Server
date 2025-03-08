using ForestSystem_Server.Dao;
using ForestSystem_Server.Entities;
using ForestSystem_Server.Helper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace ForestSystem_Server.Service
{
    public class SystemInitService
    {
        public static SystemInitService Instance = new SystemInitService();
        private static int AGVOrderRunNow = 0;

        /// <summary>
        /// 服务初始化动作
        /// </summary>
        public void InitService()
        {
            if (!GlobalInfo.IsRun)
            {
                string ttext = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetDayName(DateTime.Now.DayOfWeek);
                //设置线程池最小线程数为500
                ThreadPool.SetMinThreads(500, 500);
                //初始化本地日志
                ConfigAdapter.Instance.LoadConfig();
                ConfigAdapter.Instance.InitLogger();
                //数据库
                InitSQL(ConfigAdapter.Instance.Config.SQLIP, ConfigAdapter.Instance.Config.SQLStorehouse);

                //SFCS初始化
                ITInterDao.Instance.InitSFCS();
                //WebSocket服务初始化
                MessageService.Instance.Init(ConfigAdapter.Instance.Config.WsPort);
                //AGV任务线程
                TimingDelivertask();
                //货架补充线程
                SupShlep();
                //AGV状态线程
                //FlushedAGVState();

                GlobalInfo.IsRun = true;
                LoggerHelper.Info($"服务器启动初始化完成！");

            }
        }

        /// <summary>
        /// 定时刷新RCS获取AGV状态，,TODO：推送首页显示
        /// </summary>
        public void FlushedAGVState()
        {
            Task.Run(() =>
            {
                //ChatHub hub = new ChatHub();
                //hub.SendMessage(JsonConvert.SerializeObject(viewInfo));
                AGVRequestEntity request = new AGVRequestEntity();
                List<string> agvs = new List<string> { };
                while (true)
                {
                    Thread.Sleep(1 * 1000);//线程2分钟刷新读取
                    try
                    {
                        foreach (var item in GlobalInfo.AGVStatus)
                        {
                            if (!agvs.Contains(item.Key)) { agvs.Add(item.Key); }
                        }
                        if (agvs.Count() <= 0) return;
                        request.reqCode = MethodHelper.Instance.GetUUID();
                        request.reqTime = DateTime.Now.ToString("yyyy-MM-dd HH: mm:ss");
                        request.clientCode = GlobalInfo.APPName;
                        request.robots = agvs.ToArray();
                        AGVStatusResEntity aGVState = RcsDao.Instance.GetAgvStatus(request);
                        if (aGVState != null && aGVState.data.Count > 0)
                        {
                            foreach (AgvStatusEntity agvStateInfo in aGVState.data)
                            {
                                ManageAGV.Instance.ChangeAGVStateInfo(agvStateInfo.robotCode, null, agvStateInfo.status);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        LoggerHelper.Error($"发生异常-{ex.Message}");
                    }
                }
            });
        }

        /// <summary>
        /// 补充货架-点位自动补充
        /// </summary>
        public void SupShlep()
        {
            Task.Run(() =>
            {
                while (true)
                {
                    Thread.Sleep(5 * 1000);//刷新读取

                    #region 根据点位自动补充
                    try
                    {
                        List<StorageCoordinateInfo> infos = ManageStorage.Instance.SelectCoordinatesInfo(true, 1);
                        if (infos == null || infos.Count <= 0) continue;
                        LoggerHelper.Info($"货架补充 需要补充点位数-{infos.Count}!");
                        foreach (StorageCoordinateInfo item in infos)
                        {
                            try
                            {
                                LoggerHelper.Info($"货架补充 处理点位：{item.LocationCode} 开始!所属场景：{item.ScenarioCode},厂别:{item.Plant} 所属区域：{item.StorageCode}");

                                AGVTemplateInfo aGVTemplate = new AGVTemplateInfo();
                                string startArea = "";
                                string endArea = "";
                                string startPoint = "";
                                string endPoint = "";
                                string ShelfCode = "";
                                string AGVreqCode = MethodHelper.Instance.GetUUID();

                                if (item.ScenarioCode.Contains("LCM"))
                                {
                                    if (string.IsNullOrEmpty(item.Plant)) continue;//厂别为空，不补充货架
                                    TaskType type = TaskType.AGVINSupShelf;
                                    //获得任务类型的描述，用此作为记录，以及查询AGV模板
                                    int value = type.GetEnumValue();
                                    string taskTypeDes = MethodHelper.GetEnumKey(typeof(TaskType), value);
                                    if (taskTypeDes.Contains("未知"))
                                    { taskTypeDes = MethodHelper.GetEnumDes(type); }
                                    //1.查询模板，根据模板拉库区，再寻找库区空闲点位
                                    aGVTemplate = ManageAGV.Instance.SelectAGVTemplatInfo(taskTypeDes);
                                    if (aGVTemplate == null || string.IsNullOrEmpty(aGVTemplate.StartArea))
                                    {
                                        LoggerHelper.Warn($"货架补充 场景{item.ScenarioCode}中补充模板未找到 ！");
                                        continue;
                                    }
                                    LoggerHelper.Info($"货架补充 AGV模板：{taskTypeDes} 的终点区域：{aGVTemplate.EndArea}");
                                    CarrierInfo buchongShelf = new CarrierInfo();

                                    #region 使用缓存区
                                    //    //补充线尾货架-查找缓存区 任务空货架
                                    //    if (item.StorageCode == aGVTemplate.EndArea)
                                    //    {
                                    //        endArea = aGVTemplate.EndArea; startArea = aGVTemplate.MidArea;

                                    //        StorageCoordinateInfo CoordinateInfo = ManageStorage.Instance.SelectCoordinateInfo(item.ScenarioCode, startArea, item.Line);
                                    //        if (CoordinateInfo == null || string.IsNullOrEmpty(CoordinateInfo.StorageCode)) continue;
                                    //        //2.补充线尾货架-查找线尾缓存区 任务空货架
                                    //        buchongShelf = ManageStorage.Instance.SelectCarrierInfo(item.ScenarioCode, CoordinateInfo?.LocationCode, 2, item.Plant, true);
                                    //    }
                                    //    //补充线尾缓存区货架-查找上包材区 任务空货架
                                    //    else if (item.StorageCode == aGVTemplate.MidArea)
                                    //    {
                                    //        endArea = aGVTemplate.MidArea; startArea = aGVTemplate.StartArea;
                                    //        StorageCoordinateInfo CoordinateInfo = ManageStorage.Instance.SelectCoordinateInfo(item.ScenarioCode, startArea, item.Line);
                                    //        if (CoordinateInfo == null || string.IsNullOrEmpty(CoordinateInfo.StorageCode)) continue;
                                    //        //2.补充线尾货架-查找线尾缓存区 任务空货架
                                    //        buchongShelf = ManageStorage.Instance.SelectCarrierInfo(item.ScenarioCode, CoordinateInfo?.LocationCode, 2, item.Plant, true);
                                    //    }
                                    //    //补充上包材区货架-查找库区 空闲空货架
                                    //    else if (item.StorageCode == aGVTemplate.StartArea)
                                    //    {
                                    //        endArea = aGVTemplate.StartArea; startArea = "LCM库区";
                                    //        //2.补充上包材区货架-查找库区空闲空货架
                                    //        List<CarrierInfo> shlefList = ManageStorage.Instance.SelectCarrierInfos(item.ScenarioCode, aGVTemplate.CtnrType, 1, item.Plant, true);
                                    //        if (shlefList == null || shlefList.Count <= 0)
                                    //        {
                                    //            LoggerHelper.Info($"货架补充 场景：{item.ScenarioCode} 厂别：{item.Plant} 容器类型:{aGVTemplate.CtnrType}-没有空货架！");
                                    //            continue;
                                    //        }
                                    //        List<string> shlefs = new List<string>();
                                    //        foreach (CarrierInfo shlef in shlefList)
                                    //        {
                                    //            shlefs.Add(shlef.CarrierCode);
                                    //        }
                                    //        //从WMS判断可用货架
                                    //        LCMReturnWMSEntity data = new LCMReturnWMSEntity { ShelfList = shlefs.ToArray(), Plant = item.Plant, AGVGroup = item.ScenarioCode };
                                    //        WMSResEntity wMSRes = ITInterDao.Instance.GetDataFromWMS(WMSAndAGVDataType.AGVFreeRack, data);
                                    //        if (wMSRes == null || wMSRes.Data == null) continue;
                                    //        WMSGetDataEntity dataEntity = JsonConvert.DeserializeObject<WMSGetDataEntity>(wMSRes.Data.ToString());
                                    //        if (dataEntity.FreeShelfList.Count < 0)
                                    //        {
                                    //            LoggerHelper.Warn($"货架补充 WMS返回货架均占用!");
                                    //            continue;
                                    //        }
                                    //        foreach (CarrierInfo carrier in shlefList)
                                    //        {
                                    //            if (carrier.CarrierCode.Contains(dataEntity.FreeShelfList[0]))
                                    //            {
                                    //                buchongShelf = carrier;
                                    //                break;
                                    //            }
                                    //        }
                                    //    }
                                    #endregion

                                    #region 不使用缓存点
                                    //补充线尾货架-查找上包材区 任务空货架
                                    if (item.StorageCode == aGVTemplate.EndArea)
                                    {
                                        endArea = aGVTemplate.EndArea; startArea = aGVTemplate.MidArea;

                                        StorageCoordinateInfo CoordinateInfo = ManageStorage.Instance.SelectCoordinateInfo(item.ScenarioCode, startArea, item.Line);
                                        if (CoordinateInfo == null || string.IsNullOrEmpty(CoordinateInfo.StorageCode)) continue;
                                        //2.补充线尾货架-查找上包材区 任务空货架
                                        buchongShelf = ManageStorage.Instance.SelectCarrierInfo(item.ScenarioCode, CoordinateInfo?.LocationCode, 2, item.Plant, true);
                                    }
                                    //补充上包材区货架-查找库区 空闲空货架
                                    else if (item.StorageCode == aGVTemplate.MidArea)
                                    {
                                        endArea = aGVTemplate.MidArea; startArea = aGVTemplate.StartArea;
                                        //2.补充上包材区货架-查找库区空闲空货架
                                        List<CarrierInfo> shlefList = ManageStorage.Instance.SelectCarrierInfos(item.ScenarioCode, aGVTemplate.CtnrType, 1, item.Plant, true);
                                        if (shlefList == null || shlefList.Count <= 0)
                                        {
                                            LoggerHelper.Info($"货架补充 场景：{item.ScenarioCode} 厂别：{item.Plant} 容器类型:{aGVTemplate.CtnrType}-没有空货架！");
                                            continue;
                                        }
                                        List<string> shlefs = new List<string>();
                                        foreach (CarrierInfo shlef in shlefList)
                                        {
                                            shlefs.Add(shlef.CarrierCode);
                                        }
                                        //从WMS判断可用货架
                                        LCMReturnWMSEntity data = new LCMReturnWMSEntity { ShelfList = shlefs.ToArray(), Plant = item.Plant, AGVGroup = item.ScenarioCode };
                                        WMSResEntity wMSRes = ITInterDao.Instance.GetDataFromWMS(WMSAndAGVDataType.AGVFreeRack, item.ScenarioCode, data);
                                        if (wMSRes == null || wMSRes.Data == null) continue;
                                        WMSGetDataEntity dataEntity = JsonConvert.DeserializeObject<WMSGetDataEntity>(wMSRes.Data.ToString());
                                        if (dataEntity.FreeShelfList.Count <= 0)
                                        {
                                            LoggerHelper.Warn($"货架补充 WMS返回货架均占用!");
                                            continue;
                                        }
                                        foreach (CarrierInfo carrier in shlefList)
                                        {
                                            if (carrier.CarrierCode.Contains(dataEntity.FreeShelfList[0]))
                                            {
                                                buchongShelf = carrier;
                                                break;
                                            }
                                        }
                                    }

                                    #endregion

                                    if (buchongShelf == null || string.IsNullOrEmpty(buchongShelf.CarrierCode))
                                    {
                                        LoggerHelper.Warn($"货架补充 区域-{startArea}-未找到 空闲的空货架！厂别:{item.Plant}!");
                                        continue;
                                    }
                                    startPoint = buchongShelf.MapPointCode;
                                    endPoint = item.LocationCode;
                                    ShelfCode = buchongShelf.CarrierCode;

                                    //补充上包材区 MidArea 货架-通知WMS货架占用
                                    if (item.StorageCode.Contains(aGVTemplate.MidArea))//StartArea="库区" MidArea="上包材区"
                                    {
                                        LoggerHelper.Info($"货架补充 通知WMS货架占用:{ShelfCode}-{TaskType.OccupiedRack.ToString()}-补充到达区域:{aGVTemplate.StartArea}-点位:{endPoint}!");
                                        //通知WMS货架占用
                                        LCMReturnWMSEntity dataf = new LCMReturnWMSEntity { ShelfList = new string[] { ShelfCode }, Plant = buchongShelf.Plant, AGVGroup = buchongShelf.ScenarioCode };
                                        WMSResEntity wMSResf = ITInterDao.Instance.FeedbackToWMS(AGVreqCode, CommandType.NONE.ToString(), TaskType.OccupiedRack.ToString(), item.ScenarioCode, dataf);
                                    }

                                    LoggerHelper.Info($"货架补充 起点:{startPoint}-终点:{endPoint}-货架码:{buchongShelf.CarrierCode}!");
                                    //修改起点-货架所在点位，终点-补充点位；点位状态改为任务状态
                                    int res1 = ManageStorage.Instance.ChangeCoordinateInfo(startPoint, item.ScenarioCode, null, 2, true);
                                    int res2 = ManageStorage.Instance.ChangeCoordinateInfo(endPoint, item.ScenarioCode, null, 2, true);
                                    if (res1 != 0 || res2 != 0) { LoggerHelper.Warn($"货架补充 起点:{startPoint}-修改结果{res1}，终点:{endPoint}-修改结果{res2}！修改失败"); }
                                    WorkStationInfo workStationInfo = ManageStorage.Instance.SelectWorkSationInfo(item.Line);
                                    if (workStationInfo == null)
                                    {
                                        LoggerHelper.Info($"货架补充 查询工作台-{item.Line}-为空！-信息：{JsonConvert.SerializeObject(workStationInfo)}！");
                                        continue;
                                    }
                                    BasicConfigInfo configInfo = ManageStorage.Instance.SelectBasicConfigInfo(aGVTemplate.ScenarioCode);
                                    string ShelfDir = string.IsNullOrEmpty(configInfo?.StoreDir) ? "0" : configInfo?.StoreDir;
                                    string[] runpath = new string[] { startPoint, endPoint };
                                    ManageOrder.Instance.AddAGVOrderInfo(AGVreqCode, item.ScenarioCode, "", taskTypeDes, aGVTemplate.TaskType, buchongShelf.Plant, buchongShelf.CarrierCode, AlgorithmHelper.Instance.GetShelfDir(workStationInfo.Direction, ShelfDir),
                                        runpath, 0, null, aGVTemplate.Priority, "0", null, 3);
                                    GlobalInfo.LCMOrdersQueue.Add(AGVreqCode);
                                    LoggerHelper.Info($"货架补充 任务{AGVreqCode}：下发成功！货架：{ShelfCode}");
                                    //修改货架为任务状态
                                    ManageStorage.Instance.ChangeCarrierInfo(ShelfCode, null, null, null, AGVreqCode, 2);

                                }

                                #region 原料自动补充
                                //else if (item.ScenarioCode.Contains("YLSX"))
                                //{
                                //    CarrierInfo Supshlef = new CarrierInfo();
                                //    List<StorageCoordinateInfo> coordinateInfos = ManageStorage.Instance.SelectCoordinateInfoList(item.ScenarioCode, item.Line, null, 4);
                                //    if (coordinateInfos == null || coordinateInfos.Count <= 0)
                                //    {
                                //        LoggerHelper.Warn($"线边仓：{item.Line},未找到补充起点-点位！");
                                //        continue;
                                //    }
                                //    else
                                //    {
                                //        LoggerHelper.Info($"货架补充 处理点位：{item.LocationCode} 获取有货架点位数{coordinateInfos.Count}");
                                //        foreach (StorageCoordinateInfo point in coordinateInfos)
                                //        {
                                //             Supshlef = ManageStorage.Instance.SelectCarrierInfo(item.ScenarioCode, point.LocationCode, 0, null, true, true);
                                //            if (Supshlef != null && Supshlef?.MapPointCode == point.LocationCode)
                                //            {
                                //                break;
                                //            }
                                //        }
                                //        if (Supshlef == null || string.IsNullOrEmpty(Supshlef.CarrierCode))
                                //        {
                                //            LoggerHelper.Warn($"线边仓：{item.Line},未找到空货架/托盘！");
                                //            continue;
                                //        }
                                //    }
                                //    LoggerHelper.Info($"货架补充 处理点位：{item.LocationCode} 查找任务模板");
                                //    //查询模板，根据模板拉库区，再寻找库区空闲点位
                                //    aGVTemplate = ManageAGV.Instance.SelectAGVTemplatInfo("YLSX货架补充");
                                //    if (aGVTemplate == null || string.IsNullOrEmpty(aGVTemplate.StartArea))
                                //    {
                                //        LoggerHelper.Warn($"货架补充 场景{item.ScenarioCode}中补充模板-YLSX货架补充-未找到 ！");
                                //        continue;
                                //    }
                                //    LoggerHelper.Info($"货架补充 处理点位：{item.LocationCode}-查找基础配置！ ");
                                //    BasicConfigInfo configInfo = ManageStorage.Instance.SelectBasicConfigInfo(item.ScenarioCode);
                                //    string ShelfDir = string.IsNullOrEmpty(configInfo?.StoreDir) ? "0" : configInfo?.StoreDir;
                                //    string[] runpath = new string[] { Supshlef.LocationCode, item.LocationCode };
                                //    ManageOrder.Instance.AddAGVOrderInfo(AGVreqCode, item.ScenarioCode, "", aGVTemplate.TaskName, aGVTemplate.TaskType, Supshlef.Plant, Supshlef.CarrierCode, ShelfDir,
                                //        runpath, 0, null, aGVTemplate.Priority, "0", null, 3);
                                //    int res1 = ManageStorage.Instance.ChangeCoordinateInfo(Supshlef.LocationCode, item.ScenarioCode, null, 2, true);
                                //    int res2 = ManageStorage.Instance.ChangeCoordinateInfo(item.LocationCode, item.ScenarioCode, null, 2, true);
                                //    LoggerHelper.Info($"货架补充 处理点位：{item.LocationCode}-完成！ ");
                                //}
                                #endregion
                                //LoggerHelper.Info($"货架补充 处理点位：{item.LocationCode} 结束! 生成AGV任务：{AGVreqCode}");
                                Thread.Sleep(2 * 1000);//刷新读取
                            }
                            catch (Exception ex)
                            {
                                LoggerHelper.Error($"货架补充 处理点位：{item.LocationCode} 流程处理 发生异常{ex.Message}！");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        LoggerHelper.Error($"点位自动补充处理 发生异常-{ex.Message}");
                    }
                    #endregion

                    #region 根据工作台自动补充 TODO:20241226
                    //try
                    //{
                    //    List<WorkStationInfo> workStations = ManageStorage.Instance.SelectWorkSationInfo(null, true);
                    //    foreach (WorkStationInfo workStation in workStations)
                    //    {
                    //        if (!workStation.WorkStationType.Contains("线尾")) continue;//非线尾工作台不执行补充空货架
                    //        StorageCoordinateInfo NeedSupPoint = new StorageCoordinateInfo();
                    //        CarrierInfo Supshlef = new CarrierInfo();
                    //        if (!string.IsNullOrEmpty(workStation.MainPointCode))
                    //        {
                    //            StorageCoordinateInfo MainPointCode = new StorageCoordinateInfo();
                    //            StorageCoordinateInfo AwaitPointCode = new StorageCoordinateInfo();
                    //            StorageCoordinateInfo RevolvePointCode = new StorageCoordinateInfo();

                    //            //三个点补充
                    //            if (!string.IsNullOrEmpty(workStation.AwaitPointCode) && !string.IsNullOrEmpty(workStation.RevolvePointCode))
                    //            {
                    //                MainPointCode = ManageStorage.Instance.SelectCoordinateInfo(workStation.MainPointCode);
                    //                AwaitPointCode = ManageStorage.Instance.SelectCoordinateInfo(workStation.AwaitPointCode);
                    //                RevolvePointCode = ManageStorage.Instance.SelectCoordinateInfo(workStation.RevolvePointCode);
                    //                if (string.IsNullOrEmpty(MainPointCode.LocationCode) || string.IsNullOrEmpty(AwaitPointCode.LocationCode) || string.IsNullOrEmpty(RevolvePointCode.LocationCode))
                    //                {
                    //                    LoggerHelper.Warn($"工作台货架自动补充 工作台{workStation.WorkStationCode}设置的主点位不存在！");
                    //                    continue;
                    //                }
                    //                if (RevolvePointCode.State == 1 && AwaitPointCode.State == 1 && MainPointCode.State == 1)
                    //                {
                    //                    NeedSupPoint = RevolvePointCode;
                    //                }
                    //                else if (RevolvePointCode.State == 4 && AwaitPointCode.State == 1 && MainPointCode.State == 1)
                    //                {
                    //                    NeedSupPoint = AwaitPointCode;
                    //                }
                    //                else if (RevolvePointCode.State == 4 && AwaitPointCode.State == 4 && MainPointCode.State == 1)
                    //                {
                    //                    NeedSupPoint = MainPointCode;
                    //                }
                    //                else
                    //                {
                    //                    //LoggerHelper.Info($"工作台货架自动补充 工作台{workStation.WorkStationCode}-主点状态{MainPointCode.State}-补充点1状态{AwaitPointCode.State}-补充点2状态{RevolvePointCode.State}！");
                    //                    continue;
                    //                }
                    //            }
                    //            //单补充主点
                    //            else if (string.IsNullOrEmpty(workStation.AwaitPointCode) && string.IsNullOrEmpty(workStation.RevolvePointCode))
                    //            {
                    //                MainPointCode = ManageStorage.Instance.SelectCoordinateInfo(workStation.MainPointCode);
                    //                if (string.IsNullOrEmpty(MainPointCode.LocationCode))
                    //                {
                    //                    LoggerHelper.Warn($"工作台货架自动补充 工作台{workStation.WorkStationCode}设置的主点位不存在！");
                    //                    continue;
                    //                }
                    //                NeedSupPoint = MainPointCode;

                    //            }
                    //            //两个点补充
                    //            else
                    //            {
                    //                string mindPoint = string.IsNullOrEmpty(workStation.AwaitPointCode) ? workStation.RevolvePointCode : workStation.AwaitPointCode;
                    //                MainPointCode = ManageStorage.Instance.SelectCoordinateInfo(workStation.MainPointCode);
                    //                AwaitPointCode = ManageStorage.Instance.SelectCoordinateInfo(mindPoint);
                    //                if (string.IsNullOrEmpty(MainPointCode.LocationCode) || string.IsNullOrEmpty(AwaitPointCode.LocationCode))
                    //                {
                    //                    LoggerHelper.Warn($"工作台货架自动补充 工作台{workStation.WorkStationCode}设置的主点位不存在！");
                    //                    continue;
                    //                }

                    //                if (AwaitPointCode.State == 1 && MainPointCode.State == 1)
                    //                {
                    //                    NeedSupPoint = AwaitPointCode;
                    //                }
                    //                else if (AwaitPointCode.State == 4 && MainPointCode.State == 1)
                    //                {
                    //                    NeedSupPoint = MainPointCode;
                    //                }
                    //                else
                    //                {

                    //                }
                    //            }
                    //        }
                    //        else
                    //        {
                    //            LoggerHelper.Warn($"工作台货架自动补充 工作台:{workStation.WorkStationCode}-补充点位（主点）不存在！");
                    //            continue;
                    //        }

                    //    }
                    //}
                    //catch (Exception ex)
                    //{
                    //    LoggerHelper.Error($"工作台货架自动补充 处理发生异常-{ex.Message}");
                    //}
                    #endregion
                }
            });
        }

        /// <summary>
        /// 定时判断任务队列下发任务
        /// </summary>
        public void TimingDelivertask()
        {
            Task.Run(() =>
            {
                while (true)
                {
                    Thread.Sleep(3 * 1000);
                    try
                    {
                        //遍历所有场景的任务
                        foreach (var Configitem in GlobalInfo.BasicConfigs)
                        {
                            AGVOrderRunNow = 0;
                            //按照场景获取正在执行的AGV任务,遍历  TODO：或者 统计查询空闲AGV
                            //LoggerHelper.Info($"场景:{Configitem.Key}-现在AGV任务数量：{GlobalInfo.AGVOrder.Count},排队任务数量：{GlobalInfo.LCMOrdersQueue.Count}！");
                            try
                            {
                                foreach (var kvp in GlobalInfo.AGVOrder)
                                {
                                    if (kvp.Value.ScenarioCode == Configitem.Key && kvp.Value.ExecuteState == 2) AGVOrderRunNow++;
                                }
                                if (AGVOrderRunNow > 0 && GlobalInfo.OrdersWaitQueue.Count > 0)
                                {
                                    LoggerHelper.Info($"场景:{Configitem.Key}-现在任务运行数量：{AGVOrderRunNow},排队任务数量：{GlobalInfo.OrdersWaitQueue.Count}！");
                                }
                                RunInfo.RunOrdersCount.AddOrUpdate(Configitem.Key, AGVOrderRunNow, (x, xx) => AGVOrderRunNow);
                            }
                            catch (Exception ex)
                            {
                                LoggerHelper.Warn($"场景:{Configitem.Key},获取正在执行的AGV任务异常！{ex.Message}");
                            }
                            //按照场景获取排队AGV任务并根据条件(场景阈值、工作台)执行
                            try
                            {
                                foreach (AGVOrderInfo order in GlobalInfo.OrdersWaitQueue)
                                {
                                    //1.判断 正在执行的任务数是否小于调度阈值
                                    if (AGVOrderRunNow >= Configitem.Value.Threshold) { break;/*超过阈值执行下一个场景*/ }
                                    if (order.ScenarioCode == Configitem.Key && order.ExecuteState == 3)
                                    {
                                        List<AGVRequestEntity> CallAGVList = new List<AGVRequestEntity>();
                                        AGVOrderInfo aGVOrderInfo = ManageOrder.Instance.SelectAGVOrderInfo(order.TaskCode, null);
                                        LoggerHelper.Info($"1.处理AGV任务:{order.TaskCode}, 所属IT任务:{aGVOrderInfo?.JobOrderCode}-{(string.IsNullOrEmpty(aGVOrderInfo?.JobOrderCode) ? "执行内部任务流程" : "执行外部任务流程")},AGV任务状态:{aGVOrderInfo?.ExecuteState}-{(aGVOrderInfo?.ExecuteState == 3 ? "排队中" : "已经执行")},任务步骤:{aGVOrderInfo?.ExecuteSteps}！");
                                        if (aGVOrderInfo == null || string.IsNullOrEmpty(aGVOrderInfo.TaskCode) || aGVOrderInfo.ExecuteState != 3 || aGVOrderInfo.ExecuteSteps != "0")
                                        {
                                            GlobalInfo.OrdersWaitQueue.Remove(order);
                                            continue;/*执行下一个*/
                                        }

                                        //执行内部任务
                                        if (string.IsNullOrEmpty(aGVOrderInfo.JobOrderCode))
                                        {
                                            List<PositionCodePath> positionCodePaths = new List<PositionCodePath>();
                                            if (!string.IsNullOrEmpty(aGVOrderInfo.CtnrCode))
                                            {
                                                CarrierInfo Ctnr = ManageStorage.Instance.SelectCarrierInfo(aGVOrderInfo.CtnrCode);
                                                aGVOrderInfo.PositionCodePath[0] = Ctnr.MapPointCode;
                                            }
                                            for (int i = 0; i < aGVOrderInfo.PositionCodePath.Length; i++)
                                            {
                                                positionCodePaths.Insert(i, new PositionCodePath { positionCode = aGVOrderInfo.PositionCodePath[i], type = "00" });
                                            }
                                            AGVRequestEntity request = new AGVRequestEntity();
                                            //跨电梯场景，不发货架号
                                            if (!aGVOrderInfo.ScenarioCode.Contains("YLSX")) 
                                            {
                                                request.podCode = aGVOrderInfo.CtnrCode;
                                            }
                                            request.reqCode = aGVOrderInfo.TaskCode;
                                            request.reqTime = DateTime.Now.ToString("yyyy-MM-dd HH: mm:ss");
                                            request.taskCode = aGVOrderInfo.TaskCode;
                                            request.clientCode = GlobalInfo.APPName;
                                            request.taskTyp = aGVOrderInfo.TaskType;
                                            request.agvCode = aGVOrderInfo.AGVCode;
                                            request.taskMode = "0";
                                            request.positionCodePath = positionCodePaths;
                                            request.podDir = aGVOrderInfo.PodDir;
                                            request.priority = aGVOrderInfo.Priority;
                                         
                                            AGVResEntity resData = RcsDao.Instance.GenAgvSchedulingTask(request, Configitem.Value.RCSServer.Trim());
                                            if (resData.Code == "0") //任务单生成成功
                                            {
                                                ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrderInfo.TaskCode, aGVOrderInfo.ScenarioCode, "1", aGVOrderInfo.CommandTyp, 2);
                                                foreach (string code in aGVOrderInfo.PositionCodePath)
                                                {
                                                    //修改所有任务点位状态，改为任务状态
                                                    int cRes = ManageStorage.Instance.ChangeCoordinateInfo(code, aGVOrderInfo.ScenarioCode, null, 2, true);
                                                }
                                                //修改货架为任务状态
                                                ManageStorage.Instance.ChangeCarrierInfo(aGVOrderInfo.CtnrCode, request.positionCodePath[0].positionCode, aGVOrderInfo.PodDir, aGVOrderInfo.Plant, request.taskCode, 2);
                                                //完成后，将队列中任务删除
                                                GlobalInfo.OrdersWaitQueue.Remove(order);
                                                AGVOrderRunNow++;
                                                LoggerHelper.Info($"下发AGV任务完成:{aGVOrderInfo.TaskCode},RCS返回：{resData.Code},货架:{aGVOrderInfo.CtnrCode}-任务状态！");
                                            }
                                            else
                                            {
                                                LoggerHelper.Error($"AGV任务队列 任务下发失败，任务{aGVOrderInfo.TaskCode}，RCS返回信息: Code:{resData.Code},消息:{resData.message}！");
                                                //TODO:任务下发不成功 异常处理
                                            }
                                        }
                                        //执行外部系统任务
                                        else
                                        {
                                            //2.查找IT任务信息，以获取工作台信息
                                            JobOrderInfo jobOrder = ManageOrder.Instance.SelectJobOrderInfo(aGVOrderInfo.JobOrderCode);
                                            if (jobOrder == null || string.IsNullOrEmpty(jobOrder.ITOrderCode))
                                            {
                                                GlobalInfo.OrdersWaitQueue.Remove(order);
                                                LoggerHelper.Warn($"未找到 IT任务:{aGVOrderInfo.JobOrderCode},查询结果:{JsonConvert.SerializeObject(jobOrder)}！");
                                                continue;
                                            }
                                            //3.查找 工作台
                                            WorkStationInfo workStation = ManageStorage.Instance.SelectWorkSationInfo(jobOrder.WorkStation);
                                            if (workStation == null || string.IsNullOrEmpty(workStation.WorkStationCode))
                                            {
                                                LoggerHelper.Warn($"未找到 工作台:{jobOrder.WorkStation},查询结果:{JsonConvert.SerializeObject(workStation)}！");
                                                continue;
                                            }
                                            if (!workStation.WorkStationType.Contains("线尾"))
                                            {
                                                if (workStation.MaxQueue <= workStation.NowQueue)
                                                {
                                                    LoggerHelper.Info($"工作台:{jobOrder.WorkStation}-当前处理达到上限,最大排队数:{workStation.MaxQueue}，当前排队数:{workStation.NowQueue}！");
                                                    continue;
                                                }
                                            }

                                            AGVRequestEntity request = new AGVRequestEntity();
                                            List<PositionCodePath> positionCodePaths = new List<PositionCodePath>();

                                            if (jobOrder.JobType == "AGVBinInit" || jobOrder.JobType.Contains("货架初始化入库") || jobOrder.JobType == "AGV_MOStoreIn" || jobOrder.JobType.Contains("工单入库") || jobOrder.JobType == "AGVSFCSRevolve" || jobOrder.JobType.Contains("SFCS旋转货架"))
                                            {
                                                if (!string.IsNullOrEmpty(aGVOrderInfo.CtnrCode))
                                                {
                                                    CarrierInfo carrier = ManageStorage.Instance.SelectCarrierInfo(aGVOrderInfo.CtnrCode);
                                                    if (carrier == null || string.IsNullOrEmpty(carrier.CarrierCode))
                                                    {
                                                        LoggerHelper.Warn($"货架:{aGVOrderInfo.CtnrCode}未找到,AGV任务单号:{aGVOrderInfo.TaskCode},查询结果:{JsonConvert.SerializeObject(carrier)}！");
                                                        continue;
                                                    }
                                                    aGVOrderInfo.PositionCodePath[0] = carrier.MapPointCode;
                                                }
                                                for (int i = 0; i < aGVOrderInfo.PositionCodePath.Length; i++)
                                                {
                                                    positionCodePaths.Insert(i, new PositionCodePath { positionCode = aGVOrderInfo.PositionCodePath[i], type = "00" });
                                                }
                                            }
                                            //理货任务 先出母货架，母货架到达再出子货架
                                            else if (jobOrder.JobType == "AGVBinToBinTransfer" || jobOrder.JobType.Contains("理货"))
                                            {
                                                CarrierInfo carrier = new CarrierInfo();
                                                if (aGVOrderInfo.IsMain)
                                                {
                                                    //判断货架是否存在及状态\当前点位
                                                    carrier = ManageStorage.Instance.SelectCarrierInfo(aGVOrderInfo.CtnrCode);

                                                    LoggerHelper.Info($"处理-理货母货架-AGV任务:{aGVOrderInfo.TaskCode},获取货架:{aGVOrderInfo.CtnrCode},货架状态:{carrier.CarrierState}！");
                                                }
                                                else
                                                {
                                                    AGVOrderInfo aGVOrder = new AGVOrderInfo();
                                                    //4.根据IT任务单号，查询任务联表，获得AGV任务集合
                                                    List<OrdersTable> Orders = ManageOrder.Instance.SelectOrdersTable(null, aGVOrderInfo.JobOrderCode);
                                                    if (Orders == null || Orders.Count <= 0)
                                                    {
                                                        LoggerHelper.Warn($"关联表查询为空：外部任务-{aGVOrderInfo.JobOrderCode}");
                                                        continue;
                                                    }
                                                    //获取母货架执行状态，母货架未到达不执行子货架
                                                    foreach (OrdersTable item in Orders)
                                                    {
                                                        aGVOrder = ManageOrder.Instance.SelectAGVOrderInfo(item.AGVOrderCode, null);
                                                        if (aGVOrder != null && !string.IsNullOrEmpty(aGVOrder.TaskCode) && aGVOrder.IsMain) break;
                                                    }
                                                    if (aGVOrder.ExecuteSteps != "3")
                                                    {
                                                        LoggerHelper.Info($"处理-理货子货架-判断母货架AGV任务:{aGVOrder.TaskCode},任务执行状态:{aGVOrder.ExecuteSteps}！");
                                                        continue;
                                                    }
                                                    carrier = ManageStorage.Instance.SelectCarrierInfo(aGVOrderInfo.CtnrCode);
                                                    LoggerHelper.Info($"处理-理货子货架-AGV任务:{aGVOrderInfo.TaskCode},获取货架:{aGVOrderInfo.CtnrCode},货架状态:{carrier?.CarrierState}！");
                                                    //Thread.Sleep(30 * 1000);//母货架出储位，等30S子货架开始执行
                                                }
                                                //int index = Array.IndexOf(storageCoordinates.ToArray(), aGVOrder.PositionCodePath[1]);
                                                //判断货架是否存在及状态\当前点位
                                                if (carrier == null || string.IsNullOrEmpty(carrier.CarrierCode) || carrier.CarrierState != 1)
                                                {
                                                    LoggerHelper.Warn($"货架:{aGVOrderInfo.CtnrCode}未找到/占用中,AGV任务单号:{aGVOrderInfo.TaskCode},查询结果:{JsonConvert.SerializeObject(carrier)}！");
                                                    continue;
                                                }
                                                aGVOrderInfo.PositionCodePath[0] = carrier.MapPointCode;
                                                for (int i = 0; i < 2; i++)
                                                {
                                                    positionCodePaths.Insert(i, new PositionCodePath { positionCode = aGVOrderInfo.PositionCodePath[i], type = "00" });
                                                }
                                            }
                                            //IT任务-AGV任务 分段 先下两个点
                                            else
                                            {
                                                //判断货架是否存在及状态\当前点位
                                                CarrierInfo carrier = ManageStorage.Instance.SelectCarrierInfo(aGVOrderInfo.CtnrCode);
                                                if (carrier == null || string.IsNullOrEmpty(carrier.CarrierCode) || carrier.CarrierState != 1)
                                                {
                                                    LoggerHelper.Warn($"货架:{aGVOrderInfo.CtnrCode}未找到/占用中,AGV任务单号:{aGVOrderInfo.TaskCode},查询结果:{JsonConvert.SerializeObject(carrier)}！");
                                                    continue;
                                                }
                                                aGVOrderInfo.PositionCodePath[0] = carrier.MapPointCode;
                                                for (int i = 0; i < 2; i++)
                                                {
                                                    positionCodePaths.Insert(i, new PositionCodePath { positionCode = aGVOrderInfo.PositionCodePath[i], type = "00" });
                                                }
                                            }

                                            LoggerHelper.Info($"2.准备下发AGV任务:{aGVOrderInfo.TaskCode},路径点位数:{positionCodePaths?.Count}(需要大于1)！RCS服务器地址：{Configitem.Value.RCSServer.Trim()}");
                                            if (positionCodePaths == null || positionCodePaths.Count <= 1) { continue; }

                                            request.reqCode = aGVOrderInfo.TaskCode;
                                            request.reqTime = DateTime.Now.ToString("yyyy-MM-dd HH: mm:ss");
                                            request.taskCode = aGVOrderInfo.TaskCode;
                                            request.clientCode = GlobalInfo.APPName;
                                            request.taskTyp = aGVOrderInfo.TaskType;
                                            request.taskMode = "0";
                                            request.positionCodePath = positionCodePaths;
                                            request.podCode = aGVOrderInfo.CtnrCode;
                                            request.podDir = aGVOrderInfo.PodDir;
                                            request.priority = aGVOrderInfo.Priority;
                                            AGVResEntity resData = RcsDao.Instance.GenAgvSchedulingTask(request, Configitem.Value.RCSServer.Trim());
                                            if (resData != null && resData.Code == "0" && GlobalInfo.OrdersWaitQueue.Remove(order)) //任务单生成成功
                                            {
                                                AGVOrderRunNow++;
                                                //工作台排队数量加一
                                                if (jobOrder.JobType != "AGVBinInit" && !jobOrder.JobType.Contains("货架初始化入库") && jobOrder.JobType != "AGV_MOStoreIn" && jobOrder.JobType != "AGVSFCSRevolve" && jobOrder.JobType != "AGVPreparationOnline")
                                                {
                                                    ManageStorage.Instance.ChangeWorkSationInfo(workStation.WorkStationCode, workStation.ScenarioCode, 1);
                                                }
                                                ManageOrder.Instance.ChangeAGVOrderInfo(request.taskCode, aGVOrderInfo.ScenarioCode, "1", aGVOrderInfo.CommandTyp, 2);
                                                foreach (string code in aGVOrderInfo.PositionCodePath)
                                                {
                                                    //修改任务所有点位状态，改为任务状态
                                                    int cRes = ManageStorage.Instance.ChangeCoordinateInfo(code, aGVOrderInfo.ScenarioCode, null, 2, true);
                                                }
                                                //修改货架为任务状态
                                                ManageStorage.Instance.ChangeCarrierInfo(aGVOrderInfo.CtnrCode, request.positionCodePath[0].positionCode, aGVOrderInfo.PodDir, aGVOrderInfo.Plant, request.taskCode, 2);
                                                //完成后，将队列中任务删除
                                                GlobalInfo.OrdersWaitQueue.Remove(order);
                                                LoggerHelper.Info($"3.下发AGV任务完成:{aGVOrderInfo.TaskCode},RCS返回：{resData.Code},货架:{aGVOrderInfo.CtnrCode}-任务状态！");
                                            }
                                            else
                                            {
                                                LoggerHelper.Error($"AGV任务队列 任务下发失败，任务{aGVOrderInfo.TaskCode}，RCS返回信息: Code:{resData.Code},消息:{resData.message}！");
                                                //TODO:任务下发不成功 异常处理
                                            }
                                        }
                                    }
                                    Thread.Sleep(100);
                                }//场景内任务循环下发
                            }
                            catch (Exception ex)
                            {
                                LoggerHelper.Error($" {Configitem.Key}场景-AGV任务下发逻辑部分 发生异常:{ex.Message}！");
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        LoggerHelper.Error($"任务下发线程 发生异常-{ex.Message}");
                    }
                }
            });
        }

        public void InitSQL(string ip, string database)
        {
            try
            {
                //原生数据库初始化
                //DB.Instance.InitSQL(ip, "5020", "postgres", "000704", database);
                DB.Instance.InitSQL(ip, "5432", "postgres", "postgres", database);

                //初始化AGV任务缓存
                //try { }
                //catch(Exception ex){ }
                List<AGVOrderInfo> RunAGVOrders = new List<AGVOrderInfo>();
                List<AGVOrderInfo> RunAGVOrders1 = ManageOrder.Instance.SelectAGVOrderInfo(null, 2);
                if (RunAGVOrders1 != null && RunAGVOrders1.Count > 0)
                    RunAGVOrders.AddRange(RunAGVOrders1);
                List<AGVOrderInfo> RunAGVOrders2 = ManageOrder.Instance.SelectAGVOrderInfo(null, 3);
                if (RunAGVOrders2 != null && RunAGVOrders2.Count > 0)
                {
                    RunAGVOrders.AddRange(RunAGVOrders2);
                    //排队中的任务放入队列
                    foreach (AGVOrderInfo item in RunAGVOrders2)
                    {
                        GlobalInfo.OrdersWaitQueue.Add(item);
                        //根据场景-将未完成的IT任务加入任务队列
                        if (item.ScenarioCode == "LCM")
                        {
                            GlobalInfo.LCMOrdersQueue.Add(item.TaskCode);
                        }
                    }
                }
                if (RunAGVOrders != null)
                {
                    foreach (AGVOrderInfo item in RunAGVOrders)
                    {
                        GlobalInfo.AGVOrder.GetOrAdd(item.TaskCode, item);
                    }
                }
                //初始化IT任务缓存
                List<JobOrderInfo> ITOrders = ManageOrder.Instance.SelectJobOrderInfo(null, null, null, "N");
                if (ITOrders != null)
                {
                    foreach (JobOrderInfo item in ITOrders)
                    {
                        GlobalInfo.ITOrder.GetOrAdd(item.ITOrderCode, item);
                    }
                }
                //初始化货架缓存(所有货架)
                List<CarrierInfo> Carriers = ManageStorage.Instance.SelectCarrierInfo(null, null, null, null, null, null, null, 0);
                if (Carriers != null)
                {
                    foreach (CarrierInfo item in Carriers)
                    {
                        GlobalInfo.Carriers.AddOrUpdate(item.CarrierCode, item, (x, xx) => item);
                    }
                }
                //初始化点位缓存(所有点位)
                List<StorageCoordinateInfo> Coordinates = ManageStorage.Instance.SelectCoordinatesInfo(null, null, null);
                if (Coordinates != null)
                {
                    foreach (StorageCoordinateInfo item in Coordinates)
                    {
                        GlobalInfo.Coordinates.AddOrUpdate(item.LocationCode, item, (x, xx) => item);
                    }
                }
                //初始化基础配置缓存(所有)
                List<BasicConfigInfo> BasicConfigs = ManageStorage.Instance.SelectBasicConfigInfo();
                if (BasicConfigs != null)
                {
                    foreach (BasicConfigInfo item in BasicConfigs)
                    {
                        GlobalInfo.BasicConfigs.AddOrUpdate(item.ScenarioCode, item, (x, xx) => item);
                    }
                }
                //初始化工作台缓存(所有)
                List<WorkStationInfo> WorkStations = ManageStorage.Instance.SelectWorkSationInfo(null, null, null, null, null, -1, null);
                if (WorkStations != null)
                {
                    foreach (WorkStationInfo item in WorkStations)
                    {
                        GlobalInfo.WorkStations.AddOrUpdate(item.WorkStationCode, item, (x, xx) => item);
                    }
                }
                //初始化AGV模板缓存(所有)
                List<AGVTemplateInfo> AGVTemplates = ManageAGV.Instance.SelectAGVTemplatInfo(null, null, null, null, null, null, null, null, null, null);
                if (AGVTemplates != null)
                {
                    foreach (AGVTemplateInfo item in AGVTemplates)
                    {
                        GlobalInfo.AGVTemplates.AddOrUpdate(item.TaskName, item, (x, xx) => item);
                    }
                }
                //初始化AGV缓存(所有)
                List<AGVStateInfo> AGVStates = ManageAGV.Instance.SelectAGVStateInfo(null, null, null);
                if (AGVStates != null)
                {
                    foreach (AGVStateInfo item in AGVStates)
                    {
                        GlobalInfo.AGVStatus.AddOrUpdate(item.AGVCode, item, (x, xx) => item);
                    }
                }

            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"初始化数据库出现错误！{ex.Message}");
            }
        }

    }
}