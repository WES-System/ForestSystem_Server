using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Entities
{
    public class LCMDelShelvesEntity
    {
        /// <summary>
        /// 货架码
        /// </summary>
        [JsonProperty("Rack")]
        public string[] Racks { get; set; }
    }
}