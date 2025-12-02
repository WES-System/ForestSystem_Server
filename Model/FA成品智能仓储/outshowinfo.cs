using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 出库显示信息
    /// </summary>
    public class outshowinfo
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public long id { get; set; }

        /// <summary>
        /// it任务单号
        /// </summary>
        [SugarColumn(ColumnName = "box", IsNullable = true)]
        public string ittaskcode { get; set; }

        /// <summary>
        /// 线别
        /// DA1/DA5
        /// </summary>
        [SugarColumn(ColumnName = "line", IsNullable = true)]
        public string line { get; set; }

        /// <summary>
        /// 标记(被标记的，不参与运算，运算完成结束标记)
        /// Y/N
        /// </summary>
        [SugarColumn(ColumnName = "flag", IsNullable = true)]
        public string flag { get; set; }
    }
}
