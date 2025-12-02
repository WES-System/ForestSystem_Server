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
    /// 角色-菜单 BLL
    /// </summary>
    public class SysRoleToSysMenuBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public void AddRoleToMenu(sysrolesysmenu data)
        {
            new SysRoleToSysMenuDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public void AddRoleToMenuList(List<sysrolesysmenu> data)
        {
            new SysRoleToSysMenuDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public void DeleteRoleToMenu(sysrolesysmenu data)
        {
            new SysRoleToSysMenuDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public void DeleteRoleToMenuList(List<sysrolesysmenu> data)
        {
            new SysRoleToSysMenuDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public void UpdateRoleToMenu(sysrolesysmenu data)
        {
            new SysRoleToSysMenuDal().Update(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public void UpdateRoleToMenuObj(Dictionary<string, object> data, string tableName, string key, object val)
        {
            new SysRoleToSysMenuDal().UpdateDBobj(data, tableName, key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<sysrolesysmenu> QueryRoleToMenu(int page = 1, int pageSize = 1000000)
        {
            List<sysrolesysmenu> data = new SysRoleToSysMenuDal().Query(page, pageSize);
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
        public List<sysrolesysmenu> QueryRoleToMenuObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new SysRoleToSysMenuDal().QueryDBobj("sysrolesysmenu", key, val, page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="roleid">角色id</param>
        /// <param name="menuid">菜单id</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<sysrolesysmenu> QueryRoleToMenuExp(int roleid,int menuid, int page = 1, int pageSize = 1000000)
        {
            Expressionable<sysrolesysmenu> exp = new Expressionable<sysrolesysmenu>();
            if (roleid != 0) exp.And(o => o.roleid == roleid);
            if (menuid != 0) exp.And(o => o.menuid == menuid);
            var data = new SysRoleToSysMenuDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        #endregion
    }
}
