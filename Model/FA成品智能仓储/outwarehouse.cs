using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 出库回库临时判定表(outwarehouse)
    /// </summary>
    public class outwarehouse
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public long id { get; set; }

        /// <summary>
        /// RCS任务单号
        /// </summary>
        [SugarColumn(ColumnName = "robottaskcode", IsNullable = true)]
        public string robottaskcode { get; set; }

        /// <summary>
        /// 涉及到的usn序列/box集合
        /// </summary>
        [SugarColumn(ColumnName = "tlist", Length = 9999999, IsNullable = true)]
        public string tlist { get; set; }

        /// <summary>
        /// 剩余将出未出的机台数/剩余未到位的理货box数
        /// </summary>
        [SugarColumn(ColumnName = "count", Length = 9999999, IsNullable = true)]
        public int count { get; set; }

        /// <summary>
        /// 是否出货完成
        /// </summary>
        [SugarColumn(ColumnName = "isdone", IsNullable = true)]
        public string isdone { get; set; }
    }
}
