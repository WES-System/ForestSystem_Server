using log4net;
using Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class RCSDal
    {
        private string URL = System.Configuration.ConfigurationManager.AppSettings["RCSUrl"];//"http://10.62.202.211:8181";
        private string REST = System.Configuration.ConfigurationManager.AppSettings["RESTUrl"];//"/rcms/services/rest/hikRpcService";

        /// <summary>
        /// 生成任务单。
        /// 上层系统平台发送调度请求, RCS 通过请求参数, 生成调度 AGV 任务单。
        /// 生成所有车型的搬运任务
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        public async Task<AGVResEntity> GenAgvSchedulingTask(AGVRequestEntity request)
        {
            try
            {
                string Url = URL + REST + "/genAgvSchedulingTask";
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
                body["userCallCodePath"] = request.userCallCodePath;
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
                string data = JsonConvert.SerializeObject(body);
                LogManager.GetLogger("Forest").Info($"请求生成任务的参数为：{data}");

                //new ExceptionDal().Insert(new exceptionrecord { excmessage = "请求访问的url为", stacktrace = Url, thentime = DateTime.Now.ToString() });
                //new ExceptionDal().Insert(new exceptionrecord { excmessage = "请求生成任务的参数为", stacktrace = data, thentime = DateTime.Now.ToString() });
                var res = await HttpClientAsync.Instance.SendAsync(Url, data);
                //new ExceptionDal().Insert(new exceptionrecord { excmessage = "HTTP访问结果为", stacktrace = res, thentime = DateTime.Now.ToString() });

                LogManager.GetLogger("Forest").Info($"HTTP访问结果：{res}");
                AGVResEntity resData = new AGVResEntity();
                if (res.Contains("发送API失败")) resData.message = res;
                else resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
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
        public async Task<AGVResEntity> ContinueTask(AGVRequestEntity request)
        {
            try
            {
                string Url = URL + REST + "/continueTask";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["wbCode"] = request.wbCode;
                body["podCode"] = request.podCode;
                body["agvCode"] = request.agvCode;
                body["taskCode"] = request.taskCode;              //必填
                body["taskSeq"] = request.taskSeq;
                body["nextPositionCode"] = request.nextPositionCode;
                string data = JsonConvert.SerializeObject(body);
                LogManager.GetLogger("Forest").Info($"请求继续任务的参数为：{data}");

                //new ExceptionDal().Insert(new exceptionrecord { excmessage = "请求访问的url为", stacktrace = Url, thentime = DateTime.Now.ToString() });
                //new ExceptionDal().Insert(new exceptionrecord { excmessage = "请求继续任务的参数为", stacktrace = data, thentime = DateTime.Now.ToString() });
                var res = await HttpClientAsync.Instance.SendAsync(Url, data);
                //new ExceptionDal().Insert(new exceptionrecord { excmessage = "HTTP访问结果为", stacktrace = res, thentime = DateTime.Now.ToString() });

                LogManager.GetLogger("Forest").Info($"HTTP访问结果：{res}");
                AGVResEntity resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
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
        public async Task<AGVResEntity> CancelTask(AGVRequestEntity request)
        {
            try
            {
                string Url = URL + REST + "/cancelTask";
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
                string data = JsonConvert.SerializeObject(body);
                LogManager.GetLogger("Forest").Info($"请求取消任务的参数为：{data}");

                var res = await HttpClientAsync.Instance.SendAsync(Url, data);

                LogManager.GetLogger("Forest").Info($"HTTP访问结果：{res}");
                AGVResEntity resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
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
        public async Task<AGVResEntity> SetTaskPriority(AGVRequestEntity request)
        {
            try
            {
                string Url = URL + REST + "/setTaskPriority";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;                              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["priorities"] = request.priorities;             //必填
                string data = JsonConvert.SerializeObject(body);
                LogManager.GetLogger("Forest").Info($"请求设定任务优先级的参数为：{data}");

                var res = await HttpClientAsync.Instance.SendAsync(Url, data);

                LogManager.GetLogger("Forest").Info($"HTTP访问结果：{res}");
                AGVResEntity resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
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
        public async Task<AGVResEntity> BindPodAndBerth(AGVRequestEntity request)
        {
            try
            {
                string Url = URL + REST + "/bindPodAndBerth";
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
                string data = JsonConvert.SerializeObject(body);


                LogManager.GetLogger("Forest").Info($"请求货架与位置绑定解绑的参数为：{data}");

                var res = await HttpClientAsync.Instance.SendAsync(Url, data);

                LogManager.GetLogger("Forest").Info($"HTTP访问结果：{res}");
                AGVResEntity resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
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
        public async Task<AGVResEntity> BindPodAndMat(AGVRequestEntity request)
        {
            try
            {
                string Url = URL + REST + "/bindPodAndMat";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["podCode"] = request.podCode;              //必填
                body["materialLot"] = request.materialLot;      //必填
                body["indBind"] = request.indBind;      //必填
                string data = JsonConvert.SerializeObject(body);

                LogManager.GetLogger("Forest").Info($"请求货架与物料绑定解绑的参数为：{data}");

                var res = await HttpClientAsync.Instance.SendAsync(Url, data);

                LogManager.GetLogger("Forest").Info($"HTTP访问结果：{res}");

                AGVResEntity resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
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
        public async Task<AGVResEntity> LockPosition(AGVRequestEntity request)
        {
            try
            {
                string Url = URL + REST + "/lockPosition";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["positionCode"] = request.positionCode;    //必填
                body["indBind"] = request.indBind;              //必填
                string data = JsonConvert.SerializeObject(body);

                LogManager.GetLogger("Forest").Info($"请求位置禁用与启用的参数为：{data}");

                var res = await HttpClientAsync.Instance.SendAsync(Url, data);

                LogManager.GetLogger("Forest").Info($"HTTP访问结果：{res}");

                AGVResEntity resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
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
        public async Task<MapInfo> SyncMapDatas(AGVRequestEntity request)
        {
            try
            {
                string Url = URL + REST + "/syncMapDatas";
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["mapDataCode"] = request.mapDataCode;
                body["mapShortName"] = request.mapShortName;    //必填
                body["dataTyp"] = request.dataTyp;
                string data = JsonConvert.SerializeObject(body);

                LogManager.GetLogger("Forest").Info($"请求地图位置信息同步的参数为：{data}");

                var res = await HttpClientAsync.Instance.SendAsync(Url, data);

                LogManager.GetLogger("Forest").Info($"HTTP访问结果：{res}");

                MapInfo resData = JsonConvert.DeserializeObject<MapInfo>(res);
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
        public async Task<PodBerthAndMatInfo> QueryPodBerthAndMat(AGVRequestEntity request)
        {
            try
            {
                string Url = URL + REST + "/queryPodBerthAndMat";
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
                string data = JsonConvert.SerializeObject(body);

                LogManager.GetLogger("Forest").Info($"请求查询货架储位与物料批次关系的参数为：{data}");

                var res = await HttpClientAsync.Instance.SendAsync(Url, data);

                LogManager.GetLogger("Forest").Info($"HTTP访问结果：{res}");

                PodBerthAndMatInfo resData = JsonConvert.DeserializeObject<PodBerthAndMatInfo>(res);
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
        public async Task<AGVResEntity> BlockStgBin(AGVRequestEntity request)
        {
            string Url = URL + REST + "/blockStgBin";
            //创建应答接收管理
            Dictionary<string, object> body = new Dictionary<string, object>();
            body["reqCode"] = request.reqCode;              //必填
            body["reqTime"] = request.reqTime;
            body["clientCode"] = request.clientCode;
            body["tokenCode"] = request.tokenCode;
            body["data"] = request.data1.ToString();                   //必填
            string data = JsonConvert.SerializeObject(body);

            LogManager.GetLogger("Forest").Info($"请求仓位禁用与启用的参数为：{data}");

            var res = await HttpClientAsync.Instance.SendAsync(Url, data);

            LogManager.GetLogger("Forest").Info($"HTTP访问结果：{res}");

            AGVResEntity resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
            return resData;
        }
        /// <summary>
        /// 容器与仓位绑定与解绑。
        /// 仓位与容器的关系绑定, 容器类型编号写入仓位表。
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AGVResEntity> BindCtnrAndBin(AGVRequestEntity request)
        {
            try
            {
                string Url = URL + REST + "/bindCtnrAndBin";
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
                string data = JsonConvert.SerializeObject(body);

                LogManager.GetLogger("Forest").Info($"请求容器与仓位绑定与解绑的参数为：{data}");

                var res = await HttpClientAsync.Instance.SendAsync(Url, data);

                LogManager.GetLogger("Forest").Info($"HTTP访问结果：{res}");

                AGVResEntity resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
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
        public async Task<TaskInfo>  QueryTaskStatus(AGVRequestEntity request)
        {
            try
            {
                string Url = URL + REST + "/queryTaskStatus";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["taskCodes"] = request.taskCodes;          //必填
                body["agvCode"] = request.agvCode;
                string data = JsonConvert.SerializeObject(body);

                LogManager.GetLogger("Forest").Info($"请求查询任务状态的参数为：{data}");

                var res = await HttpClientAsync.Instance.SendAsync(Url, data);

                LogManager.GetLogger("Forest").Info($"HTTP访问结果：{res}");

                TaskInfo resData = JsonConvert.DeserializeObject<TaskInfo>(res);
                return resData;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        /// <summary>
        /// 查询AGV状态。
        /// 通过请求参数, 查询 AGV 状态信息，包括电池电量。
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AGVInfo1> QueryAgvStatus(AGVRequestEntity request)
        {
            try
            {
                string Url = URL + REST + "/queryAgvStatus";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["mapCode"] = request.mapCode;
                string data = JsonConvert.SerializeObject(body);

                LogManager.GetLogger("Forest").Info($"请求查询AGV状态的参数为：{data}");

                var res = await HttpClientAsync.Instance.SendAsync(Url, data);

                LogManager.GetLogger("Forest").Info($"HTTP访问结果：{res}");

                AGVInfo1 resData = JsonConvert.DeserializeObject<AGVInfo1>(res);
                return resData;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        /// <summary>
        /// 查询AGV状态。前提：得先知道一个或多个AGV编号。
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AGVInfo1> GetAgvStatus(AGVRequestEntity request)
        {
            try
            {
                string Url = URL + REST + "/getAgvStatus";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["mapCode"] = request.mapCode;
                body["robots"] = request.robots;              //必填
                string data = JsonConvert.SerializeObject(body);

                LogManager.GetLogger("Forest").Info($"请求查询AGV状态的参数为：{data}");

                var res = await HttpClientAsync.Instance.SendAsync(Url, data);

                LogManager.GetLogger("Forest").Info($"HTTP访问结果：{res}");

                AGVInfo1 resData = JsonConvert.DeserializeObject<AGVInfo1>(res);
                return resData;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        /// <summary>
        /// 查询AGV状态。通过地图编号。
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AGVInfo1> FindAllAgvStatus(AGVRequestEntity request)
        {
            try
            {
                string Url = URL + REST + "/findAllAgv";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["mapCode"] = request.mapCode;              //必填
                string data = JsonConvert.SerializeObject(body);

                LogManager.GetLogger("Forest").Info($"请求查询AGV状态的参数为：{data}");

                var res = await HttpClientAsync.Instance.SendAsync(Url, data);

                LogManager.GetLogger("Forest").Info($"HTTP访问结果：{res}");

                AGVInfo1 resData = JsonConvert.DeserializeObject<AGVInfo1>(res);

                //AGVInfo1 aa = JsonConvert.DeserializeObject<AGVInfo1>("{\"code\":\"0\",\"data\":[{\"code\":\"279\",\"mapCode\":\"FF\",\"name\":\"0279\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-C5(M)(E02)\"},{\"code\":\"4801\",\"mapCode\":\"HK\",\"name\":\"4801\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-1000CE5GH(E03)\"},{\"code\":\"4809\",\"mapCode\":\"HK\",\"name\":\"4809\",\"status\":\"正常\",\"typeCode\":\" MR-Q3-600CE-19P\"},{\"code\":\"4792\",\"mapCode\":\"FF\",\"name\":\"4792\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-C5(M)(S02B)\"},{\"code\":\"4798\",\"mapCode\":\"FF\",\"name\":\"4798\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-C5(M)(E02)\"},{\"code\":\"283\",\"mapCode\":\"FF\",\"name\":\"0283\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-WIFI\"},{\"code\":\"4803\",\"mapCode\":\"HK\",\"name\":\"4803\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-1000CE5GH(E03)\"},{\"code\":\"4790\",\"mapCode\":\"FF\",\"name\":\"4790\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-C5(M)(E02)\"},{\"code\":\"288\",\"mapCode\":\"FF\",\"name\":\"0288\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-C5(M)(E02)\"},{\"code\":\"1080\",\"mapCode\":\"SS\",\"name\":\"1080\",\"status\":\"正常\",\"typeCode\":\"slam叉车\"},{\"code\":\"4789\",\"mapCode\":\"FF\",\"name\":\"4789\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-C5(M)(E02)\"},{\"code\":\"4793\",\"mapCode\":\"FF\",\"name\":\"4793\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-C5(M)(E02)\"},{\"code\":\"7838\",\"mapCode\":\"FF\",\"name\":\"7838\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-WIFI\"},{\"code\":\"4313\",\"mapCode\":\"HK\",\"name\":\"4313\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-C2(01)\"},{\"code\":\"296\",\"mapCode\":\"HK\",\"name\":\"296\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-C2(01)\"},{\"code\":\"4805\",\"mapCode\":\"FF\",\"name\":\"4805\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-DS5\"},{\"code\":\"4806\",\"mapCode\":\"HK\",\"name\":\"4806\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-1000CE5GH(E03)\"},{\"code\":\"1081\",\"mapCode\":\"SS\",\"name\":\"1081\",\"status\":\"正常\",\"typeCode\":\"slam叉车\"},{\"code\":\"4804\",\"mapCode\":\"HK\",\"name\":\"4804\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-1000CE5GH(E03)\"},{\"code\":\"4794\",\"mapCode\":\"FF\",\"name\":\"4794\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-1000CE5GH-94\"},{\"code\":\"4317\",\"mapCode\":\"HK\",\"name\":\"4317\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-C2(01)\"},{\"code\":\"4316\",\"mapCode\":\"HK\",\"name\":\"4316\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-C2(01)\"},{\"code\":\"4807\",\"mapCode\":\"FF\",\"name\":\"4807\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-C5(M)(E02)\"},{\"code\":\"4808\",\"mapCode\":\"FF\",\"name\":\"4808\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-C5(M)(E02)\"},{\"code\":\"4788\",\"mapCode\":\"FF\",\"name\":\"4788\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-1000CE5GH-88\"},{\"code\":\"4797\",\"mapCode\":\"HK\",\"name\":\"4797\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-C2(01)\"},{\"code\":\"282\",\"mapCode\":\"FF\",\"name\":\"0282\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-C5(M)(E02)\"},{\"code\":\"7880\",\"mapCode\":\"FF\",\"name\":\"7880\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-WIFI\"},{\"code\":\"4314\",\"mapCode\":\"HK\",\"name\":\"4314\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-C2(01)\"},{\"code\":\"1084\",\"mapCode\":\"SS\",\"name\":\"1084\",\"status\":\"正常\",\"typeCode\":\"slam叉车\"},{\"code\":\"4318\",\"mapCode\":\"HK\",\"name\":\"4318\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-C2(01)\"},{\"code\":\"4319\",\"mapCode\":\"FF\",\"name\":\"4319\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-C5(M)(E02)\"},{\"code\":\"4799\",\"mapCode\":\"FF\",\"name\":\"4799\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-C5(M)(S02B)\"},{\"code\":\"280\",\"mapCode\":\"FF\",\"name\":\"0280\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-C5(M)(E02)\"},{\"code\":\"7881\",\"mapCode\":\"FF\",\"name\":\"7881\",\"status\":\"正常\",\"typeCode\":\"MR-Q3-600CE-WIFI\"}],\"interrupt\":false,\"message\":\"成功\",\"reqCode\":\"GetAgv_20240712043951\"}");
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
        public async Task<AGVResEntity> StopRobot(AGVRequestEntity request)
        {
            try
            {
                string Url = URL + REST + "/stopRobot";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["robotCount"] = request.robotCount;
                body["mapShortName"] = request.mapShortName;
                body["robots"] = request.robots;
                string data = JsonConvert.SerializeObject(body);

                LogManager.GetLogger("Forest").Info($"请求查询AGV状态的参数为：{data}");

                var res = await HttpClientAsync.Instance.SendAsync(Url, data);

                LogManager.GetLogger("Forest").Info($"HTTP访问结果：{res}");

                AGVResEntity resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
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
        public async Task<AGVResEntity> ResumeRobot(AGVRequestEntity request)
        {
            try
            {
                string Url = URL + REST + "/resumeRobot";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["robotCount"] = request.robotCount;
                body["mapShortName"] = request.mapShortName;
                body["robots"] = request.robots;
                string data = JsonConvert.SerializeObject(body);

                LogManager.GetLogger("Forest").Info($"请求查询AGV状态的参数为：{data}");

                var res = await HttpClientAsync.Instance.SendAsync(Url, data);

                LogManager.GetLogger("Forest").Info($"HTTP访问结果：{res}");

                AGVResEntity resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
                return resData;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// RCS4.2 新生成任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AGVResEntity> Submit(AGVRequestEntity request)
        {
            try
            {
                string Url = URL + REST + "/task/submit";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["taskTyp"] = request.taskTyp;
                body["ctnrTyp"] = request.ctnrTyp;
                body["ctnrCode"] = request.ctnrCode;
                body["ctnrNum"] = request.ctnrNum;
                body["taskMode"] = request.taskMode;
                body["wbCode"] = request.wbCode;
                body["positionCodePath"] = request.positionCodePath;
                body["userCallCodePath"] = request.userCallCodePath;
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

                body["robotCode"] = request.robotCode;
                body["robotType"] = request.robotType;
                body["taskType"] = request.taskType;
                body["targetRoute"] = request.targetRoute;
                body["extra"] = request.extra;
                body["robotTaskCode"] = request.robotTaskCode;

                string data = JsonConvert.SerializeObject(body);
                //string data = JsonConvert.SerializeObject(request);
                data = data.Replace("@", "");
                LogManager.GetLogger("Forest").Info($"请求查询AGV状态的参数为：{data}");

                var res = await HttpClientAsync.Instance.SendAsync(Url, data);

                LogManager.GetLogger("Forest").Info($"HTTP访问结果：{res}");

                AGVResEntity resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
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
        public async Task<AGVResEntity> Continue(AGVRequestEntity request)
        {
            try
            {
                string Url = URL + REST + "/task/extend/continue";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;              //必填
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["wbCode"] = request.wbCode;
                body["podCode"] = request.podCode;
                body["agvCode"] = request.agvCode;
                body["taskCode"] = request.taskCode;              //必填
                body["taskSeq"] = request.taskSeq;
                body["nextPositionCode"] = request.nextPositionCode;


                body["triggerType"] = request.triggerType;
                body["triggerCode"] = request.triggerCode;
                body["extra"] = request.extra;


                string data = JsonConvert.SerializeObject(body);
                LogManager.GetLogger("Forest").Info($"请求继续任务的参数为：{data}");

                var res = await HttpClientAsync.Instance.SendAsync(Url, data);

                LogManager.GetLogger("Forest").Info($"HTTP访问结果：{res}");
                AGVResEntity resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
                return resData;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// RCS4.2 新取消任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AGVResEntity> CancelTaskNew(AGVRequestEntity request)
        {
            try
            {
                string Url = URL + REST + "/task/cancel";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = request.reqCode;
                body["reqTime"] = request.reqTime;
                body["clientCode"] = request.clientCode;
                body["tokenCode"] = request.tokenCode;
                body["taskTyp"] = request.taskTyp;
                body["ctnrTyp"] = request.ctnrTyp;
                body["ctnrCode"] = request.ctnrCode;
                body["ctnrNum"] = request.ctnrNum;
                body["taskMode"] = request.taskMode;
                body["wbCode"] = request.wbCode;
                body["positionCodePath"] = request.positionCodePath;
                body["userCallCodePath"] = request.userCallCodePath;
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

                body["robotTaskCode"] = request.robotTaskCode;
                body["cancelType"] = request.cancelType;
                body["extra"] = request.extra;

                string data = JsonConvert.SerializeObject(body);
                //string data = JsonConvert.SerializeObject(request);
                data = data.Replace("@", "");
                LogManager.GetLogger("Forest").Info($"请求查询AGV状态的参数为：{data}");

                var res = await HttpClientAsync.Instance.SendAsync(Url, data);

                LogManager.GetLogger("Forest").Info($"HTTP访问结果：{res}");

                AGVResEntity resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
                return resData;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// 存储对象与搬运对象绑定
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AGVResEntity> BindStorageHandNew(AGVRequestEntity request)
        {
            try
            {
                string Url = URL + REST + "/site/bind";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["slotCategory"] = request.slotCategory;
                body["slotCode"] = request.slotCode;
                body["carrierCategoty"] = request.carrierCategoty;
                body["carrierCode"] = request.carrierCode;
                body["invoke"] = request.invoke;

                string data = JsonConvert.SerializeObject(body);
                data = data.Replace("@", "");
                LogManager.GetLogger("Forest").Info($"请求查询AGV状态的参数为：{data}");

                var res = await HttpClientAsync.Instance.SendAsync(Url, data);

                LogManager.GetLogger("Forest").Info($"HTTP访问结果：{res}");

                AGVResEntity resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
                return resData;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// 查询机器人状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AGVResEntity> QueryRobotNew(AGVRequestEntity request)
        {
            try
            {
                string Url = URL + REST + "/robot/query";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["singleRobotCode"] = request.singleRobotCode;

                string data = JsonConvert.SerializeObject(body);
                data = data.Replace("@", "");
                LogManager.GetLogger("Forest").Info($"请求查询AGV状态的参数为：{data}");

                var res = await HttpClientAsync.Instance.SendAsync(Url, data);

                LogManager.GetLogger("Forest").Info($"HTTP访问结果：{res}");

                AGVResEntity resData = JsonConvert.DeserializeObject<AGVResEntity>(res);
                return resData;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}
