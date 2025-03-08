using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Model
{
    /// <summary>
    /// 设定的定时任务的时间间隔，timeMM为分钟
    /// </summary>
    public class scheduletime
    {
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]
        public int id { get; set; }
        /// <summary>
        /// 场景名称
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 场景定时任务的时间间隔
        /// </summary>
        public int timemm { get; set; }
        /// <summary>
        /// 上一次的定时
        /// </summary>
        public int lasttime { get; set; }
        /// <summary>
        /// 任务类型（模板）
        /// </summary>
        public string tasktype { get; set; }
        /// <summary>
        /// 点位
        /// </summary>
        [SugarColumn(ColumnName = "stacktrace", Length = 555555)]
        public string pointcodepath { get; set; }
        /// <summary>
        /// 最后一次任务的任务单号
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string taskcode { get; set; }

    }
}