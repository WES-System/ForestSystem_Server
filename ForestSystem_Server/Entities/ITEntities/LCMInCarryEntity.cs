using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Entities
{
    /// <summary>
    /// LCM货架入库
    /// </summary>
    [Serializable]
    public class LCMInCarryEntity
    {
        /// <summary>
        /// 料号
        /// </summary>
        public string PN { get; set; }
        /// <summary>
        /// 货架码
        /// </summary>
        public string ShelfCode { get; set; }
        /// <summary>
        /// 线别 做工作台识别
        /// </summary>
        public string Line { get; set; }

    }
}