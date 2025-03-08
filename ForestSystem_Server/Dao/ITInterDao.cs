using ForestSystem_Server.Entities;
using ForestSystem_Server.Helper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace ForestSystem_Server.Dao
{
    public class ITInterDao
    {
        public static ITInterDao Instance = new ITInterDao();
        private WistronSFCS_716.WebServiceSoapClient wistronSFCS_716_clent;
        private WistronSFCS_715.WebServiceSoapClient wistronSFCS_715_clent;
        HttpHelper httpr = new HttpHelper();
        public void InitSFCS()
        {
            try
            {
                wistronSFCS_716_clent = new WistronSFCS_716.WebServiceSoapClient();
                wistronSFCS_715_clent = new WistronSFCS_715.WebServiceSoapClient();
            }
            catch { }
        }
        public void UpdateMember()
        {
            //string urlFormat = "http://10.60.209.53:8182/rcms/services/rest/hikRpcService/syncMapDatas";

            //var userdata = Json(new
            //{
            //    reqCode = "MapTest_202402051313",
            //    mapShortName = "E03FA车间"
            //});
            //var url = string.Format(urlFormat);
            //string jsonStr = userdata.Data.ToString();
            //byte[] postData = Encoding.UTF8.GetBytes(jsonStr);
            //using (var client = new System.Net.WebClient())
            //{
            //    client.Headers.Add("Content-Type", "application/x-www-form-urlencoded");//采取POST方式必须加的header，如果改为GET方式的话就去掉这句话即可
            //    var ret = client.UploadData(url, "POST", postData);
            //    var str = Encoding.UTF8.GetString(ret);
            //    var response = JsonConvert.DeserializeObject<Dictionary<string, string>>(str);
            //    if (response["errcode"] != "0")
            //    {
            //        // 请求失败
            //    }
            //    else
            //    {
            //    }
            //}

        }
        /// <summary>
        ///  Feedback(通知WMS)
        /// </summary>
        /// <returns></returns>
        public WMSResEntity FeedbackToWMS(string taskID, string commandType, string taskType, string aGVGroup, object data)
        {
            try
            {
                WMSResEntity wMSRes = new WMSResEntity();
                string status = "成功";
                string Url = ConfigAdapter.Instance.Config.WMSUrl + "wms/wmsexternal/AGVTask/FeedbackToWMS";
                //创建
                CommandType CommandTyp = new CommandType();
                bool b1 = Enum.TryParse(commandType, out CommandTyp);
                TaskType TaskTyp = new TaskType();
                bool b = Enum.TryParse(taskType, out TaskTyp);
                WMSCallEntity body = new WMSCallEntity();
                body.TaskId = taskID;
                body.CommandType = CommandTyp;
                body.TaskType = TaskTyp;
                body.AGVGroup = aGVGroup;
                body.data = data;
                string sendData = JsonConvert.SerializeObject(body);
                LoggerHelper.Info($"(通知WMS)发送信息：{sendData}！");
                DateTime startTime = DateTime.Now;
                var res = httpr.SendMessageToWMS(Url, 20000, "4.0", sendData);
                LoggerHelper.Info($"(通知WMS)返回信息：{res}！");

                try { wMSRes = JsonConvert.DeserializeObject<WMSResEntity>(res); } catch { status = "失败"; }
                if (!wMSRes.Flag)
                {
                    //5S重抛
                    System.Threading.Thread.Sleep(5000);
                    res = httpr.SendMessageToWMS(Url, 20000, "4.0", sendData);
                    try { wMSRes = JsonConvert.DeserializeObject<WMSResEntity>(res); } catch { status = "失败"; }
                }
                DateTime endTime = DateTime.Now;
                LoggerHelper.APISendMessageLog(aGVGroup, taskID, "FeedbackToWMS", Url, status, sendData, res, startTime, endTime);
                return wMSRes;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"(通知WMS)内容处理异常{ex.Message}");
                return null;
            }
        }
        /// <summary>
        ///  获取信息(WMS)
        /// </summary>
        /// <returns></returns>
        public WMSResEntity GetDataFromWMS(WMSAndAGVDataType wMSAndAGVData, string agvGroup, object data)
        {
            try
            {
                WMSResEntity wMSRes = new WMSResEntity();
                string status = "成功";
                string Url = ConfigAdapter.Instance.Config.WMSUrl + "wms/wmsexternal/AGVTask/GetData";
                //创建
                WMSCallEntity body = new WMSCallEntity();
                body.DataType = wMSAndAGVData;
                body.AGVGroup = agvGroup;
                body.Condition = data;
                string sendData = JsonConvert.SerializeObject(body);
                DateTime startTime = DateTime.Now;
                var res = httpr.SendMessageToWMS(Url, 20000, "4.0", sendData);
                try { wMSRes = JsonConvert.DeserializeObject<WMSResEntity>(res); } catch { status = "失败"; }
                DateTime endTime = DateTime.Now;
                LoggerHelper.APISendMessageLog(agvGroup, null, "GetData", Url, status, sendData, res, startTime, endTime);
                return wMSRes;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"(通知WMS)内容处理异常{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 空货架到达线尾 (通知SFCS)
        /// </summary>
        /// <param name="reqCode">唯一码（AGV任务码）</param>
        /// <param name="stgTypCode">车间</param>
        /// <param name="shelfID">货架码</param>
        /// <param name="shelfType">货架类型</param>
        /// <param name="shelfSide">货架面</param>
        /// <param name="plantCode">厂别</param>
        /// <param name="productLine">线别</param>
        /// <param name="positionCode">搬运到达点位码</param>
        /// <param name="warehouses">库别</param>
        /// <returns></returns>
        public string EmptyPodArrive(string reqCode, string stgTypCode, string shelfID, string shelfType, string shelfSide, string plantCode, string productLine, string positionCode, string warehouses)
        {
            try
            {
                string status = "成功";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = reqCode;              //必填
                body["data"] = new
                {
                    stgTypCode = stgTypCode,
                    podCode = shelfID,
                    podTypeCode = shelfType,
                    podDirCode = shelfSide,
                    plantCode = plantCode,
                    wlCode = productLine,
                    positionCode = positionCode,
                    stgLocCodes = warehouses
                };
                string data = JsonConvert.SerializeObject(body);
                string url = "";
                string resData = "";
                DateTime startTime = DateTime.Now;
                if (plantCode.Contains("716"))
                {
                    resData = wistronSFCS_716_clent.EmptyPodArrive(data);
                    url = wistronSFCS_716_clent.Endpoint.Address.ToString();
                }
                else
                {
                    resData = wistronSFCS_715_clent.EmptyPodArrive(data);
                    url = wistronSFCS_715_clent.Endpoint.Address.ToString();
                }
                LoggerHelper.Info($"空货架到达线尾 (通知SFCS)！SFCS返回：{JsonConvert.SerializeObject(resData)}");
                DateTime endTime = DateTime.Now;
                SFCSResEntity iTRes = JsonConvert.DeserializeObject<SFCSResEntity>(resData);
                if (iTRes.code != 0)
                {
                    LoggerHelper.Warn($"空货架到达线尾 (通知SFCS)！SFCS返回：{resData}");
                    status = "失败";
                }
                LoggerHelper.APISendMessageLog("LCM", reqCode, "EmptyPodArrive", url, status, data, resData, startTime, endTime);
                return status;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"空货架到达线尾 (通知SFCS)内容处理异常：{ex.Message}");
                return "";
            }
        }
        /// <summary>
        /// 货架旋转完成 (通知SFCS)
        /// </summary>
        /// <param name="reqCode">唯一码（AGV任务码）</param>
        /// <param name="stgTypCode">车间</param>
        /// <param name="positionCode">点位</param>
        /// <param name="warehouses">库别</param>
        /// <param name="shelfID">货架码</param>
        /// <param name="shelfType">货架类型</param>
        /// <param name="shelfSide">货架面</param>
        /// <param name="plantCode">厂别</param>
        /// <param name="productLine">线别</param>
        /// <returns></returns>
        public string PodRotateFinish(string reqCode, string stgTypCode, string positionCode, string warehouses, string shelfID, string shelfType, string shelfSide, string plantCode, string productLine)
        {
            try
            {
                string status = "成功";
                //创建应答接收管理
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["reqCode"] = reqCode;              //必填
                body["data"] = new
                {
                    stgTypCode = stgTypCode,
                    positionCode = positionCode,
                    stgLocCodes = warehouses,
                    podCode = shelfID,
                    podTypeCode = shelfType,
                    podDirCode = shelfSide,
                    plantCode = plantCode,
                    wlCode = productLine,
                };
                string data = JsonConvert.SerializeObject(body);
                string url = "";
                string resData = "";
                DateTime startTime = DateTime.Now;
                if (plantCode.Contains("716"))
                {
                    resData = wistronSFCS_716_clent.PodRotateFinish(data);
                    url = wistronSFCS_716_clent.Endpoint.Address.ToString();
                }
                else
                {
                    resData = wistronSFCS_715_clent.PodRotateFinish(data);
                    url = wistronSFCS_715_clent.Endpoint.Address.ToString();
                }
                DateTime endTime = DateTime.Now;
                LoggerHelper.Info($"货架旋转完成 (通知SFCS)！SFCS返回：{JsonConvert.SerializeObject(resData)}");
                SFCSResEntity Res = JsonConvert.DeserializeObject<SFCSResEntity>(resData);
                if (Res.code != 0)
                {
                    LoggerHelper.Warn($"货架旋转完成 (通知SFCS)！SFCS返回：{resData}");
                    status = "失败";
                }
                LoggerHelper.APISendMessageLog("LCM", reqCode, "PodRotateFinish", url, status, data, resData, startTime, endTime);
                return status;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"货架旋转完成 (通知SFCS)内容处理异常{ex.Message}");
                return "";
            }
        }

    }
}