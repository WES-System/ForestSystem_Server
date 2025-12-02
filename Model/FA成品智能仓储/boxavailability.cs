using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 料框利用率 (boxavailability)
    /// </summary>
    public class boxavailability
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public long id { get; set; }

        /// <summary>
        /// 全空框(无机台空框)
        /// </summary>
        [SugarColumn(ColumnName = "emptybox", IsNullable = true)]
        public string emptybox { get; set; }

        /// <summary>
        /// 非空非满框(存在usn机台1~3pcs)
        /// </summary>
        [SugarColumn(ColumnName = "existbox", IsNullable = true)]
        public string existbox { get; set; }

        /// <summary>
        /// 1pcs机台的料框
        /// </summary>
        [SugarColumn(ColumnName = "onepcsbox", IsNullable = true)]
        public string onepcsbox { get; set; }

        /// <summary>
        /// 2pcs机台的料框
        /// </summary>
        [SugarColumn(ColumnName = "twopcsbox", IsNullable = true)]
        public string twopcsbox { get; set; }

        /// <summary>
        /// 3pcs机台的料框
        /// </summary>
        [SugarColumn(ColumnName = "threepcsbox", IsNullable = true)]
        public string threepcsbox { get; set; }

        /// <summary>
        /// 全满框(4pcs机台满框)
        /// </summary>
        [SugarColumn(ColumnName = "fullbox", IsNullable = true)]
        public string fullbox { get; set; }

        /// <summary>
        /// 无框(空位置无料框)
        /// </summary>
        [SugarColumn(ColumnName = "nullbox", IsNullable = true)]
        public string nullbox { get; set; }

        /// <summary>
        /// 线别
        /// DA1/DA5
        /// </summary>
        [SugarColumn(ColumnName = "line", IsNullable = true)]
        public string line { get; set; }

        /// <summary>
        /// 记录时间
        /// string形式保存
        /// </summary>
        [SugarColumn(ColumnName = "recordtime", IsNullable = true)]
        public string recordtime { get; set; }
    }
}
