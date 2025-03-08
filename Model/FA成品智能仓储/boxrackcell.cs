using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 料框-货架仓位 表(boxrackcell)
    /// </summary>
    public class boxrackcell
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public long id { get; set; }

        /// <summary>
        /// 料框编号
        /// </summary>
        [SugarColumn(ColumnName = "box", IsNullable = true)]
        public string box { get; set; }

        /// <summary>
        /// 货架仓位
        /// </summary>
        [SugarColumn(ColumnName = "rackcell", IsNullable = true)]
        public string rackcell { get; set; }

        /// <summary>
        /// 超时时间
        /// </summary>
        [SugarColumn(ColumnName = "time", IsNullable = true)]
        public string time { get; set; }

        /// <summary>
        /// 是否可用
        /// 在任务中就不可用
        /// </summary>
        [SugarColumn(ColumnName = "isok")]
        public bool isok { get; set; }

    }
}
