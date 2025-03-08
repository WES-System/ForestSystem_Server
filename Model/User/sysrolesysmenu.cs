using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 角色-菜单表
    /// </summary>
    public class sysrolesysmenu
    {
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public int id { get; set; }

        /// <summary>
        /// 角色id
        /// </summary>
        [SugarColumn(ColumnName = "roleid", IsNullable = true)]
        public int roleid { get; set; }

        /// <summary>
        /// 菜单id
        /// </summary>
        [SugarColumn(ColumnName = "menuid", IsNullable = true)]
        public int menuid { get; set; }
    }
}
