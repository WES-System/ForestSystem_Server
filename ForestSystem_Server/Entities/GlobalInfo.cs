using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Entities
{
    public static class GlobalInfo
    {
        /// <summary>
        /// 此应用
        /// </summary>
        public static string APPName = "ForestSystem";
        public static bool IsRun = false;

        private static object lockobj;
        private static object lockwaitobj;
        private static List<string> lcmOrdersQueue = new List<string>();

        private static List<AGVOrderInfo> ordersWaitQueue = new List<AGVOrderInfo>();
        /// <summary>
        /// LCM 任务列表(存AGV任务，线程定时下发)
        /// </summary>
        public static List<string> LCMOrdersQueue
        {
            get { return lcmOrdersQueue; }
            set
            {
                lock (lockobj)
                {
                    lcmOrdersQueue = value;
                }
            }
        }
        /// <summary>
        /// 任务总列表(存AGV任务，线程定时下发)
        /// </summary>
        public static List<AGVOrderInfo> OrdersWaitQueue
        {
            get { return ordersWaitQueue; }
            set
            {
                lock (lockwaitobj)
                {
                    ordersWaitQueue = value;
                }
            }
        }

        private static ConcurrentDictionary<string, JobOrderInfo> itOrder = new ConcurrentDictionary<string, JobOrderInfo>();
        private static ConcurrentDictionary<string, AGVOrderInfo> agvOrder = new ConcurrentDictionary<string, AGVOrderInfo>();
        private static ConcurrentDictionary<string, OrdersTable> ordersTable = new ConcurrentDictionary<string, OrdersTable>();
        /// <summary>
        /// IT任务  key-IT任务码，value-类
        /// </summary>
        public static ConcurrentDictionary<string, JobOrderInfo> ITOrder
        {
            get { return itOrder; }
            set { itOrder = value; }
        }
        /// <summary>
        /// AGV任务  key-AGV任务码，value-类
        /// </summary>
        public static ConcurrentDictionary<string, AGVOrderInfo> AGVOrder
        {
            get { return agvOrder; }
            set { agvOrder = value; }
        }
        /// <summary>
        /// IT任务-AGV任务关联表 key-AGV任务码，value-类
        /// </summary>
        public static ConcurrentDictionary<string, OrdersTable> OrdersTable
        {
            get { return ordersTable; }
            set { ordersTable = value; }
        }


        private static ConcurrentDictionary<string, CarrierInfo> carriers = new ConcurrentDictionary<string, CarrierInfo>();
        private static ConcurrentDictionary<string, StorageCoordinateInfo> coordinates = new ConcurrentDictionary<string, StorageCoordinateInfo>();
        private static ConcurrentDictionary<string, BasicConfigInfo> basicConfigs = new ConcurrentDictionary<string, BasicConfigInfo>();
        private static ConcurrentDictionary<string, WorkStationInfo> workStations = new ConcurrentDictionary<string, WorkStationInfo>();
        private static ConcurrentDictionary<string, AGVTemplateInfo> agvTemplates = new ConcurrentDictionary<string, AGVTemplateInfo>();
        private static ConcurrentDictionary<string, AGVStateInfo> agvStatus = new ConcurrentDictionary<string, AGVStateInfo>();
        /// <summary>
        /// 缓存货架信息 key-货架码，value-类
        /// </summary>
        public static ConcurrentDictionary<string, CarrierInfo> Carriers
        {
            get { return carriers; }
            set { carriers = value; }
        }

        /// <summary>
        /// 缓存点位信息 key-点位码，value-类
        /// </summary>
        public static ConcurrentDictionary<string, StorageCoordinateInfo> Coordinates
        {
            get { return coordinates; }
            set { coordinates = value; }
        }

        /// <summary>
        /// 缓存基础配置 key-场景，value-类
        /// </summary>
        public static ConcurrentDictionary<string, BasicConfigInfo> BasicConfigs
        {
            get { return basicConfigs; }
            set { basicConfigs = value; }
        }

        /// <summary>
        /// 缓存工作台 key-工作台编码，value-类
        /// </summary>
        public static ConcurrentDictionary<string, WorkStationInfo> WorkStations
        {
            get { return workStations; }
            set { workStations = value; }
        }

        /// <summary>
        /// 缓存AGV模板 key-模板名，value-类
        /// </summary>
        public static ConcurrentDictionary<string, AGVTemplateInfo> AGVTemplates
        {
            get { return agvTemplates; }
            set { agvTemplates = value; }
        }

        /// <summary>
        /// 缓存AGV状态 key-AGV，value-类
        /// </summary>
        public static ConcurrentDictionary<string, AGVStateInfo> AGVStatus
        {
            get { return agvStatus; }
            set { agvStatus = value; }
        }

    }
}