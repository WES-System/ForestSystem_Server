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
    public class BoxRackCellSqlBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public void AddBoxRackCell(boxrackcell data)
        {
            new BoxRackCellSqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public int AddBoxRackCellList(List<boxrackcell> data)
        {
            return new BoxRackCellSqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public void DeleteBoxRackCell(boxrackcell data)
        {
            new BoxRackCellSqlDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public void DeleteBoxRackCellList(List<boxrackcell> data)
        {
            new BoxRackCellSqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public void UpdateBoxRackCell(boxrackcell data)
        {
            new BoxRackCellSqlDal().Update(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public void UpdateBoxRackCellObj(Dictionary<string, object> data, string tableName, string key, object val)
        {
            new BoxRackCellSqlDal().UpdateDBobj(data, tableName, key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为10000</param>
        /// <returns></returns>
        public List<boxrackcell> QueryBoxRackCell(int page = 1, int pageSize = 10000)
        {
            List<boxrackcell> data = new BoxRackCellSqlDal().Query(page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准单条件查询
        /// </summary>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为10000</param>
        /// <returns></returns>
        public List<boxrackcell> QueryBoxRackCellObj(string key, object val, int page = 1, int pageSize = 10000)
        {
            var data = new BoxRackCellSqlDal().QueryDBobj("boxrackcell", key, val, page, pageSize);
            return data;
        }
        ///// <summary>
        ///// 精准多条件查询
        ///// </summary>
        ///// <param name="rolename">角色名称</param>
        ///// <param name="page">当前页码，默认为1</param>
        ///// <param name="pageSize">每页显示条数，默认为10000</param>
        ///// <returns></returns>
        //public List<boxrackcell> QueryRoleExp(boxrackcell role, int page = 1, int pageSize = 10000)
        //{
        //    Expressionable<boxrackcell> exp = new Expressionable<boxrackcell>();
        //    if (!string.IsNullOrEmpty(role.rolename)) exp.And(o => o.rolename == role.rolename);
        //    if (!string.IsNullOrEmpty(role.rolestatus)) exp.And(o => o.rolestatus == role.rolestatus);
        //    var data = new BoxRackCellSqlDal().QueryDBobj(exp, page, pageSize);
        //    return data;
        //}
        ///// <summary>
        ///// 模糊多条件查询
        ///// </summary>
        ///// <param name="role">role</param>
        ///// <param name="page">当前页码，默认为1</param>
        ///// <param name="pageSize">每页显示条数，默认为10000</param>
        ///// <returns></returns>
        //public List<boxrackcell> QueryRoleExpFuzzy(boxrackcell role, int page = 1, int pageSize = 10000)
        //{
        //    Expressionable<boxrackcell> exp = new Expressionable<boxrackcell>();
        //    if (role.roleid != 0) exp.And(o => o.roleid == role.roleid);
        //    if (!string.IsNullOrEmpty(role.rolename)) exp.And(o => o.rolename.Contains(role.rolename));
        //    if (!string.IsNullOrEmpty(role.rolestatus)) exp.And(o => o.rolestatus.Contains(role.rolestatus));

        //    var data = new BoxRackCellSqlDal().QueryDBobj(exp, page, pageSize);
        //    return data;
        //}
        #endregion
    }
}
