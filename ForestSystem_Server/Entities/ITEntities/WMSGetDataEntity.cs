using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Entities
{
    public class WMSGetDataEntity
    {
        /// <summary>
        /// 厂别
        /// </summary>
        [JsonProperty("plant")]
        public string Plant { get; set; }
        /// <summary>
        /// 场景
        /// </summary>
        [JsonProperty("agvGroup")]
        public string AGVGroup { get; set; }
        /// <summary>
        /// 空闲货架列表
        /// </summary>
        [JsonProperty("freeShelfList")]
        public List<string> FreeShelfList { get; set; }
        /// <summary>
        /// 使用货架列表
        /// </summary>
        [JsonProperty("usingShelfList")]
        public List<string> UsingShelfList { get; set; }

    }
}