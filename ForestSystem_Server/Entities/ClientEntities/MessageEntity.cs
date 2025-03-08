using Newtonsoft.Json;

namespace ForestSystem_Server.Entities
{
    public class MessageEntity
    {
        /// <summary>
        /// 程序ID
        /// </summary>
        [JsonProperty("progId")]
        public int progId { get; set; }
        /// <summary>
        /// 命令字符
        /// </summary>
        [JsonProperty("command")]
        public string command { get; set; }
        /// <summary>
        /// 数据
        /// </summary>
        [JsonProperty("data")]
        public object data { get; set; }
    }
}
