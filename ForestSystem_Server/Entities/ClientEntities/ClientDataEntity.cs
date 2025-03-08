using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Entities
{
    public class ClientDataEntity
    {
        /// <summary>
        /// 点位集合,工作台点位,批量修改时使用
        /// </summary>
        [JsonProperty("LocationCodes")]
        public string LocationCodes { get; set; }
        /// <summary>
        /// 呼叫点位
        /// </summary>
        [JsonProperty("CallPoint")]
        public string CallPoint { get; set; }
        /// <summary>
        /// 运行点位、起点/终点
        /// </summary>
        [JsonProperty("RunPoint")]
        public string RunPoint { get; set; }
        /// <summary>
        /// 起点
        /// </summary>
        [JsonProperty("StartPoint")]
        public string StartPoint { get; set; }
        /// <summary>
        /// 终点
        /// </summary>
        [JsonProperty("EndPoint")]
        public string EndPoint { get; set; }
        /// <summary>
        /// 台车、货架码
        /// </summary>
        [JsonProperty("CarrierCode")]
        public string CarrierCode { get; set; }
    }
}