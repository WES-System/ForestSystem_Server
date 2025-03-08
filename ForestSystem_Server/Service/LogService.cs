using ForestSystem_Server.Dao;
using ForestSystem_Server.Entities;
using ForestSystem_Server.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Service
{
    public class LogService
    {
        public static LogService Instance = new LogService();

        /// <summary>
        /// 加载数据库中 接口调用日志
        /// </summary>
        public List<APIinvokeLog> SelectAPIinvokeLogInfo(string scenarioCode, string callMethod, string isSucceed, int page = 1, int limit = 10000)
        {
            try
            {
                APIinvokeLog Info = new APIinvokeLog()
                {
                    ScenarioCode = scenarioCode,
                    CallMethod = callMethod,
                    IsSucceed = isSucceed
                };
                List<APIinvokeLog> Infos = DB.Instance.APIinvokeLogSelect(Info, page, limit);
                return Infos;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取接口调用日志数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 加载数据库中 接口调用日志的数量
        /// </summary>
        public long SelectAPIinvokeLogCount(string scenarioCode, string callMethod, string isSucceed)
        {
            try
            {
                APIinvokeLog Info = new APIinvokeLog()
                {
                    ScenarioCode = scenarioCode,
                    CallMethod = callMethod,
                    IsSucceed = isSucceed
                };
                long count = DB.Instance.APIinvokeLogSelectCount(Info);
                return count;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取接口调用日志数量，异常！{ex.Message}");
                return 0;
            }
        }


    }
}