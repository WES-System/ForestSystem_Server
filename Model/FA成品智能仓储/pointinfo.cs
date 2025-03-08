using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 地码点位表(pointinfo)
    /// </summary>
    public class pointinfo
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public long id { get; set; }

        /// <summary>
        /// 地码
        /// </summary>
        [SugarColumn(ColumnName = "usercallcode", IsNullable = true)]
        public string usercallcode { get; set; }

        /// <summary>
        /// 区域
        /// </summary>
        [SugarColumn(ColumnName = "area", IsNullable = true)]
        public string area { get; set; }

        /// <summary>
        /// 设备区域
        /// </summary>
        [SugarColumn(ColumnName = "device", IsNullable = true)]
        public string device { get; set; }

        /// <summary>
        /// 货架编号
        /// </summary>
        [SugarColumn(ColumnName = "rack", IsNullable = true)]
        public string rack { get; set; }

        /// <summary>
        /// 是否有货架
        /// 0-跳过
        /// 1-有货架
        /// 2-无货架
        /// </summary>
        [SugarColumn(ColumnName = "status", IsNullable = true)]
        public int status { get; set; }

        /// <summary>
        /// 是否任务占用
        /// 0-跳过
        /// 1-有任务占用
        /// 2-无任务占用
        /// </summary>
        [SugarColumn(ColumnName = "occupy", IsNullable = true)]
        public int occupy { get; set; }

    }
}
