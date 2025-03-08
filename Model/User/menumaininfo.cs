using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 主题表（菜单主题）
    /// </summary>
    public class menumaininfo
    {
        /// <summary>
        /// 主题id
        /// </summary>
        [SugarColumn(ColumnName = "menumainid", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public int menumainid { get; set; }

        /// <summary>
        /// 主题名称
        /// </summary>
        [SugarColumn(ColumnName = "menumain", IsNullable = true)]
        public string menumain { get; set; }

        /// <summary>
        /// href地址
        /// </summary>
        [SugarColumn(ColumnName = "href", IsNullable = true)]
        public string href { get; set; }

        /// <summary>
        /// icon图标
        /// </summary>
        [SugarColumn(ColumnName = "icon", IsNullable = true)]
        public string icon { get; set; }

        /// <summary>
        /// target模式
        /// </summary>
        [SugarColumn(ColumnName = "target", IsNullable = true)]
        public string target { get; set; }
    }
}
