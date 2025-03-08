using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Entities
{
    /// <summary>
    /// LCM工作台旋转回库，继续任务
    /// </summary>
    [Serializable]
    public class LCMContinueTaskEntity
    {
        /// <summary>
        /// 货架码
        /// </summary>
        public string ShelfCode { get; set; }
        /// <summary>
        /// 是否空货架
        /// </summary>
        public bool Empty { get; set; }

    }
}