using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 货架仓位-地码 表(rackcellinfo)
    /// </summary>
    public class rackcellinfo
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public long id { get; set; }

        /// <summary>
        /// 货架仓位
        /// </summary>
        [SugarColumn(ColumnName = "rackcell", IsNullable = true)]
        public string rackcell { get; set; }

        /// <summary>
        /// 货架编号
        /// </summary>
        [SugarColumn(ColumnName = "rack", IsNullable = true)]
        public string rack { get; set; }

        /// <summary>
        /// 货架区域
        /// </summary>
        [SugarColumn(ColumnName = "area", IsNullable = true)]
        public string area { get; set; }

        /// <summary>
        /// 设备区域
        /// </summary>
        [SugarColumn(ColumnName = "device", IsNullable = true)]
        public string device { get; set; }

        /// <summary>
        /// 地码编号
        /// </summary>
        [SugarColumn(ColumnName = "usercallcode", IsNullable = true)]
        public string usercallcode { get; set; }

        /// <summary>
        /// 是否有料框
        /// 1:有
        /// 2:无
        /// 0:忽略
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 是否有任务占用
        /// 1:有
        /// 2:无
        /// 0:忽略
        /// </summary>
        public int occupy { get; set; }
    }
}
