using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Model
{
    /// <summary>
    /// 工作位告警信息
    /// </summary>
    public class workalarm
    {
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]
        public int id { get; set; }
		/// <summary>
		/// 工作位程序名
		/// </summary>
		public string name { get; set; }
		/// <summary>
		/// 告警级别,
		/// 1：正常
		/// 2：黄灯_稍后处理
		/// 3：红灯_人工处理
		/// </summary>
		public int rank { get; set; }
		/// <summary>
		/// 告警信息
		/// </summary>
		[SugarColumn(ColumnName = "alarm", Length = 555555)]
		public string alarm { get; set; }
        /// <summary>
        /// 是否解决
        /// true：解决
        /// false：未解决
        /// </summary>
        public bool issolve { get; set; }
        /// <summary>
        /// 告警信息生成时间
        /// </summary>
        public DateTime starttime { get; set; }
        /// <summary>
        /// 告警状态更新时间
        /// </summary>
        public DateTime endtime { get; set; }
    }
}