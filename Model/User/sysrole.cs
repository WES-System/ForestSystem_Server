using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 角色表
    /// </summary>
    public class sysrole
    {
        /// <summary>
        /// 角色id
        /// </summary>
        [SugarColumn(ColumnName = "roleid", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public int roleid { get; set; }

        /// <summary>
        /// 角色名称
        /// </summary>
        [SugarColumn(ColumnName = "rolename", IsNullable = true)]
        public string rolename { get; set; }

        /// <summary>
        /// 角色状态
        /// </summary>
        [SugarColumn(ColumnName = "rolestatus", IsNullable = true)]
        public string rolestatus { get; set; }

    }
}
