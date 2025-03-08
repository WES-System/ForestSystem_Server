using System;
using System.Collections.Generic;
using ForestSystem_Server.Dao;
using ForestSystem_Server.Entities;
using ForestSystem_Server.Helper;
using Newtonsoft.Json;

namespace ForestSystem_Server.Service
{
    public class AGVOperateService
    {
        public static AGVOperateService Instance = new AGVOperateService();

        /// <summary>
        /// 手动任务启动
        /// </summary>
        /// <param name="AGVCode"></param>
        /// <returns></returns>
        public string StartOrder(string scenarioCode, string taskName, string AGVCode, string shelfCode, string shlefDir, string locationCodes)
        {
            try
            {
                string AGVreqCode = MethodHelper.Instance.GetUUID();
                List<PositionCodePath> positionCodePaths = new List<PositionCodePath>();

                string[] RunPath = locationCodes.Split(new char[] { ',', '，' }, StringSplitOptions.RemoveEmptyEntries);
                AGVTemplateInfo aGVTemplate = ManageAGV.Instance.SelectAGVTemplatInfo(taskName);
                LoggerHelper.Info($"手动任务启动 查找模板:{taskName}-信息:{JsonConvert.SerializeObject(aGVTemplate)}");
                if (aGVTemplate == null || string.IsNullOrEmpty(aGVTemplate.TaskName))
                {
                    return $"未找到AGV任务模板-{taskName}";
                }
                if (string.IsNullOrEmpty(aGVTemplate.SecendTaskType) && string.IsNullOrEmpty(aGVTemplate.ThreeTaskType))
                {
                    if (RunPath.Length < 2) return $"包含点位{locationCodes}，需要至少2个点";
                }
                else if ((string.IsNullOrEmpty(aGVTemplate.SecendTaskType) && !string.IsNullOrEmpty(aGVTemplate.ThreeTaskType)) ||
                     (!string.IsNullOrEmpty(aGVTemplate.SecendTaskType) && string.IsNullOrEmpty(aGVTemplate.ThreeTaskType)))
                {
                    if (RunPath.Length < 3) return $"包含点位{locationCodes}，需要至少3个点";
                }
                else if (!string.IsNullOrEmpty(aGVTemplate.SecendTaskType) && !string.IsNullOrEmpty(aGVTemplate.ThreeTaskType))
                {
                    if (RunPath.Length < 4) return $"包含点位{locationCodes}，需要至少4个点";
                }
                //StorageCoordinateInfo startPointInfo = ManageStorage.Instance.SelectCoordinateInfo(startPoint);
                //StorageCoordinateInfo endPointInfo = ManageStorage.Instance.SelectCoordinateInfo(endPoint);
                for (int i = 0; i < 2; i++)
                {
                    positionCodePaths.Insert(i, new PositionCodePath { positionCode = RunPath[i], type = "00" });
                }
                StorageCoordinateInfo PointInfo = ManageStorage.Instance.SelectCoordinateInfo(positionCodePaths[1].positionCode);
                if (PointInfo == null || string.IsNullOrEmpty(PointInfo.LocationCode) || PointInfo.State != 1) return $"不存在点位/点位已使用-{RunPath[1]}";

                BasicConfigInfo configInfo = ManageStorage.Instance.SelectBasicConfigInfo(scenarioCode);
                AGVRequestEntity request = new AGVRequestEntity()
                {
                    reqCode = AGVreqCode,
                    reqTime = DateTime.Now.ToString("yyyy-MM-dd HH: mm:ss"),
                    taskCode = AGVreqCode,
                    clientCode = GlobalInfo.APPName,
                    taskTyp = aGVTemplate.TaskType,
                    taskMode = "0",
                    positionCodePath = positionCodePaths,
                    agvCode = AGVCode,
                    podCode = shelfCode,
                    podDir = shlefDir,
                    priority = "1"
                };
                AGVResEntity resData = RcsDao.Instance.GenAgvSchedulingTask(request, configInfo?.RCSServer.Trim());
                if (resData.Code == "0") //任务单生成成功
                {
                    ManageOrder.Instance.AddAGVOrderInfo(AGVreqCode, scenarioCode, null, taskName, aGVTemplate.TaskType, null, shelfCode, shlefDir,
                        RunPath, 0, null, "1", "1", null, 2);
                    //修改任务点位状态，改为任务状态
                    foreach (PositionCodePath code in request.positionCodePath)
                    {
                        //修改任务点位状态，改为任务状态
                        ManageStorage.Instance.ChangeCoordinateInfo(code.positionCode, scenarioCode, null, 2, true);
                    }
                    LoggerHelper.Info($"手动任务-{AGVreqCode}：下发成功！");
                    return "成功";
                }
                else
                {
                    LoggerHelper.Warn($"手动任务启动 任务下发失败，任务{AGVreqCode}，RCS返回信息: Code:{resData.Code},消息:{resData.message}！");
                    return $"任务下发失败，RCS返回信息: Code:{resData.Code},消息:{resData.message}";
                }

            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"手动任务启动 任务下发异常,消息:{ex.Message}！");
                return $"异常-{ex.Message}";
            }
        }
        /// <summary>
        /// 手动任务取消
        /// </summary>
        /// <param name="taskCode"></param>
        /// <returns></returns>
        public string CancelOrder(string taskCode)
        {
            try
            {
                AGVOrderInfo aGVOrder = ManageOrder.Instance.SelectAGVOrderInfo(taskCode, null);
                if (aGVOrder == null || string.IsNullOrEmpty(aGVOrder.TaskCode))
                {
                    LoggerHelper.Info($"取消任务 未找到AGV任务:{taskCode}信息！");
                    return $"未找到AGV任务:{taskCode}信息";
                }
                BasicConfigInfo configInfo = ManageStorage.Instance.SelectBasicConfigInfo(aGVOrder.ScenarioCode);
                string AGVreqCode = MethodHelper.Instance.GetUUID();
                string[] runpath = aGVOrder.PositionCodePath;
                AGVRequestEntity request = new AGVRequestEntity();
                AGVResEntity resData = new AGVResEntity();
                if (aGVOrder.ExecuteState == 2)
                {
                    switch (aGVOrder.ExecuteSteps)
                    {
                        case "0":
                            GlobalInfo.OrdersWaitQueue.Remove(aGVOrder);
                            ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "11", null, 1);
                            LoggerHelper.Info($"取消任务 {aGVOrder.TaskCode}-排队中-已经取消！");
                            return "成功";
                        case "10":
                        case "11":
                            return "成功";
                        case "1":
                        case "4":
                        case "7":
                            //给RCS发信息取消任务
                            request.reqCode = AGVreqCode;
                            request.reqTime = DateTime.Now.ToString("yyyy-MM-dd HH: mm:ss");
                            request.taskCode = taskCode;
                            request.clientCode = GlobalInfo.APPName;
                            request.forceCancel = "0";
                            request.agvCode = aGVOrder.AGVCode;
                            resData = RcsDao.Instance.CancelTask(request, configInfo.RCSServer.Trim());
                            if (resData.Code == "0") //任务单生成成功
                            {
                                if (!string.IsNullOrEmpty(aGVOrder.CtnrCode))
                                {
                                    CarrierInfo carrier = ManageStorage.Instance.SelectCarrierInfo(aGVOrder.CtnrCode);
                                    if (carrier != null || string.IsNullOrEmpty(carrier.CarrierCode))
                                    {
                                        ManageStorage.Instance.ChangeCarrierInfo(aGVOrder.CtnrCode, carrier.MapPointCode, null, null, null, 1);
                                        for (int i = 0; i < aGVOrder.PositionCodePath.Length; i++)
                                        {
                                            if (aGVOrder.PositionCodePath[i] == carrier.MapPointCode)
                                                ManageStorage.Instance.ChangeCoordinateInfo(carrier?.MapPointCode, aGVOrder.ScenarioCode, null, 4, true);
                                            else
                                                ManageStorage.Instance.ChangeCoordinateInfo(aGVOrder.PositionCodePath[i], aGVOrder.ScenarioCode, null, 1, false);
                                        }
                                        LoggerHelper.Info($"任务取消 改变点位:{carrier?.MapPointCode}-锁定--其他点位:-空闲！货架空闲！任务取消完成！");
                                    }
                                }
                                ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "11", null, 1);
                            }
                            else
                            {
                                LoggerHelper.Warn($"任务取消 任务下发失败，任务{taskCode}，请求编号{AGVreqCode}，RCS返回信息: Code:{resData.Code},消息:{resData.message}！");
                            }
                            break;
                        case "2":
                        case "5":
                        case "8"://走出点位，无法判断位置，不允许取消
                            return "任务走出点位，不允许取消!";
                        case "3"://下发回库
                        case "6"://下发回库
                        case "9"://下发回库
                            AGVTemplateInfo aGVTemplate = ManageAGV.Instance.SelectAGVTemplatInfo(aGVOrder.TemplateCode);
                            if (aGVTemplate == null)
                            {
                                return "取消任务 任务模板未找到!";
                            }
                            string AGVTaskType = "";
                            if (string.IsNullOrEmpty(aGVTemplate.ThreeTaskType))
                            {
                                AGVTaskType = string.IsNullOrEmpty(aGVTemplate.SecendTaskType) ? aGVTemplate.TaskType : aGVTemplate.SecendTaskType;
                            }
                            else { AGVTaskType = aGVTemplate.ThreeTaskType; }
                            //4.寻找库区空闲点位
                            StorageCoordinateInfo coordinateInfo = ManageStorage.Instance.SelectCoordinateInfo(aGVTemplate?.ScenarioCode, aGVTemplate?.EndArea, aGVOrder.Plant, 1);
                            if (coordinateInfo == null)
                            {
                                return "取消任务 终点区域 未找到空闲点位!";
                            }
                            //5.准备继续任务数据
                            List<PositionCodePath> positionCodePaths = new List<PositionCodePath>();
                            positionCodePaths.Insert(0, new PositionCodePath { positionCode = aGVOrder.PositionCodePath[aGVOrder.PositionCodePath.Length - 2], type = "00" });
                            positionCodePaths.Insert(1, new PositionCodePath { positionCode = coordinateInfo.LocationCode, type = "00" });
                            Random random = new Random();
                            int re = random.Next(0, 100);
                            request.reqCode = aGVOrder.TaskCode + "_" + re;
                            request.reqTime = DateTime.Now.ToString("yyyy-MM-dd HH: mm:ss");
                            request.taskCode = aGVOrder.TaskCode + "_" + re;
                            request.clientCode = GlobalInfo.APPName;
                            request.taskTyp = AGVTaskType;
                            request.taskMode = "0";
                            request.positionCodePath = positionCodePaths;
                            request.podCode = aGVOrder.CtnrCode;
                            request.agvCode = aGVOrder.AGVCode;
                            request.podDir = configInfo?.StoreDir;
                            request.priority = aGVOrder.Priority;

                            //4.继续AGV任务(旋转·回库·点位)
                            resData = RcsDao.Instance.GenAgvSchedulingTask(request, configInfo.RCSServer.Trim());
                            if (resData.Code == "0") //任务单生成成功
                            {
                                runpath[runpath.Length - 1] = positionCodePaths[positionCodePaths.Count - 1]?.positionCode;
                                //改变工作台点位 空闲
                                ManageStorage.Instance.ChangeCoordinateInfo(aGVOrder.PositionCodePath[aGVOrder.PositionCodePath.Length - 2], aGVOrder.ScenarioCode, aGVTemplate.StartArea, 1, true);
                                //改变回库点位，状态任务
                                ManageStorage.Instance.ChangeCoordinateInfo(coordinateInfo.LocationCode, coordinateInfo.ScenarioCode, coordinateInfo.StorageCode, 2, true);
                                //修改当前AGV任务状态 AGV任务路径信息
                                ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "11", CommandType.CANCEL.ToString(), 2, runpath);
                                //工作台排队数量减一
                                if (!string.IsNullOrEmpty(aGVOrder.JobOrderCode))
                                {
                                    JobOrderInfo jobOrder = ManageOrder.Instance.SelectJobOrderInfo(aGVOrder.JobOrderCode);
                                    ManageStorage.Instance.ChangeWorkSationInfo(jobOrder.WorkStation, aGVTemplate.ScenarioCode, -1);
                                }
                            }
                            else
                            {
                                LoggerHelper.Error($"取消任务 任务下发失败，继续的任务号:{aGVOrder.TaskCode},reqCode:{request.reqCode }，RCS返回信息: Code:{resData.Code},消息:{resData.message}！");
                                //TODO:任务下发不成功 异常处理
                            }
                            break;
                    }
                }
                else if (aGVOrder.ExecuteState == 3)
                {
                    GlobalInfo.OrdersWaitQueue.Remove(aGVOrder);
                    //修改目标点位为空闲状态
                    ManageStorage.Instance.ChangeCoordinateInfo(aGVOrder.PositionCodePath[1], aGVOrder.ScenarioCode, null, 1, false);
                    ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "11", null, 1);
                    LoggerHelper.Info($"取消任务 {aGVOrder.TaskCode}-排队中-已经取消！");
                }
                return "成功";
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"AGV任务取消 任务下发异常,消息:{ex.Message}！");
                return $"任务取消失败,异常:{ex.Message}";
            }
        }
        /// <summary>
        /// 手动任务继续
        /// </summary>
        /// <param name="taskCode"></param>
        /// <returns></returns>
        public string ContinueOrder(string taskCode, string point, bool isRev)
        {
            try
            {
                AGVOrderInfo aGVOrder = ManageOrder.Instance.SelectAGVOrderInfo(taskCode, "");
                if (aGVOrder == null || string.IsNullOrEmpty(aGVOrder.TaskCode))
                {
                    return $"未找到AGV任务:{taskCode}信息";
                }
                if (string.IsNullOrEmpty(aGVOrder.AGVCode))
                {
                    LoggerHelper.Warn($"继续任务 未找到AGV任务({aGVOrder.TaskCode})的使用AGV编号：{aGVOrder.AGVCode}！");
                    return $"继续任务 继续AGV任务({aGVOrder.TaskCode})失败！任务使用AGV编号为空";
                }

                //1.查询模板，根据模板拉区域信息，再寻找区域点位
                AGVTemplateInfo aGVTemplate = ManageAGV.Instance.SelectAGVTemplatInfo(aGVOrder.TemplateCode);
                LoggerHelper.Info($"继续任务 查询模板-{aGVOrder.TemplateCode}-信息：{JsonConvert.SerializeObject(aGVTemplate)}！");
                if (aGVTemplate == null)
                {
                    LoggerHelper.Warn($"继续任务 未找到对应AGV模板信息，货架出库搬运（库区-工作台-库区）");
                    return $"继续任务 未找到对应AGV模板信息";
                }
                if (string.IsNullOrEmpty(aGVTemplate.SecendTaskType) && string.IsNullOrEmpty(aGVTemplate.ThreeTaskType))
                {
                    LoggerHelper.Warn($"继续任务 对应AGV模板信息 不存在第二段/第三段RCS任务模板，需要检查配置！");
                    return $"AGV模板不需要继续任务，需要检查配置！";
                }
                CarrierInfo carrier = ManageStorage.Instance.SelectCarrierInfo(aGVOrder.CtnrCode);
                BasicConfigInfo configInfo = ManageStorage.Instance.SelectBasicConfigInfo(aGVTemplate.ScenarioCode);
                string ShelfDir = string.IsNullOrEmpty(aGVOrder.PodDir) ? configInfo?.StoreDir : aGVOrder.PodDir;
                if (isRev)
                {
                    if (ShelfDir == "180") ShelfDir = "0";
                    else if (ShelfDir == "0") ShelfDir = "180";
                    else if (ShelfDir == "90") ShelfDir = "-90";
                    else if (ShelfDir == "-90") ShelfDir = "90";
                }

                //2.准备继续任务数据
                AGVRequestEntity request = new AGVRequestEntity();
                string AGVreqCode = MethodHelper.Instance.GetUUID();
                string TaskType = "";
                List<PositionCodePath> positionCodePaths = new List<PositionCodePath>();
                if (aGVOrder.ExecuteSteps == "3")//第一段任务结束
                {
                    TaskType = aGVTemplate.SecendTaskType;
                    positionCodePaths.Insert(0, new PositionCodePath { positionCode = aGVOrder.PositionCodePath[1], type = "00" });
                    positionCodePaths.Insert(1, new PositionCodePath { positionCode = string.IsNullOrEmpty(point) ? aGVOrder.PositionCodePath[2] : point, type = "00" });

                }
                else if (aGVOrder.ExecuteSteps == "6" && aGVOrder.PositionCodePath.Length > 3)
                {
                    TaskType = aGVTemplate.ThreeTaskType;
                    positionCodePaths.Insert(0, new PositionCodePath { positionCode = aGVOrder.PositionCodePath[aGVOrder.PositionCodePath.Length - 2], type = "00" });
                    positionCodePaths.Insert(1, new PositionCodePath { positionCode = string.IsNullOrEmpty(point) ? aGVOrder.PositionCodePath[aGVOrder.PositionCodePath.Length - 1] : point, type = "00" });
                }
                else { return "暂时不能执行继续任务"; }
                StorageCoordinateInfo PointInfo = ManageStorage.Instance.SelectCoordinateInfo(positionCodePaths[1]?.positionCode);
                LoggerHelper.Error($"继续任务 点位信息={JsonConvert.SerializeObject(PointInfo)}");
                if (PointInfo == null || string.IsNullOrEmpty(PointInfo.LocationCode) || PointInfo.State != 1) return $"不存在点位/点位已使用-{positionCodePaths[1]?.positionCode}";
                Random random = new Random();
                int re = random.Next(0, 100);
                request.reqCode = aGVOrder.TaskCode + "_" + re;
                request.reqTime = DateTime.Now.ToString("yyyy-MM-dd HH: mm:ss");
                request.taskCode = aGVOrder.TaskCode + "_" + re;
                request.clientCode = GlobalInfo.APPName;
                request.taskTyp = TaskType;
                request.taskMode = "0";
                request.positionCodePath = positionCodePaths;
                request.podCode = aGVOrder.CtnrCode;
                request.agvCode = aGVOrder.AGVCode;
                request.podDir = ShelfDir;
                request.priority = aGVOrder.Priority;

                //4.生成AGV任务(旋转·回库·点位)
                AGVResEntity resData = RcsDao.Instance.GenAgvSchedulingTask(request, configInfo.RCSServer.Trim());
                if (resData.Code == "0") //任务单成功
                {
                    string[] runpath = aGVOrder.PositionCodePath;
                    //继续任务点位 任务状态
                    ManageStorage.Instance.ChangeCoordinateInfo(positionCodePaths[0]?.positionCode, aGVOrder.ScenarioCode, null, 2, true);
                    ManageStorage.Instance.ChangeCoordinateInfo(positionCodePaths[1]?.positionCode, aGVOrder.ScenarioCode, null, 2, true);
                    if (aGVOrder.ExecuteSteps == "3")
                    {
                        if (aGVOrder.PositionCodePath.Length == 3)
                            runpath[2] = positionCodePaths[1]?.positionCode;
                        else if (aGVOrder.PositionCodePath.Length == 4)
                            runpath[2] = positionCodePaths[1]?.positionCode;
                        ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "4", null, 2, runpath);
                    }
                    else if (aGVOrder.ExecuteSteps == "6")
                    {
                        if (aGVOrder.PositionCodePath.Length == 3)
                        {
                            runpath[2] = positionCodePaths[1]?.positionCode;
                            ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "10", null, 2, runpath);
                        }
                        else if (aGVOrder.PositionCodePath.Length == 4)
                        {
                            runpath[3] = positionCodePaths[1]?.positionCode;
                            ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "7", null, 2, runpath);
                        }
                    }
                }
                else
                {
                    LoggerHelper.Error($"继续任务 任务下发失败，继续的任务号:{aGVOrder.TaskCode},reqCode:{AGVreqCode}-AGV:{aGVOrder.AGVCode}-TaskType:{TaskType}，RCS返回信息: Code:{resData.Code},消息:{resData.message}！");
                    return $"任务下发AGV任务失败！RCS返回Code：{resData.Code},Msg:{resData.message}";
                }
                ManageStorage.Instance.ChangeCarrierInfo(aGVOrder.CtnrCode, request.positionCodePath[0].positionCode, ShelfDir, null, null, 2);
                LoggerHelper.Info($"继续任务 任务{taskCode}-下发完成-请求:{request.reqCode}!");
                return "成功";
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"继续任务 任务处理异常,消息:{ex.Message}！");
                return $"继续任务 任务处理异常:{ex.Message}！";
            }
        }
        /// <summary>
        /// 手动任务继续,RCS模板继续任务
        /// </summary>
        /// <param name="AGVCode"></param>
        /// <returns></returns>
        public string ContinueOrder(string taskCode, string AGVCode, string point)
        {
            try
            {
                List<PositionCodePath> positionCodePaths = new List<PositionCodePath>();
                AGVOrderInfo aGVOrder = ManageOrder.Instance.SelectAGVOrderInfo(taskCode, "");
                if (aGVOrder == null || string.IsNullOrEmpty(aGVOrder.TaskCode))
                {
                    LoggerHelper.Warn($"手动继续  查询AGV任务为空，TaskCode:{taskCode}。");
                    return $"查询任务单号为空,TaskCode:{taskCode}。";
                }
                BasicConfigInfo configInfo = ManageStorage.Instance.SelectBasicConfigInfo(aGVOrder.ScenarioCode);
                string AGVreqCode = MethodHelper.Instance.GetUUID();
                positionCodePaths.Insert(0, new PositionCodePath { positionCode = point, type = "00" });
                AGVRequestEntity request = new AGVRequestEntity()
                {
                    reqCode = AGVreqCode,
                    reqTime = DateTime.Now.ToString("yyyy-MM-dd HH: mm:ss"),
                    clientCode = GlobalInfo.APPName,
                    taskCode = taskCode,
                    agvCode = AGVCode,
                    nextPositionCode = positionCodePaths//回库重新下发点位
                };
                AGVResEntity resData = RcsDao.Instance.ContinueTask(request, configInfo.RCSServer.Trim());
                if (resData.Code == "0") //任务单生成成功
                {

                    LoggerHelper.Info($"手动继续 AGV任务:{aGVOrder?.TaskCode}-点位数:{aGVOrder?.PositionCodePath.Length}！");
                    if (aGVOrder != null && !string.IsNullOrEmpty(aGVOrder.TaskCode))
                    {
                        string[] runpath = aGVOrder.PositionCodePath;
                        runpath[runpath.Length - 1] = point;
                        //改变回库点位信息
                        ManageStorage.Instance.ChangeCoordinateInfo(point, aGVOrder.ScenarioCode, null, 2, true);
                        //改变当前点位信息
                        ManageStorage.Instance.ChangeCoordinateInfo(runpath[runpath.Length - 2], aGVOrder.ScenarioCode, null, 1, true);
                        LoggerHelper.Info($"手动继续 改变点位:{point}-任务--点位:{runpath[runpath.Length - 2]}-空闲！");
                        //修改当前AGV任务状态 AGV任务路径信息
                        ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "6", null, 2, runpath);
                        LoggerHelper.Info($"手动继续 完成！");
                    }

                    LoggerHelper.Warn($"手动任务继续 任务下发成功，任务：{taskCode}，AGV：{AGVCode}！");
                    return "";
                }
                else
                {
                    LoggerHelper.Warn($"手动任务继续任务下发失败，任务{taskCode}，请求编号{AGVreqCode}，RCS返回信息: Code:{resData.Code},消息:{resData.message}！");
                    return "";
                }

            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"AGV停止 任务下发异常,消息:{ex.Message}！");
                return "";
            }
        }
        /// <summary>
        /// 停止AGV
        /// </summary>
        /// <param name="AGVCode"></param>
        /// <returns></returns>
        public int StopAGV(string AGVCode)
        {
            try
            {
                string AGVreqCode = MethodHelper.Instance.GetUUID();
                AGVRequestEntity request = new AGVRequestEntity()
                {
                    reqCode = AGVreqCode,
                    reqTime = DateTime.Now.ToString("yyyy-MM-dd HH: mm:ss"),
                    taskCode = AGVreqCode,
                    clientCode = GlobalInfo.APPName,
                    robotCount = "1",
                    robots = new string[] { AGVCode },
                };
                AGVStateInfo aGVState = ManageAGV.Instance.SelectAGVStateInfo(AGVCode, null);
                BasicConfigInfo configInfo = ManageStorage.Instance.SelectBasicConfigInfo(aGVState?.ScenarioCode);

                AGVResEntity resData = RcsDao.Instance.StopRobot(request, configInfo?.RCSServer.Trim());
                if (resData.Code == "0") //任务单生成成功
                {
                    return 0;
                }
                else
                {
                    LoggerHelper.Warn($"AGV停止 任务下发失败，任务{AGVreqCode}，RCS返回信息: Code:{resData.Code},消息:{resData.message}！");
                    return 1;
                }

            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"AGV停止 任务下发异常,消息:{ex.Message}！");
                return 1;
            }
        }
        /// <summary>
        /// 继续AGV
        /// </summary>
        /// <param name="AGVCode"></param>
        /// <returns></returns>
        public int KeepAGV(string AGVCode)
        {
            try
            {
                string AGVreqCode = MethodHelper.Instance.GetUUID();
                AGVRequestEntity request = new AGVRequestEntity()
                {
                    reqCode = AGVreqCode,
                    reqTime = DateTime.Now.ToString("yyyy-MM-dd HH: mm:ss"),
                    clientCode = GlobalInfo.APPName,
                    robotCount = "1",
                    robots = new string[] { AGVCode },
                };
                AGVStateInfo aGVState = ManageAGV.Instance.SelectAGVStateInfo(AGVCode, null);
                BasicConfigInfo configInfo = ManageStorage.Instance.SelectBasicConfigInfo(aGVState?.ScenarioCode);

                AGVResEntity resData = RcsDao.Instance.ResumeRobot(request, configInfo?.RCSServer.Trim());
                if (resData.Code == "0") //任务单生成成功
                {
                    return 0;
                }
                else
                {
                    LoggerHelper.Error($"AGV恢复 任务下发失败，任务{AGVreqCode}，RCS返回信息: Code:{resData.Code},消息:{resData.message}！");
                    return 1;
                }
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"AGV恢复 任务下发异常,消息:{ex.Message}！");
                return 1;
            }
        }
        /// <summary>
        /// 货架与位置绑定
        /// </summary>
        /// <param name="scenarioCode"></param>
        /// <param name="shlefCode"></param>
        /// <param name="point">点位</param>
        /// <param name="bind">1-绑定；0-解绑</param>
        /// <returns></returns>
        public string BindPodAndShelf(string scenarioCode, string shlefCode, string point, string bind)
        {
            try
            {
                BasicConfigInfo configInfo = ManageStorage.Instance.SelectBasicConfigInfo(scenarioCode);
                string AGVreqCode = MethodHelper.Instance.GetUUID();
                AGVRequestEntity request = new AGVRequestEntity();
                request.reqCode = MethodHelper.Instance.GetUUID();        //必填
                request.reqTime = DateTime.Now.ToString("yyyy-MM-dd HH: mm:ss");
                request.clientCode = GlobalInfo.APPName;
                request.podCode = shlefCode;     //必填
                request.positionCode = point;    //必填
                request.indBind = bind;          //必填
                AGVResEntity res = RcsDao.Instance.BindPodAndBerth(request, configInfo.RCSServer.Trim());
                if (res.Code == "0")
                    return "成功";
                else
                    return res.message;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"货架与位置绑定/解绑 任务下发异常,消息:{ex.Message}！");
                return $"货架与位置绑定/解绑失败,异常:{ex.Message}";
            }
        }

        /// <summary>
        /// 获取地图信息,初始化增加点位
        /// </summary>
        /// <param name="scenarioCode">场景</param>
        /// <param name="mapShortName">地图简称</param>
        /// <param name="dataTyp">地图元素类型</param>
        /// <returns></returns>
        public string SyncRCSMapDatas(string scenarioCode, string mapShortName, string dataTyp)
        {
            try
            {
                string AGVreqCode = MethodHelper.Instance.GetUUID();
                AGVRequestEntity request = new AGVRequestEntity()
                {
                    reqCode = AGVreqCode,
                    reqTime = DateTime.Now.ToString("yyyy-MM-dd HH: mm:ss"),
                    clientCode = GlobalInfo.APPName,
                    mapShortName = mapShortName,
                    dataTyp = dataTyp
                };
                BasicConfigInfo configInfo = ManageStorage.Instance.SelectBasicConfigInfo(scenarioCode);
                AGVMapResEntity resData = RcsDao.Instance.SyncMapDatas(request, configInfo?.RCSServer.Trim());
                if (resData != null && resData.code == "0") //任务单生成成功
                {
                    string res = "";
                    //批量增加点位
                    foreach (AGVMapEntity item in resData.data)
                    {
                        if (item.userCallCode.Contains(scenarioCode))
                        {
                            //判断障碍物,点位状态设置禁用,为空设置为禁用状态,
                            int state = string.IsNullOrEmpty(item.dataTyp) ? 3 : 1;
                            if (item.dataTyp == "1")
                            {
                                StorageCoordinateInfo info = ManageStorage.Instance.SelectCoordinateInfo(item.userCallCode);
                                if (info != null || string.IsNullOrEmpty(info.LocationCode))
                                {
                                    res = ManageStorage.Instance.AddCoordinateInfo(item.userCallCode, item.userCallCode, scenarioCode, null, null, null, false, item.cooX, item.cooY, item.dataTyp, 1);
                                }
                            }
                        }
                    }
                    return "成功";
                }
                else if (resData != null && resData.code != "0")
                {
                    LoggerHelper.Error($"获取地图信息失败，任务{AGVreqCode}，RCS返回信息: Code:{resData.code},消息:{resData.message}！");
                    return resData.message;
                }
                else
                {
                    LoggerHelper.Error($"获取地图信息失败，任务{AGVreqCode}，RCS返回信息: Code:{resData.code},消息:{resData.message}！");
                    return "失败";
                }

            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"获取地图信息,初始化增加点位 流程处理异常:{ex.Message}！");
                return $"获取地图信息,初始化增加点位异常:{ex.Message}";
            }
        }


    }
}