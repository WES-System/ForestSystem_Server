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
        public async Task<int> AddTaskRelationship(taskrelationship data)
        {
            return await new TaskRelationshipSqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddTaskRelationshipList(List<taskrelationship> data)
        {
            return await new TaskRelationshipSqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteTaskRelationship(taskrelationship data)
        {
            return new TaskRelationshipSqlDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteTaskRelationshipList(List<taskrelationship> data)
        {
            return new TaskRelationshipSqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateTaskRelationship(taskrelationship data)
        {
            return new TaskRelationshipSqlDal().Update(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public int UpdateTaskRelationshipObj(Dictionary<string, object> data, string key, object val)
        {
            return new TaskRelationshipSqlDal().UpdateDBobj(data, "taskrelationship", key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<taskrelationship> QueryTaskRelationship(int page = 1, int pageSize = 1000000)
        {
            List<taskrelationship> data = new TaskRelationshipSqlDal().Query(page, pageSize).ToList(); ;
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
        public List<taskrelationship> QueryTaskRelationshipObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new TaskRelationshipSqlDal().QueryDBobj("taskrelationship", key, val, page, pageSize).ToList(); ;
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="trs"></param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<taskrelationship> QueryTaskRelationshipExp(taskrelationship trs, int page = 1, int pageSize = 1000000)
        {
            Expressionable<taskrelationship> exp = new Expressionable<taskrelationship>();
            if (trs.id != 0) exp.And(o => o.id == trs.id);
            if (!string.IsNullOrEmpty(trs.robottaskcode)) exp.And(o => o.robottaskcode == trs.robottaskcode);
            if (!string.IsNullOrEmpty(trs.ittaskcode)) exp.And(o => o.ittaskcode == trs.ittaskcode);
            if (!string.IsNullOrEmpty(trs.ittasktype)) exp.And(o => o.ittasktype == trs.ittasktype);
            if (!string.IsNullOrEmpty(trs.tasktype)) exp.And(o => o.tasktype == trs.tasktype);
            if (!string.IsNullOrEmpty(trs.startpoint)) exp.And(o => o.startpoint == trs.startpoint);
            if (!string.IsNullOrEmpty(trs.endpoint)) exp.And(o => o.endpoint == trs.endpoint);
            if (!string.IsNullOrEmpty(trs.isreturn)) exp.And(o => o.isreturn == trs.isreturn);
            if (!string.IsNullOrEmpty(trs.taskstatus)) exp.And(o => o.taskstatus == trs.taskstatus);
            if (!string.IsNullOrEmpty(trs.isdone)) exp.And(o => o.isdone == trs.isdone);
            if (!string.IsNullOrEmpty(trs.carriertype)) exp.And(o => o.carriertype == trs.carriertype);
            if (!string.IsNullOrEmpty(trs.carriercode)) exp.And(o => o.carriercode == trs.carriercode);
            if (exp.ToExpression().ToString() == "it => True") return new List<taskrelationship>();
            var data = new TaskRelationshipSqlDal().QueryDBobj(exp, page, pageSize).ToList();
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="trs">trs</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<taskrelationship> QueryTaskRelationshipFuzzy(taskrelationship trs, int page = 1, int pageSize = 1000000)
        {
            Expressionable<taskrelationship> exp = new Expressionable<taskrelationship>();
            if (trs.id != 0) exp.And(o => o.id == trs.id);
            if (!string.IsNullOrEmpty(trs.robottaskcode)) exp.And(o => o.robottaskcode.Contains(trs.robottaskcode));
            if (!string.IsNullOrEmpty(trs.ittaskcode)) exp.And(o => o.ittaskcode.Contains(trs.ittaskcode));
            if (!string.IsNullOrEmpty(trs.ittasktype)) exp.And(o => o.ittasktype.Contains(trs.ittasktype));
            if (!string.IsNullOrEmpty(trs.tasktype)) exp.And(o => o.tasktype.Contains(trs.tasktype));
            if (!string.IsNullOrEmpty(trs.startpoint)) exp.And(o => o.startpoint.Contains(trs.startpoint));
            if (!string.IsNullOrEmpty(trs.endpoint)) exp.And(o => o.endpoint.Contains(trs.endpoint));
            if (!string.IsNullOrEmpty(trs.isreturn)) exp.And(o => o.isreturn.Contains(trs.isreturn));
            if (!string.IsNullOrEmpty(trs.taskstatus)) exp.And(o => o.taskstatus.Contains(trs.taskstatus));
            if (!string.IsNullOrEmpty(trs.isdone)) exp.And(o => o.isdone.Contains(trs.isdone));
            if (!string.IsNullOrEmpty(trs.carriertype)) exp.And(o => o.carriertype.Contains(trs.carriertype));
            if (!string.IsNullOrEmpty(trs.carriercode)) exp.And(o => o.carriercode.Contains(trs.carriercode));
            if (exp.ToExpression().ToString() == "it => True") return new TaskRelationshipSqlDal().Query(page, pageSize);
            var data = new TaskRelationshipSqlDal().QueryDBobj(exp, page, pageSize).ToList();
            return data;
        }
        public List<taskrelationship> QueryTaskRelationshipFuzzy(taskrelationship trs, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            Expressionable<taskrelationship> exp = new Expressionable<taskrelationship>();
            if (trs.id != 0) exp.And(o => o.id == trs.id);
            if (!string.IsNullOrEmpty(trs.robottaskcode)) exp.And(o => o.robottaskcode.Contains(trs.robottaskcode));
            if (!string.IsNullOrEmpty(trs.ittaskcode)) exp.And(o => o.ittaskcode.Contains(trs.ittaskcode));
            if (!string.IsNullOrEmpty(trs.ittasktype)) exp.And(o => o.ittasktype.Contains(trs.ittasktype));
            if (!string.IsNullOrEmpty(trs.tasktype)) exp.And(o => o.tasktype.Contains(trs.tasktype));
            if (!string.IsNullOrEmpty(trs.startpoint)) exp.And(o => o.startpoint.Contains(trs.startpoint));
            if (!string.IsNullOrEmpty(trs.endpoint)) exp.And(o => o.endpoint.Contains(trs.endpoint));
            if (!string.IsNullOrEmpty(trs.isreturn)) exp.And(o => o.isreturn.Contains(trs.isreturn));
            if (!string.IsNullOrEmpty(trs.taskstatus)) exp.And(o => o.taskstatus.Contains(trs.taskstatus));
            if (!string.IsNullOrEmpty(trs.isdone)) exp.And(o => o.isdone.Contains(trs.isdone));
            if (!string.IsNullOrEmpty(trs.carriertype)) exp.And(o => o.carriertype.Contains(trs.carriertype));
            if (!string.IsNullOrEmpty(trs.carriercode)) exp.And(o => o.carriercode.Contains(trs.carriercode));
            if (exp.ToExpression().ToString() == "it => True") return new TaskRelationshipSqlDal().Query(page, pageSize, ref totalNumber, ref totalPage);
            var data = new TaskRelationshipSqlDal().QueryDBobj(exp, page, pageSize, ref totalNumber, ref totalPage).ToList();
            return data;
        }
        #endregion


        /// <summary>
        /// [定制化功能] 模糊多条件查询得到的count
        /// </summary>
        /// <param name="trs">trs</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public long QueryTaskRelationshipFuzzyCount(taskrelationship trs, int page = 1, int pageSize = 1000000)
        {
            Expressionable<taskrelationship> exp = new Expressionable<taskrelationship>();
            if (trs.id != 0) exp.And(o => o.id == trs.id);
            if (!string.IsNullOrEmpty(trs.robottaskcode)) exp.And(o => o.robottaskcode.Contains(trs.robottaskcode));
            if (!string.IsNullOrEmpty(trs.ittaskcode)) exp.And(o => o.ittaskcode.Contains(trs.ittaskcode));
            if (!string.IsNullOrEmpty(trs.ittasktype)) exp.And(o => o.ittasktype.Contains(trs.ittasktype));
            if (!string.IsNullOrEmpty(trs.tasktype)) exp.And(o => o.tasktype.Contains(trs.tasktype));
            if (!string.IsNullOrEmpty(trs.startpoint)) exp.And(o => o.startpoint.Contains(trs.startpoint));
            if (!string.IsNullOrEmpty(trs.endpoint)) exp.And(o => o.endpoint.Contains(trs.endpoint));
            if (!string.IsNullOrEmpty(trs.isreturn)) exp.And(o => o.isreturn.Contains(trs.isreturn));
            if (!string.IsNullOrEmpty(trs.taskstatus)) exp.And(o => o.taskstatus.Contains(trs.taskstatus));
            if (!string.IsNullOrEmpty(trs.isdone)) exp.And(o => o.isdone.Contains(trs.isdone));
            if (!string.IsNullOrEmpty(trs.carriertype)) exp.And(o => o.carriertype.Contains(trs.carriertype));
            if (!string.IsNullOrEmpty(trs.carriercode)) exp.And(o => o.carriercode.Contains(trs.carriercode));
            if (exp.ToExpression().ToString() == "it => True") return new TaskRelationshipSqlDal().Query(page, pageSize).Count();
            var data = new TaskRelationshipSqlDal().QueryDBobj(exp, page, pageSize).ToList().Count();
            return data;
        }
    }
}
