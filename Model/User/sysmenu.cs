using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 菜单表
    /// </summary>
    public class sysmenu
    {
        /// <summary>
        /// 菜单id
        /// </summary>
        [SugarColumn(ColumnName = "menuid", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public int menuid { get; set; }

        /// <summary>
        /// 菜单名称
        /// </summary>
        [SugarColumn(ColumnName = "menuname", IsNullable = true)]
        public string menuname { get; set; }

        /// <summary>
        /// 所属功能模块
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

        /// <summary>
        /// 菜单状态（启用和禁用）
        /// </summary>
        [SugarColumn(ColumnName = "menustatus", IsNullable = true)]
        public bool menustatus { get; set; }

        //（含id，pid，菜单名称、href地址，icon图标，target模式，菜单状态（启用和禁用））
    }
}
