using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Entities
{
    [Serializable]
    public class WMSCallEntity
    {
        /// <summary>
        /// 任务单号
        /// </summary>
        public string TaskId { get; set; }
        /// <summary>
        /// 任务指令
        /// </summary>
        public CommandType CommandType { get; set; }
        /// <summary>
        /// 任务类型
        /// </summary>
        public TaskType TaskType { get; set; }
        /// <summary>
        /// 获取信息类型
        /// </summary>
        public WMSAndAGVDataType DataType { get; set; }
        /// <summary>
        /// 场景信息
        /// </summary>
        public string AGVGroup { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public object Condition { get; set; }
        /// <summary>
        /// 请求数据
        /// </summary>
        public object data { get; set; }
    }
    /// <summary>
    /// 向WMS请求Data数据
    /// </summary>
    [Serializable]
    public class LCMReturnWMSEntity
    {
        /// <summary>
        /// 货架码
        /// </summary>
        public string ShelfCode { get; set; }
        /// <summary>
        /// 货架数量/是否为空
        /// </summary>
        public bool Empty { get; set; }
        /// <summary>
        /// 厂别
        /// </summary>
        public string Plant { get; set; }
        /// <summary>
        /// 场景信息
        /// </summary>
        public string AGVGroup { get; set; }
        /// <summary>
        /// 货架列表，从WMS获取是否能用
        /// </summary>
        public string[] ShelfList { get; set; }

    }
}