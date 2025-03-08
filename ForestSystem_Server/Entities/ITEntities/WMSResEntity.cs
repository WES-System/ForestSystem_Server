using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Entities
{
    public class WMSResEntity
    {
        /// <summary>
        /// 返回码
        /// </summary>
        [JsonProperty("code")]
        public int code { get; set; }
        /// <summary>
        /// 消息
        /// </summary>
        [JsonProperty("message")]
        public string message { get; set; }
        /// <summary>
        /// 返回请求是否成功
        /// </summary>
        [JsonProperty("flag")]
        public bool Flag { get; set; }
        /// <summary>
        /// 结果
        /// </summary>
        [JsonProperty("result")]
        public string Result { get; set; }


        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("dataType")]
        public string DataType { get; set; }
        /// <summary>
        /// 获取 返回数据
        /// </summary>
        [JsonProperty("data")]
        public object Data { get; set; }
    }
}