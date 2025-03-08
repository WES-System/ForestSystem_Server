using ForestSystem_Server.Entities;
using ForestSystem_Server.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Dao
{
    public class ManageAGV
    {
        public static ManageAGV Instance = new ManageAGV();

        #region AGV信息操作
        /// <summary>
        /// 新增AGV数据
        /// </summary>
        /// <param name="aGVCode">AGV编码 必填</param>
        /// <param name="scenarioCode">所属场景 必填</param>
        /// <param name="areaCode">所属区域 必填</param>
        /// <returns></returns>
        public string AddAGVStateInfo(string aGVCode, string scenarioCode)
        {
            string res = "";
            try
            {
                AGVStateInfo Info = new AGVStateInfo()
                {
                    AGVCode = aGVCode,
                    ScenarioCode = scenarioCode,
                };
                res = DB.Instance.Insert(typeof(AGVStateInfo), Info);
                //写入缓存
                GlobalInfo.AGVStatus.AddOrUpdate(aGVCode, Info, (x, xx) => Info);
                return res;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"新增AGV状态数据出现错误！{(ex.Message.Contains("23505") ? "增加数据主键重复" : ex.Message)}");
                if (ex.Message.Contains("23505"))//重复键违反唯一约束
                {
                    res = "增加数据主键重复";
                }
                else
                {
                    res = "数据库异常";
                }
                return res;
            }
        }
        /// <summary>
        /// 删除AGV数据
        /// </summary>
        public int DelAGVStateInfo(string aGVCode, string scenarioCode)
        {
            try
            {
                AGVStateInfo Info = new AGVStateInfo()
                {
                    AGVCode = aGVCode,
                    ScenarioCode = scenarioCode,
                };
                string res = DB.Instance.Delete(typeof(AGVStateInfo), Info);
                //删除缓存
                GlobalInfo.AGVStatus.TryRemove(aGVCode, out Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"删除AGV状态数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 修改AGV状态信息
        /// </summary>
        /// <param name="aGVCode">AGV编码 必填</param>
        /// <param name="scenarioCode">所属场景 必填</param>
        /// <param name="areaCode">所属区域 必填</param>
        /// <param name="executeState">任务状态</param>
        /// <param name="taskID">当前任务编号</param>
        /// <param name="toLocation">目标点位</param>
        /// <param name="battery">电量</param>
        /// <param name="direction">机器人方向(范围 -180~360 度)</param>
        /// <param name="exclude">是否已被排除 被排除后不接受新任务（ 1-排除， 0-正常）</param>
        /// <param name="excludeStr">正常</param>
        /// <param name="podCode">背货架的编号</param>
        /// <param name="podDir">背货架的方向</param>
        /// <param name="posX">机器人 x 坐标   单位:毫米</param>
        /// <param name="PosY">机器人 y 坐标   单位:毫米</param>
        /// <param name="RobotIp">机器人IP</param>
        /// <param name="Stop">是否暂停 0-否 1-是</param>
        /// <returns></returns>
        public int ChangeAGVStateInfo(string aGVCode, string scenarioCode, string executeState = null, string taskID = null,
                                 string toLocation = null, string battery = null, string direction = null, string exclude = null, string excludeStr = null,
                                 string podCode = null, string podDir = null, string posX = null, string PosY = null, string RobotIp = null, string Stop = null)
        {
            try
            {
                AGVStateInfo Info = new AGVStateInfo();
                AGVStateInfo outInfo = new AGVStateInfo();
                if (!GlobalInfo.AGVStatus.TryGetValue(aGVCode, out outInfo))
                {
                    List<AGVStateInfo> Infos = DB.Instance.AGVStateSelect(new AGVStateInfo { AGVCode = aGVCode });
                    if (Infos.Count <= 0)
                        return 2;
                    Info = Infos[0];
                }
                else { Info = outInfo; }

                if (!string.IsNullOrEmpty(scenarioCode))
                    Info.ScenarioCode = scenarioCode;
                if (!string.IsNullOrEmpty(executeState))
                    Info.ExecuteState = executeState;
                if (!string.IsNullOrEmpty(taskID))
                    Info.TaskID = taskID;
                if (!string.IsNullOrEmpty(toLocation))
                    Info.ToLocation = toLocation;
                if (!string.IsNullOrEmpty(battery))
                    Info.Battery = battery;
                if (!string.IsNullOrEmpty(direction))
                    Info.Direction = direction;
                if (!string.IsNullOrEmpty(exclude))
                    Info.Exclude = exclude;
                if (!string.IsNullOrEmpty(excludeStr))
                    Info.ExcludeStr = excludeStr;
                if (!string.IsNullOrEmpty(podCode))
                    Info.PodCode = podCode;
                if (!string.IsNullOrEmpty(podDir))
                    Info.PodDir = podDir;
                if (!string.IsNullOrEmpty(posX))
                    Info.PosX = posX;
                if (!string.IsNullOrEmpty(PosY))
                    Info.PosY = PosY;
                if (!string.IsNullOrEmpty(RobotIp))
                    Info.RobotIp = RobotIp;
                if (!string.IsNullOrEmpty(Stop))
                    Info.Stop = Stop;

                string res = DB.Instance.Update(typeof(AGVStateInfo), Info);
                //缓存更新
                GlobalInfo.AGVStatus.AddOrUpdate(aGVCode, Info, (x, xx) => Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改AGV状态数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 加载数据库中指定AVG
        /// </summary>
        public AGVStateInfo SelectAGVStateInfo(string aGVCode, string scenarioCode)
        {
            try
            {
                AGVStateInfo ResInfo = new AGVStateInfo();
                AGVStateInfo outInfo = new AGVStateInfo();
                if (!GlobalInfo.AGVStatus.TryGetValue(aGVCode, out outInfo))
                {
                    List<AGVStateInfo> Infos = DB.Instance.AGVStateSelect(new AGVStateInfo { AGVCode = aGVCode, ScenarioCode = scenarioCode });
                    if (Infos.Count > 0)
                        ResInfo = Infos[0];
                }
                else { ResInfo = outInfo; }
                return ResInfo;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取AGV{aGVCode}状态数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 加载数据库中AVG
        /// </summary>
        public List<AGVStateInfo> SelectAGVStateInfo(string aGVCode, string scenarioCode, string executeState, int page = 1, int limit = 10000)
        {
            try
            {
                AGVStateInfo Info = new AGVStateInfo()
                {
                    AGVCode = aGVCode,
                    ScenarioCode = scenarioCode,
                    ExecuteState = executeState
                };
                List<AGVStateInfo> Infos = DB.Instance.AGVStateSelect(Info);
                return Infos;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取AGV状态数据，异常！{ex.Message}");
                return null;
            }
        }
        public long SelectAGVStateInfoCount(string aGVCode, string scenarioCode, string executeState)
        {
            try
            {
                AGVStateInfo Info = new AGVStateInfo()
                {
                    AGVCode = aGVCode,
                    ScenarioCode = scenarioCode,
                    ExecuteState = executeState
                };
                long count = DB.Instance.AGVStateSelectCount(Info);
                return count;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取AGV状态数量，异常！{ex.Message}");
                return 0;
            }
        }
        #endregion

        #region AGV模板操作
        /// <summary>
        /// 新增AGV模板数据
        /// </summary>
        /// <param name="taskName">模板名 必填</param>
        /// <param name="ITtaskType">IT交互传入TaskType 必填</param>
        /// <param name="scenarioCode">所属场景 必填</param>
        /// <param name="aGVType">AGV类型</param>
        /// <param name="ctnrType">容器类型</param>
        /// <param name="startArea">起点区域</param>
        /// <param name="endArea">终点区域</param>
        /// <param name="taskMode">任务模式</param>
        /// <param name="taskType">任务类型（与RCS-2000配置的主任务类型编号一致）</param>
        /// <param name="priority">y优先级</param>
        /// <returns></returns>
        public string AddAGVTemplatInfo(string taskName, string jobTaskType, string scenarioCode, string aGVType, string ctnrType, string startArea, string midArea, string endArea, string taskMode, string taskType, string secendTaskType, string threeTaskType, string priority)
        {
            string res = "";
            try
            {
                AGVTemplateInfo Info = new AGVTemplateInfo()
                {
                    TaskName = taskName,
                    JobTaskType = jobTaskType,
                    ScenarioCode = scenarioCode,
                    AGVType = aGVType,
                    CtnrType = ctnrType,
                    StartArea = startArea,
                    MidArea = midArea,
                    EndArea = endArea,
                    TaskMode = taskMode,
                    TaskType = taskType,
                    SecendTaskType = secendTaskType,
                    ThreeTaskType = threeTaskType,
                    Priority = priority
                };
                //DatabaseOperation.Insert<UserInfo>(userInfo);
                res = DB.Instance.Insert(typeof(AGVTemplateInfo), Info);
                //写入缓存
                bool cacheres = GlobalInfo.AGVTemplates.TryAdd(taskName, Info);
                return res;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"新增AGV模板数据出现错误！{ex.Message}");
                if (ex.Message.Contains("23505:"))
                {
                    res = "增加数据主键重复";
                }
                else
                {
                    res = "数据库异常";
                }
                return res;
            }
        }
        /// <summary>
        /// 删除AGV模板数据
        /// </summary>
        public int DelAGVTemplatInfo(int id, string taskName, string scenarioCode, string startArea, string midArea, string endArea, string taskType)
        {
            try
            {
                AGVTemplateInfo Info = new AGVTemplateInfo()
                {
                    ID=id,
                    TaskName = taskName,
                    ScenarioCode = scenarioCode,
                    StartArea = startArea,
                    MidArea = midArea,
                    EndArea = endArea,
                    TaskType = taskType,
                };
                string res = DB.Instance.Delete(typeof(AGVTemplateInfo), Info);
                //删除缓存
                GlobalInfo.AGVTemplates.TryRemove(taskName, out Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"删除AGV状态数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 修改AGV模板信息
        /// </summary>
        /// <param name="taskName">模板名 必填</param>
        /// <param name="scenarioCode">所属场景 必填</param>
        /// <param name="aGVType">AGV类型</param>
        /// <param name="ctnrType">容器类型</param>
        /// <param name="startArea">起点区域</param>
        /// <param name="midArea">中间区域</param>
        /// <param name="endArea">终点区域</param>
        /// <param name="taskMode">任务模式</param>
        /// <param name="taskType">任务类型（与RCS-2000配置的主任务类型编号一致）</param>
        /// <param name="priority">y优先级</param>
        /// <returns></returns>
        public int ChangeAGVTemplatInfo(string taskName, string scenarioCode, string aGVType, string ctnrType, string startArea, string midArea, string endArea, string taskMode, string taskType, string secendTaskType, string threeTaskType, string priority)
        {
            try
            {
                AGVTemplateInfo Info = new AGVTemplateInfo();
                AGVTemplateInfo outInfo = new AGVTemplateInfo();
                if (!GlobalInfo.AGVTemplates.TryGetValue(taskName, out outInfo))
                {
                    List<AGVTemplateInfo> Infos = DB.Instance.AGVTemplateInfoSelect(new AGVTemplateInfo { TaskName = taskName });
                    if (Infos.Count <= 0)
                        return 2;
                    Info = Infos[0];
                }
                else { Info = outInfo; }
                if (!string.IsNullOrEmpty(scenarioCode))
                    Info.ScenarioCode = scenarioCode;
                if (!string.IsNullOrEmpty(aGVType))
                    Info.AGVType = aGVType;
                if (!string.IsNullOrEmpty(ctnrType))
                    Info.CtnrType = ctnrType;
                if (!string.IsNullOrEmpty(startArea))
                    Info.StartArea = startArea;
                if (!string.IsNullOrEmpty(midArea))
                    Info.MidArea = midArea;
                if (!string.IsNullOrEmpty(endArea))
                    Info.EndArea = endArea;
                if (!string.IsNullOrEmpty(taskMode))
                    Info.TaskMode = taskMode;
                if (!string.IsNullOrEmpty(taskType))
                    Info.TaskType = taskType;
                if (!string.IsNullOrEmpty(secendTaskType))
                    Info.SecendTaskType = secendTaskType;
                if (!string.IsNullOrEmpty(threeTaskType))
                    Info.ThreeTaskType = threeTaskType;
                if (!string.IsNullOrEmpty(priority))
                    Info.Priority = priority;

                string res = DB.Instance.Update(typeof(AGVTemplateInfo), Info);
                //缓存更新
                GlobalInfo.AGVTemplates.AddOrUpdate(taskName, Info, (x, xx) => Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改AGV状态数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 加载指定AGV模板
        /// </summary>
        public AGVTemplateInfo SelectAGVTemplatInfo(int id)
        {
            try
            {
                List<AGVTemplateInfo> Infos = DB.Instance.AGVTemplateInfoSelect(new AGVTemplateInfo {ID=id });
                if (Infos.Count > 0)
                    return Infos[0];
                else
                    return null;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取AGV模板数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 加载指定AGV模板
        /// </summary>
        public AGVTemplateInfo SelectAGVTemplatInfo(string taskName)
        {
            try
            {
                AGVTemplateInfo ResInfo = new AGVTemplateInfo();
                AGVTemplateInfo outInfo = new AGVTemplateInfo();
                if (!GlobalInfo.AGVTemplates.TryGetValue(taskName, out outInfo))
                {
                    List<AGVTemplateInfo> Infos = DB.Instance.AGVTemplateInfoSelect(new AGVTemplateInfo { TaskName = taskName });
                    if (Infos.Count > 0)
                        ResInfo = Infos[0];
                }
                else { ResInfo = outInfo; }
                return ResInfo;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取AGV模板数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 加载数据库中所有场景
        /// </summary>
        public List<AGVTemplateInfo> SelectAGVTemplatInfo(string taskName, string scenarioCode, string aGVType, string ctnrType, string startArea, string midArea, string endArea, string taskMode, string taskType, string priority, int page = 1, int limit = 10000)
        {
            try
            {
                AGVTemplateInfo Info = new AGVTemplateInfo()
                {
                    TaskName = taskName,
                    ScenarioCode = scenarioCode,
                    AGVType = aGVType,
                    CtnrType = ctnrType,
                    StartArea = startArea,
                    MidArea = midArea,
                    EndArea = endArea,
                    TaskMode = taskMode,
                    TaskType = taskType,
                    Priority = priority
                };
                List<AGVTemplateInfo> Infos = DB.Instance.AGVTemplateInfoSelect(Info,page,limit);//DatabaseOperation.Select<UserInfo>(a => true);
                return Infos;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取AGV状态数据，异常！{ex.Message}");
                return null;
            }
        }
        public long SelectAGVTemplatInfoCount(string taskName, string scenarioCode, string aGVType, string ctnrType, string startArea, string midArea, string endArea, string taskMode, string taskType, string priority)
        {
            try
            {
                AGVTemplateInfo Info = new AGVTemplateInfo()
                {
                    TaskName = taskName,
                    ScenarioCode = scenarioCode,
                    AGVType = aGVType,
                    CtnrType = ctnrType,
                    StartArea = startArea,
                    MidArea = midArea,
                    EndArea = endArea,
                    TaskMode = taskMode,
                    TaskType = taskType,
                    Priority = priority
                };
                long count = DB.Instance.AGVTemplateInfoSelectCount(Info);
                return count;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取AGV模板数量，异常！{ex.Message}");
                return 0;
            }
        }
        #endregion
    }
}