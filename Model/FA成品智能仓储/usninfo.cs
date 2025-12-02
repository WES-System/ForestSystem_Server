using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// USN信息表（usninfo）
    /// </summary>
    public class usninfo
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public long id { get; set; }

        /// <summary>
        /// 机台序列号(Unit Serial Number)
        /// </summary>
        [SugarColumn(ColumnName = "usn", IsNullable = true)]
        public string usn { get; set; }

        /// <summary>
        /// 销售订单号(Sales order)
        /// </summary>
        [SugarColumn(ColumnName = "so", IsNullable = true)]
        public string so { get; set; }

        /// <summary>
        /// MO的类型(Motype)
        /// </summary>
        [SugarColumn(ColumnName = "motype", IsNullable = true)]
        public string motype { get; set; }

        /// <summary>
        /// 库别(Store Location)
        /// </summary>
        [SugarColumn(ColumnName = "storeloc", IsNullable = true)]
        public string storeloc { get; set; }

        /// <summary>
        /// 外箱料号(Unit Part Number)
        /// </summary>
        [SugarColumn(ColumnName = "upn", IsNullable = true)]
        public string upn { get; set; }

        /// <summary>
        /// BatchNO
        /// </summary>
        [SugarColumn(ColumnName = "batchid", IsNullable = true)]
        public string batchid { get; set; }

        /// <summary>
        /// 集货地
        /// </summary>
        [SugarColumn(ColumnName = "mcid", IsNullable = true)]
        public string mcid { get; set; }

        /// <summary>
        /// OOB通过Area来区分:比如:"CTN",且会包含error信息
        /// </summary>
        [SugarColumn(ColumnName = "area", IsNullable = true)]
        public string area { get; set; }

        /// <summary>
        /// "Key":"UPN | BATCHID"
        /// </summary>
        [SugarColumn(ColumnName = "key", IsNullable = true)]
        public string key { get; set; }

        /// <summary>
        /// 是否是最后一台
        /// </summary>
        [SugarColumn(ColumnName = "lastusnflag", IsNullable = true)]
        public string lastusnflag { get; set; }

        /// <summary>
        /// 判断仅1台还是多台
        /// </summary>
        [SugarColumn(ColumnName = "onlyoneusnflag", IsNullable = true)]
        public string onlyoneusnflag { get; set; }

        /// <summary>
        /// 是否属于PackingSlip
        /// </summary>
        [SugarColumn(ColumnName = "packingslip", IsNullable = true)]
        public string packingslip { get; set; }

        /// <summary>
        /// 一包一还是多合一(Packing Type)
        /// </summary>
        [SugarColumn(ColumnName = "packingtype", IsNullable = true)]
        public string packingtype { get; set; }

        /// <summary>
        /// Carton ID
        /// </summary>
        [SugarColumn(ColumnName = "cartonid", IsNullable = true)]
        public string cartonid { get; set; }

        /// <summary>
        /// carton里面的机台数量
        /// </summary>
        [SugarColumn(ColumnName = "usnqtybycarton", IsNullable = true)]
        public int usnqtybycarton { get; set; }

        /// <summary>
        /// 一个carton里面有多少机台
        /// </summary>
        [SugarColumn(ColumnName = "qtyper", IsNullable = true)]
        public int qtyper { get; set; }

        /// <summary>
        /// 是否是特殊料号
        /// </summary>
        [SugarColumn(ColumnName = "specialupnflag", IsNullable = true)]
        public string specialupnflag { get; set; }

        /// <summary>
        /// 线别
        /// </summary>
        [SugarColumn(ColumnName = "line", IsNullable = true)]
        public string line { get; set; }

        /// <summary>
        /// MO工单
        /// </summary>
        [SugarColumn(ColumnName = "mo", IsNullable = true)]
        public string mo { get; set; }

        /// <summary>
        /// 机种
        /// </summary>
        [SugarColumn(ColumnName = "modelfamily", IsNullable = true)]
        public string modelfamily { get; set; }

        /// <summary>
        /// 厂别
        /// </summary>
        [SugarColumn(ColumnName = "plant", IsNullable = true)]
        public string plant { get; set; }

        /// <summary>
        /// 是否是大箱子
        /// Y/N
        /// </summary>
        [SugarColumn(ColumnName = "oversizeflag", IsNullable = true)]
        public string oversizeflag { get; set; }

        /// <summary>
        /// SFCS给WMS
        /// </summary>
        [SugarColumn(ColumnName = "forwms", Length = 9999999, IsNullable = true)]
        public string forwms { get; set; }

        /// <summary>
        /// 料框储位
        /// </summary>
        [SugarColumn(ColumnName = "boxcell", IsNullable = true)]
        public string boxcell { get; set; }
    }
}
