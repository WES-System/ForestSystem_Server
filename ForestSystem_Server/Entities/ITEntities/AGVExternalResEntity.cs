using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Entities.ITEntities
{
    /// <summary>
    /// AGV外部呼叫API返回
    /// </summary>
    public class AGVExternalResEntity
    {
        /// <summary>
        /// 任务ID
        /// </summary>
        [JsonProperty("TaskId")]
        public string TaskId { get; set; }
        /// <summary>
        /// 任务指令 搬运入，搬运出，回库，旋转 不为空
        /// </summary>
        [JsonProperty("CommandType")]
        public string CommandType { get; set; }
        /// <summary>
        /// 任务类型 不为空
        /// </summary>
        [JsonProperty("TaskType")]
        public string TaskType { get; set; }
        /// <summary>
        /// 工作台，不为空
        /// </summary>
        [JsonProperty("UserId")]
        public string WorkStation { get; set; }
        /// <summary>
        /// User，不为空
        /// </summary>
        [JsonProperty("UserId")]
        public string UserId { get; set; }
    }
}