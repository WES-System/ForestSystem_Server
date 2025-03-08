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
    public class AGVExternalService
    {
        public static AGVExternalService Instance = new AGVExternalService();

        #region LCM接口流程
        /// <summary>
        /// LCM工单入库搬运（线尾-库区）任务队列 √
        /// </summary>
        /// <param name="taskID">IT任务单号</param>
        /// <param name="taskType">任务类型</param>
        /// <param name="workStation">工作台</param>
        /// <param name="plant">厂别</param>
        /// <param name="data">其他信息</param>
        /// <param name="systemCall"></param>
        /// <returns></returns>
        public string LCMInCarry(string taskID, TaskType taskType, CommandType commandType, string workStation, string plant, object data, string systemCall)
        {
            try
            {
                string endArea = "";
                string StartPoint = "";
                LoggerHelper.Info($"LCM工单入库搬运 0.接收数据:taskID-{taskID}！");
                if (string.IsNullOrEmpty(data.ToString()))
                {
                    LoggerHelper.Warn($"LCM工单入库搬运 Data内容格式不正确，内容为{data.ToString()}");
                    return $"Data内容为空，信息不符合要求";
                }
                LCMInCarryEntity entity = JsonConvert.DeserializeObject<LCMInCarryEntity>(data.ToString());
                if (entity == null)
                {
                    LoggerHelper.Warn($"LCM工单入库搬运 Data内容格式不正确，内容为{data.ToString()}");
                    return $"Data内容格式不正确，内容为{data.ToString()}";
                }
                //获得任务类型的描述，用此作为记录，以及查询AGV模板
                int value = taskType.GetEnumValue();
                string taskTypeDes = MethodHelper.GetEnumKey(typeof(TaskType), value);
                if (taskTypeDes.Contains("未知"))
                { taskTypeDes = MethodHelper.GetEnumDes(taskType); }
                //1.查询模板，根据模板拉库区，再寻找库区空闲点位
                AGVTemplateInfo aGVTemplate = ManageAGV.Instance.SelectAGVTemplatInfo(taskTypeDes);
                if (aGVTemplate == null) { endArea = "LCM库区"; }
                else { endArea = aGVTemplate.EndArea; }
                LoggerHelper.Info($"LCM工单入库搬运 1.查询模板{taskTypeDes}-信息:{JsonConvert.SerializeObject(aGVTemplate)}！");

                //2.查找货架位置，判断搬运起始点位
                CarrierInfo carrier = ManageStorage.Instance.SelectCarrierInfo(entity.ShelfCode);
                if (carrier == null || string.IsNullOrEmpty(carrier.MapPointCode))
                {
                    LoggerHelper.Warn($"LCM工单入库搬运（线尾-库区）未找到货架{entity.ShelfCode}信息");
                    WorkStationInfo workStationInfo = ManageStorage.Instance.SelectWorkSationInfo(entity.Line);
                    if (workStationInfo == null || string.IsNullOrEmpty(workStationInfo.MainPointCode))
                    {
                        LoggerHelper.Warn($"LCM工单入库搬运（线尾-库区）未找到线别工作台{entity.Line}信息");
                        return $"LCM工单入库未找到货架{entity.ShelfCode}位置信息-线别{entity.Line}";
                    }
                    StartPoint = workStationInfo.MainPointCode;
                }
                else { StartPoint = carrier?.MapPointCode; }

                //3,查找区域空闲点位，终点
                StorageCoordinateInfo coordinateInfo = ManageStorage.Instance.SelectCoordinateInfo(aGVTemplate.ScenarioCode, endArea, plant, 1);
                if (coordinateInfo == null)
                {
                    LoggerHelper.Warn($"LCM工单入库搬运（线尾-库区）寻找{aGVTemplate.ScenarioCode}场景-{endArea}区域-{plant}厂别，空闲点位 为空！");
                    return $"LCM工单入库 未找到空闲点位！";
                }

                //4.记录IT任务单,存入队列
                int addRes = ManageOrder.Instance.AddJobOrderInfo(taskID, aGVTemplate.ScenarioCode, systemCall, taskType.ToString(), entity.Line, null, plant, 0, new string[] { entity.ShelfCode }, "N");
                if (addRes != 0)
                {
                    if (addRes == 2) { return $"任务{taskID}已存在！需要保持唯一"; }
                    else { return $"记录任务{taskID}存在异常！需要检查森林系统数据库"; }
                }

                LoggerHelper.Info($"LCM工单入库搬运 2.It任务:{taskID} 数据存储完成！起始点:{StartPoint}-终点:{coordinateInfo.LocationCode}！");
                //5.处理货架方向
                string ShelfDir = "0";
                BasicConfigInfo basicConfig = ManageStorage.Instance.SelectBasicConfigInfo("LCM");
                if (basicConfig != null && !string.IsNullOrEmpty(basicConfig.StoreDir))
                {
                    ShelfDir = basicConfig.StoreDir;
                }
                string AGVreqCode = MethodHelper.Instance.GetUUID();
                string[] runpath = new string[] { StartPoint, coordinateInfo.LocationCode };
                //6.记录AGV任务信息,IT任务-AGV任务关联表
                ManageOrder.Instance.AddOrdersTable(AGVreqCode, taskID);
                ManageOrder.Instance.AddAGVOrderInfo(AGVreqCode, aGVTemplate.ScenarioCode, taskID, aGVTemplate.TaskName, aGVTemplate.TaskType, plant, entity.ShelfCode, ShelfDir,
                runpath, 0, null, aGVTemplate.Priority, "0", commandType.ToString(), 3);
                //修改目标点位为任务状态
                ManageStorage.Instance.ChangeCoordinateInfo(coordinateInfo.LocationCode, coordinateInfo.ScenarioCode, null, 2, true);
                ////线尾工作台排队数量减一
                //ManageStorage.Instance.ChangeWorkSationInfo(entity.Line, aGVTemplate.ScenarioCode, -1);
                //修改货架厂别以及 非空货架
                ManageStorage.Instance.ChangeCarrierInfo(entity.ShelfCode, null, plant, false, true);
                LoggerHelper.Info($"LCM工单入库搬运 3.AGV任务:{AGVreqCode} 数据存储完成！");

                return "成功";
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"LCM工单入库搬运（线尾-库区）API接口流程处理异常:{ex.Message}！");
                return $"任务流程处理异常:{ex.Message}";
            }
        }
        /// <summary>
        /// LCM货架出库搬运（库区-工作台-库区）
        /// </summary>
        /// <returns></returns>
        public string LCMOutCarry(string taskID, TaskType taskType, CommandType commandType, string workStation, string plant, object data, string systemCall)
        {
            try
            {
                LoggerHelper.Info($"LCM货架出库搬运 0.接收数据:taskID-{taskID}！");
                if (string.IsNullOrEmpty(data.ToString()))
                {
                    LoggerHelper.Warn($"LCM货架出库搬运 Data内容格式不正确，内容为{data.ToString()}");
                    return $"Data内容为空，信息不符合要求";
                }
                List<LCMOutCarryEntity> entity = JsonConvert.DeserializeObject<List<LCMOutCarryEntity>>(data.ToString());
                if (entity == null)
                {
                    LoggerHelper.Warn($"LCM货架出库搬运 Data内容格式不正确，内容为{data.ToString()}");
                    return $"Data内容格式不正确，内容为{data.ToString()}";
                }
                List<string> shelevs = new List<string>();
                //获得任务类型的描述，用此作为记录，以及查询AGV模板
                int value = taskType.GetEnumValue();
                string taskTypeDes = MethodHelper.GetEnumKey(typeof(TaskType), value);
                if (taskTypeDes.Contains("未知"))
                { taskTypeDes = MethodHelper.GetEnumDes(taskType); }
                //1.查询模板，根据模板拉区域信息，再寻找区域点位
                AGVTemplateInfo aGVTemplate = ManageAGV.Instance.SelectAGVTemplatInfo(taskTypeDes);
                LoggerHelper.Info($"LCM货架出库搬运 1.查询模板-{taskTypeDes}-信息：{JsonConvert.SerializeObject(aGVTemplate)}！");
                if (aGVTemplate == null)
                {
                    LoggerHelper.Warn($"LCM{taskTypeDes}未找到对应AGV模板信息，货架出库搬运（库区-工作台-库区）");
                    return $"LCM{taskTypeDes}未找到对应AGV模板信息";
                }
                if (string.IsNullOrEmpty(aGVTemplate.SecendTaskType) || string.IsNullOrEmpty(aGVTemplate.ThreeTaskType))
                {
                    LoggerHelper.Warn($"LCM{taskTypeDes}对应AGV模板信息 不存在第二段/第三段RCS任务模板，需要检查配置！");
                    return $"LCM{taskTypeDes}对应AGV模板信息 不存在第二段/第三段RCS任务模板，需要检查配置！";
                }
                //2.查找工作台点位,判断工作点位
                WorkStationInfo WorkStationInfo = ManageStorage.Instance.SelectWorkSationInfo(workStation);
                LoggerHelper.Info($"LCM货架出库搬运 2.查询工作台-{workStation}-信息：{JsonConvert.SerializeObject(WorkStationInfo)}-Next：判断货架是否都存在！");
                if (WorkStationInfo == null || string.IsNullOrEmpty(WorkStationInfo.WorkStationCode))
                {
                    LoggerHelper.Warn($"LCM货架出库搬运（库区-工作台-库区）未找到工作台{workStation}信息");
                    return $"LCM出库未找到工作台{workStation}信息";
                }

                //3.判断工作台点位是否符合 与 货架是否都存在
                foreach (LCMOutCarryEntity shelev in entity)
                {
                    if (string.IsNullOrEmpty(WorkStationInfo.MainPointCode)) return $"工作台{workStation} 主点位未设置";

                    CarrierInfo carrier = ManageStorage.Instance.SelectCarrierInfo(shelev.ShelfCode);
                    if (carrier == null || carrier.CarrierCode == null || carrier.MapPointCode == null)
                    {
                        LoggerHelper.Warn($"LCM货架出库搬运（库区-工作台-库区）未找到货架{shelev.ShelfCode}信息");
                        return $"LCM出库未找到货架{shelev.ShelfCode}信息";
                    }
                    shelevs.Add(shelev.ShelfCode);
                    LoggerHelper.Info($"LCM货架出库搬运 3.1货架{shelev.ShelfCode}存在-位于{carrier.MapPointCode}！");
                    System.Threading.Thread.Sleep(10);
                }
                LoggerHelper.Info($"LCM货架出库搬运 3.判断货架数量-{entity.Count}-都存在！Next:存储IT任务！");
                //4.新增IT任务信息，加入任务队列
                string[] Shelevs = shelevs.ToArray();
                int addRes = ManageOrder.Instance.AddJobOrderInfo(taskID, aGVTemplate.ScenarioCode, systemCall, taskType.ToString(), workStation, null, plant, 0, Shelevs, "N");
                if (addRes != 0)
                {
                    if (addRes == 2) { return $"任务{taskID}已存在！需要保持唯一"; }
                    else { return $"记录任务{taskID}存在异常！需要检查森林系统数据库"; }
                }
                LoggerHelper.Info($"LCM货架出库搬运 4.新增IT任务-{taskID}：成功！Next：根据货架下发AGV任务！");
                BasicConfigInfo configInfo = ManageStorage.Instance.SelectBasicConfigInfo(aGVTemplate.ScenarioCode);
                string ShelfDir = string.IsNullOrEmpty(configInfo?.StoreDir) ? "0" : configInfo?.StoreDir;
                //5.根据货架下发任务
                foreach (LCMOutCarryEntity shelev in entity)
                {
                    //5.1查找货架
                    List<PositionCodePath> positionCodePaths = new List<PositionCodePath>() { };
                    CarrierInfo carrier = ManageStorage.Instance.SelectCarrierInfo(shelev.ShelfCode);
                    LoggerHelper.Info($"LCM货架出库搬运 5.1.查找货架{shelev.ShelfCode}，货架有{shelev.ShelfDir.Length}面任务;货架信息={JsonConvert.SerializeObject(carrier)}");
                    if (shelev.ShelfDir.Length < 0 || carrier == null || carrier.MapPointCode == null)
                    {
                        LoggerHelper.Warn($"LCM货架出库搬运 5.1.查找货架{shelev.ShelfCode}，货架有{shelev.ShelfDir.Length}面任务,异常！");
                        continue;
                        //TODO:没有货架异常处理
                    }
                    //5.2.根据货架涉及到的面，选择不同RCS任务模板,下发点位不一样
                    List<string> runpathlist = new List<string>();
                    if (shelev.ShelfDir.Length == 1)//不旋转货架
                    {
                        runpathlist.Add(carrier.MapPointCode);
                        runpathlist.Add(WorkStationInfo.MainPointCode);
                        runpathlist.Add(carrier.MapPointCode);
                        if (shelev.ShelfDir[0].Contains("1"))
                        {
                            ShelfDir = string.IsNullOrEmpty(configInfo?.StoreDir) ? "0" : configInfo?.StoreDir;
                        }
                        else
                        {
                            int Dir = string.IsNullOrEmpty(configInfo?.StoreDir) ? 180 : 180 - Convert.ToInt32(configInfo?.StoreDir);
                            if (Dir > 180) { Dir = Dir - 180; }
                            ShelfDir = Dir.ToString();
                        }
                    }
                    else if (shelev.ShelfDir.Length > 1) //需要旋转
                    {
                        runpathlist.Add(carrier.MapPointCode);
                        runpathlist.Add(WorkStationInfo.MainPointCode);
                        runpathlist.Add(WorkStationInfo.MainPointCode);
                        runpathlist.Add(carrier.MapPointCode);
                        ShelfDir = string.IsNullOrEmpty(configInfo?.StoreDir) ? "0" : configInfo?.StoreDir;
                    }
                    string[] runPath = runpathlist.ToArray();
                    string AGVreqCode = MethodHelper.Instance.GetUUID();
                    //5.3.IT任务AGV任务关联表，AGV任务信息写入数据库
                    ManageOrder.Instance.AddOrdersTable(AGVreqCode, taskID);
                    ManageOrder.Instance.AddAGVOrderInfo(AGVreqCode, aGVTemplate.ScenarioCode, taskID, aGVTemplate.TaskName, aGVTemplate.TaskType, plant, shelev.ShelfCode, AlgorithmHelper.Instance.GetShelfDir(WorkStationInfo.Direction, ShelfDir), runPath, 0, null, aGVTemplate.Priority, "0", commandType.ToString(), 3);

                    LoggerHelper.Info($"LCM货架出库搬运 5.2.新增AGV任务-{AGVreqCode}：成功！RCS任务模板-{ aGVTemplate.TaskType}，货架-{shelev.ShelfCode}！");
                    Thread.Sleep(10);
                }

                LoggerHelper.Info($"LCM货架出库搬运 任务流程完成！");
                return "成功";
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"LCM货架出库搬运（库区-工作台-库区）API接口流程处理异常:{ex.Message}！");

                return $"任务流程处理异常:{ex.Message}";
            }
        }
        /// <summary>
        /// LCM出库继续任务（旋转）
        /// </summary>
        /// <returns></returns>
        public string LCMContinueTask_Revolve(string taskID, TaskType taskType, CommandType commandType, string workStation, string plant, object data, string systemCall)
        {
            try
            {
                LoggerHelper.Info($"LCM出库继续任务（旋转） 0.接收数据:taskID-{taskID}！");
                if (string.IsNullOrEmpty(taskID))
                {
                    return $"TaskID内容为空，信息不符合要求";
                }
                if (string.IsNullOrEmpty(data.ToString()))
                {
                    LoggerHelper.Warn($"LCM出库继续任务（旋转） Data内容格式不正确，内容为{data.ToString()}");
                    return $"Data内容为空，信息不符合要求";
                }
                LCMContinueTaskEntity entity = JsonConvert.DeserializeObject<LCMContinueTaskEntity>(data.ToString());
                if (entity == null)
                {
                    LoggerHelper.Warn($"LCM出库继续任务（旋转） Data内容格式不正确，内容为{data.ToString()}");
                    return $"Data内容格式不正确，内容为{data.ToString()}";
                }
                //获得任务类型的描述，用此作为记录，以及查询AGV模板
                int value = taskType.GetEnumValue();
                string taskTypeDes = MethodHelper.GetEnumKey(typeof(TaskType), value);
                if (taskTypeDes.Contains("未知"))
                { taskTypeDes = MethodHelper.GetEnumDes(taskType); }
                //1.查询模板，根据模板拉区域信息，再寻找区域点位
                AGVTemplateInfo aGVTemplate = ManageAGV.Instance.SelectAGVTemplatInfo(taskTypeDes);
                LoggerHelper.Info($"LCM{taskTypeDes}-继续任务（旋转） 查询模板-{taskTypeDes}-信息：{JsonConvert.SerializeObject(aGVTemplate)}！");
                if (aGVTemplate == null)
                {
                    LoggerHelper.Warn($"LCM{taskTypeDes}-继续任务（旋转） 未找到对应AGV模板信息，货架出库搬运（库区-工作台-库区）");
                    return $"LCM{taskTypeDes}继续任务（旋转） 未找到对应AGV模板信息";
                }
                if (string.IsNullOrEmpty(aGVTemplate.SecendTaskType) || string.IsNullOrEmpty(aGVTemplate.ThreeTaskType))
                {
                    LoggerHelper.Warn($"LCM{taskTypeDes}-继续任务（旋转）对应AGV模板信息 不存在第二段/第三段RCS任务模板，需要检查配置！");
                    return $"LCM{taskTypeDes}对应AGV模板信息 不存在第二段/第三段RCS任务模板，需要检查配置！";
                }

                //0.根据IT的任务单号，获取AGV的任务单号列表
                List<OrdersTable> Orders = ManageOrder.Instance.SelectOrdersTable(null, taskID);
                LoggerHelper.Info($"LCM{taskTypeDes}-继续任务（旋转） IT任务{taskID}中，AGV任务数量-{Orders.Count}！");
                if (Orders == null || Orders.Count < 0)
                {
                    LoggerHelper.Warn($"LCM{taskTypeDes}-继续任务（旋转）不存在任务{taskID}！");
                    return $"货架{entity.ShelfCode}（旋转）不存在任务{taskID}！";
                }
                //1.按照IT任务单号-货架查找未完成的AGV任务
                AGVOrderInfo aGVOrder = ManageOrder.Instance.SelectAGVOrderInfo(Orders, entity.ShelfCode, 2);
                LoggerHelper.Info($"LCM{taskTypeDes}-继续任务（旋转） 拿到AGV任务:TaskCode-{aGVOrder?.TaskCode}-{aGVOrder?.TemplateCode}-任务执行AGV{aGVOrder?.AGVCode}-任务路径{aGVOrder.PositionCodePath?.Length}-任务是否旋转:{aGVOrder?.IsRevolve}！");
                if (aGVOrder == null)
                {
                    LoggerHelper.Warn($"LCM{taskTypeDes}-继续任务（旋转） 未找到货架{entity.ShelfCode}的AGV任务信息！");
                    return $"LCM（旋转）未找到货架{entity.ShelfCode}的AGV任务信息";
                }
                if (string.IsNullOrEmpty(aGVOrder.AGVCode))
                {
                    LoggerHelper.Warn($"LCM{taskTypeDes}-继续任务（旋转） 未找到AGV任务({aGVOrder.TaskCode})的使用AGV编号：{aGVOrder.AGVCode}！");
                    return $"LCM{taskTypeDes}继续任务（旋转）继续AGV任务({aGVOrder.TaskCode})失败！任务使用AGV编号为空";
                }
                if (aGVOrder.PositionCodePath == null || aGVOrder.PositionCodePath.Length < 4)
                {
                    LoggerHelper.Warn($"LCM{taskTypeDes}-继续任务（旋转） AGV任务({aGVOrder.TaskCode})非旋转任务！任务点位数-{aGVOrder.PositionCodePath?.Length}");
                    return $"LCM{taskTypeDes}继续任务（旋转）AGV任务({aGVOrder.TaskCode})非旋转任务！";
                }
                if (aGVOrder.IsRevolve) { return "成功"; }
                CarrierInfo carrier = ManageStorage.Instance.SelectCarrierInfo(aGVOrder.CtnrCode);
                if (carrier == null) { return $"任务货架{aGVOrder.CtnrCode}未查询到！异常"; }
                BasicConfigInfo configInfo = ManageStorage.Instance.SelectBasicConfigInfo(aGVTemplate.ScenarioCode);
                string ShelfDir = string.IsNullOrEmpty(aGVOrder?.PodDir) ? carrier?.CarrierDir : aGVOrder?.PodDir;
                if (ShelfDir == "180") ShelfDir = "0";
                else if (ShelfDir == "0") ShelfDir = "180";
                else if (ShelfDir == "90") ShelfDir = "-90";
                else if (ShelfDir == "-90") ShelfDir = "90";

                //2.准备继续任务数据
                AGVRequestEntity request = new AGVRequestEntity();
                string AGVreqCode = MethodHelper.Instance.GetUUID();
                List<PositionCodePath> positionCodePaths = new List<PositionCodePath>();
                positionCodePaths.Insert(0, new PositionCodePath { positionCode = aGVOrder.PositionCodePath[1], type = "00" });
                positionCodePaths.Insert(1, new PositionCodePath { positionCode = aGVOrder.PositionCodePath[2], type = "00" });
                Random random = new Random();
                int re = random.Next(0, 100);
                request.reqCode = aGVOrder.TaskCode + "_" + re;
                request.reqTime = DateTime.Now.ToString("yyyy-MM-dd HH: mm:ss");
                request.taskCode = aGVOrder.TaskCode + "_" + re;
                request.clientCode = GlobalInfo.APPName;
                request.taskTyp = aGVTemplate.SecendTaskType;
                request.taskMode = "0";
                request.positionCodePath = positionCodePaths;
                request.podCode = aGVOrder.CtnrCode;
                request.agvCode = aGVOrder.AGVCode;
                request.podDir = ShelfDir;
                request.priority = aGVOrder.Priority;

                //3.修改当前AGV任务状态信息 旋转(任务二开始)
                ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "4", commandType.ToString(), 2);
                //4.继续AGV任务(旋转·回库·点位)
                AGVResEntity resData = RcsDao.Instance.GenAgvSchedulingTask(request, configInfo.RCSServer.Trim());
                if (resData == null || resData.Code != "0") //任务单生成失败
                {
                    LoggerHelper.Error($"LCM{taskTypeDes}-继续任务（旋转） 任务下发失败，继续的任务号:{aGVOrder.TaskCode},reqCode:{AGVreqCode}，RCS返回信息: Code:{resData.Code},消息:{resData.message}！");
                    //TODO:任务下发不成功 异常处理
                    return $"LCM{taskTypeDes}任务下发AGV任务失败！RCS返回Code：{resData.Code},Msg:{resData.message}";
                }
                ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, true);
                ManageStorage.Instance.ChangeCarrierInfo(aGVOrder.CtnrCode, request.positionCodePath[0].positionCode, ShelfDir, null, null, 2);
                LoggerHelper.Info($"LCM{taskTypeDes}-继续任务（旋转） 任务{taskID}下发完成-请求:{request.reqCode}!");
                return "成功";

            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"LCM出库-继续任务（旋转） API接口流程处理异常:{ex.Message}！");
                return $"任务流程处理异常:{ex.Message}";
            }
        }
        /// <summary>
        /// LCM出库继续任务（回库）
        /// </summary>
        /// <returns></returns>
        public string LCMContinueTask_Back(string taskID, TaskType taskType, CommandType commandType, string workStation, string plant, object data, string systemCall)
        {
            try
            {
                LoggerHelper.Info($"LCM出库继续任务（回库） 0.接收数据:taskID-{taskID}！");
                if (string.IsNullOrEmpty(taskID))
                {
                    return $"TaskID内容为空，信息不符合要求";
                }
                if (string.IsNullOrEmpty(data.ToString()))
                {
                    LoggerHelper.Warn($"LCM出库继续任务（回库） Data内容格式不正确，内容为{data.ToString()}");
                    return $"Data内容为空，信息不符合要求";
                }
                LCMContinueTaskEntity entity = JsonConvert.DeserializeObject<LCMContinueTaskEntity>(data.ToString());
                if (entity == null)
                {
                    LoggerHelper.Warn($"LCM出库继续任务（回库） Data内容格式不正确，内容为{data.ToString()}");
                    return $"Data内容格式不正确，内容为{data.ToString()}";
                }
                //获得任务类型的描述，用此作为记录，以及查询AGV模板
                int value = taskType.GetEnumValue();
                string taskTypeDes = MethodHelper.GetEnumKey(typeof(TaskType), value);
                if (taskTypeDes.Contains("未知"))
                { taskTypeDes = MethodHelper.GetEnumDes(taskType); }
                //1.查询模板，根据模板拉区域信息，再寻找区域点位
                AGVTemplateInfo aGVTemplate = ManageAGV.Instance.SelectAGVTemplatInfo(taskTypeDes);
                LoggerHelper.Info($"LCM{taskTypeDes}-继续任务（回库） 查询模板-{taskTypeDes}-信息：{JsonConvert.SerializeObject(aGVTemplate)}！");
                if (aGVTemplate == null)
                {
                    LoggerHelper.Warn($"LCM{taskTypeDes}-继续任务（回库） 未找到对应AGV模板信息，货架出库搬运（库区-工作台-库区）");
                    return $"LCM{taskTypeDes}继续任务（回库） 未找到对应AGV模板信息";
                }
                if (string.IsNullOrEmpty(aGVTemplate.SecendTaskType) || string.IsNullOrEmpty(aGVTemplate.ThreeTaskType))
                {
                    LoggerHelper.Warn($"LCM{taskTypeDes}-继续任务（回库）对应AGV模板信息 不存在第二段/第三段RCS任务模板，需要检查配置！");
                    return $"LCM{taskTypeDes}对应AGV模板信息 不存在第二段/第三段RCS任务模板，需要检查配置！";
                }
                BasicConfigInfo configInfo = ManageStorage.Instance.SelectBasicConfigInfo(aGVTemplate.ScenarioCode);
                string ShelfDir = string.IsNullOrEmpty(configInfo?.StoreDir) ? "0" : configInfo?.StoreDir;

                //0.根据IT的任务单号，获取AGV的任务单号列表
                List<OrdersTable> Orders = ManageOrder.Instance.SelectOrdersTable(null, taskID);
                LoggerHelper.Info($"LCM{taskTypeDes}-继续任务（回库）IT任务{taskID}中，AGV任务数量-{Orders.Count}！");
                if (Orders == null || Orders.Count < 0)
                {
                    LoggerHelper.Warn($"LCM{taskTypeDes}-继续任务（回库）不存在任务{taskID}！");
                    return $"货架{entity.ShelfCode}（回库）不存在任务{taskID}！";
                }
                //1.按照IT任务单号-货架查找未完成的AGV任务
                AGVOrderInfo aGVOrder = ManageOrder.Instance.SelectAGVOrderInfo(Orders, entity.ShelfCode, 2);
                LoggerHelper.Info($"LCM{taskTypeDes}-继续任务（回库） 拿到AGV任务:TaskCode-{aGVOrder?.TaskCode}-森林系统模板：{aGVOrder?.TemplateCode}！");
                if (aGVOrder == null || string.IsNullOrEmpty(aGVOrder.TaskCode))
                {
                    LoggerHelper.Warn($"LCM{taskTypeDes}-继续任务（回库） 未找到货架{entity.ShelfCode}的AGV任务信息！");
                    return $"LCM（回库）未找到货架{entity.ShelfCode}的AGV任务信息";
                }
                if (string.IsNullOrEmpty(aGVOrder.AGVCode))
                {
                    LoggerHelper.Warn($"LCM{taskTypeDes}-继续任务（回库） 未找到AGV任务({aGVOrder.TaskCode})的使用AGV编号：{aGVOrder.AGVCode}！");
                    return $"LCM{taskTypeDes}继续任务（旋转）继续AGV任务({aGVOrder.TaskCode})失败！任务使用AGV编号为缺失";
                }
                if (aGVOrder.PositionCodePath == null || aGVOrder.PositionCodePath.Length < 2)
                {
                    LoggerHelper.Warn($"LCM{taskTypeDes}-继续任务（回库） AGV任务({aGVOrder.TaskCode})任务路径点缺失！");
                    return $"LCM{taskTypeDes}继续任务（回库）AGV任务({aGVOrder.TaskCode})任务路径点缺失！";
                }

                //2.寻找库区空闲点位
                StorageCoordinateInfo coordinateInfo = ManageStorage.Instance.SelectCoordinateInfo(aGVOrder.PositionCodePath[aGVOrder.PositionCodePath.Length - 1]);
                if (coordinateInfo == null || coordinateInfo?.State != 1)
                {
                    coordinateInfo = ManageStorage.Instance.SelectCoordinateInfo(aGVTemplate?.ScenarioCode, aGVTemplate?.EndArea, plant, 1);
                    if (coordinateInfo == null || string.IsNullOrEmpty(coordinateInfo?.LocationCode))
                    {
                        //TODO:没有空闲点位异常处理
                        LoggerHelper.Warn($"LCM{taskTypeDes}-继续任务（回库）异常处理-未找到空闲点位{aGVTemplate?.ScenarioCode}-{aGVTemplate?.EndArea}-{plant}！");
                        return $"LCM{taskTypeDes}继续任务（回库）未找到空闲点位";
                    }
                }
                //3.准备继续任务数据
                AGVRequestEntity request = new AGVRequestEntity();
                string AGVreqCode = MethodHelper.Instance.GetUUID();
                List<PositionCodePath> positionCodePaths = new List<PositionCodePath>();
                positionCodePaths.Insert(0, new PositionCodePath { positionCode = aGVOrder.PositionCodePath[aGVOrder.PositionCodePath.Length - 2], type = "00" });
                positionCodePaths.Insert(1, new PositionCodePath { positionCode = coordinateInfo.LocationCode, type = "00" });
                Random random = new Random();
                int re = random.Next(0, 100);
                request.reqCode = aGVOrder.TaskCode + "_" + re;
                request.reqTime = DateTime.Now.ToString("yyyy-MM-dd HH: mm:ss");
                request.taskCode = aGVOrder.TaskCode + "_" + re;
                request.clientCode = GlobalInfo.APPName;
                request.taskTyp = aGVTemplate.ThreeTaskType;
                request.taskMode = "0";
                request.positionCodePath = positionCodePaths;
                request.podCode = aGVOrder.CtnrCode;
                request.agvCode = aGVOrder.AGVCode;
                request.podDir = ShelfDir;
                request.priority = aGVOrder.Priority;

                //3.继续AGV任务(旋转·回库·点位)
                AGVResEntity resData = RcsDao.Instance.GenAgvSchedulingTask(request, configInfo.RCSServer.Trim());
                if (resData != null && resData.Code == "0") //任务单生成成功
                {

                    LoggerHelper.Info($"LCM{taskTypeDes}-继续任务（回库） 任务下发成功，继续的任务号:{aGVOrder.TaskCode},点位数:{aGVOrder.PositionCodePath.Length}！");
                    string[] runpath = aGVOrder.PositionCodePath;
                    runpath[runpath.Length - 1] = positionCodePaths[positionCodePaths.Count - 1]?.positionCode;
                    //修改当前AGV任务状态 (任务三开始)
                    if (runpath.Length == 4)
                    { ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "7", commandType.ToString(), 2, runpath); }
                    else { ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "4", commandType.ToString(), 2, runpath); }

                    //修改回库点位,状态任务
                    ManageStorage.Instance.ChangeCoordinateInfo(coordinateInfo.LocationCode, coordinateInfo.ScenarioCode, coordinateInfo.StorageCode, 2, true);
                    //修改货架厂别以及空是否空货架
                    ManageStorage.Instance.ChangeCarrierInfo(aGVOrder.CtnrCode, null, plant, entity.Empty, true);
                    ManageStorage.Instance.ChangeCarrierInfo(aGVOrder.CtnrCode, request.positionCodePath[0].positionCode, ShelfDir, null, null, 2);
                    //工作台排队数量减一
                    ManageStorage.Instance.ChangeWorkSationInfo(workStation, aGVTemplate.ScenarioCode, -1);
                }
                else
                {
                    LoggerHelper.Error($"LCM{taskTypeDes}-继续任务（回库） 任务下发失败，继续的任务号:{aGVOrder.TaskCode},reqCode:{AGVreqCode}，RCS返回信息: Code:{resData.Code},消息:{resData.message}！");
                    //TODO:任务下发不成功 异常处理
                    return $"LCM回库任务下发AGV任务失败！RCS返回Code：{resData.Code}";
                }
                LoggerHelper.Info($"LCM{taskTypeDes}-继续任务（回库） 任务{taskID}下发完成-请求:{request.reqCode}!");
                return "成功";
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"LCM出库继续任务（回库） API接口流程处理异常:{ex.Message}！");
                return $"任务流程处理异常:{ex.Message}";
            }
        }
        /// <summary>
        /// LCM理货任务搬运
        /// </summary>
        /// <returns></returns>
        public string LCMTally(string taskID, TaskType taskType, CommandType commandType, string workStation, string plant, object data, string systemCall)
        {
            try
            {
                LoggerHelper.Info($"LCM理货任务 0.接收数据:taskID-{taskID}！");
                if (string.IsNullOrEmpty(data.ToString()))
                {
                    LoggerHelper.Warn($"LCM理货任务 Data内容格式不正确，内容为{data.ToString()}");
                    return $"Data内容为空，信息不符合要求";
                }
                LCMTallyEntity entity = JsonConvert.DeserializeObject<LCMTallyEntity>(data.ToString());
                if (entity == null)
                {
                    LoggerHelper.Warn($"LCM理货任务 Data内容格式不正确，内容为{data.ToString()}");
                    return $"Data内容格式不正确，内容为{data.ToString()}";
                }
                //获得任务类型的描述，用此作为记录，以及查询AGV模板
                int value = taskType.GetEnumValue();
                string taskTypeDes = MethodHelper.GetEnumKey(typeof(TaskType), value);
                if (taskTypeDes.Contains("未知"))
                { taskTypeDes = MethodHelper.GetEnumDes(taskType); }
                //1.查询模板
                AGVTemplateInfo aGVTemplate = ManageAGV.Instance.SelectAGVTemplatInfo(taskTypeDes);
                LoggerHelper.Info($"LCM理货任务 1.查询AGV模板-{taskTypeDes}-信息：{JsonConvert.SerializeObject(aGVTemplate)},Next：判断货架是否都存在！");
                if (aGVTemplate == null || string.IsNullOrEmpty(aGVTemplate.TaskName))
                {
                    LoggerHelper.Warn($"LCM{taskTypeDes}未找到对应AGV模板信息，货架出库搬运（库区-工作台-库区）");
                    return $"LCM{taskTypeDes}未找到对应AGV模板信息";
                }
                if (string.IsNullOrEmpty(aGVTemplate.SecendTaskType))
                {
                    LoggerHelper.Warn($"LCM理货任务不存在 第二段RCS任务模板，需要检查配置！");
                    return $"LCM理货任务 不存在第二段RCS任务模板，需要检查配置！";
                }
                //2.判断货架是否都存在
                List<string> shelevs = new List<string>();
                CarrierInfo carrier21 = ManageStorage.Instance.SelectCarrierInfo(entity.ToShelfCode);
                if (carrier21 == null || string.IsNullOrEmpty(carrier21?.MapPointCode))
                {
                    LoggerHelper.Warn($"LCM理货任务 未找到母货架{entity.ToShelfCode}信息");
                    return $"LCM理货未找到母货架{entity.ToShelfCode}或在任务中";
                }
                shelevs.Add(carrier21.CarrierCode);
                foreach (string shelev in entity.FromShelfCode)
                {
                    CarrierInfo carrier = ManageStorage.Instance.SelectCarrierInfo(shelev);
                    if (carrier == null || string.IsNullOrEmpty(carrier?.MapPointCode))
                    {
                        LoggerHelper.Warn($"LCM理货任务未找到子货架{shelev}信息");
                        return $"LCM理货未找到子货架{shelev}信息";
                    }
                    shelevs.Add(carrier.CarrierCode);
                    System.Threading.Thread.Sleep(5);
                }
                LoggerHelper.Info($"LCM理货任务 2.判断货架都存在-母货架{entity.ToShelfCode},子货架数{entity.FromShelfCode.Length},Next：查找工作台点位！");
                //3.查找工作台点位
                WorkStationInfo WorkStationInfo = ManageStorage.Instance.SelectWorkSationInfo(workStation);
                LoggerHelper.Info($"LCM理货任务 3.查询工作台-{workStation}-信息：{JsonConvert.SerializeObject(WorkStationInfo)},Next：新增IT任务信息，加入任务队列！");
                if (WorkStationInfo == null)
                {
                    return $"LCM理货 未找到工作台{workStation}信息";
                }
                if (string.IsNullOrEmpty(WorkStationInfo.MainPointCode) || string.IsNullOrEmpty(WorkStationInfo.AwaitPointCode)) //理货条件？理货工作台必须有两个空闲点位
                {
                    return $"LCM理货 工作台{workStation}空闲点位非空闲状态";
                }
                //4.新增IT任务信息，加入任务队列
                string[] Shelevs = shelevs.ToArray();
                int addRes = ManageOrder.Instance.AddJobOrderInfo(taskID, aGVTemplate.ScenarioCode, systemCall, taskType.ToString(), workStation, null, plant, 0, Shelevs, "N");
                if (addRes != 0)
                {
                    if (addRes == 2) { return $"任务{taskID}已存在！需要保持唯一"; }
                    else { return $"记录任务{taskID}存在异常！需要检查森林系统数据库"; }
                }
                LoggerHelper.Info($"LCM理货任务 4.新增IT任务-{taskID}：成功！Next：母货架下发AGV任务！");
                //库区统一存放货架方向，LCM 一面为-90°
                BasicConfigInfo configInfo = ManageStorage.Instance.SelectBasicConfigInfo(aGVTemplate.ScenarioCode);
                string ShelfDir = string.IsNullOrEmpty(configInfo?.StoreDir) ? "0" : configInfo?.StoreDir;

                //5.查找母货架所在位置 AGV任务生成
                CarrierInfo carrier1 = ManageStorage.Instance.SelectCarrierInfo(entity.ToShelfCode);
                int executestate = 3;//AGV任务默认排队
                string AGVreqCode1 = MethodHelper.Instance.GetUUID();
                ManageOrder.Instance.AddOrdersTable(AGVreqCode1, taskID);
                string[] runpath1 = new string[] { carrier1.MapPointCode, WorkStationInfo.MainPointCode, carrier1.MapPointCode };
                ManageOrder.Instance.AddAGVOrderInfo(AGVreqCode1, aGVTemplate?.ScenarioCode, taskID, aGVTemplate?.TaskName, aGVTemplate.TaskType, plant, entity.ToShelfCode, AlgorithmHelper.Instance.GetShelfDir(WorkStationInfo.Direction, ShelfDir)
                    , runpath1, 0, null, aGVTemplate.Priority, "0", commandType.ToString(), executestate, true);

                LoggerHelper.Info($"LCM理货任务 5.母货架任务{AGVreqCode1} 数据存储完成-货架：{entity.ToShelfCode}；处理子货架开始！");
                //6.根据子货架下发任务
                foreach (string shelev in entity.FromShelfCode)
                {
                    Thread.Sleep(10);
                    //6.1查找子货架所在点位
                    List<PositionCodePath> positionCodePaths = new List<PositionCodePath>();
                    CarrierInfo carrier = ManageStorage.Instance.SelectCarrierInfo(shelev);
                    LoggerHelper.Info($"LCM理货任务 6.1 子货架任务处理开始-货架：{shelev}-信息：{JsonConvert.SerializeObject(carrier)}！");
                    if (carrier == null) { }
                    //6.2.创建子货架AGV任务信息
                    string AGVreqCode = MethodHelper.Instance.GetUUID();
                    //6.3 IT任务-AGV任务关联表 新增AGV任务信息
                    ManageOrder.Instance.AddOrdersTable(AGVreqCode, taskID);
                    string[] runpath = new string[] { carrier.MapPointCode, WorkStationInfo.AwaitPointCode, carrier.MapPointCode };
                    ManageOrder.Instance.AddAGVOrderInfo(AGVreqCode, aGVTemplate?.ScenarioCode, taskID, aGVTemplate?.TaskName, aGVTemplate.TaskType, plant, shelev, AlgorithmHelper.Instance.GetShelfDir(WorkStationInfo.Direction, ShelfDir)
                        , runpath, 0, null, aGVTemplate?.Priority, "0", commandType.ToString(), executestate);

                    LoggerHelper.Info($"LCM理货任务 6.2 子货架任务{AGVreqCode} 数据存储完成-货架：{shelev}！");
                }
                LoggerHelper.Info($"LCM理货任务 理货处理完成-IT任务：{taskID}！");
                return "成功";
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"LCM理货任务 API接口流程处理异常:{ex.Message}！");
                return $"任务流程处理异常:{ex.Message}";
            }
        }
        /// <summary>
        /// LCM理货继续任务（回库）
        /// </summary>
        /// <returns></returns>
        public string LCMTally_Back(string taskID, TaskType taskType, CommandType commandType, string workStation, string plant, object data, string systemCall)
        {
            try
            {
                LoggerHelper.Info($"LCM理货继续任务（回库） 0.接收数据:taskID-{taskID}！");
                if (string.IsNullOrEmpty(taskID))
                {
                    return $"TaskID内容为空，信息不符合要求";
                }
                if (string.IsNullOrEmpty(data.ToString()))
                {
                    LoggerHelper.Warn($"LCM理货继续任务（回库） Data内容格式不正确，内容为{data.ToString()}");
                    return $"Data内容为空，信息不符合要求";
                }
                List<LCMContinueTaskEntity> entity = JsonConvert.DeserializeObject<List<LCMContinueTaskEntity>>(data.ToString());
                if (entity == null || entity.Count <= 0)
                {
                    LoggerHelper.Warn($"LCM理货继续任务（回库） Data内容格式不正确，内容为{data.ToString()}");
                    return $"Data内容格式不正确，内容为{data.ToString()}";
                }
                int value = taskType.GetEnumValue();
                string taskTypeDes = MethodHelper.GetEnumKey(typeof(TaskType), value);
                if (taskTypeDes.Contains("未知"))
                { taskTypeDes = MethodHelper.GetEnumDes(taskType); }
                List<LCMContinueTaskEntity> entity1 = entity.Where((x, i) => entity.FindIndex(z => z.ShelfCode == x.ShelfCode) == i).ToList();
                if (entity1 == null || entity1.Count <= 0) entity1 = entity;
                //1.查询模板
                AGVTemplateInfo aGVTemplate = ManageAGV.Instance.SelectAGVTemplatInfo(taskTypeDes);
                LoggerHelper.Info($"LCM理货继续任务（回库） 查询AGV模板-{taskTypeDes}-信息：{JsonConvert.SerializeObject(aGVTemplate)},Next：判断货架是否都存在！");
                if (aGVTemplate == null || string.IsNullOrEmpty(aGVTemplate.TaskName))
                {
                    LoggerHelper.Warn($"LCM{taskTypeDes}-理货继续任务（回库）未找到对应AGV模板信息）");
                    return $"LCM{taskTypeDes}-（回库）未找到对应AGV模板信息";
                }
                if (string.IsNullOrEmpty(aGVTemplate.SecendTaskType))
                {
                    LoggerHelper.Warn($"LCM理货继续任务（回库）不存在第二段RCS任务模板，需要检查配置！");
                    return $"LCM{taskTypeDes}（回库）不存在第二段RCS任务模板，需要检查配置！";
                }
                BasicConfigInfo configInfo = ManageStorage.Instance.SelectBasicConfigInfo(aGVTemplate.ScenarioCode);
                string ShelfDir = string.IsNullOrEmpty(configInfo?.StoreDir) ? "0" : configInfo?.StoreDir;

                //2.根据IT的任务单号，获取AGV的任务单号列表
                List<OrdersTable> Orders = ManageOrder.Instance.SelectOrdersTable(null, taskID);
                LoggerHelper.Info($"LCM理货继续任务（回库） IT任务{taskID}中，AGV任务数量-{Orders?.Count}！回库货架数量{entity?.Count}");
                if (Orders == null || Orders.Count < 0)
                {
                    LoggerHelper.Warn($"LCM理货继续任务（回库）不存在任务{taskID}的相关AGV任务！");
                    return $"LCM理货（理货回库）不存在任务{taskID}的相关AGV任务！";
                }

                foreach (LCMContinueTaskEntity taskEntity in entity1)
                {
                    //3.按照IT任务单号-货架查找未完成的AGV任务
                    AGVOrderInfo aGVOrder = ManageOrder.Instance.SelectAGVOrderInfo(Orders, taskEntity.ShelfCode, 2);
                    if (aGVOrder == null)
                    {
                        LoggerHelper.Warn($"LCM理货继续任务（回库） 未找到货架{taskEntity.ShelfCode}的AGV任务信息！");
                        return $"LCM理货（回库）未找到货架{taskEntity.ShelfCode}的AGV任务信息";
                    }
                    if (string.IsNullOrEmpty(aGVOrder.AGVCode))
                    {
                        LoggerHelper.Warn($"LCM理货继续任务（回库） 未找到AGV任务({aGVOrder.TaskCode})的使用AGV编号：{aGVOrder.AGVCode}！");
                        return $"LCM理货（回库）继续AGV任务({aGVOrder.TaskCode})失败！任务使用AGV编号为空";
                    }
                    if (aGVOrder.PositionCodePath == null || aGVOrder.PositionCodePath.Length < 2)
                    {
                        LoggerHelper.Warn($"LCM理货继续任务（回库） AGV任务({aGVOrder.TaskCode})任务路径点缺失！");
                        return $"LCM理货继续任务（回库）AGV任务({aGVOrder.TaskCode})任务路径点缺失！";
                    }
                    if (aGVOrder.ExecuteState == 1 || aGVOrder.ExecuteSteps.Contains("4") || aGVOrder.ExecuteSteps.Contains("5") ||
                        aGVOrder.ExecuteSteps.Contains("6") || aGVOrder.ExecuteSteps.Contains("10") || aGVOrder.ExecuteSteps.Contains("11"))
                    {
                        LoggerHelper.Info($"LCM理货继续任务（回库） AGV任务:{aGVOrder.TaskCode}-步骤:{aGVOrder.ExecuteSteps}-已回库/已完成/取消！");
                        continue;
                    }

                    LoggerHelper.Info($"LCM理货继续任务（回库） 货架：{taskEntity.ShelfCode}，AGV任务信息-{JsonConvert.SerializeObject(aGVOrder)}！");

                    //4.寻找库区空闲点位
                    StorageCoordinateInfo coordinateInfo = ManageStorage.Instance.SelectCoordinateInfo(aGVOrder.PositionCodePath[aGVOrder.PositionCodePath.Length - 1]);
                    if (coordinateInfo == null || coordinateInfo?.State != 1)
                    {
                        coordinateInfo = ManageStorage.Instance.SelectCoordinateInfo(aGVTemplate?.ScenarioCode, aGVTemplate?.EndArea, plant, 1);
                        if (coordinateInfo == null || string.IsNullOrEmpty(coordinateInfo?.LocationCode) || coordinateInfo.State != 1)
                        {
                            //TODO:没有空闲点位异常处理
                            LoggerHelper.Warn($"LCM理货继续任务（回库） 未找到空闲点位异常处理{aGVTemplate?.ScenarioCode}-{aGVTemplate?.EndArea}-{plant}！");
                            return "LCM理货（回库）未找到空闲点位";
                        }
                    }
                    //5.准备继续任务数据
                    AGVRequestEntity request = new AGVRequestEntity();
                    List<PositionCodePath> positionCodePaths = new List<PositionCodePath>();
                    positionCodePaths.Insert(0, new PositionCodePath { positionCode = aGVOrder.PositionCodePath[aGVOrder.PositionCodePath.Length - 2], type = "00" });
                    positionCodePaths.Insert(1, new PositionCodePath { positionCode = coordinateInfo.LocationCode, type = "00" });
                    Random random = new Random();
                    int re = random.Next(0, 100);
                    request.reqCode = aGVOrder.TaskCode + "_" + re;
                    request.reqTime = DateTime.Now.ToString("yyyy-MM-dd HH: mm:ss");
                    request.taskCode = aGVOrder.TaskCode + "_" + re;
                    request.clientCode = GlobalInfo.APPName;
                    request.taskTyp = aGVTemplate.SecendTaskType;
                    request.taskMode = "0";
                    request.positionCodePath = positionCodePaths;
                    request.podCode = aGVOrder.CtnrCode;
                    request.agvCode = aGVOrder.AGVCode;
                    request.podDir = ShelfDir;
                    request.priority = aGVOrder.Priority;

                    //4.继续AGV任务(旋转·回库·点位)
                    AGVResEntity resData = RcsDao.Instance.GenAgvSchedulingTask(request, configInfo.RCSServer.Trim());
                    if (resData != null && resData.Code == "0") //任务单生成成功
                    {
                        string[] runpath = aGVOrder.PositionCodePath;
                        runpath[runpath.Length - 1] = positionCodePaths[positionCodePaths.Count - 1]?.positionCode;
                        //改变回库点位，状态任务
                        ManageStorage.Instance.ChangeCoordinateInfo(coordinateInfo.LocationCode, coordinateInfo.ScenarioCode, coordinateInfo.StorageCode, 2, true);
                        //修改当前AGV任务状态 AGV任务路径信息
                        if (runpath.Length == 4)
                        { ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "7", commandType.ToString(), 2, runpath); }
                        else { ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "4", commandType.ToString(), 2, runpath); }
                        //修改货架厂别以及是否空货架
                        ManageStorage.Instance.ChangeCarrierInfo(aGVOrder.CtnrCode, null, plant, taskEntity.Empty, true);
                        ManageStorage.Instance.ChangeCarrierInfo(aGVOrder.CtnrCode, request.positionCodePath[0].positionCode, ShelfDir, plant, request.taskCode, 2);
                        //工作台排队数量减一
                        JobOrderInfo itOrder = ManageOrder.Instance.SelectJobOrderInfo(taskID);
                        workStation = string.IsNullOrEmpty(workStation) ? itOrder.WorkStation : workStation;
                        ManageStorage.Instance.ChangeWorkSationInfo(workStation, aGVTemplate.ScenarioCode, -1);
                    }
                    else
                    {
                        LoggerHelper.Error($"LCM理货继续任务（回库） 任务下发失败，继续的任务号:{aGVOrder.TaskCode},reqCode:{request.reqCode }，RCS返回信息: Code:{resData.Code},消息:{resData.message}！");
                        //TODO:任务下发不成功 异常处理
                        return $"LCM理货（回库）下发AGV任务失败！RCS返回Code：{resData?.Code},{resData?.message}";
                    }
                    LoggerHelper.Info($"LCM理货继续任务（回库） 货架:{taskEntity.ShelfCode}-处理完成！");
                }
                LoggerHelper.Info($"LCM理货继续任务（回库） 流程完成！");
                return "成功";

            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"LCM出库继续任务（回库） API接口流程处理异常:{ex.Message}！");
                return $"LCM理货（回库）任务流程处理异常:{ex.Message}";
            }
        }
        /// <summary>
        /// 取消任务（所有执行任务回库，未执行任务取消）20241108-流程完善
        /// </summary>
        /// <returns></returns>
        public string ExternalOrders_Cancel(string taskID, TaskType taskType, CommandType commandType, string workStation, string plant, object data, string systemCall)
        {
            try
            {
                LoggerHelper.Info($"取消任务 0.接收数据:taskID:{taskID}-TaskType:{taskType}！");
                if (string.IsNullOrEmpty(taskID))
                {
                    return $"TaskID内容为空，信息不符合要求";
                }
                int value = taskType.GetEnumValue();
                string taskTypeDes = MethodHelper.GetEnumKey(typeof(TaskType), value);
                if (taskTypeDes.Contains("未知"))
                { taskTypeDes = MethodHelper.GetEnumDes(taskType); }

                //1.查询模板
                AGVTemplateInfo aGVTemplate = ManageAGV.Instance.SelectAGVTemplatInfo(taskTypeDes);
                LoggerHelper.Info($"取消任务 查询AGV模板-{taskTypeDes}-信息：{JsonConvert.SerializeObject(aGVTemplate)},Next：判断货架是否都存在！");
                if (aGVTemplate == null || string.IsNullOrEmpty(aGVTemplate.TaskName))
                {
                    LoggerHelper.Warn($"取消任务 未找到对应AGV模板信息）");
                    return $"取消任务-未找到{taskType}-对应AGV模板信息";
                }
                BasicConfigInfo configInfo = ManageStorage.Instance.SelectBasicConfigInfo(aGVTemplate.ScenarioCode);
                string ShelfDir = string.IsNullOrEmpty(configInfo?.StoreDir) ? "0" : configInfo?.StoreDir;

                //2.获取AGV的任务单号列表，处理判断所有任务情况
                List<AGVOrderInfo> cancelOrder = new List<AGVOrderInfo>();
                List<AGVOrderInfo> aGVOrders = ManageOrder.Instance.SelectAGVOrderInfo(null, null, taskID);
                if (aGVOrders == null || aGVOrders.Count < 0)
                {
                    LoggerHelper.Warn($"取消任务 不存在任务{taskID}的相关AGV任务！");
                    return $"取消任务 不存在任务{taskID}的相关AGV任务！";
                }
                int needPointNum = 0;
                foreach (AGVOrderInfo aGVOrder in aGVOrders)
                {
                    if (aGVOrder.ExecuteSteps == "2" || aGVOrder.ExecuteSteps == "5" || aGVOrder.ExecuteSteps == "8")//走出储位不能取消
                    {
                        LoggerHelper.Warn($"取消任务 AGV任务({aGVOrder.TaskCode})已执行：{aGVOrder.AGVCode}！");
                        return $"取消失败-任务:{aGVOrder.TaskCode}-已执行未到达不能取消！";
                    }
                    if ((aGVOrder.ExecuteSteps == "3" || aGVOrder.ExecuteSteps == "6" || aGVOrder.ExecuteSteps == "9") && string.IsNullOrEmpty(aGVOrder.AGVCode))
                    {
                        LoggerHelper.Warn($"取消任务 未找到AGV任务({aGVOrder.TaskCode})的使用AGV编号：{aGVOrder.AGVCode}！");
                        return $"取消失败-任务:{aGVOrder.TaskCode}-使用AGV编号错误！";
                    }
                    if (aGVOrder.PositionCodePath == null || aGVOrder.PositionCodePath.Length < 2)
                    {
                        LoggerHelper.Warn($"取消任务 AGV任务({aGVOrder.TaskCode})任务路径点缺失！");
                        return $"取消失败-任务:{aGVOrder.TaskCode}-路径点缺失！";
                    }
                    if (aGVOrder.PositionCodePath.Length == 3 && string.IsNullOrEmpty(aGVTemplate.SecendTaskType))
                    {
                        LoggerHelper.Warn($"取消任务 不存在第二段RCS任务模板，需要检查&配置！");
                        return $"取消任务 不存在第二段RCS任务模板，需要检查&配置！";
                    }
                    if (aGVOrder.PositionCodePath.Length > 3 && string.IsNullOrEmpty(aGVTemplate.ThreeTaskType))
                    {
                        LoggerHelper.Warn($"取消任务 不存在第三段RCS任务模板，需要检查&配置！");
                        return $"取消任务 不存在第三段RCS任务模板，需要检查&配置！";
                    }
                    if (aGVOrder.ExecuteState == 1 || (aGVOrder.PositionCodePath.Length == 3 && aGVOrder.ExecuteSteps == "4") || (aGVOrder.PositionCodePath.Length == 4 && aGVOrder.ExecuteSteps == "7")
                        || aGVOrder.ExecuteSteps == "10" || aGVOrder.ExecuteSteps == "11")
                    {
                        LoggerHelper.Info($"取消任务 AGV任务:{aGVOrder.TaskCode}-步骤:{aGVOrder.ExecuteSteps}-已回库/已完成/取消！");
                        continue;
                    }
                    if (aGVOrder.ExecuteState == 2) { needPointNum++; }
                    cancelOrder.Add(aGVOrder);
                    LoggerHelper.Info($"取消任务 AGV任务:{aGVOrder.TaskCode}，判断可以取消；AGV任务信息-{JsonConvert.SerializeObject(aGVOrder)}！");
                }
                //4.寻找库区空闲点位
                List<StorageCoordinateInfo> coordinateInfo = ManageStorage.Instance.SelectCoordinateInfoList(aGVTemplate?.ScenarioCode, aGVTemplate?.EndArea, plant, 1);
                if (coordinateInfo == null || coordinateInfo.Count < needPointNum)
                {
                    //TODO:没有空闲点位异常处理
                    LoggerHelper.Warn($"取消任务 需要库区点位数-{needPointNum} 未找到足够回库空闲点位：{aGVTemplate?.ScenarioCode}-{aGVTemplate?.EndArea}-{plant}！");
                    return $"取消任务 需要{needPointNum}个点位 未找到足够回库空闲点位";
                }
                foreach (AGVOrderInfo aGVOrder in cancelOrder)//已经到工作台的任务 || 排队中的任务
                {
                    if (aGVOrder.ExecuteState == 3)
                    {
                        //将队列中任务删除
                        GlobalInfo.LCMOrdersQueue.Remove(aGVOrder.TaskCode);
                        GlobalInfo.OrdersWaitQueue.Remove(aGVOrder);
                        ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "11", null, 1);
                        LoggerHelper.Info($"取消任务 AGV任务(排队中){aGVOrder.TaskCode}-取消完成！");
                        continue;
                    }
                    string TaskType = "ForestSystemT1";
                    if (aGVOrder.PositionCodePath.Length == 3)
                    {
                        TaskType = aGVTemplate.SecendTaskType;
                    }
                    else if (aGVOrder.PositionCodePath.Length > 3)
                    {
                        TaskType = aGVTemplate.ThreeTaskType;
                    }

                    //5.准备继续任务数据
                    AGVRequestEntity request = new AGVRequestEntity();
                    List<PositionCodePath> positionCodePaths = new List<PositionCodePath>();
                    positionCodePaths.Insert(0, new PositionCodePath { positionCode = aGVOrder.PositionCodePath[aGVOrder.PositionCodePath.Length - 2], type = "00" });
                    positionCodePaths.Insert(1, new PositionCodePath { positionCode = coordinateInfo[0].LocationCode, type = "00" });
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

                    AGVResEntity resData = RcsDao.Instance.GenAgvSchedulingTask(request, configInfo.RCSServer.Trim());
                    if (resData != null && resData.Code == "0") //任务单生成成功
                    {
                        string[] runpath = aGVOrder.PositionCodePath;
                        runpath[runpath.Length - 1] = positionCodePaths[positionCodePaths.Count - 1]?.positionCode;
                        //改变工作台点位 空闲
                        ManageStorage.Instance.ChangeCoordinateInfo(aGVOrder.PositionCodePath[aGVOrder.PositionCodePath.Length - 2], aGVOrder.ScenarioCode, aGVTemplate.StartArea, 1, true);
                        //改变回库点位，状态任务
                        ManageStorage.Instance.ChangeCoordinateInfo(coordinateInfo[0].LocationCode, coordinateInfo[0].ScenarioCode, coordinateInfo[0].StorageCode, 2, true);
                        coordinateInfo.RemoveAt(0);
                        //修改当前AGV任务状态 AGV任务路径信息
                        ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "11", commandType.ToString(), 2, runpath);
                        //工作台排队数量减一
                        workStation = string.IsNullOrEmpty(workStation) ? ManageOrder.Instance.SelectJobOrderInfo(taskID).WorkStation : workStation;
                        ManageStorage.Instance.ChangeWorkSationInfo(workStation, aGVTemplate.ScenarioCode, -1);
                    }
                    else
                    {
                        LoggerHelper.Error($"取消任务 任务下发失败，继续任务号:{aGVOrder.TaskCode},reqCode:{request.reqCode }，RCS返回信息: Code:{resData.Code},消息:{resData.message}！");
                        //TODO:任务下发不成功 异常处理
                    }
                }
                ManageOrder.Instance.JobOrdeAddRemark(taskID, "任务取消", "Y");
                LoggerHelper.Info($"LCM理货取消任务 流程完成！");
                return "成功";

            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"LCM出库取消任务 API接口流程处理异常:{ex.Message}！");
                return $"LCM理货取消 任务流程处理异常:{ex.Message}";
            }
        }
        /// <summary>
        /// LCM货架初始化（工作台-库区）√
        /// </summary>
        /// <returns></returns>
        public string LCMInitShelves(string taskID, TaskType taskType, CommandType commandType, string workStation, string plant, object data, string systemCall)
        {
            try
            {
                LoggerHelper.Info($"LCM货架初始化 0.接收数据:taskID-{taskID}！");
                if (string.IsNullOrEmpty(data.ToString()))
                {
                    LoggerHelper.Warn($"LCM货架初始化 Data内容格式不正确，内容为{data.ToString()}");
                    return $"Data内容为空，信息不符合要求";
                }
                LCMInitShelvesEntity entity = JsonConvert.DeserializeObject<LCMInitShelvesEntity>(data.ToString());
                if (entity == null)
                {
                    LoggerHelper.Warn($"LCM货架初始化 Data内容格式不正确，内容为{data.ToString()}");
                    return $"Data内容格式不正确，内容为{data.ToString()}";
                }
                CarrierInfo carrier = ManageStorage.Instance.SelectCarrierInfo(entity.RackID);
                if (carrier != null && carrier.CarrierCode == entity.RackID)
                {
                    LoggerHelper.Info($"LCM货架初始化 查询到货架{entity.RackID}，内容为{JsonConvert.SerializeObject(carrier)}");
                    return $"存在货架{entity.RackID}";
                }
                string endArea = "";
                //获得任务类型的描述，用此作为记录，以及查询AGV模板
                int value = taskType.GetEnumValue();
                string taskTypeDes = MethodHelper.GetEnumKey(typeof(TaskType), value);
                if (taskTypeDes.Contains("未知"))
                { taskTypeDes = MethodHelper.GetEnumDes(taskType); }

                //1.查询模板，根据模板拉库区，再寻找库区空闲点位
                AGVTemplateInfo aGVTemplate = ManageAGV.Instance.SelectAGVTemplatInfo(taskTypeDes);
                LoggerHelper.Info($"LCM货架初始化 1.查询AGV模板-{taskTypeDes}，信息：{JsonConvert.SerializeObject(aGVTemplate)}！");
                if (aGVTemplate == null || string.IsNullOrEmpty(aGVTemplate.TaskName))
                {
                    return $"模板为空，未找到任务模板-{taskTypeDes}";
                }
                else { endArea = aGVTemplate.EndArea; }
                //2.查询工作台，寻找货架所在点位
                WorkStationInfo workStationInfo = ManageStorage.Instance.SelectWorkSationInfo(workStation);
                LoggerHelper.Info($"LCM货架初始化 2.查询工作台-{workStation}，信息：{JsonConvert.SerializeObject(workStationInfo)}！");
                if (workStationInfo == null || string.IsNullOrEmpty(workStationInfo.WorkStationCode))
                {
                    LoggerHelper.Warn($"LCM货架初始化（工作台-库区）未找到工作台{workStation}信息");
                    return $"LCM货架初始化 未找到工作台{workStation}信息";
                }
                //3.寻找库区空闲点位
                StorageCoordinateInfo coordinateInfo = new StorageCoordinateInfo();
                List<StorageCoordinateInfo> coordinateList = ManageStorage.Instance.SelectCoordinateInfoList(aGVTemplate.ScenarioCode, endArea, plant, 1);
                LoggerHelper.Info($"LCM货架初始化 3.寻找库区空闲点位-数量:{coordinateList?.Count}！");
                if (coordinateList == null || coordinateList.Count <= 0)
                {
                    LoggerHelper.Warn($"LCM货架初始化（工作台-库区）空闲点位为空！参数：{aGVTemplate.ScenarioCode}-{endArea}-{plant}-状态空闲!");
                    return $"LCM货架初始化 未找到库区空闲点位";
                }
                foreach (StorageCoordinateInfo coordinate in coordinateList)
                {
                    if (coordinate == null || string.IsNullOrEmpty(coordinate.LocationCode) || !string.IsNullOrEmpty(coordinate.ShelfBind))
                    {
                        continue;
                    }
                    coordinateInfo = coordinate; break;
                }
                if (coordinateInfo == null || string.IsNullOrEmpty(coordinateInfo.LocationCode))
                {
                    return $"LCM货架初始化 未找到库区空闲点位";
                }
                //4.记录IT任务，加入任务队列
                int addRes = ManageOrder.Instance.AddJobOrderInfo(taskID, aGVTemplate.ScenarioCode, systemCall, taskType.ToString(), workStation, null, plant, 0, new string[] { entity.RackID }, "N");
                if (addRes != 0)
                {
                    if (addRes == 2) { return $"任务{taskID}已存在！需要保持唯一"; }
                    else { return $"记录任务{taskID}存在异常！需要检查森林系统"; }
                }
                LoggerHelper.Info($"LCM货架初始化 4.新增IT任务-{taskID}：成功！Next：创建AGV任务！");
                //库区统一存放货架方向，LCM 一面为180°
                BasicConfigInfo configInfo = ManageStorage.Instance.SelectBasicConfigInfo(aGVTemplate.ScenarioCode);
                string ShelfDir = string.IsNullOrEmpty(configInfo?.StoreDir) ? "0" : configInfo?.StoreDir;
                //5.创建AGV任务信息
                string AGVreqCode = MethodHelper.Instance.GetUUID();
                ManageOrder.Instance.AddOrdersTable(AGVreqCode, taskID);
                string[] runpath = new string[] { workStationInfo.MainPointCode, coordinateInfo.LocationCode };//工作台主点位起点
                ManageOrder.Instance.AddAGVOrderInfo(AGVreqCode, aGVTemplate.ScenarioCode, taskID, aGVTemplate.TaskName, aGVTemplate.TaskType, plant, entity.RackID, ShelfDir,
                    runpath, 0, null, aGVTemplate.Priority, "0", commandType.ToString(), 3);

                LoggerHelper.Info($"LCM货架初始化 5.新增AGV任务-{AGVreqCode}：成功！Next：新增货架信息！");
                //6.新增货架信息
                string res = ManageStorage.Instance.AddCarrierInfo(entity.RackID, aGVTemplate.ScenarioCode, endArea, workStationInfo.MainPointCode, plant, coordinateInfo.LocationCode, entity.ShelfType, 2, true);
                //修改工作台点位状态，改为锁定状态,目标点位为任务状态
                ManageStorage.Instance.ChangeCoordinateInfo(workStationInfo.MainPointCode, workStationInfo.ScenarioCode, null, 4, true);
                ManageStorage.Instance.ChangeCoordinateInfo(coordinateInfo.LocationCode, coordinateInfo.ScenarioCode, null, 2, true);
                //库区点位绑定
                ManageStorage.Instance.CoordinateBind(coordinateInfo.LocationCode, coordinateInfo.ScenarioCode, coordinateInfo.StorageCode, entity.RackID);
                if (res.Contains("成功"))
                {
                    LoggerHelper.Info($"LCM货架初始化 6.新增货架-{entity.RackID}：成功！");
                }
                else { LoggerHelper.Error($"LCM货架初始化 6.新增货架-{entity.RackID}：失败！返回-{res}-需要处理"); }
                //7.储位批量增加，写入数据库
                ManageStorage.Instance.BacthDelAddBinInfo(entity.Bin, aGVTemplate.ScenarioCode, endArea, entity.RackID, 0);
                ////8.RCS货架绑定位置
                //RcsDao.Instance.BindPodAndBerth(new AGVRequestEntity
                //{
                //    reqCode = AGVreqCode + "BD",
                //    reqTime = DateTime.Now.ToString("yyyy-MM-dd HH: mm:ss"),
                //    clientCode = GlobalInfo.APPName,
                //    podCode = entity.RackID,
                //    positionCode = coordinateInfo.LocationCode,
                //    indBind = "1"
                //});
                return "成功";
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"LCM货架初始化（工作台-库区）API接口流程处理异常:{ex.Message}！{taskID}-{workStation}-{plant}-{data}");
                return $"LCM货架初始化 任务流程处理异常:{ex.Message}";
            }
        }

        /// <summary>
        /// LCM货架删除√
        /// </summary>
        /// <returns></returns>
        public string LCMDelShelve(string taskID, string workStation, string plant, object data, string systemCall)
        {
            try
            {
                LoggerHelper.Info($"LCM货架删除 0.接收数据:taskID-{taskID}！");
                if (string.IsNullOrEmpty(data.ToString()))
                {
                    LoggerHelper.Warn($"LCM货架删除 Data内容格式不正确，内容为{data.ToString()}");
                    return $"Data内容为空，信息不符合要求";
                }
                LCMDelShelvesEntity entity = JsonConvert.DeserializeObject<LCMDelShelvesEntity>(data.ToString());
                if (entity == null)
                {
                    LoggerHelper.Warn($"LCM货架删除 Data内容格式不正确，内容为{data.ToString()}");
                    return $"Data内容格式不正确，内容为{data.ToString()}";
                }
                foreach (string Shelf in entity.Racks)
                {
                    //1.查询货架 释放点位
                    CarrierInfo carrier = ManageStorage.Instance.SelectCarrierInfo(Shelf);
                    if (carrier == null || carrier.CarrierCode != Shelf)
                    {
                        LoggerHelper.Info($"LCM货架删除 未查询到货架{Shelf}");
                        return $"未查询到货架{Shelf}";
                    }
                    StorageCoordinateInfo point = ManageStorage.Instance.SelectCoordinateInfo(carrier.MapPointCode);
                    if (point != null && !string.IsNullOrEmpty(point.LocationCode))
                    {
                        ManageStorage.Instance.ChangeCoordinateInfo(point.LocationCode,point.LocationName, point.ScenarioCode, point.StorageCode, point.Line, point.Plant, point.IsAutoSup, point.X, point.Y, 1, true);
                    }
                    //2.删除货架信息
                    int res = ManageStorage.Instance.DelCarrierInfo(Shelf);
                    if (res == 0)
                    {
                        //3.储位批量删除
                        int re = ManageStorage.Instance.BacthDelBinInfo(Shelf);
                        if (res == 0)
                        {
                            LoggerHelper.Info($"LCM货架删除 3.删除货架相应储位-{Shelf}：成功！");
                        }
                        else { LoggerHelper.Error($"LCM货架删除 3.删除相应储位-{Shelf}：失败！返回-{res}-需要处理"); }

                        LoggerHelper.Info($"LCM货架删除 2.删除货架-{Shelf}：成功！");
                    }
                    else { LoggerHelper.Error($"LCM货架删除 2.删除货架-{Shelf}：失败！返回-{res}-需要处理"); }
                }

                return "成功";
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"LCM货架删除 API接口流程处理异常:{ex.Message}！{taskID}-{workStation}-{plant}-{data}");
                return $"LCM货架删除 任务流程处理异常:{ex.Message}";
            }
        }

        /// <summary>
        /// LCM旋转货架流程函数√
        /// </summary>
        /// <param name="itOrderCode">IT任务单号</param>
        /// <param name="shelfCode">旋转货架码</param>
        /// <param name="workStation">旋转的工作台</param>
        /// <param name="plant">厂别</param>
        /// <param name="systemCall">呼叫的系统</param>
        /// <returns></returns>
        public string LCMShelfRevolve(string itOrderCode, TaskType taskType, string shelfCode, string workStation, string plant, string systemCall)
        {
            try
            {
                string StartPoint = "";
                string RevlovePoint = "201400CW201400";
                string ScenarioCode = "LCM";
                string TaskTyp = "F05";
                string Priority = "5";
                LoggerHelper.Info($"LCM旋转货架(SFCS) 0.接收数据:IT任务-{itOrderCode}-任务类型：{taskType}！");
                //0.获得任务类型的描述，用此作为记录，以及查询AGV模板
                int value = taskType.GetEnumValue();
                string taskTypeDes = MethodHelper.GetEnumKey(typeof(TaskType), value);
                if (taskTypeDes.Contains("未知"))
                { taskTypeDes = MethodHelper.GetEnumDes(taskType); }
                AGVTemplateInfo aGVTemplate = ManageAGV.Instance.SelectAGVTemplatInfo(taskTypeDes);
                if (aGVTemplate == null)
                {
                    LoggerHelper.Warn($"SFCS旋转货架未找到对应AGV模板信息，SFCS旋转货架");
                }
                else
                {
                    ScenarioCode = aGVTemplate.ScenarioCode;
                    TaskTyp = aGVTemplate.TaskType;
                    Priority = aGVTemplate.Priority;
                }

                //1.查询货架所在点位
                CarrierInfo carrier = ManageStorage.Instance.SelectCarrierInfo(shelfCode);
                //查询工作台寻找货架搬运起始点位,旋转定点位
                WorkStationInfo workStationInfo = ManageStorage.Instance.SelectWorkSationInfo(workStation);
                if (workStationInfo == null)
                {
                    LoggerHelper.Warn($"LCM货架旋转 未找到线尾工作台{workStation}信息");
                    return $"未找到线尾工作台{workStation}信息";
                }
                RevlovePoint = string.IsNullOrEmpty(workStationInfo.RevolvePointCode) ? "201400CW201400" : workStationInfo.RevolvePointCode;
                if (carrier == null && string.IsNullOrEmpty(carrier.MapPointCode))
                {
                    StartPoint = workStationInfo.MainPointCode;
                }
                else
                {
                    StartPoint = carrier.MapPointCode;
                }
                LoggerHelper.Info($"LCM旋转货架(SFCS) 1.查找货架{shelfCode} 位于：{StartPoint}点位！");

                //2.记录IT任务信息
                int addRes = ManageOrder.Instance.AddJobOrderInfo(itOrderCode, ScenarioCode, systemCall, taskType.ToString(), workStation, null, plant, 0, new string[] { shelfCode }, "N");
                if (addRes != 0)
                {
                    if (addRes == 2) { return $"任务{itOrderCode}已存在！需要保持唯一"; }
                    else { return $"记录任务{itOrderCode}存在异常！需要检查森林系统数据库"; }
                }
                LoggerHelper.Info($"LCM旋转货架(SFCS) 2.IT任务-{itOrderCode} 数据存储完成！");
                //3.记录AGV任务信息，IT任务 - AGV任务关联表
                BasicConfigInfo configInfo = ManageStorage.Instance.SelectBasicConfigInfo(aGVTemplate.ScenarioCode);
                string Dir = string.IsNullOrEmpty(carrier.CarrierDir) ? configInfo?.StoreDir : carrier.CarrierDir;
                if (Dir == "180") Dir = "0";
                else if (Dir == "0") Dir = "180";
                else if (Dir == "90") Dir = "-90";
                else if (Dir == "-90") Dir = "90";
                string AGVreqCode = MethodHelper.Instance.GetUUID();
                string[] runpath = new string[] { StartPoint, StartPoint };
                ManageOrder.Instance.AddOrdersTable(AGVreqCode, itOrderCode);
                ManageOrder.Instance.AddAGVOrderInfo(AGVreqCode, ScenarioCode, itOrderCode, aGVTemplate.TaskName, TaskTyp, plant, shelfCode, Dir, runpath, 0, null, Priority, "0", CommandType.AGVRevolve.ToString(), 3);

                LoggerHelper.Info($"LCM旋转货架(SFCS) 3.AGV任务-{AGVreqCode} 数据存储完成！");
                return "成功";
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"LCM货架旋转 任务处理异常，IT任务-货架-工作台-厂别：{itOrderCode}-{shelfCode}-{workStation}-{plant},异常消息:{ex.Message}！");
                return $"LCM货架旋转任务处理异常:{ex.Message}";
            }
        }

        /// <summary>
        /// 备料上线模板流程
        /// </summary>
        /// <param name="AGVCode"></param>
        /// <returns></returns>
        public string PreparationOnline(string taskID, TaskType taskType, CommandType commandType, string workStation, object data, string systemCall)
        {
            try
            {
                ClientDataEntity entity = JsonConvert.DeserializeObject<ClientDataEntity>(data.ToString());
                if (entity == null || string.IsNullOrEmpty(taskID))
                {
                    LoggerHelper.Warn($"备料上线 Data内容格式不正确，内容为{data.ToString()}");
                    return $"Data内容格式不正确，内容为{data.ToString()}";
                }
                //string[] RunPath = entity.LocationCodes.Split(new char[] { ',', '，' }, StringSplitOptions.RemoveEmptyEntries);
                //if (RunPath.Length < 1) return $"路径:{entity.LocationCodes},至少应包含一个点";
                StorageCoordinateInfo runPointInfo = new StorageCoordinateInfo();
                //获得任务类型的描述，用此作为记录，以及查询AGV模板
                int value = taskType.GetEnumValue();
                string taskName = MethodHelper.GetEnumKey(typeof(TaskType), value);
                if (taskName.Contains("未知"))
                { taskName = MethodHelper.GetEnumDes(taskType); }
                //1.查找模板
                AGVTemplateInfo aGVTemplate = ManageAGV.Instance.SelectAGVTemplatInfo(taskName);
                LoggerHelper.Info($"备料上线 1.查找模板:{taskName}-信息:{JsonConvert.SerializeObject(aGVTemplate)}");
                if (aGVTemplate == null || string.IsNullOrEmpty(aGVTemplate.TaskName))
                {
                    return $"未找到AGV任务模板-{taskName}";
                }
                if (string.IsNullOrEmpty(aGVTemplate.EndArea) || string.IsNullOrEmpty(aGVTemplate.TaskType))
                {
                    return $"AGV任务模板-{taskName}-配置不符合要求(起始区域-RCS模板不能为空)";
                }
                StorageCoordinateInfo callPointInfo = ManageStorage.Instance.SelectCoordinateInfo(entity.CallPoint);
                if (callPointInfo == null || string.IsNullOrEmpty(callPointInfo.LocationCode))
                    return $"不存在点位-{entity.CallPoint}";

                CarrierInfo carrier = new CarrierInfo();
                BasicConfigInfo configInfo = ManageStorage.Instance.SelectBasicConfigInfo(aGVTemplate.ScenarioCode);
                List<string> runPath = new List<string>();
                string AGVreqCode = MethodHelper.Instance.GetUUID();
                switch (commandType)
                {
                    case CommandType.AGVCarryOut://货架上线
                        carrier = ManageStorage.Instance.SelectCarrierInfo(aGVTemplate.ScenarioCode, callPointInfo.LocationCode, 1, null, true);
                        if (carrier == null)
                        {
                            LoggerHelper.Warn($"备料上线 点位:{callPointInfo.LocationCode}-未找到相应货架信息!");
                            return $"备料上线 点位:{callPointInfo.LocationCode}-未找到相应货架信息!";
                        }
                        //2.查询工作台，选择点位
                        WorkStationInfo workStationInfo = ManageStorage.Instance.SelectWorkSationInfo(workStation);
                        LoggerHelper.Info($"备料上线  2.查询工作台-{workStation}，信息：{JsonConvert.SerializeObject(workStationInfo)}！");
                        if (workStationInfo == null || string.IsNullOrEmpty(workStationInfo.WorkStationCode))
                        {
                            LoggerHelper.Warn($"备料上线 未找到工作台{workStation}信息");
                            return $"备料上线 未找到工作台{workStation}信息";
                        }
                        runPointInfo = ManageStorage.Instance.SelectCoordinateInfo(workStationInfo.MainPointCode);
                        if (runPointInfo == null || string.IsNullOrEmpty(runPointInfo.LocationCode) || runPointInfo.State != 1)
                        {
                            runPointInfo = ManageStorage.Instance.SelectCoordinateInfo(workStationInfo.AwaitPointCode);
                            if (runPointInfo == null || string.IsNullOrEmpty(runPointInfo.LocationCode) || runPointInfo.State != 1)
                            {
                                return $"{workStation}线，线边仓无空闲点";
                            }
                        }

                        runPath.Add(callPointInfo.LocationCode);
                        runPath.Add(runPointInfo.LocationCode);
                        //修改目标点位状态，改为任务状态
                        int cRes = ManageStorage.Instance.ChangeCoordinateInfo(runPointInfo.LocationCode, runPointInfo.ScenarioCode, null, 2, true);
                        ManageStorage.Instance.ChangeWorkSationInfo(workStation, aGVTemplate.ScenarioCode, 1);
                        break;
                    case CommandType.AGVBack://补充货架
                        if (callPointInfo.State != 1) return $"点位:{callPointInfo.LocationCode}-非空闲状态！";
                        //2.补充货架-空闲空货架
                        List<CarrierInfo> shlefList = ManageStorage.Instance.SelectCarrierInfos(aGVTemplate.ScenarioCode, aGVTemplate.CtnrType, 1, null, true);
                        if (shlefList == null || shlefList.Count <= 0)
                        {
                            LoggerHelper.Info($"货架补充 场景：{aGVTemplate.ScenarioCode} 容器类型:{aGVTemplate.CtnrType}-没有空货架！");
                            return $"场景：{aGVTemplate.ScenarioCode} 容器类型:{aGVTemplate.CtnrType}-没有空货架";
                        }
                        else
                        {
                            carrier = shlefList[0];
                            runPointInfo = ManageStorage.Instance.SelectCoordinateInfo(carrier.MapPointCode);
                            if (runPointInfo == null || string.IsNullOrEmpty(runPointInfo.LocationCode))
                            {
                                return $"货架-{shlefList[0]}-所在点位信息未查询到";
                            }
                        }
                        runPath.Add(runPointInfo.LocationCode);
                        runPath.Add(callPointInfo.LocationCode);
                        //修改货架为任务状态
                        ManageStorage.Instance.ChangeCarrierInfo(carrier.CarrierCode, null, null, null, AGVreqCode, 2);
                        break;
                    case CommandType.AGVCarryIn://货架回存储区
                        carrier = ManageStorage.Instance.SelectCarrierInfo(aGVTemplate.ScenarioCode, callPointInfo.LocationCode, 1, null, true);
                        if (carrier == null)
                        {
                            LoggerHelper.Warn($"备料上线 点位:{callPointInfo.LocationCode}-未找到相应货架信息!");
                            return $"备料上线 点位:{callPointInfo.LocationCode}-未找到相应货架信息!";
                        }
                        runPointInfo = ManageStorage.Instance.SelectCoordinateInfo(aGVTemplate.ScenarioCode, aGVTemplate.EndArea, null, 1);
                        if (runPointInfo == null || string.IsNullOrEmpty(runPointInfo.LocationCode) || runPointInfo.State != 1) return $"区域{aGVTemplate.EndArea}-不存在空闲点位";
                        runPath.Add(callPointInfo.LocationCode);
                        runPath.Add(runPointInfo.LocationCode);
                        ManageStorage.Instance.ChangeWorkSationInfo(workStation, aGVTemplate.ScenarioCode, -1);
                        break;
                    default:
                        return $"CommandType指令不正确";
                }

                int addRes = ManageOrder.Instance.AddJobOrderInfo(taskID, aGVTemplate.ScenarioCode, systemCall, taskType.ToString(), workStation, null, null, 0, new string[] { carrier.CarrierCode }, "N");
                if (addRes != 0)
                {
                    if (addRes == 2) { return $"任务{taskID}已存在！需要保持唯一"; }
                    else { return $"记录任务{taskID}存在异常！需要检查森林系统数据库"; }
                }
                ManageOrder.Instance.AddOrdersTable(AGVreqCode, taskID);
                ManageOrder.Instance.AddAGVOrderInfo(AGVreqCode, aGVTemplate.ScenarioCode, taskID, aGVTemplate.TaskName, aGVTemplate.TaskType, "", carrier.CarrierCode, configInfo?.StoreDir, runPath.ToArray(), 0, null, aGVTemplate.Priority, "0", commandType.ToString(), 3);

                LoggerHelper.Info($"备料上线-{AGVreqCode}：下发成功！");
                return "成功";

            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"备料上线任务启动 任务下发异常,消息:{ex.Message}！");
                return $"异常-{ex.Message}";
            }
        }
        #endregion

    }
}