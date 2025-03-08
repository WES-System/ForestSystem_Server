using ForestSystem_Server.Entities;
using ForestSystem_Server.Helper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Dao
{
    public class ManageOrder
    {
        public static ManageOrder Instance = new ManageOrder();
        /// <summary>
        /// 
        /// </summary>
        /// <param name="itOrderCode"></param>
        /// <param name="scenarioCode"></param>
        /// <returns>true-完成，false-未完成</returns>
        public bool CheckITOrderAllFinish(string itOrderCode, string scenarioCode)
        {
            bool res = true;
            List<OrdersTable> orders = ManageOrder.Instance.SelectOrdersTable(null, itOrderCode);
            foreach (OrdersTable info in orders)
            {
                AGVOrderInfo Info = new AGVOrderInfo { TaskCode = info.AGVOrderCode };
                List<AGVOrderInfo> Infos = DB.Instance.AGVOrderInfoSelect(Info);//DatabaseOperation.Select<UserInfo>(a => true);
                foreach (AGVOrderInfo item in Infos)
                {
                    res = res && (item.ExecuteState == 2 ? false : true);
                }
            }
            return res;
        }

        #region AGV任务信息操作
        /// <summary>
        /// 新增AGV任务
        /// </summary>
        /// <param name="scenarioCode">所属场景 必填</param>
        /// <returns></returns>
        public int AddAGVOrderInfo(string taskCode, string scenarioCode, string jobOrderCode, string templateCode, string rcstaskType, string plant,
            string ctnrCode, string podDir, string[] positionCodePath, int machineCount, string pn, string priority, string executeSteps, string commandTyp, int executeState, bool isMain = false, bool isRevolve = false, bool isResError = false)
        {
            try
            {
                AGVOrderInfo Info = new AGVOrderInfo()
                {
                    TaskCode = taskCode,
                    ScenarioCode = scenarioCode,
                    JobOrderCode = jobOrderCode,
                    TemplateCode = templateCode,
                    TaskType = rcstaskType,
                    CtnrCode = ctnrCode,
                    PodDir = podDir,
                    PositionCodePath = positionCodePath,
                    MachineCount = machineCount,
                    PN = pn,
                    Priority = priority,
                    ExecuteSteps = executeSteps,
                    CommandTyp = commandTyp,
                    ExecuteState = executeState,
                    IsMain = isMain,
                    IsRevolve = isRevolve,
                    IsResError = isResError,
                    Plant = plant
                };
                Info.StartTime = DateTime.Now;
                Info.EndTime = Info.StartTime;
                //写入缓存
                bool cacheres = GlobalInfo.AGVOrder.TryAdd(taskCode, Info);
                if (executeSteps == "0" && executeState == 3)
                {
                    GlobalInfo.OrdersWaitQueue.Add(Info);
                    GlobalInfo.LCMOrdersQueue.Add(taskCode);
                }
                //写入数据库
                //DatabaseOperation.Insert<UserInfo>(userInfo);
                string res = DB.Instance.Insert(typeof(AGVOrderInfo), Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"新增AGV任务数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 删除AGV任务
        /// </summary>
        public int DelAGVOrderInfo(string taskCode, string scenarioCode)
        {
            try
            {
                AGVOrderInfo Info = new AGVOrderInfo()
                {
                    TaskCode = taskCode,
                    ScenarioCode = scenarioCode,
                };
                //数据库
                string res = DB.Instance.Delete(typeof(AGVOrderInfo), Info);
                //删除缓存
                GlobalInfo.AGVOrder.TryRemove(taskCode, out Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"删除AGV任务数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 修改AGV任务
        /// </summary>
        public int ChangeAGVOrderInfo(string taskCode, string scenarioCode, string jobOrderCode, string templateCode, string taskType,
            string ctnrCode, string podDir, string[] positionCodePath, int machineCount, string pn, string priority, string commandTyp, string executeSteps, int executeState)
        {
            try
            {
                AGVOrderInfo Info = new AGVOrderInfo();
                AGVOrderInfo outInfo = new AGVOrderInfo();
                if (!GlobalInfo.AGVOrder.TryGetValue(taskCode, out outInfo))
                {
                    List<AGVOrderInfo> Infos = DB.Instance.AGVOrderInfoSelect(new AGVOrderInfo { TaskCode = taskCode });
                    if (Infos.Count <= 0)
                        return 2;
                    Info = Infos[0];
                }
                else { Info = outInfo; }
                if (!string.IsNullOrEmpty(scenarioCode))
                    Info.ScenarioCode = scenarioCode;
                if (!string.IsNullOrEmpty(jobOrderCode))
                    Info.JobOrderCode = jobOrderCode;
                if (!string.IsNullOrEmpty(templateCode))
                    Info.TemplateCode = templateCode;
                if (!string.IsNullOrEmpty(taskType))
                    Info.TaskType = taskType;
                if (!string.IsNullOrEmpty(ctnrCode))
                    Info.CtnrCode = ctnrCode;
                if (!string.IsNullOrEmpty(podDir))
                    Info.PodDir = podDir;
                if (positionCodePath.Length > 0)
                    Info.PositionCodePath = positionCodePath;
                if (machineCount >= 0)
                    Info.MachineCount = machineCount;
                if (!string.IsNullOrEmpty(pn))
                    Info.PN = pn;
                if (!string.IsNullOrEmpty(priority))
                    Info.Priority = priority;
                if (!string.IsNullOrEmpty(commandTyp) && Info.CommandTyp != commandTyp)
                    Info.CommandTyp = commandTyp;
                if (!string.IsNullOrEmpty(executeSteps))
                    Info.ExecuteSteps = executeSteps;
                if (Info.ExecuteState != executeState && executeState > 0)
                    Info.ExecuteState = executeState;
                //数据库更新
                string res = DB.Instance.Update(typeof(AGVOrderInfo), Info);
                if (executeState == 1) //任务完成
                {
                    AGVOrderInfo info = new AGVOrderInfo();
                    GlobalInfo.AGVOrder.TryRemove(taskCode, out info);
                    LoggerHelper.Info($"AGV任务{info?.TaskCode}完成!");
                }
                else
                {
                    //缓存更新
                    GlobalInfo.AGVOrder.AddOrUpdate(taskCode, Info, (x, xx) => Info);
                }
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改AGV任务数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 修改数据库任务状态及路径，如果任务完成删除缓存中的AGV任务
        /// </summary>
        public int ChangeAGVOrderInfo(string taskCode, string scenarioCode, string executeSteps, string commandTyp, int executeState, string[] positionCodePath = null)
        {
            try
            {
                AGVOrderInfo Info = new AGVOrderInfo();
                AGVOrderInfo outInfo = new AGVOrderInfo();
                if (!GlobalInfo.AGVOrder.TryGetValue(taskCode, out outInfo))
                {
                    List<AGVOrderInfo> Infos = DB.Instance.AGVOrderInfoSelect(new AGVOrderInfo { TaskCode = taskCode, ScenarioCode = scenarioCode });
                    if (Infos == null || Infos.Count <= 0)
                        return 2;
                    Info = Infos[0];
                }
                else { Info = outInfo; }
                if (!string.IsNullOrEmpty(executeSteps) && Info.ExecuteSteps != executeSteps)
                    Info.ExecuteSteps = executeSteps;
                if (!string.IsNullOrEmpty(commandTyp) && Info.CommandTyp != commandTyp)
                    Info.CommandTyp = commandTyp;
                if (Info.ExecuteState != executeState)
                    Info.ExecuteState = executeState;
                if (positionCodePath != null && positionCodePath.Length > 0)
                    Info.PositionCodePath = positionCodePath;

                if (executeState == 1) //任务完成
                {
                    Info.EndTime = DateTime.Now;
                    bool delRes = GlobalInfo.AGVOrder.TryRemove(taskCode, out outInfo);
                    //LoggerHelper.Info($"AGV任务:{taskCode}-完成,缓存删除-{JsonConvert.SerializeObject(outInfo)}!");
                }
                else
                {
                    //缓存更新
                    GlobalInfo.AGVOrder.AddOrUpdate(taskCode, Info, (x, xx) => Info);
                }
                //数据库更新
                string res = DB.Instance.Update(typeof(AGVOrderInfo), Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改AGV任务状态出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 修改AGV任务的AGV编号
        /// </summary>
        /// <param name="taskCode">任务单号</param>
        /// <param name="executeSteps">任务状态，11-代表取消任务</param>
        /// <param name="agvCode">AGV编号</param>
        /// <returns></returns>
        public int ChangeAGVOrderInfo(string taskCode, string executeSteps, string agvCode)
        {
            try
            {
                AGVOrderInfo Info = new AGVOrderInfo();
                AGVOrderInfo outInfo = new AGVOrderInfo();
                if (!GlobalInfo.AGVOrder.TryGetValue(taskCode, out outInfo))
                {
                    List<AGVOrderInfo> Infos = DB.Instance.AGVOrderInfoSelect(new AGVOrderInfo { TaskCode = taskCode });
                    if (Infos == null || Infos.Count <= 0)
                        return 2;
                    Info = Infos[0];
                }
                else { Info = outInfo; }

                if (!string.IsNullOrEmpty(executeSteps))
                {
                    Info.ExecuteSteps = executeSteps;
                    if (executeSteps == "11")
                    {
                        Info.ExecuteState = 1;
                        Info.EndTime = DateTime.Now;
                    }
                }
                if (!string.IsNullOrEmpty(agvCode) && Convert.ToInt32(agvCode) > 0)
                    Info.AGVCode = agvCode;
                //数据库更新
                string res = DB.Instance.Update(typeof(AGVOrderInfo), Info); //DatabaseOperation.Update<UserInfo>(userInfo);
                if (executeSteps == "11") //任务完成
                {
                    bool delRes = GlobalInfo.AGVOrder.TryRemove(taskCode, out outInfo);
                    if (delRes)
                        LoggerHelper.Info($"AGV任务:{Info?.TaskCode}-取消,缓存删除!");
                }
                else
                {
                    //缓存更新
                    GlobalInfo.AGVOrder.AddOrUpdate(taskCode, Info, (x, xx) => Info);
                }
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改AGV任务状态出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 修改数据库任务是否旋转
        /// </summary>
        public int ChangeAGVOrderInfo(string taskCode, bool isRevolve = false)
        {
            try
            {
                AGVOrderInfo Info = new AGVOrderInfo();
                AGVOrderInfo outInfo = new AGVOrderInfo();
                if (!GlobalInfo.AGVOrder.TryGetValue(taskCode, out outInfo))
                {
                    List<AGVOrderInfo> Infos = DB.Instance.AGVOrderInfoSelect(new AGVOrderInfo { TaskCode = taskCode });
                    if (Infos == null || Infos.Count <= 0)
                        return 2;
                    Info = Infos[0];
                }
                else { Info = outInfo; }
                Info.IsRevolve = isRevolve;
                //缓存更新
                GlobalInfo.AGVOrder.AddOrUpdate(taskCode, Info, (x, xx) => Info);
                //数据库更新
                string res = DB.Instance.Update(typeof(AGVOrderInfo), Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改AGV任务状态出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 修改AGV任务是否存在回复异常
        /// </summary>
        public int ChangeAGVOrderErrorInfo(string taskCode, bool isResError = false)
        {
            try
            {
                AGVOrderInfo Info = new AGVOrderInfo();
                AGVOrderInfo outInfo = new AGVOrderInfo();
                if (!GlobalInfo.AGVOrder.TryGetValue(taskCode, out outInfo))
                {
                    List<AGVOrderInfo> Infos = DB.Instance.AGVOrderInfoSelect(new AGVOrderInfo { TaskCode = taskCode });
                    if (Infos == null || Infos.Count <= 0)
                        return 2;
                    Info = Infos[0];
                }
                else { Info = outInfo; }
                Info.IsResError = isResError;
                //缓存更新
                GlobalInfo.AGVOrder.AddOrUpdate(taskCode, Info, (x, xx) => Info);
                //数据库更新
                string res = DB.Instance.Update(typeof(AGVOrderInfo), Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改AGV任务状态出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 按照任务单号与货架码 加载数据库中AGV任务
        /// </summary>
        public AGVOrderInfo SelectAGVOrderInfo(string taskCode, string ctnrCode)
        {
            try
            {
                AGVOrderInfo ResInfo = new AGVOrderInfo();
                AGVOrderInfo outInfo = new AGVOrderInfo();
                bool res = GlobalInfo.AGVOrder.TryGetValue(taskCode, out outInfo);
                if (!res)//缓存中未找到任务，在数据库中寻找
                {
                    List<AGVOrderInfo> Infos = DB.Instance.AGVOrderInfoSelect(new AGVOrderInfo
                    {
                        TaskCode = taskCode,
                        CtnrCode = ctnrCode,
                    });
                    if (Infos != null && Infos.Count > 0)
                        ResInfo = Infos[0];
                    else
                        ResInfo = null;
                }
                else { ResInfo = outInfo; }

                return ResInfo;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取AGV任务数据,taskCode={taskCode},ctnrCode={ctnrCode}，异常！{ex.Message}!");
                return null;
            }
        }
        /// <summary>
        /// 继续任务，回库任务，按照IT任务与货架获取AGV任务信息
        /// </summary>
        public AGVOrderInfo SelectAGVOrderInfo(List<OrdersTable> taskCodes, string ctnrCode, int executeState)
        {
            try
            {
                AGVOrderInfo ResInfo = new AGVOrderInfo();
                AGVOrderInfo outInfo = new AGVOrderInfo();
                foreach (OrdersTable taskCode in taskCodes)
                {
                    bool res = GlobalInfo.AGVOrder.TryGetValue(taskCode.AGVOrderCode, out outInfo);
                    if (!res || outInfo == null)//缓存中未找到AGV任务，在数据库中寻找
                    {
                        List<AGVOrderInfo> Infos = DB.Instance.AGVOrderInfoSelect(new AGVOrderInfo { TaskCode = taskCode.AGVOrderCode, CtnrCode = ctnrCode });
                        if (Infos == null || Infos.Count <= 0)
                            continue;
                        else
                            ResInfo = Infos[0];
                    }
                    else { ResInfo = outInfo; }
                    if (ResInfo != null && ResInfo.CtnrCode == ctnrCode && ResInfo.ExecuteState == executeState)
                    {
                        break;
                    }
                }
                return ResInfo;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取AGV任务数据，异常！{ex.Message},关联表信息={JsonConvert.SerializeObject(taskCodes)},ctnrCode={ctnrCode}");
                return null;
            }
        }
        /// <summary>
        /// 按照任务单号判断AGV任务是否完成
        /// </summary>
        /// <param name="taskCode"></param>
        /// <returns>true-完成，false-未完成</returns>
        public bool JudgeAGVOrderFinish(string taskCode, out AGVOrderInfo outInfo)
        {
            try
            {
                bool res = GlobalInfo.AGVOrder.TryGetValue(taskCode, out outInfo);
                if (res)
                {
                    if (outInfo.ExecuteState == 1)
                        return true;
                    else
                        return false;
                }
                else
                {
                    List<AGVOrderInfo> Infos = DB.Instance.AGVOrderInfoSelect(new AGVOrderInfo { TaskCode = taskCode });
                    if (Infos != null && Infos.Count > 0 &&
                        (Infos[0]?.ExecuteState == 1 || Infos[0]?.ExecuteSteps == "10" || Infos[0]?.ExecuteSteps == "11"))
                    {
                        outInfo = Infos[0];
                        return true;
                    }
                    else
                    {
                        outInfo = null;
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取AGV任务数据判断AGV任务是否完成，异常！{ex.Message}");
                outInfo = null;
                return true;
            }
        }
        /// <summary>
        /// 加载数据库中所有AGV任务
        /// </summary>
        public List<AGVOrderInfo> SelectAGVOrderInfo(string scenarioCode)
        {
            try
            {
                AGVOrderInfo Info = new AGVOrderInfo()
                {
                    ScenarioCode = scenarioCode,
                };
                List<AGVOrderInfo> Infos = DB.Instance.AGVOrderInfoSelect(Info);//DatabaseOperation.Select<UserInfo>(a => true);
                return Infos;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取AGV任务数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 加载数据库中所有AGV任务
        /// </summary>
        public List<AGVOrderInfo> SelectAGVOrderInfo(string scenarioCode, string taskCode, string jobOrderCode,string ctnrCode="", int executeState = 0)
        {
            try
            {
                AGVOrderInfo Info = new AGVOrderInfo()
                {
                    TaskCode = taskCode,
                    JobOrderCode = jobOrderCode,
                    ExecuteState = executeState,
                    ScenarioCode = scenarioCode,
                    CtnrCode = ctnrCode,

                };
                List<AGVOrderInfo> Infos = DB.Instance.AGVOrderInfoSelect(Info);//DatabaseOperation.Select<UserInfo>(a => true);
                return Infos;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取AGV任务数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 加载数据库中指定状态的AGV任务
        /// </summary>
        public List<AGVOrderInfo> SelectAGVOrderInfo(string scenarioCode, int executeState)
        {
            try
            {
                AGVOrderInfo Info = new AGVOrderInfo()
                {
                    ScenarioCode = scenarioCode,
                    ExecuteState = executeState,
                };
                List<AGVOrderInfo> Infos = DB.Instance.AGVOrderInfoSelect(Info);
                return Infos;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取AGV任务数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 加载数据库中指定状态的AGV任务数量
        /// </summary>
        public long SelectAGVOrderInfoCount(string scenarioCode, int executeState)
        {
            try
            {
                AGVOrderInfo Info = new AGVOrderInfo()
                {
                    ScenarioCode = scenarioCode,
                    ExecuteState = executeState,
                };
                long count = DB.Instance.AGVOrderInfoSelectCount(Info);
                return count;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取AGV任务数量，异常！{ex.Message}");
                return 0;
            }
        }

        #endregion

        #region IT任务信息操作
        /// <summary>
        /// 新增IT任务
        /// </summary>
        public int AddJobOrderInfo(string itOrderCode, string scenarioCode, string systemCall, string jobType, string workStation, string pn, string plant, int machineCount, string[] carriersCode, string isDone)
        {
            try
            {
                JobOrderInfo Info = new JobOrderInfo();
                if (!string.IsNullOrEmpty(itOrderCode))
                    Info.ITOrderCode = itOrderCode;
                if (!string.IsNullOrEmpty(scenarioCode))
                    Info.ScenarioCode = scenarioCode;
                if (!string.IsNullOrEmpty(systemCall))
                    Info.SystemCall = systemCall;
                if (!string.IsNullOrEmpty(jobType) && Enum.IsDefined(typeof(TaskType), jobType))
                    Info.JobType = jobType;
                if (!string.IsNullOrEmpty(workStation))
                    Info.WorkStation = workStation;
                if (!string.IsNullOrEmpty(pn))
                    Info.PN = pn;
                if (!string.IsNullOrEmpty(plant))
                    Info.Plant = plant;
                if (machineCount >= 0)
                    Info.MachineCount = machineCount;
                if (carriersCode.Length > 0)
                    Info.CarriersCode = carriersCode;
                if (!string.IsNullOrEmpty(isDone))
                    Info.IsDone = isDone;
                Info.StartTime = DateTime.Now;
                Info.EndTime = Info.StartTime;

                //写入缓存
                bool cacheres = GlobalInfo.ITOrder.TryAdd(itOrderCode, Info);
                //写入数据库
                string res1 = DB.Instance.Insert(typeof(JobOrderInfo), Info);

                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"新增IT任务信息数据出现错误！{ex.Message}");
                if (ex.Message.Contains("23505:"))//重复键违反唯一约束
                {
                    return 2;
                }
                else
                {
                    return 1;
                }

            }
        }
        /// <summary>
        /// 删除IT任务
        /// </summary>
        public int DelJobOrderInfo(string itOrderCode, string scenarioCode)
        {
            try
            {
                JobOrderInfo Info = new JobOrderInfo()
                {
                    ITOrderCode = itOrderCode,
                    ScenarioCode = scenarioCode,
                };
                //缓存
                JobOrderInfo job = new JobOrderInfo();
                GlobalInfo.ITOrder.TryRemove(itOrderCode, out job);
                if (job == null)
                {
                    List<JobOrderInfo> orders = DB.Instance.JobOrderInfoSelect(Info);
                    Info = orders[0];
                }
                else { Info = job; }
                //数据库
                string res = DB.Instance.Delete(typeof(JobOrderInfo), Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"删除IT任务信息数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 修改IT任务
        /// </summary>
        public int ChangeJobOrderInfo(string itOrderCode, string scenarioCode, string systemCall, string jobType, string workStation, string pn, string plant, int machineCount, string[] carriersCode, string isDone)
        {
            try
            {
                JobOrderInfo Info = new JobOrderInfo();
                JobOrderInfo outInfo = new JobOrderInfo();
                if (!GlobalInfo.ITOrder.TryGetValue(itOrderCode, out outInfo))
                {
                    List<JobOrderInfo> Infos = DB.Instance.JobOrderInfoSelect(new JobOrderInfo { ITOrderCode = itOrderCode });
                    if (Infos.Count <= 0)
                        return 2;
                    Info = Infos[0];
                }
                else { Info = outInfo; }
                if (!string.IsNullOrEmpty(scenarioCode))
                    Info.ScenarioCode = scenarioCode;
                if (!string.IsNullOrEmpty(systemCall))
                    Info.SystemCall = systemCall;
                if (!string.IsNullOrEmpty(jobType) && Enum.IsDefined(typeof(TaskType), jobType))
                    Info.JobType = jobType;
                if (!string.IsNullOrEmpty(workStation))
                    Info.WorkStation = workStation;
                if (!string.IsNullOrEmpty(pn))
                    Info.PN = pn;
                if (!string.IsNullOrEmpty(plant))
                    Info.Plant = plant;
                if (machineCount >= 0)
                    Info.MachineCount = machineCount;
                if (carriersCode.Length > 0)
                    Info.CarriersCode = carriersCode;
                if (!string.IsNullOrEmpty(isDone))
                    Info.IsDone = isDone;

                //数据库更新
                string res = DB.Instance.Update(typeof(JobOrderInfo), Info); //DatabaseOperation.Update<UserInfo>(userInfo);
                if (isDone == "Y") //任务完成
                {
                    GlobalInfo.ITOrder.TryRemove(itOrderCode, out Info);
                    LoggerHelper.Info($"AGV任务:{Info?.ITOrderCode}-完成,缓存删除!");
                }
                else
                {
                    //缓存更新
                    GlobalInfo.ITOrder.AddOrUpdate(itOrderCode, Info, (x, xx) => Info);
                }
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改IT任务信息数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 修改数据库IT任务完成，删除缓存中的IT任务
        /// </summary>
        public int ChangeJobOrderInfo(string itOrderCode, string isDone = "Y")
        {
            try
            {
                JobOrderInfo Info = new JobOrderInfo();
                JobOrderInfo outInfo = new JobOrderInfo();
                if (!GlobalInfo.ITOrder.TryGetValue(itOrderCode, out outInfo))
                {
                    List<JobOrderInfo> Infos = DB.Instance.JobOrderInfoSelect(new JobOrderInfo { ITOrderCode = itOrderCode });
                    if (Infos.Count <= 0)
                        return 2;
                    Info = Infos[0];
                }
                else { Info = outInfo; }

                if (!string.IsNullOrEmpty(isDone))
                    Info.IsDone = isDone;

                if (isDone == "Y") //任务完成
                {
                    Info.EndTime = DateTime.Now;
                    JobOrderInfo Info1 = new JobOrderInfo();
                    GlobalInfo.ITOrder.TryRemove(itOrderCode, out Info1);
                    //LoggerHelper.Info($"IT任务:{Info?.ITOrderCode}-完成,缓存删除-{JsonConvert.SerializeObject(Info1)}");
                }
                else
                {
                    //缓存更新
                    GlobalInfo.ITOrder.AddOrUpdate(itOrderCode, Info, (x, xx) => Info);
                }
                //数据库更新
                string res = DB.Instance.Update(typeof(JobOrderInfo), Info);

                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改AGV任务状态出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 修改数据库IT任务，增加备注
        /// </summary>
        public int JobOrdeAddRemark(string itOrderCode, string remark, string isDone = "Y")
        {
            try
            {
                JobOrderInfo Info = new JobOrderInfo();
                JobOrderInfo outInfo = new JobOrderInfo();
                if (!GlobalInfo.ITOrder.TryGetValue(itOrderCode, out outInfo))
                {
                    List<JobOrderInfo> Infos = DB.Instance.JobOrderInfoSelect(new JobOrderInfo { ITOrderCode = itOrderCode });
                    if (Infos.Count <= 0)
                        return 2;
                    Info = Infos[0];
                }
                else { Info = outInfo; }

                if (string.IsNullOrEmpty(remark))//清空备注
                    Info.Remark = remark;
                else
                    Info.Remark += remark;
                if (!string.IsNullOrEmpty(isDone))
                    Info.IsDone = isDone;

                //缓存更新
                GlobalInfo.ITOrder.AddOrUpdate(itOrderCode, Info, (x, xx) => Info);
                //数据库更新
                string res = DB.Instance.Update(typeof(JobOrderInfo), Info);

                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改AGV任务备注 出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 加载数据库中指定任务
        /// </summary>
        public JobOrderInfo SelectJobOrderInfo(string itOrderCode)
        {
            try
            {
                JobOrderInfo ResInfo = new JobOrderInfo();
                JobOrderInfo outInfo = new JobOrderInfo();
                bool res = GlobalInfo.ITOrder.TryGetValue(itOrderCode, out outInfo);
                if (!res)//缓存中未找到任务，在数据库中寻找
                {
                    List<JobOrderInfo> Infos = DB.Instance.JobOrderInfoSelect(new JobOrderInfo { ITOrderCode = itOrderCode });
                    if (Infos != null && Infos.Count > 0)
                        ResInfo = Infos[0];
                    else
                        ResInfo = null;
                }
                else { ResInfo = outInfo; }
                return ResInfo;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取IT任务信息数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 加载数据库中所有IT任务
        /// </summary>
        public List<JobOrderInfo> SelectJobOrderInfo(string itOrderCode, string scenarioCode, string plant, string isDone)
        {
            try
            {
                JobOrderInfo Info = new JobOrderInfo()
                {
                    ITOrderCode = itOrderCode,
                    ScenarioCode = scenarioCode,
                    Plant = plant,
                    IsDone = isDone
                };
                List<JobOrderInfo> Infos = DB.Instance.JobOrderInfoSelect(Info);
                return Infos;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取IT任务信息数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 加载数据库中所有IT任务数量
        /// </summary>
        public long SelectJobOrderInfoCount(string itOrderCode, string scenarioCode, string plant, string isDone)
        {
            try
            {
                JobOrderInfo Info = new JobOrderInfo()
                {
                    ITOrderCode = itOrderCode,
                    ScenarioCode = scenarioCode,
                    Plant = plant,
                    IsDone = isDone
                };
                long count = DB.Instance.JobOrderInfoSelectCount(Info);
                return count;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取IT任务数量，异常！{ex.Message}");
                return 0;
            }
        }
        #endregion

        #region IT任务-AGV任务联表操作
        /// <summary>
        /// 新增IT任务-AGV任务关系
        /// </summary>
        public int AddOrdersTable(string agvOrderCode, string jobOrderCode)
        {
            try
            {
                OrdersTable Info = new OrdersTable();
                OrdersTable outInfo = new OrdersTable();
                bool res = GlobalInfo.OrdersTable.TryGetValue(agvOrderCode, out outInfo);
                if (!string.IsNullOrEmpty(jobOrderCode))
                    Info.JobOrderCode = jobOrderCode;
                if (!string.IsNullOrEmpty(agvOrderCode))
                    Info.AGVOrderCode = agvOrderCode;
                if (res)
                {
                    //缓存更新
                    GlobalInfo.OrdersTable.AddOrUpdate(jobOrderCode, Info, (x, xx) => Info);
                    //数据库更新
                    string res1 = DB.Instance.Update(typeof(OrdersTable), Info);
                }
                else
                {
                    //写入缓存
                    bool cacheres = GlobalInfo.OrdersTable.TryAdd(jobOrderCode, Info);
                    //写入数据库
                    string res1 = DB.Instance.Insert(typeof(OrdersTable), Info);
                }
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"新增任务关联表数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 删除关联表任务
        /// </summary>
        public int DelOrdersTable(string agvOrderCode, string jobOrderCode)
        {
            try
            {
                OrdersTable Info = new OrdersTable()
                {
                    AGVOrderCode = agvOrderCode,
                    JobOrderCode = jobOrderCode,
                };
                //缓存
                GlobalInfo.OrdersTable.TryRemove(agvOrderCode, out Info);
                //数据库
                string res = DB.Instance.Delete(typeof(OrdersTable), Info);

                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"删除任务关联表数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 修改关联表任务
        /// </summary>
        public int ChangeOrdersTable(string agvOrderCode, string jobOrderCode)
        {
            try
            {
                OrdersTable Info = new OrdersTable();
                OrdersTable outInfo = new OrdersTable();
                if (!GlobalInfo.OrdersTable.TryGetValue(agvOrderCode, out outInfo))
                {
                    List<OrdersTable> Infos = DB.Instance.OrdersInfoSelect(new OrdersTable { AGVOrderCode = agvOrderCode });
                    if (Infos.Count <= 0)
                        return 2;
                    Info = Infos[0];
                }
                else { Info = outInfo; }
                if (!string.IsNullOrEmpty(jobOrderCode))
                    Info.JobOrderCode = jobOrderCode;

                //数据库更新
                string res = DB.Instance.Update(typeof(JobOrderInfo), Info);

                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改任务关联表出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 加载数据库中指定任务
        /// </summary>
        public OrdersTable SelectOrdersTable(string agvOrderCode)
        {
            try
            {
                OrdersTable ResInfo = new OrdersTable();
                OrdersTable outInfo = new OrdersTable();
                bool res = GlobalInfo.OrdersTable.TryGetValue(agvOrderCode, out outInfo);
                if (res == false)//缓存中未找到任务，在数据库中寻找
                {
                    List<OrdersTable> Infos = DB.Instance.OrdersInfoSelect(new OrdersTable { AGVOrderCode = agvOrderCode });
                    if (Infos.Count > 0)
                        ResInfo = Infos[0];
                    else
                        ResInfo = null;
                }
                else { ResInfo = outInfo; }
                return ResInfo;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取任务关联表信息数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 加载数据库关联表所有IT任务
        /// </summary>
        public List<OrdersTable> SelectOrdersTable(string agvOrderCode, string jobOrderCode)
        {
            try
            {
                OrdersTable Info = new OrdersTable()
                {
                    JobOrderCode = jobOrderCode,
                    AGVOrderCode = agvOrderCode
                };
                List<OrdersTable> Infos = DB.Instance.OrdersInfoSelect(Info);
                return Infos;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取数据库关联表信息数据，异常！{ex.Message}");
                return null;
            }
        }
        #endregion
    }
}