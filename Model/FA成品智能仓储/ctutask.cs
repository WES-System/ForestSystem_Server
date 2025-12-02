using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// CTU身上背的任务 (ctutask)
    /// </summary>
    public class ctutask
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public long id { get; set; }

        /// <summary>
        /// CTU编号
        /// </summary>
        [SugarColumn(ColumnName = "ctu", IsNullable = true)]
        public string ctu { get; set; }

        /// <summary>
        /// 任务单号
        /// </summary>
        [SugarColumn(ColumnName = "taskcode", IsNullable = true)]
        public string taskcode { get; set; }

        /// <summary>
        /// 任务属性
        /// K/M   空/满
        /// </summary>
        [SugarColumn(ColumnName = "property", IsNullable = true)]
        public string property { get; set; }

        /// <summary>
        /// 载具编号
        /// </summary>
        [SugarColumn(ColumnName = "carriercode", IsNullable = true)]
        public string carriercode { get; set; }

        /// <summary>
        /// 线别(码垛小巷道管理)
        /// </summary>
        [SugarColumn(ColumnName = "line", IsNullable = true)]
        public string line { get; set; }

        /// <summary>
        /// 任务是否已经开始执行(指box已经背在CTU上)
        /// </summary>
        [SugarColumn(ColumnName = "isok", IsNullable = true)]
        public string isok { get; set; }
    }
}
