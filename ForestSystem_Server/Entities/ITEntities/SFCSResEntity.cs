using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Entities
{
    public class SFCSResEntity
    {
        /// <summary>
        /// 返回码 SFCS
        /// </summary>
        [JsonProperty("code")]
        public int code { get; set; }
        /// <summary>
        /// 消息 SFCS
        /// </summary>
        [JsonProperty("message")]
        public string message { get; set; }
        /// <summary>
        /// 任务码 SFCS
        /// </summary>
        [JsonProperty("reqCode")]
        public string reqCode { get; set; }
    }
}