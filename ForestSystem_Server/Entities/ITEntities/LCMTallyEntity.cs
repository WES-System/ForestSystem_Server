using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Entities
{
    /// <summary>
    /// LCM理货
    /// </summary>
    [Serializable]
    public class LCMTallyEntity
    {
        /// <summary>
        /// 母货架码
        /// </summary>
        public string ToShelfCode { get; set; }
        /// <summary>
        /// 子货架码
        /// </summary>
        public string[] FromShelfCode { get; set; }

    }
}