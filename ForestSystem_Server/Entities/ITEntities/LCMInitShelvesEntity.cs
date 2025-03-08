using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Entities
{
    /// <summary>
    /// LCM初始化货架
    /// </summary>
    //[Serializable]
    public class LCMInitShelvesEntity
    {
        /// <summary>
        /// 货架码
        /// </summary>
        [JsonProperty("Rack")]
        public string RackID { get; set; }
        /// <summary>
        /// 货架类型
        /// </summary>
        [JsonProperty("ShelfType")]
        public string ShelfType { get; set; }
        /// <summary>
        /// 货架储位集合
        /// </summary>
        [JsonProperty("Bin")]
        public string[] Bin { get; set; }

    }
}