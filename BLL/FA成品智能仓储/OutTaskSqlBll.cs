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
    public class OutTaskSqlBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public void AddOutTask(outtaskinfo data)
        {
            new OutTaskSqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public int AddOutTaskList(List<outtaskinfo> data)
        {
            return new OutTaskSqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public void DeleteOutTask(outtaskinfo data)
        {
            new OutTaskSqlDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public void DeleteOutTaskList(List<outtaskinfo> data)
        {
            new OutTaskSqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public void UpdateOutTask(outtaskinfo data)
        {
            new OutTaskSqlDal().Update(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public void UpdateOutTaskObj(Dictionary<string, object> data, string tableName, string key, object val)
        {
            new OutTaskSqlDal().UpdateDBobj(data, tableName, key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为10000</param>
        /// <returns></returns>
        public List<outtaskinfo> QueryOutTask(int page = 1, int pageSize = 10000)
        {
            List<outtaskinfo> data = new OutTaskSqlDal().Query(page, pageSize);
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
        public List<outtaskinfo> QueryOutTaskObj(string key, object val, int page = 1, int pageSize = 10000)
        {
            var data = new OutTaskSqlDal().QueryDBobj("outtaskinfo", key, val, page, pageSize);
            return data;
        }
        ///// <summary>
        ///// 精准多条件查询
        ///// </summary>
        ///// <param name="rolename">角色名称</param>
        ///// <param name="page">当前页码，默认为1</param>
        ///// <param name="pageSize">每页显示条数，默认为10000</param>
        ///// <returns></returns>
        //public List<outtaskinfo> QueryRoleExp(outtaskinfo role, int page = 1, int pageSize = 10000)
        //{
        //    Expressionable<outtaskinfo> exp = new Expressionable<outtaskinfo>();
        //    if (!string.IsNullOrEmpty(role.rolename)) exp.And(o => o.rolename == role.rolename);
        //    if (!string.IsNullOrEmpty(role.rolestatus)) exp.And(o => o.rolestatus == role.rolestatus);
        //    var data = new OutTaskSqlDal().QueryDBobj(exp, page, pageSize);
        //    return data;
        //}
        ///// <summary>
        ///// 模糊多条件查询
        ///// </summary>
        ///// <param name="role">role</param>
        ///// <param name="page">当前页码，默认为1</param>
        ///// <param name="pageSize">每页显示条数，默认为10000</param>
        ///// <returns></returns>
        //public List<outtaskinfo> QueryRoleExpFuzzy(outtaskinfo role, int page = 1, int pageSize = 10000)
        //{
        //    Expressionable<outtaskinfo> exp = new Expressionable<outtaskinfo>();
        //    if (role.roleid != 0) exp.And(o => o.roleid == role.roleid);
        //    if (!string.IsNullOrEmpty(role.rolename)) exp.And(o => o.rolename.Contains(role.rolename));
        //    if (!string.IsNullOrEmpty(role.rolestatus)) exp.And(o => o.rolestatus.Contains(role.rolestatus));

        //    var data = new OutTaskSqlDal().QueryDBobj(exp, page, pageSize);
        //    return data;
        //}
        #endregion


        /// <summary>
        /// [定制化功能] 精准单条件查询，且优先级降序及id升序
        /// </summary>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为10000</param>
        /// <returns></returns>
        public List<outtaskinfo> QueryOutTaskObjSort(string key, object val, int page = 1, int pageSize = 10000)
        {
            var data = new OutTaskSqlDal().QueryDBobj("outtaskinfo", key, val, page, pageSize)
                .OrderByDescending(x => x.priority)  // 第一优先级降序
                .ThenBy(x => x.id)                  // 第二优先级升序;
                .ToList();
            return data;
        }
    }
}
