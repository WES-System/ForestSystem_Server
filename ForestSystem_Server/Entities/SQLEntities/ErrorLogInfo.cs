using FreeSql.DataAnnotations;
using System;

namespace ForestSystem_Server.Entities
{
    /// <summary>
    /// 错误异常信息记录表
    /// </summary>
    public class ErrorLogInfo
    {
        /// <summary>
        /// 时间
        /// </summary>
        public DateTime ErrorTime { get; set; } = DateTime.Now;
        /// <summary>
        /// 异常方法
        /// </summary>
        public string AbnormalFunction { get; set; }
        /// <summary>
        /// 参数
        /// </summary>
        public string Parameter { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Describe { get; set; }
        /// <summary>
        /// 异常信息
        /// </summary>
        public string AbnormalInformation { get; set; }

    }
}
