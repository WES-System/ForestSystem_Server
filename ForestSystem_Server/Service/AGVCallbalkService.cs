using ForestSystem_Server.Dao;
using ForestSystem_Server.Entities;
using ForestSystem_Server.Helper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Service
{
    public class AGVCallbackService
    {
        public static AGVCallbackService Instance = new AGVCallbackService();
        /// <summary>
        /// AGV到达需要回外部系统信息 -后面拓展其他系统回复
        /// </summary>
        /// <param name="aGVOrder">AGV任务</param>
        /// <param name="endpoint">到达点</param>
        /// <param name="shelfcode">货架码</param>
        /// <returns></returns>
        public string AGVArriveCallOtherSystem(AGVOrderInfo aGVOrder, string endpoint, string shelfcode)
        {
            try
            {
                string res = "";
                //外部任务-判断需要回复外部系统
                if (!string.IsNullOrEmpty(aGVOrder.JobOrderCode))
                {
                    //查找IT任务
                    JobOrderInfo itOrder = ManageOrder.Instance.SelectJobOrderInfo(aGVOrder.JobOrderCode);
                    LoggerHelper.Info($"AGV完成回调(回复外部系统) 查找IT任务:{aGVOrder.JobOrderCode}-获得TaskType:{itOrder?.JobType}-信息:{JsonConvert.SerializeObject(itOrder)}!");
                    TaskType jobType = TaskType.AGV;
                    if (MethodHelper.Instance.IsChineseByReg(itOrder?.JobType))
                    {
                        switch (itOrder?.JobType)
                        {
                            case "货架初始化入库":
                                jobType = TaskType.AGVBinInit;
                                break;
                            case "单据入库":
                                jobType = TaskType.AGVTicketGR;
                                break;
                            case "单据出库":
                                jobType = TaskType.AGVTicketGI;
                                break;
                            case "内部转库":
                                jobType = TaskType.AGVTicketTransfer;
                                break;
                            case "DN出库":
                                jobType = TaskType.AGV_DN_ShipOut;
                                break;
                            case "DN退库":
                                jobType = TaskType.AGV_DN_PGIReverse;
                                break;
                            case "工单入库":
                                jobType = TaskType.AGV_MOStoreIn;
                                break;
                            case "工单出库(Picking List出库)":
                                jobType = TaskType.AGV_MOGI;
                                break;
                            case "盘点":
                                jobType = TaskType.AGVCycleCount;
                                break;
                            case "理货":
                                jobType = TaskType.AGVBinToBinTransfer;
                                break;
                            case "删除货架":
                                jobType = TaskType.AGVBinDeInit;
                                break;
                            case "SFCS旋转货架":
                                jobType = TaskType.AGVSFCSRevolve;
                                break;
                            case "LCM货架补充":
                                jobType = TaskType.AGVINSupShelf;
                                break;
                            case "工作台备料上线":
                                jobType = TaskType.AGVPreparationOnline;
                                break;
                            case "AGV系统货架占用":
                                jobType = TaskType.OccupiedRack;
                                break;
                            case "AGV系统货架释放":
                                jobType = TaskType.ReleaseRack;
                                break;
                        }
                    }//读取数据库TaskType中文预防
                    if (Enum.IsDefined(typeof(TaskType), itOrder.JobType))
                    {
                        jobType = (TaskType)Enum.Parse(typeof(TaskType), itOrder.JobType.ToString());
                    }
                    //int index = Array.IndexOf(aGVOrder.PositionCodePath, entity.currentPositionCode);
                    LoggerHelper.Info($"AGV完成回调(回复外部系统) jobType:{jobType}-taskCode:{aGVOrder.TaskCode}-itOrderCode:{itOrder.ITOrderCode}-ShelfCode:{aGVOrder.CtnrCode}!");

                    try
                    {
                        switch (jobType)
                        {
                            //回复WMS
                            case TaskType.AGVBinInit://初始化入库
                            case TaskType.AGV_MOStoreIn://工单入库
                            case TaskType.AGVTicketGR://出库搬运
                            case TaskType.AGVTicketGI:
                            case TaskType.AGVTicketTransfer:
                            case TaskType.AGV_DN_ShipOut:
                            case TaskType.AGV_DN_PGIReverse:
                            case TaskType.AGV_MOGI:
                            case TaskType.AGVCycleCount:
                            case TaskType.AGVBinToBinTransfer:
                                //res = LCMAGVArrive(aGVOrder.TaskCode, aGVOrder.CommandTyp, itOrder.ITOrderCode, jobType.ToString(), aGVOrder.ScenarioCode, ctnCode, entity.podDir, aGVOrder.PositionCodePath, endPoint);
                                List<LCMReturnWMSEntity> data = new List<LCMReturnWMSEntity>();
                                data.Add(new LCMReturnWMSEntity { ShelfCode = shelfcode });
                                CommandType commandType = (CommandType)Enum.Parse(typeof(CommandType), aGVOrder.CommandTyp);
                                LoggerHelper.Info($"AGV完成回调(回复外部系统) 外部任务:{aGVOrder.JobOrderCode}-commandType:{commandType}！");
                                //2.回复IT货架到达 
                                WMSResEntity wMSRes = ITInterDao.Instance.FeedbackToWMS(aGVOrder.JobOrderCode, commandType.ToString(), jobType.ToString(), aGVOrder.ScenarioCode, data);
                                if (wMSRes == null || !wMSRes.Flag)
                                {
                                    ManageOrder.Instance.ChangeAGVOrderErrorInfo(aGVOrder.TaskCode, true);
                                    ManageOrder.Instance.JobOrdeAddRemark(aGVOrder.JobOrderCode, $"{aGVOrder.CtnrCode}-FeedbackToWMS 失败！", "Y");
                                }
                                else
                                {
                                    ManageOrder.Instance.ChangeAGVOrderErrorInfo(aGVOrder.TaskCode, false);
                                }
                                break;
                            //回复SFCS
                            case TaskType.AGVSFCSRevolve://SFCS旋转
                                res = LCMShelfRevolveAGVArrive(aGVOrder.TaskCode, itOrder.ITOrderCode, aGVOrder.ScenarioCode, shelfcode, itOrder.WorkStation, aGVOrder.PodDir, aGVOrder.PositionCodePath);
                                break;
                            default:
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        LoggerHelper.Info($"AGV完成回调(回复外部系统) 任务:{aGVOrder.JobOrderCode}回复时发生异常-{ex.Message}！");
                    }

                    bool BackAllAGVOrderFinish = true;
                    List<OrdersTable> BackOrders = ManageOrder.Instance.SelectOrdersTable(null, aGVOrder.JobOrderCode);
                    foreach (OrdersTable item in BackOrders)
                    {
                        AGVOrderInfo orderInfo = new AGVOrderInfo();
                        BackAllAGVOrderFinish = BackAllAGVOrderFinish && ManageOrder.Instance.JudgeAGVOrderFinish(item.AGVOrderCode, out orderInfo);
                    }
                    LoggerHelper.Info($"AGV完成回调(回复外部系统) 判断-外部任务:{aGVOrder.JobOrderCode}中AGV任务数量:{BackOrders.Count} -是否都完成{BackAllAGVOrderFinish}！");
                    if (BackAllAGVOrderFinish) { ManageOrder.Instance.ChangeJobOrderInfo(aGVOrder.JobOrderCode, "Y"); }

                    res = "成功";
                }
                else if (aGVOrder.ScenarioCode.Contains("LCM"))
                {
                    if (aGVOrder.TemplateCode.Contains("货架补充"))
                    {
                        AGVTemplateInfo aGVTemplate = ManageAGV.Instance.SelectAGVTemplatInfo(aGVOrder.TemplateCode);
                        res = LCMShelfSupAGVArrive(aGVOrder.TaskCode, aGVOrder.ScenarioCode, aGVTemplate?.EndArea, shelfcode, aGVOrder.PodDir, endpoint);
                    }
                    //回库区，通知WMS货架释放
                    StorageCoordinateInfo endPointInfo = ManageStorage.Instance.SelectCoordinateInfo(aGVOrder.PositionCodePath[aGVOrder.PositionCodePath.Length - 1]);
                    if (endPointInfo != null && endPointInfo.StorageCode.Contains("库区") && !string.IsNullOrEmpty(shelfcode))
                    {
                        CarrierInfo carrier = ManageStorage.Instance.SelectCarrierInfo(shelfcode);
                        if (carrier != null)
                        {
                            LCMReturnWMSEntity wmsdata = new LCMReturnWMSEntity { ShelfList = new string[] { carrier.CarrierCode }, Plant = carrier.Plant, AGVGroup = carrier.ScenarioCode };
                            WMSResEntity wMSResf = ITInterDao.Instance.FeedbackToWMS(aGVOrder.TaskCode, CommandType.NONE.ToString(), TaskType.ReleaseRack.ToString(), aGVOrder.ScenarioCode, wmsdata);

                            LoggerHelper.Info($"AGV完成回调(回复外部系统) 通知WMS释放货架:{shelfcode},释放是否成功-{wMSResf.Flag}！");
                        }
                    }
                    res = "成功";
                }
                return res;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"AGV完成回调(回复外部系统) 处理异常:任务{aGVOrder.TaskCode},信息-{ex.Message}！");
                return $"任务{aGVOrder.TaskCode}完成回调(回复外部系统) 处理异常!";
            }
        }
        /// <summary>
        /// LCM 货架补充到达（SFCS）
        /// </summary>
        /// <param name="taskCode">AGV任务单号</param>
        /// <param name="shelfCode">搬运货架码</param>
        /// <param name="podDir">货架方向</param>
        /// <param name="aGVTemplatEndArea">模板终点区域</param>
        /// <returns></returns>
        public string LCMShelfSupAGVArrive(string taskCode, string scenarioCode, string aGVTemplatEndArea, string shelfCode, string podDir, string endpoint)
        {
            try
            {
                if (string.IsNullOrEmpty(aGVTemplatEndArea))
                {
                    aGVTemplatEndArea = "LCM线尾";
                }
                //1.查询货架信息
                CarrierInfo carrier = ManageStorage.Instance.SelectCarrierInfo(shelfCode);
                if (carrier == null)
                {
                    LoggerHelper.Warn($"货架补充到达AGV回调函数 查询货架信息为空，货架码:{shelfCode}。");
                    return $"数据库查询货架信息为空，货架码:{shelfCode}。";
                }
                LoggerHelper.Info($"货架补充到达AGV回调函数1 查询货架：{shelfCode}-搬运到点位：{endpoint}！");
                StorageCoordinateInfo pointInfo = ManageStorage.Instance.SelectCoordinateInfo(endpoint);
                if (pointInfo == null || string.IsNullOrEmpty(pointInfo.LocationCode))
                {
                    LoggerHelper.Warn($"货架补充到达AGV回调函数 终点点位查询为空，终点点位码:{endpoint}。");
                    return $"数据库查询点位为空，终点点位码:{endpoint}。";
                }
                LoggerHelper.Info($"货架补充到达AGV回调函数2 查询点位：{endpoint}-所属区域：{pointInfo.StorageCode}！");
                if (pointInfo.StorageCode == aGVTemplatEndArea)
                {
                    //3.1.查询车间 库别
                    BasicConfigInfo configInfo = ManageStorage.Instance.SelectBasicConfigInfo(scenarioCode);
                    if (configInfo == null)
                    {
                        LoggerHelper.Warn($"货架补充到达AGV回调函数 查询基础信息为空。参数：场景={scenarioCode}");
                        return "异常-查询基础信息为空";
                    }

                    string Shelfmian = "1";
                    WorkStationInfo workStation = ManageStorage.Instance.SelectWorkSationInfo(pointInfo.Line);
                    if (workStation == null || string.IsNullOrEmpty(workStation.Direction))
                    { Shelfmian = podDir == "180" ? "1" : "3"; }
                    else { Shelfmian = podDir == workStation.Direction ? "1" : "3"; }

                    List<WarehouseInfo> warehouseInfo = ManageStorage.Instance.SelectWarehouseInfo(null, scenarioCode, carrier.Plant);
                    LoggerHelper.Info($"货架补充到达AGV回调函数3.1 厂别{carrier.Plant}中的库别数量:{warehouseInfo.Count}");
                    string stgLocCodes = "";
                    if (warehouseInfo == null || warehouseInfo.Count <= 0)
                    {
                        LoggerHelper.Warn($"货架补充到达AGV回调函数 查询库别为空。参数：场景-厂别={scenarioCode}-{carrier.Plant}");
                    }
                    else
                    {
                        foreach (WarehouseInfo item in warehouseInfo)
                        {
                            if (!stgLocCodes.Contains(item.WarehouseCode))
                            {
                                stgLocCodes += item.WarehouseCode + ",";
                            }
                        }
                    }
                    LoggerHelper.Info($"货架补充到达AGV回调函数3.2 回复SFCS:reqCode-{taskCode}，车间-{configInfo.WorkShop}，货架-{shelfCode}，货架类型-{carrier?.CarrierType}，货架面-{Shelfmian}，厂别-{carrier.Plant}，线别-{pointInfo.Line}，点位-{endpoint}，库别-{stgLocCodes}");
                    //3.2.通知SFCS货架到达
                    ITInterDao.Instance.EmptyPodArrive(taskCode, configInfo.WorkShop, shelfCode, carrier.CarrierType, Shelfmian, carrier.Plant, pointInfo.Line, endpoint, stgLocCodes);
                }

                //3.任务完成修改数据库，删除缓存中的任务
                ManageOrder.Instance.ChangeAGVOrderInfo(taskCode, scenarioCode, "10", null, 1);
                LoggerHelper.Info($"货架补充到达AGV回调函数3 改变完成-AGV任务:{taskCode}-到达-任务已完成！");
                //4.修改点位，货架信息,起点在出储位时就已经修改
                ManageStorage.Instance.ChangeCoordinateInfo(endpoint, scenarioCode, null, 4, false);
                ManageStorage.Instance.ChangeCarrierInfo(shelfCode, endpoint, podDir, null, null, 2);
                LoggerHelper.Info($"货架补充到达AGV回调函数4 修改->点位{endpoint}-锁定！货架{shelfCode}-任务{2}！");
                return $"成功";
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"货架补充到达AGV回调函数，内容为{taskCode};请求内容处理异常{ex.Message}");
                return "异常";
            }
        }
        /// <summary>
        /// LCM 货架旋转完成（SFCS）
        /// </summary>
        /// <param name="taskCode">AGV任务单号</param>
        /// <param name="shelfCode">搬运货架码</param>
        /// <param name="podDir">货架方向</param>
        /// <param name="points">路径点位</param>
        /// <returns></returns>
        public string LCMShelfRevolveAGVArrive(string taskCode, string itOrderCode, string scenarioCode, string shelfCode, string line, string podDir, string[] points)
        {
            try
            {
                string point = "";
                if (points.Length == 3) { point = points[1]; }
                else if (points.Length != 0) { point = points[points.Length / 2]; }
                //2.查询货架信息
                CarrierInfo carrier = ManageStorage.Instance.SelectCarrierInfo(shelfCode);
                if (carrier == null)
                {
                    LoggerHelper.Warn($"LCM（SFCS）旋转货架AGV回调函数 查询货架信息为空，货架码:{shelfCode}。");
                    //TODO:异常处理
                }
                LoggerHelper.Info($"LCM（SFCS）旋转货架AGV回调函数2 查询货架信息:{shelfCode}-所在点位:{point}");

                //4.查询车间 库别
                BasicConfigInfo configInfo = ManageStorage.Instance.SelectBasicConfigInfo(scenarioCode);
                if (configInfo == null)
                {
                    LoggerHelper.Warn($"LCM（SFCS）旋转货架AGV回调函数 查询基础信息为空。参数：场景={scenarioCode}");
                    return "异常-查询基础信息为空";
                }
                string Shelfmian = "1";
                WorkStationInfo workStation = ManageStorage.Instance.SelectWorkSationInfo(line);
                if (workStation == null || string.IsNullOrEmpty(workStation.Direction))
                { Shelfmian = podDir == "180" ? "1" : "3"; }
                else { Shelfmian = podDir == workStation.Direction ? "1" : "3"; }

                List<WarehouseInfo> warehouseInfo = ManageStorage.Instance.SelectWarehouseInfo(null, scenarioCode, carrier.Plant);
                LoggerHelper.Info($"LCM（SFCS）旋转货架AGV回调函数4 厂别{carrier.Plant}中的库别数量:{warehouseInfo.Count}");
                string stgLocCodes = "";
                if (warehouseInfo == null || warehouseInfo.Count <= 0)
                {
                    LoggerHelper.Warn($"LCM（SFCS）旋转货架AGV回调函数 查询库别为空。参数：场景-厂别={scenarioCode}-{carrier.Plant}");
                }
                else
                {
                    foreach (WarehouseInfo item in warehouseInfo)
                    {
                        if (!stgLocCodes.Contains(item.WarehouseCode))
                        {
                            stgLocCodes += item.WarehouseCode + ",";
                        }
                    }
                }
                LoggerHelper.Info($"LCM（SFCS）旋转货架AGV回调函数5 回复SFCS:reqCode-{taskCode}，车间-{configInfo.WorkShop}，点位-{point}，库别-{stgLocCodes}，货架-{shelfCode}，货架类型-{carrier?.CarrierType}，货架面-{Shelfmian}，厂别-{carrier.Plant}，线别-{line}");
                //5.通知SFCS货架旋转完毕
                ITInterDao.Instance.PodRotateFinish(taskCode, configInfo.WorkShop, point, stgLocCodes, shelfCode, carrier?.CarrierType, Shelfmian, carrier.Plant, line);
                //6.任务完成修改数据库，删除缓存中的任务
                ManageOrder.Instance.ChangeAGVOrderInfo(taskCode, scenarioCode, "10", null, 1);
                ManageOrder.Instance.ChangeJobOrderInfo(itOrderCode, "Y");
                LoggerHelper.Info($"LCM（SFCS）旋转货架AGV回调函数6 改变完成-AGV任务:{taskCode}-IT任务:{itOrderCode} 到达-任务已完成！");
                //7.修改点位锁定与货架 面信息
                ManageStorage.Instance.ChangeCoordinateInfo(point, scenarioCode, null, 4, false);
                ManageStorage.Instance.ChangeCarrierInfo(shelfCode, point, podDir, null, null, 2);
                LoggerHelper.Info($"LCM（SFCS）旋转货架AGV回调函数7 修改->货架{shelfCode}-任务{2}！");
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"LCM（SFCS）旋转货架AGV回调函数 异常{ex.Message}！");
                return "异常";
            }

            return "成功";
        }

        /// <summary>
        /// 手动任务继续
        /// </summary>
        /// <param name="taskCode"></param>
        /// <returns></returns>
        public string ContinueOrder(string taskCode, string point, bool isRev)
        {
            return "";
        }
    }
}