using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 理货结果表 (tallyresult)
    /// </summary>
    public class tallyresult
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public long id { get; set; }

        /// <summary>
        /// 机台序列号
        /// </summary>
        [SugarColumn(ColumnName = "usn", IsNullable = true)]
        public string usn { get; set; }

        /// <summary>
        /// 理货前所在的box料框编号
        /// </summary>
        [SugarColumn(ColumnName = "oldbox", IsNullable = true)]
        public string oldbox { get; set; }

        /// <summary>
        /// 理货前所在的boxcell料框储位
        /// </summary>
        [SugarColumn(ColumnName = "oldboxcell", IsNullable = true)]
        public string oldboxcell { get; set; }

        /// <summary>
        /// 理货前所在的rack货架编号
        /// </summary>
        [SugarColumn(ColumnName = "oldrack", IsNullable = true)]
        public string oldrack { get; set; }

        /// <summary>
        /// 理货前所在的rackcell货架仓位
        /// </summary>
        [SugarColumn(ColumnName = "oldrackcell", IsNullable = true)]
        public string oldrackcell { get; set; }

        /// <summary>
        /// 理货后所在的box料框编号
        /// </summary>
        [SugarColumn(ColumnName = "newbox", IsNullable = true)]
        public string newbox { get; set; }

        /// <summary>
        /// 理货后所在的boxcell料框储位
        /// </summary>
        [SugarColumn(ColumnName = "newboxcell", IsNullable = true)]
        public string newboxcell { get; set; }

        /// <summary>
        /// 理货后所在的rack货架编号
        /// </summary>
        [SugarColumn(ColumnName = "newrack", IsNullable = true)]
        public string newrack { get; set; }

        /// <summary>
        /// 理货后所在的rackcell货架仓位
        /// </summary>
        [SugarColumn(ColumnName = "newrackcell", IsNullable = true)]
        public string newrackcell { get; set; }
    }
}
