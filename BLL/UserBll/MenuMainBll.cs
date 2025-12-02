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
    /// 菜单主题 BLL
    /// </summary>
    public class MenuMainBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public void AddMenu(menumaininfo data)
        {
            new MenuMainDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public void AddMenuList(List<menumaininfo> data)
        {
            new MenuMainDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public void DeleteMenu(menumaininfo data)
        {
            new MenuMainDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public void DeleteMenuList(List<menumaininfo> data)
        {
            new MenuMainDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public void UpdateMenu(menumaininfo data)
        {
            new MenuMainDal().Update(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public void UpdateMenuObj(Dictionary<string, object> data, string tableName, string key, object val)
        {
            new MenuMainDal().UpdateDBobj(data, tableName, key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<menumaininfo> QueryMenu(int page = 1, int pageSize = 1000000)
        {
            List<menumaininfo> data = new MenuMainDal().Query(page, pageSize);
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
        public List<menumaininfo> QueryMenuObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new MenuMainDal().QueryDBobj("menumaininfo", key, val, page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="accountnumber">账号</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<menumaininfo> QueryMenuExp(menumaininfo menu, int page = 1, int pageSize = 1000000)
        {
            Expressionable<menumaininfo> exp = new Expressionable<menumaininfo>();
            if (menu.menumainid != 0) exp.And(o => o.menumainid == menu.menumainid);
            if (!string.IsNullOrEmpty(menu.menumain)) exp.And(o => o.menumain == menu.menumain);
            if (!string.IsNullOrEmpty(menu.href)) exp.And(o => o.href == menu.href);
            if (!string.IsNullOrEmpty(menu.icon)) exp.And(o => o.icon == menu.icon);
            if (!string.IsNullOrEmpty(menu.target)) exp.And(o => o.target == menu.target);

            var data = new MenuMainDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="menu">menu</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<menumaininfo> QueryMenuExpFuzzy(menumaininfo menu, int page = 1, int pageSize = 1000000)
        {
            Expressionable<menumaininfo> exp = new Expressionable<menumaininfo>();
            if (menu.menumainid != 0) exp.And(o => o.menumainid == menu.menumainid);
            if (!string.IsNullOrEmpty(menu.menumain)) exp.And(o => o.menumain.Contains(menu.menumain));
            if (!string.IsNullOrEmpty(menu.href)) exp.And(o => o.href.Contains(menu.href));
            if (!string.IsNullOrEmpty(menu.icon)) exp.And(o => o.icon.Contains(menu.icon));
            if (!string.IsNullOrEmpty(menu.target)) exp.And(o => o.target.Contains(menu.target));

            var data = new MenuMainDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        #endregion

        /// <summary>
        /// [定制化功能]  查询菜单列表里的数据
        /// </summary>
        /// <param name="menu">menu</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<menumaininfo> QueryMenuExpList(List<int> idList, int page = 1, int pageSize = 1000000)
        {
            Expressionable<menumaininfo> exp = new Expressionable<menumaininfo>();

            exp.And(o => idList.Contains(o.menumainid));
            var data = new MenuMainDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
    }
}
