using ForestSystem_Server.Dao;
using ForestSystem_Server.Entities;
using ForestSystem_Server.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Service
{
    public class OrdersService
    {
        public static OrdersService Instance = new OrdersService();
        /// <summary>
        /// 判断任务是否超阈值
        /// </summary>
        /// <returns> 超过-true，未超过-false</returns>
        public bool JudgmentOrder(string scenarioCode)
        {
            try
            {
                int runOrdersCount = 0;
                BasicConfigInfo configInfo = ManageStorage.Instance.SelectBasicConfigInfo(scenarioCode);
                RunInfo.RunOrdersCount.TryGetValue(scenarioCode,out runOrdersCount);
                if (runOrdersCount < configInfo.Threshold)
                {
                    return false;//未超过
                }
                else
                {
                    return true;//超过
                }

            }
            catch (Exception ex)
            {
                LoggerHelper.Warn($"判断任务是否超过阈值发生异常，参数{scenarioCode}内容为{ex.Message}");
                return true;
            }
        }
    }
}