using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Entities
{
    /// <summary>
    /// LCM旋转货架
    /// </summary>
    [Serializable]
    public class LCMShelfRevolveEntity
    {
        /// <summary>
        /// 任务单号
        /// </summary>
        public string reqCode { get; set; }
        /// <summary>
        /// 数据
        /// </summary>
        public ShelfRevolveData data { get; set; }

    }
    public class ShelfRevolveData
    {
        /// <summary>
        /// 货架码
        /// </summary>
        public string podCode { get; set; }
        /// <summary>
        /// 厂别
        /// </summary>
        public string plantCode { get; set; }
        /// <summary>
        /// 线别
        /// </summary>
        public string wlCode { get; set; }
    }
}