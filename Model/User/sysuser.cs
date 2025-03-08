using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 用户表
    /// </summary>
    public class sysuser
    {
        /// <summary>
        /// 用户id
        /// </summary>
        [SugarColumn(ColumnName = "userid", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public int userid { get; set; }

        /// <summary>
        /// 系统账号（工号）
        /// </summary>
        [SugarColumn(ColumnName = "accountnumber", IsNullable = true)]
        public string accountnumber { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        [SugarColumn(ColumnName = "username", IsNullable = true)]
        public string name { get; set; }

        /// <summary>
        /// 登录密码
        /// </summary>
        [SugarColumn(ColumnName = "password", IsNullable = true)]
        public string password { get; set; }

        /// <summary>
        /// 记录用户登录的ip
        /// 可以根据同账号判断登录的ip是否一样，不一样就强制退出（清空那个账号的Session）
        /// </summary>
        [SugarColumn(ColumnName = "ip", IsNullable = true)]
        public string ip { get; set; }

        /// <summary>
        /// 邮箱地址
        /// </summary>
        [SugarColumn(ColumnName = "emailaddress", IsNullable = true)]
        public string emailaddress { get; set; }

        /// <summary>
        /// 所在部门
        /// </summary>
        [SugarColumn(ColumnName = "department", IsNullable = true)]
        public string department { get; set; }

    }
}
