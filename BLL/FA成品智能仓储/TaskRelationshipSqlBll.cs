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
    public class TaskRelationshipSqlBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public void AddTaskRelationship(taskrelationship data)
        {
            new TaskRelationshipSqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public int AddTaskRelationshipList(List<taskrelationship> data)
        {
            return new TaskRelationshipSqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public void DeleteTaskRelationship(taskrelationship data)
        {
            new TaskRelationshipSqlDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public void DeleteTaskRelationshipList(List<taskrelationship> data)
        {
            new TaskRelationshipSqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public void UpdateTaskRelationship(taskrelationship data)
        {
            new TaskRelationshipSqlDal().Update(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public void UpdateTaskRelationshipObj(Dictionary<string, object> data, string tableName, string key, object val)
        {
            new TaskRelationshipSqlDal().UpdateDBobj(data, tableName, key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为10000</param>
        /// <returns></returns>
        public List<taskrelationship> QueryTaskRelationship(int page = 1, int pageSize = 10000)
        {
            List<taskrelationship> data = new TaskRelationshipSqlDal().Query(page, pageSize).OrderBy(o => o.id).ToList(); ;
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
        public List<taskrelationship> QueryTaskRelationshipObj(string key, object val, int page = 1, int pageSize = 10000)
        {
            var data = new TaskRelationshipSqlDal().QueryDBobj("taskrelationship", key, val, page, pageSize).OrderBy(o => o.id).ToList(); ;
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="trs"></param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为10000</param>
        /// <returns></returns>
        public List<taskrelationship> QueryTaskRelationshipExp(taskrelationship trs, int page = 1, int pageSize = 10000)
        {
            Expressionable<taskrelationship> exp = new Expressionable<taskrelationship>();
            if (!string.IsNullOrEmpty(trs.robottaskcode)) exp.And(o => o.robottaskcode == trs.robottaskcode);
            if (!string.IsNullOrEmpty(trs.ittaskcode)) exp.And(o => o.ittaskcode == trs.ittaskcode);
            if (!string.IsNullOrEmpty(trs.tasktype)) exp.And(o => o.tasktype == trs.tasktype);
            if (!string.IsNullOrEmpty(trs.startpoint)) exp.And(o => o.startpoint == trs.startpoint);
            if (!string.IsNullOrEmpty(trs.endpoint)) exp.And(o => o.endpoint == trs.endpoint);
            if (!string.IsNullOrEmpty(trs.isreturn)) exp.And(o => o.isreturn == trs.isreturn);
            if (!string.IsNullOrEmpty(trs.taskstatus)) exp.And(o => o.taskstatus == trs.taskstatus);
            if (!string.IsNullOrEmpty(trs.isdone)) exp.And(o => o.isdone == trs.isdone);
            var data = new TaskRelationshipSqlDal().QueryDBobj(exp, page, pageSize).OrderBy(o => o.id).ToList(); ;
            return data;
        }
        ///// <summary>
        ///// 模糊多条件查询
        ///// </summary>
        ///// <param name="role">role</param>
        ///// <param name="page">当前页码，默认为1</param>
        ///// <param name="pageSize">每页显示条数，默认为10000</param>
        ///// <returns></returns>
        //public List<taskrelationship> QueryRoleExpFuzzy(taskrelationship role, int page = 1, int pageSize = 10000)
        //{
        //    Expressionable<taskrelationship> exp = new Expressionable<taskrelationship>();
        //    if (role.roleid != 0) exp.And(o => o.roleid == role.roleid);
        //    if (!string.IsNullOrEmpty(role.rolename)) exp.And(o => o.rolename.Contains(role.rolename));
        //    if (!string.IsNullOrEmpty(role.rolestatus)) exp.And(o => o.rolestatus.Contains(role.rolestatus));

        //    var data = new TaskRelationshipSqlDal().QueryDBobj(exp, page, pageSize).OrderBy(o => o.id).ToList(); ;
        //    return data;
        //}
        #endregion
    }
}
