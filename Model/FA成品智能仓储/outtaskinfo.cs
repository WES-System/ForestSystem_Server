using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// LMS任务表(出库任务)(outtaskinfo)
    /// </summary>
    public class outtaskinfo
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public long id { get; set; }

        /// <summary>
        /// 子任务单号
        /// </summary>
        [SugarColumn(ColumnName = "subtaskid", IsNullable = true)]
        public string subtaskid { get; set; }

        /// <summary>
        /// 子任务优先级
        /// </summary>
        [SugarColumn(ColumnName = "priority", IsNullable = true)]
        public int priority { get; set; }

        /// <summary>
        /// 任务具体信息
        /// </summary>
        [SugarColumn(ColumnName = "subtaskinfo", Length = 9999999, IsNullable = true)]
        public string subtaskinfo { get; set; }

        /// <summary>
        /// "任务下发系统
        /// （SFCS/WMS/LMS）"
        /// </summary>
        [SugarColumn(ColumnName = "system", IsNullable = true)]
        public string system { get; set; }

        /// <summary>
        /// 是否完成
        /// </summary>
        [SugarColumn(ColumnName = "isdone", IsNullable = true)]
        public string isdone { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [SugarColumn(ColumnName = "starttime", IsNullable = true)]
        public DateTime starttime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [SugarColumn(ColumnName = "endtime", IsNullable = true)]
        public DateTime endtime { get; set; }
    }
}
