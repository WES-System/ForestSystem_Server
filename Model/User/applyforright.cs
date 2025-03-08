using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 权限申请表
    /// </summary>
    internal class applyforright
    {
        /// <summary>
        /// 权限申请id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public int id {  get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        [SugarColumn(ColumnName = "userid", IsNullable = true)]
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

        /// <summary>
        /// 申请权限
        /// </summary>
        [SugarColumn(ColumnName = "role", IsNullable = true)]
        public string role {  get; set; }

        /// <summary>
        /// 申请理由
        /// </summary>
        [SugarColumn(ColumnName = "cause", IsNullable = true)]
        public string cause {  get; set; }

        /// <summary>
        /// 处理结果：[已同意/已拒绝/未处理]
        /// </summary>
        [SugarColumn(ColumnName = "results", IsNullable = true)]
        public string results {  get; set; } 
    }
}
