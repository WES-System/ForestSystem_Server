using ForestSystem_Server.Dao;
using FreeSql.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForestSystem_Server.Entities
{
    /// <summary>
    /// 接口发送日志
    /// </summary>
    public class APISendLog
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [Column(IsIdentity = true, IsPrimary = true)]
        public int ID { get; set; }
        /// <summary>
        /// 所属场景
        /// </summary>
        public string ScenarioCode { get; set; }
        /// <summary>
        /// 任务编号
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 调用方法名
        /// </summary>
        public string CallMethod { get; set; }
        /// <summary>
        /// 调用URL
        /// </summary>
        public string CallURL { get; set; }
        /// <summary>
        /// 发送状态 成功-失败
        /// </summary>
        public string Status { get; set; }
        /// <summary>
        /// 请求数据
        /// </summary>
        [Column(StringLength = 555555)]
        public string SendMessage { get; set; }
        /// <summary>
        /// 返回数据
        /// </summary>
        [Column(StringLength = 555555)]
        public string ResMessage { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

    }
}
