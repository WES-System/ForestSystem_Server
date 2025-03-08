using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ForestSystem_Server.Dao;
using ForestSystem_Server.Entities;
using log4net;
using log4net.Config;

namespace ForestSystem_Server.Helper
{
    public class LoggerHelper
    {
        public static void Init(string fileName)
        {
            var logCfg = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + fileName);
            XmlConfigurator.Configure(logCfg);
        }
        /// <summary>
        /// 消息
        /// </summary>
        /// <param name="msg"></param>
        public static void Info(string msg)
        {
            StackTrace trace = new StackTrace();
            //获取是哪个类来调用的
            var type = trace.GetFrame(1).GetMethod().DeclaringType;
            //获取是类中的那个方法调用的
            string method = trace.GetFrame(1).GetMethod().Name;

            var logger = LogManager.GetLogger(type + "." + method);
            logger.Info(msg);
        }
        /// <summary>
        /// 警告
        /// </summary>
        /// <param name="msg"></param>
        public static void Warn(string msg)
        {
            StackTrace trace = new StackTrace();
            //获取是哪个类来调用的
            var type = trace.GetFrame(1).GetMethod().DeclaringType;
            //获取是类中的那个方法调用的
            string method = trace.GetFrame(1).GetMethod().Name;

            var logger = LogManager.GetLogger(type + "." + method);
            logger.Warn(msg);
        }
        /// <summary>
        /// 异常
        /// </summary>
        /// <param name="msg"></param>
        public static void Error(string msg)
        {
            StackTrace trace = new StackTrace();
            //获取是哪个类来调用的
            var type = trace.GetFrame(1).GetMethod().DeclaringType;
            //获取是类中的那个方法调用的
            string method = trace.GetFrame(1).GetMethod().Name;

            var logger = LogManager.GetLogger(type + "." + method);
            logger.Error(msg);
        }
        /// <summary>
        /// 错误
        /// </summary>
        /// <param name="msg"></param>
        public static void Fatal(string msg)
        {
            StackTrace trace = new StackTrace();
            //获取是哪个类来调用的
            var type = trace.GetFrame(1).GetMethod().DeclaringType;
            //获取是类中的那个方法调用的
            string method = trace.GetFrame(1).GetMethod().Name;

            var logger = LogManager.GetLogger(type + "." + method);
            logger.Fatal(msg);

        }

        /// <summary>
        /// 接口调用日志
        /// </summary>
        /// <param name="scenarioCode">场景</param>
        /// <param name="code">任务编号</param>
        /// <param name="callMethod">调用方法名</param>
        /// <param name="callIP">调用方IP</param>
        /// <param name="isSucceed">是否成功</param>
        /// <param name="recMessage">请求数据</param>
        /// <param name="resMessage">返回数据</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="consumingTime">耗时</param>
        public static void APIinvokeMessageLog(string scenarioCode, string code, string callMethod, string callIP, string recMessage, string resMessage, string isSucceed, DateTime startTime, string consumingTime)
        {
            try
            {
                StackTrace trace = new StackTrace();
                //获取是哪个类来调用的
                var type = trace.GetFrame(1).GetMethod().DeclaringType;
                //获取是类中的那个方法调用的
                string method = trace.GetFrame(1).GetMethod().Name;

                var logger = LogManager.GetLogger(type + "." + method);
                string msg = $"接口调用日志 调用方法:{callMethod};\n调用方:{callIP};\n请求:{isSucceed};\n请求数据:{recMessage}\n返回数据:{resMessage}";
                logger.Info(msg);

                DB.Instance.Insert(typeof(APIinvokeLog), new APIinvokeLog
                {
                    ScenarioCode = scenarioCode,
                    CallMethod = callMethod,
                    CallIP = callIP,
                    RecMessage = recMessage,
                    ResMessage = resMessage,
                    IsSucceed = isSucceed,
                    StartTime = startTime,
                    ConsumingTime = consumingTime
                });

            }
            catch (Exception ex) { }
        }

        /// <summary>
        /// 接口发送日志
        /// </summary>
        /// <param name="scenarioCode">场景</param>
        /// <param name="code">任务编号</param>
        /// <param name="callMethod">调用方法名</param>
        /// <param name="callURL">调用URL</param>
        /// <param name="status">发送状态</param>
        /// <param name="sendMessage">请求数据</param>
        /// <param name="resMessage">返回数据</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        public static void APISendMessageLog(string scenarioCode, string code, string callMethod, string callURL, string status, string sendMessage, string resMessage, DateTime startTime, DateTime endTime)
        {
            try
            {
                StackTrace trace = new StackTrace();
                //获取是哪个类来调用的
                var type = trace.GetFrame(1).GetMethod().DeclaringType;
                //获取是类中的那个方法调用的
                string method = trace.GetFrame(1).GetMethod().Name;

                var logger = LogManager.GetLogger(type + "." + method);
                string msg = $"接口发送日志 调用方法:{callMethod};\n调用URL:{callURL};\n请求:{status};\n请求数据:{sendMessage}\n返回数据:{resMessage}";
                logger.Info(msg);

                DB.Instance.Insert(typeof(APISendLog), new APISendLog
                {
                    ScenarioCode = scenarioCode,
                    Code = code,
                    CallMethod = callMethod,
                    CallURL = callURL,
                    Status = status,
                    SendMessage = sendMessage,
                    ResMessage = resMessage,
                    StartTime = startTime,
                    EndTime = endTime
                });

            }
            catch (Exception ex) { }
        }
        /// <summary>
        /// 接口接收日志
        /// </summary>
        /// <param name="scenarioCode">场景</param>
        /// <param name="code">任务编号</param>
        /// <param name="callMethod">调用方法名</param>
        /// <param name="callIP">调用方IP</param>
        /// <param name="status">发送状态</param>
        /// <param name="recMessage">接收到的请求数据</param>
        /// <param name="resMessage">返回数据</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        public static void APIRecMessageLog(string scenarioCode, string code, string callMethod, string callIP, string status, string recMessage, string resMessage, DateTime startTime, DateTime endTime)
        {
            try
            {
                StackTrace trace = new StackTrace();
                //获取是哪个类来调用的
                var type = trace.GetFrame(1).GetMethod().DeclaringType;
                //获取是类中的那个方法调用的
                string method = trace.GetFrame(1).GetMethod().Name;
                var logger = LogManager.GetLogger(type + "." + method);
                string msg = $"接口接收日志 被调用的方法:{callMethod};\n调用方:{callIP};\n请求:{status};\n请求数据:{recMessage}\n返回数据:{resMessage}";
                logger.Info(msg);

                DB.Instance.Insert(typeof(APIRecLog), new APIRecLog
                {
                    ScenarioCode = scenarioCode,
                    Code = code,
                    CallMethod = callMethod,
                    CallIP = callIP,
                    RecMessage = recMessage,
                    ResMessage = resMessage,
                    Status = status,
                    StartTime = startTime,
                    EndTime = endTime
                });

            }
            catch (Exception ex){  }
        }

    }
}
