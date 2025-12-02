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
    /// 菜单 BLL
    /// </summary>
    public class SysMenuBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public void AddMenu(sysmenu data)
        {
            new SysMenuDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public void AddMenuList(List<sysmenu> data)
        {
            new SysMenuDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public void DeleteMenu(sysmenu data)
        {
            new SysMenuDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public void DeleteMenuList(List<sysmenu> data)
        {
            new SysMenuDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public void UpdateMenu(sysmenu data)
        {
            new SysMenuDal().Update(data);
        }

        /// <summary>
        /// [定制化功能] 批量修改
        /// </summary>
        /// <param name="data"></param>
        public void UpdateMenuList(List<sysmenu> data)
        {
            List<string> menunames = data.Select(o => o.menuname).ToList();
            List<sysmenu> mList = QueryMenuExpList(menunames);
            data = updateIdFromP2ToListP1(data, mList);

            new SysMenuDal().UpdateList(data);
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
            new SysMenuDal().UpdateDBobj(data, tableName, key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<sysmenu> QueryMenu(int page = 1, int pageSize = 1000000)
        {
            List<sysmenu> data = new SysMenuDal().Query(page, pageSize);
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
        public List<sysmenu> QueryMenuObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new SysMenuDal().QueryDBobj("sysmenu", key, val, page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="accountnumber">账号</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<sysmenu> QueryMenuExp(sysmenu menu, int page = 1, int pageSize = 1000000)
        {
            Expressionable<sysmenu> exp = new Expressionable<sysmenu>();
            if (menu.menuid != 0) exp.And(o => o.menuid == menu.menuid);
            if (!string.IsNullOrEmpty(menu.menuname)) exp.And(o => o.menuname == menu.menuname);
            if (!string.IsNullOrEmpty(menu.menumain)) exp.And(o => o.menumain == menu.menumain);
            if (!string.IsNullOrEmpty(menu.href)) exp.And(o => o.href == menu.href);
            if (!string.IsNullOrEmpty(menu.icon)) exp.And(o => o.icon == menu.icon);
            if (!string.IsNullOrEmpty(menu.target)) exp.And(o => o.target == menu.target);
            exp.And(o => o.menustatus == menu.menustatus);

            var data = new SysMenuDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="menu">menu</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<sysmenu> QueryMenuExpFuzzy(sysmenu menu, int page = 1, int pageSize = 1000000)
        {
            Expressionable<sysmenu> exp = new Expressionable<sysmenu>();
            if (menu.menuid != 0) exp.And(o => o.menuid == menu.menuid);
            if (!string.IsNullOrEmpty(menu.menuname)) exp.And(o => o.menuname.Contains(menu.menuname));
            if (!string.IsNullOrEmpty(menu.menumain)) exp.And(o => o.menumain.Contains(menu.menumain));
            if (!string.IsNullOrEmpty(menu.href)) exp.And(o => o.href.Contains(menu.href));
            if (!string.IsNullOrEmpty(menu.icon)) exp.And(o => o.icon.Contains(menu.icon));
            if (!string.IsNullOrEmpty(menu.target)) exp.And(o => o.target.Contains(menu.target));
            
            var data = new SysMenuDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        #endregion

        /// <summary>
        /// [定制化功能] 根据id批量查询菜单列表里的数据
        /// </summary>
        /// <param name="idList">menu的ids</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<sysmenu> QueryMenuExpList(List<int> idList, int page = 1, int pageSize = 1000000)
        {
            Expressionable<sysmenu> exp = new Expressionable<sysmenu>();
            
            exp.And(o => idList.Contains(o.menuid));
            var data = new SysMenuDal().QueryDBobj(exp, page, pageSize);
            return data;
        }

        /// <summary>
        /// [定制化功能] 根据name批量查询菜单列表里的数据
        /// </summary>
        /// <param name="nameList">menu的names</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<sysmenu> QueryMenuExpList(List<string> nameList, int page = 1, int pageSize = 1000000)
        {
            Expressionable<sysmenu> exp = new Expressionable<sysmenu>();
            
            exp.And(o => nameList.Contains(o.menuname));
            var data = new SysMenuDal().QueryDBobj(exp, page, pageSize);
            return data;
        }

        /// <summary>
        /// [定制化功能] LINQ更新id
        /// </summary>
        /// <param name="p1"></param>
        /// <param name="p2"></param>
        /// <returns></returns>
        public List<sysmenu> updateIdFromP2ToListP1(List<sysmenu> data1, List<sysmenu> data2)
        {
            data1.ForEach(o =>
            {
                var match = data2.FirstOrDefault(x => x.menuname == o.menuname);
                if (match != null)
                {
                    o.menuid = match.menuid;
                }
            });
            return data1;
        }
    }
}
