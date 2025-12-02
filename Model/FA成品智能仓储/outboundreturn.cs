using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 出库回库判定表(outboundreturn)
    /// 表构建目的: 判断单个载具是否回库
    /// </summary>
    public class outboundreturn
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public long id { get; set; }

        /// <summary>
        /// 回库载具单位
        /// </summary>
        [SugarColumn(ColumnName = "carriertype", IsNullable = true)]
        public string carriertype { get; set; }

        /// <summary>
        /// 回库载具编号
        /// </summary>
        [SugarColumn(ColumnName = "carriercode", IsNullable = true)]
        public string carriercode { get; set; }

        /// <summary>
        /// 载具是否到位
        /// Y/N
        /// </summary>
        [SugarColumn(ColumnName = "isok", IsNullable = true)]
        public string isok { get; set; }

        /// <summary>
        /// 涉及到的usn序列/box集合
        /// </summary>
        [SugarColumn(ColumnName = "tlist", Length = 9999999, IsNullable = true)]
        public string tlist { get; set; }

        /// <summary>
        /// 剩余将出未出的机台数/剩余未到位的理货box数
        /// </summary>
        [SugarColumn(ColumnName = "count", IsNullable = true)]
        public int count { get; set; }

        /// <summary>
        /// usn出库记录
        /// </summary>
        [SugarColumn(ColumnName = "tlistlog", Length = 9999999, IsNullable = true)]
        public string tlistlog { get; set; }

        /// <summary>
        /// 是否出货完成
        /// Y/N
        /// </summary>
        [SugarColumn(ColumnName = "isdone", IsNullable = true)]
        public string isdone { get; set; }

        /// <summary>
        /// IT任务单号
        /// </summary>
        public string ittaskcode { get; set; }
        /// <summary>
        /// 2025.09.24增加 任务单号
        /// </summary>
        public string taskcode { get; set; }
        /// <summary>
        /// 2025.8.14增加 触发点区域
        /// </summary>
        [SugarColumn(ColumnName = "cfd", IsNullable = true)]
        public string cfd { get; set; }
    }
}
