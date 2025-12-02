using DAL;
using Model;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    /// <summary>
    /// 用户-角色 BLL
    /// </summary>
    public class SysUserToSysRoleBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public void AddUserToRole(sysusersysrole data)
        {
            new SysUserToSysRoleDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public void AddUserToRoleList(List<sysusersysrole> data)
        {
            new SysUserToSysRoleDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public void DeleteUserToRole(sysusersysrole data)
        {
            new SysUserToSysRoleDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public void DeleteUserToRoleList(List<sysusersysrole> data)
        {
            new SysUserToSysRoleDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public void UpdateUserToRole(sysusersysrole data)
        {
            new SysUserToSysRoleDal().Update(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public void UpdateUserToRoleObj(Dictionary<string, object> data, string tableName, string key, object val)
        {
            new SysUserToSysRoleDal().UpdateDBobj(data, tableName, key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<sysusersysrole> QueryUserToRole(int page = 1, int pageSize = 1000000)
        {
            List<sysusersysrole> data = new SysUserToSysRoleDal().Query(page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准单条件查询
        /// </summary>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<sysusersysrole> QueryUserToRoleObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new SysUserToSysRoleDal().QueryDBobj("sysusersysrole", key, val, page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="userid">用户id</param>
        /// <param name="roleid">角色id</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<sysusersysrole> QueryUserToRoleExp(int userid, int roleid, int page = 1, int pageSize = 1000000)
        {
            Expressionable<sysusersysrole> exp = new Expressionable<sysusersysrole>();
            if (userid != 0) exp.And(o => o.userid == userid);
            if (roleid != 0) exp.And(o => o.roleid == roleid);
            var data = new SysUserToSysRoleDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        #endregion
    }
}
