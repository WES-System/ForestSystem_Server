using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// Box储位-USN 表(boxcellusn)
    /// </summary>
    public class boxcellusn
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public long id { get; set; }
        
        /// <summary>
        /// 料框储位
        /// </summary>
        [SugarColumn(ColumnName = "boxcell", IsNullable = true)]
        public string boxcell { get; set; }

        /// <summary>
        /// 机台序列号(Unit Serial Number)
        /// </summary>
        [SugarColumn(ColumnName = "usn", IsNullable = true)]
        public string usn { get; set; }
        
        /// <summary>
        /// 料框编号
        /// </summary>
        [SugarColumn(ColumnName = "box", IsNullable = true)]
        public string box { get; set; }

        /// <summary>
        /// 分配料框后，实体机台是否到位
        /// </summary>
        [SugarColumn(ColumnName = "isok")]
        public bool isok { get; set; }
    }
}
