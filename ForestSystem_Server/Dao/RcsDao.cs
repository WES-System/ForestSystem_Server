using ForestSystem_Server.Entities;
using ForestSystem_Server.Helper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForestSystem_Server.Dao
{
    class RcsDao
    {
        HttpHelper httpr = new HttpHelper();
        public static RcsDao Instance = new RcsDao();

        /// <summary>
        /// 生成任务单。
        /// 上层系统平台发送调度请求, RCS 通过请求参数, 生成调度 AGV 任务单。
        /// 生成所有车型的搬运任务
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        public AGVResEntity GenAgvSchedulingTask(AGVRequestEntity request, string RCSAddress = @"http://10.60.209.53:8182/rcms/services/rest/hikRpcService", string scenarioCode = "LCM")
        {
            try
            {
                string Url = RCSAddress + "/genAgvSchedulingTask";
                //LoggerHelper.Info("RCS服务器-任务生成地址=" + Url);
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["taskTyp"] = request.taskTyp;              //必填
                body["ctnrTyp"] = request.ctnrTyp;
                body["ctnrCode"] = request.ctnrCode;
                body["ctnrNum"] = request.ctnrNum;
                body["taskMode"] = request.taskMode;
                body["wbCode"] = request.wbCode;
                body["positionCodePath"] = request.positionCodePath;
                body["podCode"] = request.podCode;
                body["podDir"] = request.podDir;
                body["podTyp"] = request.podTyp;
                body["materialLot"] = request.materialLot;
                body["priority"] = request.priority;
                body["taskCode"] = request.taskCode;
                body["agvCode"] = request.agvCode;
                body["groupId"] = request.groupId;
                body["agvTyp"] = request.agvTyp;
                body["positionSelStrategy"] = request.positionSelStrategy;
                DateTime startTime = DateTime.Now;
                string data = "";
                AGVResEntity resData = new AGVResEntity();
                if (ConfigAdapter.Instance.Config.RCSEnable == "true" || ConfigAdapter.Instance.Config.RCSEnable == "1")
                {
                    data = JsonConvert.SerializeObject(body);
                    var res = httpr.SendMessageToRCS2000(Url, 20000, data);
                    resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
                }
                else
                {
                    resData = new AGVResEntity { Code = "0" };
                }
                DateTime endTime = DateTime.Now;
                LoggerHelper.APISendMessageLog(scenarioCode, request.reqCode, "GenAgvSchedulingTask", Url, resData.Code == "0" ? "成功" : "失败", data, JsonConvert.SerializeObject(resData), startTime, endTime);

                return resData;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        /// <summary>
        /// 继续执行任务。
        /// 上层系统平台发送继续调度请求，RCS-2000 获取 AGV 下一个动作，继续执行。
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        public AGVResEntity ContinueTask(AGVRequestEntity request, string RCSAddress = @"http://10.60.209.53:8182/rcms/services/rest/hikRpcService", string scenarioCode = "LCM")
        {
            try
            {
                string Url = RCSAddress + "/continueTask";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = "admin";
                body["podCode"] = string.IsNullOrEmpty(request.podCode) ? "" : request.podCode;
                body["agvCode"] = string.IsNullOrEmpty(request.agvCode) ? "" : request.agvCode;
                body["taskCode"] = request.taskCode;
                DateTime startTime = DateTime.Now;
                string data = "";
                AGVResEntity resData = new AGVResEntity();
                if (ConfigAdapter.Instance.Config.RCSEnable == "true" || ConfigAdapter.Instance.Config.RCSEnable == "1")
                {
                    data = JsonConvert.SerializeObject(body);
                    var res = httpr.SendMessageToRCS2000(Url, 20000, data);
                    resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
                }
                else
                {
                    resData = new AGVResEntity { Code = "0" };
                }
                LoggerHelper.APISendMessageLog(scenarioCode, request.reqCode, "continueTask", Url, resData.Code == "0" ? "成功" : "失败", data, JsonConvert.SerializeObject(resData), startTime, DateTime.Now);

                return resData;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        /// <summary>
        /// 取消任务。
        /// 通过正在执行的任务编号,取消该任务,不再执行，
        /// AGV 如果背着货架, 
        /// 取消类型为 0 时，会把货架直接放在路上, AGV 为空闲状态，需要人工介入发指令搬走或拖走货架；
        /// 取消类型为 1 时，称为软取消， AGV 仍然背着货架，通过货架所属库区或回库区域执行回库指令，如果回库区域没有位置，返回错误信息，取消不成功。
        /// CTU 取到料箱后取消，
        /// 取消类型为 0 时，会把料箱留在 CTU 上，需要人工取走；
        /// 取消类型为 1 时，CTU 将料箱搬回指定的区域的空仓位，若区域没位置，返回错误信息，取消不成功。
        /// CTU 只能软取消回库区，支持双伸位场景，不支持软取消回输送线等工作位。
        /// 叉车、辊筒车不支持软取消
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        public AGVResEntity CancelTask(AGVRequestEntity request, string RCSAddress = @"http://10.60.209.53:8182/rcms/services/rest/hikRpcService", string scenarioCode = "LCM")
        {
            try
            {
                string Url = RCSAddress + "/cancelTask";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["forceCancel"] = request.forceCancel;
                body["matterArea"] = request.matterArea;
                body["agvCode"] = request.agvCode;
                body["taskCode"] = request.taskCode;
                DateTime startTime = DateTime.Now;
                string data = "";
                AGVResEntity resData = new AGVResEntity();
                if (ConfigAdapter.Instance.Config.RCSEnable == "true" || ConfigAdapter.Instance.Config.RCSEnable == "1")
                {
                    data = JsonConvert.SerializeObject(body);
                    var res = httpr.SendMessageToRCS2000(Url, 20000, data);
                    resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
                }
                else
                {
                    resData = new AGVResEntity { Code = "0" };
                }
                LoggerHelper.APISendMessageLog(scenarioCode, request.reqCode, "cancelTask", Url, resData.Code == "0" ? "成功" : "失败", data, JsonConvert.SerializeObject(resData), startTime, DateTime.Now);

                return resData;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        /// <summary>
        /// 任务优先级设置。
        /// 设置任务优先级(1~127 级),值越大,优先级越高。
        /// 优先级生效仅在系统中 AGV 数量不足，存在多个优先级不同的任务时候，会按照优先级的先后
        /// 顺序分配 AGV 执行。
        /// 如果设置优先级失败，则全部失败。
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        public AGVResEntity SetTaskPriority(AGVRequestEntity request, string RCSAddress = @"http://10.60.209.53:8182/rcms/services/rest/hikRpcService", string scenarioCode = "LCM")
        {
            try
            {
                string Url = RCSAddress + "/setTaskPriority";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;                              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["priorities"] = request.priorities;             //必填
                DateTime startTime = DateTime.Now;
                string data = "";
                AGVResEntity resData = new AGVResEntity();
                if (ConfigAdapter.Instance.Config.RCSEnable == "true" || ConfigAdapter.Instance.Config.RCSEnable == "1")
                {
                    data = JsonConvert.SerializeObject(body);
                    var res = httpr.SendMessageToRCS2000(Url, 20000, data);
                    resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
                }
                else
                {
                    resData = new AGVResEntity { Code = "0" };
                }
                LoggerHelper.APISendMessageLog(scenarioCode, request.reqCode, "setTaskPriority", Url, resData.Code == "0" ? "成功" : "失败", data, JsonConvert.SerializeObject(resData), startTime, DateTime.Now);

                return resData;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        /// <summary>
        /// 货架与位置绑定、解绑。
        /// 货架与储位的关系绑定和解绑, 绑定后系统可以通过货架找到对应位置，货架编号记录在点位上，解绑时货架编号从点位上清空。
        /// </summary>
        /// <param name="request">请求参数</param>
        public AGVResEntity BindPodAndBerth(AGVRequestEntity request, string RCSAddress = @"http://10.60.209.53:8182/rcms/services/rest/hikRpcService", string scenarioCode = "LCM")
        {
            try
            {
                string Url = RCSAddress + "/bindPodAndBerth";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["podCode"] = request.podCode;              //必填
                body["positionCode"] = request.positionCode;    //必填
                body["podDir"] = request.podDir;
                body["characterValue"] = request.characterValue;
                body["indBind"] = request.indBind;              //必填
                DateTime startTime = DateTime.Now;
                string data = "";
                AGVResEntity resData = new AGVResEntity();
                if (ConfigAdapter.Instance.Config.RCSEnable == "true" || ConfigAdapter.Instance.Config.RCSEnable == "1")
                {
                    data = JsonConvert.SerializeObject(body);
                    var res = httpr.SendMessageToRCS2000(Url, 20000, data);
                    resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
                }
                else
                {
                    resData = new AGVResEntity { Code = "0" };
                }
                LoggerHelper.APISendMessageLog(scenarioCode, request.reqCode, "bindPodAndBerth", Url, resData.Code == "0" ? "成功" : "失败", data, JsonConvert.SerializeObject(resData), startTime, DateTime.Now);

                return resData;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        /// <summary>
        /// 货架与物料绑定、解绑。
        /// 货架与物料批次的关系绑定, 系统可以通过物料批次找到对应货架。
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        public AGVResEntity BindPodAndMat(AGVRequestEntity request, string RCSAddress = @"http://10.60.209.53:8182/rcms/services/rest/hikRpcService", string scenarioCode = "LCM")
        {
            try
            {
                string Url = RCSAddress + "/bindPodAndMat";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["podCode"] = request.podCode;              //必填
                body["materialLot"] = request.materialLot;      //必填
                body["indBind"] = request.indBind;      //必填
                DateTime startTime = DateTime.Now;
                string data = "";
                AGVResEntity resData = new AGVResEntity();
                if (ConfigAdapter.Instance.Config.RCSEnable == "true" || ConfigAdapter.Instance.Config.RCSEnable == "1")
                {
                    data = JsonConvert.SerializeObject(body);
                    var res = httpr.SendMessageToRCS2000(Url, 20000, data);
                    resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
                }
                else
                {
                    resData = new AGVResEntity { Code = "0" };
                }
                LoggerHelper.APISendMessageLog(scenarioCode, request.reqCode, "bindPodAndMat", Url, resData.Code == "0" ? "成功" : "失败", data, JsonConvert.SerializeObject(resData), startTime, DateTime.Now);

                return resData;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        /// <summary>
        /// 位置禁用与启用。
        /// 位置禁用与启用, 位置禁用后, 从区域中寻找位置时, 不能被找到。
        /// </summary>
        /// <param name="request"></param>
        public AGVResEntity LockPosition(AGVRequestEntity request, string RCSAddress = @"http://10.60.209.53:8182/rcms/services/rest/hikRpcService", string scenarioCode = "LCM")
        {
            try
            {
                string Url = RCSAddress + "/lockPosition";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["positionCode"] = request.positionCode;    //必填
                body["indBind"] = request.indBind;              //必填
                DateTime startTime = DateTime.Now;
                string data = "";
                AGVResEntity resData = new AGVResEntity();
                if (ConfigAdapter.Instance.Config.RCSEnable == "true" || ConfigAdapter.Instance.Config.RCSEnable == "1")
                {
                    data = JsonConvert.SerializeObject(body);
                    var res = httpr.SendMessageToRCS2000(Url, 20000, data);
                    resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
                }
                else
                {
                    resData = new AGVResEntity { Code = "0" };
                }
                LoggerHelper.APISendMessageLog(scenarioCode, request.reqCode, "lockPosition", Url, resData.Code == "0" ? "成功" : "失败", data, JsonConvert.SerializeObject(resData), startTime, DateTime.Now);

                return resData;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        /// <summary>
        /// 地图位置信息同步。
        /// 全量同步地码数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public AGVMapResEntity SyncMapDatas(AGVRequestEntity request, string RCSAddress = @"http://10.60.209.53:8182/rcms/services/rest/hikRpcService", string scenarioCode = "LCM")
        {
            try
            {
                string Url = RCSAddress + "/syncMapDatas";
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["mapDataCode"] = request.mapDataCode;
                body["mapShortName"] = request.mapShortName;    //必填
                body["dataTyp"] = request.dataTyp;
                DateTime startTime = DateTime.Now;
                string data = "";
                AGVMapResEntity resData = new AGVMapResEntity();
                if (ConfigAdapter.Instance.Config.RCSEnable == "true" || ConfigAdapter.Instance.Config.RCSEnable == "1")
                {
                    data = JsonConvert.SerializeObject(body);
                    var res = httpr.SendMessageToRCS2000(Url, 20000, data);
                    resData = JsonConvert.DeserializeObject<AGVMapResEntity>(res);
                }
                else
                {
                    resData = new AGVMapResEntity { code = "0" };
                }
                LoggerHelper.APISendMessageLog(scenarioCode, request.reqCode, "syncMapDatas", Url, resData.code == "0" ? "成功" : "失败", data, JsonConvert.SerializeObject(resData), startTime, DateTime.Now);

                return resData;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        /// <summary>
        /// 查询货架储位与物料批次关系。
        /// 查询货架\储位与物料批次绑定关系，
        /// 货架,位置,批次,地图简称不能同时为空
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PodBerthMatResEntity QueryPodBerthAndMat(AGVRequestEntity request, string RCSAddress = @"http://10.60.209.53:8182/rcms/services/rest/hikRpcService", string scenarioCode = "LCM")
        {
            try
            {
                string Url = RCSAddress + "/queryPodBerthAndMat";
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["podCode"] = request.podCode;
                body["materialLot"] = request.materialLot;
                body["positionCode"] = request.positionCode;
                body["areaCode"] = request.areaCode;
                body["mapShortName"] = request.mapShortName;
                DateTime startTime = DateTime.Now;
                string data = "";
                PodBerthMatResEntity resData = new PodBerthMatResEntity();
                if (ConfigAdapter.Instance.Config.RCSEnable == "true" || ConfigAdapter.Instance.Config.RCSEnable == "1")
                {
                    data = JsonConvert.SerializeObject(body);
                    var res = httpr.SendMessageToRCS2000(Url, 20000, data);
                    resData = JsonConvert.DeserializeObject<PodBerthMatResEntity>(res);
                }
                else
                {
                    resData = new PodBerthMatResEntity { code = "0" };
                }
                LoggerHelper.APISendMessageLog(scenarioCode, request.reqCode, "queryPodBerthAndMat", Url, resData.code == "0" ? "成功" : "失败", data, JsonConvert.SerializeObject(resData), startTime, DateTime.Now);

                return resData;

            }
            catch (Exception e)
            {
                throw e;
            }
        }
        /// <summary>
        /// 仓位禁用与启用。
        /// 该接口用做批量禁用启用仓位，要么全部更新成功，要么全部更新失败。生成货架初始化的仓位都是已启用状态的。
        /// </summary>
        /// <param name="request"></param>
        public AGVResEntity BlockStgBin(AGVRequestEntity request, string RCSAddress = @"http://10.60.209.53:8182/rcms/services/rest/hikRpcService", string scenarioCode = "LCM")
        {
            string Url = RCSAddress + "/blockStgBin";
            //创建应答接收管理
            Dictionary<string, object> body = new Dictionary<string, object>();
            body["reqCode"] = request.reqCode;              //必填
            body["reqTime"] = request.reqTime;
            body["clientCode"] = request.clientCode;
            body["tokenCode"] = request.tokenCode;
            body["data"] = request.data1.ToString();                   //必填
            DateTime startTime = DateTime.Now;
            string data = "";
            AGVResEntity resData = new AGVResEntity();
            if (ConfigAdapter.Instance.Config.RCSEnable == "true" || ConfigAdapter.Instance.Config.RCSEnable == "1")
            {
                data = JsonConvert.SerializeObject(body);
                var res = httpr.SendMessageToRCS2000(Url, 20000, data);
                resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
            }
            else
            {
                resData = new AGVResEntity { Code = "0" };
            }
            LoggerHelper.APISendMessageLog(scenarioCode, request.reqCode, "blockStgBin", Url, resData.Code == "0" ? "成功" : "失败", data, JsonConvert.SerializeObject(resData), startTime, DateTime.Now);

            return resData;
        }
        /// <summary>
        /// 容器与仓位绑定与解绑。
        /// 仓位与容器的关系绑定, 容器类型编号写入仓位表。
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public AGVResEntity BindCtnrAndBin(AGVRequestEntity request, string RCSAddress = @"http://10.60.209.53:8182/rcms/services/rest/hikRpcService", string scenarioCode = "LCM")
        {
            try
            {
                string Url = RCSAddress + "/bindCtnrAndBin";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["ctnrCode"] = request.ctnrCode;
                body["ctnrTyp"] = request.ctnrTyp;
                body["stgBinCode"] = request.stgBinCode;        //必填
                body["binName"] = request.binName;
                body["characterValue"] = request.characterValue;
                body["positionCode"] = request.positionCode;
                body["indBind"] = request.indBind;
                DateTime startTime = DateTime.Now;
                string data = "";
                AGVResEntity resData = new AGVResEntity();
                if (ConfigAdapter.Instance.Config.RCSEnable == "true" || ConfigAdapter.Instance.Config.RCSEnable == "1")
                {
                    data = JsonConvert.SerializeObject(body);
                    var res = httpr.SendMessageToRCS2000(Url, 20000, data);
                    resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
                }
                else
                {
                    resData = new AGVResEntity { Code = "0" };
                }
                LoggerHelper.APISendMessageLog(scenarioCode, request.reqCode, "bindCtnrAndBin", Url, resData.Code == "0" ? "成功" : "失败", data, JsonConvert.SerializeObject(resData), startTime, DateTime.Now);

                return resData;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        /// <summary>
        /// 查询任务状态。
        /// 通过任务编号查询任务当前执行状态，支持批量查询。
        /// </summary>
        /// <param name="request"></param>
        public AGVTaskResEntity QueryTaskStatus(AGVRequestEntity request, string RCSAddress = @"http://10.60.209.53:8182/rcms/services/rest/hikRpcService", string scenarioCode = "LCM")
        {
            try
            {
                string Url = RCSAddress + "/queryTaskStatus";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["taskCodes"] = request.taskCodes;          //必填
                body["agvCode"] = request.agvCode;
                DateTime startTime = DateTime.Now;
                string data = "";
                AGVTaskResEntity resData = new AGVTaskResEntity();
                if (ConfigAdapter.Instance.Config.RCSEnable == "true" || ConfigAdapter.Instance.Config.RCSEnable == "1")
                {
                    data = JsonConvert.SerializeObject(body);
                    var res = httpr.SendMessageToRCS2000(Url, 20000, data);
                    resData = JsonConvert.DeserializeObject<AGVTaskResEntity>(res);
                }
                else
                {
                    resData = new AGVTaskResEntity { code = "0" };
                }
                LoggerHelper.APISendMessageLog(scenarioCode, request.reqCode, "queryTaskStatus", Url, resData.code == "0" ? "成功" : "失败", data, JsonConvert.SerializeObject(resData), startTime, DateTime.Now);

                return resData;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        /// <summary>
        /// 查询AGV状态。（地图编号查）
        /// 通过请求参数, 查询 AGV 状态信息，包括电池电量。
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public AGVStatusResEntity QueryAgvStatus(AGVRequestEntity request, string RCSAddress = @"http://10.60.209.53:8182/rcms/services/rest/hikRpcService", string scenarioCode = "LCM")
        {
            try
            {
                string Url = RCSAddress + "/queryAgvStatus";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["mapCode"] = request.mapCode;
                DateTime startTime = DateTime.Now;
                string data = "";
                AGVStatusResEntity resData = new AGVStatusResEntity();
                if (ConfigAdapter.Instance.Config.RCSEnable == "true" || ConfigAdapter.Instance.Config.RCSEnable == "1")
                {
                    data = JsonConvert.SerializeObject(body);
                    var res = httpr.SendMessageToRCS2000(Url, 20000, data);
                    resData = JsonConvert.DeserializeObject<AGVStatusResEntity>(res);
                }
                else
                {
                    resData = new AGVStatusResEntity { code = "0" };
                }
                LoggerHelper.APISendMessageLog(scenarioCode, request.reqCode, "queryAgvStatus", Url, resData.code == "0" ? "成功" : "失败", data, JsonConvert.SerializeObject(resData), startTime, DateTime.Now);

                return resData;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        /// <summary>
        /// 查询AGV状态（AGV编号查）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public AGVStatusResEntity GetAgvStatus(AGVRequestEntity request, string RCSAddress = @"http://10.60.209.53:8182/rcms/services/rest/hikRpcService", string scenarioCode = "LCM")
        {
            try
            {
                string Url = RCSAddress + "/getAgvStatus";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["robots"] = request.robots;          //必填
                DateTime startTime = DateTime.Now;
                string data = "";
                AGVStatusResEntity resData = new AGVStatusResEntity();
                if (ConfigAdapter.Instance.Config.RCSEnable == "true" || ConfigAdapter.Instance.Config.RCSEnable == "1")
                {
                    data = JsonConvert.SerializeObject(body);
                    var res = httpr.SendMessageToRCS2000(Url, 20000, data);
                    resData = JsonConvert.DeserializeObject<AGVStatusResEntity>(res);
                }
                else
                {
                    resData = new AGVStatusResEntity { code = "0" };
                }
                LoggerHelper.APISendMessageLog(scenarioCode, request.reqCode, "getAgvStatus", Url, resData.code == "0" ? "成功" : "失败", data, JsonConvert.SerializeObject(resData), startTime, DateTime.Now);

                return resData;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        /// <summary>
        /// 停止 AGV。
        /// 停止指定 AGV 或全部 AGV。robotCount 填 -1 的 话 ，mapShortName 必填，代表停止该地图中的全部 AGV。
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public AGVResEntity StopRobot(AGVRequestEntity request, string RCSAddress = @"http://10.60.209.53:8182/rcms/services/rest/hikRpcService", string scenarioCode = "LCM")
        {
            try
            {
                string Url = RCSAddress + "/stopRobot";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["robotCount"] = request.robotCount;
                body["mapShortName"] = request.mapShortName;
                body["robots"] = request.robots;
                DateTime startTime = DateTime.Now;
                string data = "";
                AGVResEntity resData = new AGVResEntity();
                if (ConfigAdapter.Instance.Config.RCSEnable == "true" || ConfigAdapter.Instance.Config.RCSEnable == "1")
                {
                    data = JsonConvert.SerializeObject(body);
                    var res = httpr.SendMessageToRCS2000(Url, 20000, data);
                    resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
                }
                else
                {
                    resData = new AGVResEntity { Code = "0" };
                }
                LoggerHelper.APISendMessageLog(scenarioCode, request.reqCode, "stopRobot", Url, resData.Code == "0" ? "成功" : "失败", data, JsonConvert.SerializeObject(resData), startTime, DateTime.Now);

                return resData;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        /// <summary>
        /// 恢复AGV。
        /// 恢复 AGV, 恢复后继续执行未完的任务。
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public AGVResEntity ResumeRobot(AGVRequestEntity request, string RCSAddress = @"http://10.60.209.53:8182/rcms/services/rest/hikRpcService", string scenarioCode = "LCM")
        {
            try
            {
                string Url = RCSAddress + "/resumeRobot";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["robotCount"] = request.robotCount;
                body["mapShortName"] = request.mapShortName;
                body["robots"] = request.robots;
                DateTime startTime = DateTime.Now;
                string data = "";
                AGVResEntity resData = new AGVResEntity();
                if (ConfigAdapter.Instance.Config.RCSEnable == "true" || ConfigAdapter.Instance.Config.RCSEnable == "1")
                {
                    data = JsonConvert.SerializeObject(body);
                    var res = httpr.SendMessageToRCS2000(Url, 20000, data);
                    resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
                }
                else
                {
                    resData = new AGVResEntity { Code = "0" };
                }
                LoggerHelper.APISendMessageLog(scenarioCode, request.reqCode, "resumeRobot", Url, resData.Code == "0" ? "成功" : "失败", data, JsonConvert.SerializeObject(resData), startTime, DateTime.Now);

                return resData;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}
