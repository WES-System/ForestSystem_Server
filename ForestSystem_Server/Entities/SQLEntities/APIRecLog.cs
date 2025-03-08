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
    /// 接口接收日志
    /// </summary>
    public class APIRecLog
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
        /// 调用方法
        /// </summary>
        public string CallMethod { get; set; }
        /// <summary>
        /// 调用方IP
        /// </summary>
        public string CallIP { get; set; }
        /// <summary>
        /// 接收数据
        /// </summary>
        [Column(StringLength = 555555)]
        public string RecMessage { get; set; }
        /// <summary>
        /// 返回数据
        /// </summary>
        [Column(StringLength = 555555)]
        public string ResMessage { get; set; }
        /// <summary>
        /// 处理状态 已处理-未处理
        /// </summary>
        public string Status { get; set; }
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
