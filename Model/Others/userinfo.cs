using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SqlSugar;

namespace Model
{
    public class userinfo
    {
        /// <summary>
        /// 用户id
        /// </summary>
        [SugarColumn(ColumnName = "userid", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public int userid { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        [SugarColumn(ColumnName = "username", IsNullable = true)]
        public string username { get; set; }
        /// <summary>
        /// 用户密码
        /// </summary>
        [SugarColumn(ColumnName = "password", IsNullable = true)]
        public string password { get; set; }
        /// <summary>
        /// 用户权限
        /// </summary>
        [SugarColumn(ColumnName = "role", IsNullable = true)]
        public int role { get; set; }

    }
}