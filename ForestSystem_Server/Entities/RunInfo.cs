using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Entities
{
    public static class RunInfo
    {
        private static ConcurrentDictionary<string, int> runOrdersCount = new ConcurrentDictionary<string, int>();
        /// <summary>
        /// 各场景正在执行的任务数 key-场景，value-数量
        /// </summary>
        public static ConcurrentDictionary<string, int> RunOrdersCount
        {
            get { return runOrdersCount; }
            set { runOrdersCount = value; }
        }
    }
}