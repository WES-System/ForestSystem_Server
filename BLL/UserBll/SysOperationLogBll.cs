using DAL;
using Model;
using Newtonsoft.Json;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    /// <summary>
    /// 操作日志 BLL
    /// </summary>
    public class SysOperationLogBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddOperationLog(sysoperationlog data)
        {
            return await new SysOperationLogDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="uList"></param>
        public async Task<int> AddOperationLogList(List<sysoperationlog> data)
        {
            return await new SysOperationLogDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public void DeleteOperationLog(sysoperationlog data)
        {
            new SysOperationLogDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public void DeleteOperationLogList(List<sysoperationlog> data)
        {
            new SysOperationLogDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public void UpdateOperationLog(sysoperationlog data)
        {
            new SysOperationLogDal().Update(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public void UpdateOperationLogObj(Dictionary<string, object> data, string tableName, string key, object val)
        {
            new SysOperationLogDal().UpdateDBobj(data, tableName, key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<sysoperationlog> QueryOperationLog(ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            List<sysoperationlog> data = new SysOperationLogDal().Query(page, pageSize, ref totalNumber, ref totalPage);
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
        public List<sysoperationlog> QueryOperationLogObj(string key, object val, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            var data = new SysOperationLogDal().QueryDBobj("sysoperationlog", key, val, page, pageSize, ref totalNumber, ref totalPage);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="accountnumber">账号</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<sysoperationlog> QueryOperationLogExp(sysoperationlog i, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            Expressionable<sysoperationlog> exp = new Expressionable<sysoperationlog>();
            if (!string.IsNullOrEmpty(i.operationusers)) exp.And(o => o.operationusers == i.operationusers);
            if (!string.IsNullOrEmpty(i.operationip)) exp.And(o => o.operationip == i.operationip);
            if (!string.IsNullOrEmpty(i.operationmodel)) exp.And(o => o.operationmodel == i.operationmodel);
            if (!string.IsNullOrEmpty(i.operating)) exp.And(o => o.operating == i.operating);
            if (!string.IsNullOrEmpty(i.operationlog)) exp.And(o => o.operationlog == i.operationlog);
            if (!string.IsNullOrEmpty(i.result)) exp.And(o => o.result == i.result);
            var data = new SysOperationLogDal().QueryDBobj(exp, page, pageSize, ref totalNumber, ref totalPage);
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="user">user</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<sysoperationlog> QueryOperationLogExpFuzzy(sysoperationlog i, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            Expressionable<sysoperationlog> exp = new Expressionable<sysoperationlog>();
            if (!string.IsNullOrEmpty(i.operationusers)) exp.And(o => o.operationusers.Contains(i.operationusers));
            if (!string.IsNullOrEmpty(i.operationip)) exp.And(o => o.operationip.Contains(i.operationip));
            if (!string.IsNullOrEmpty(i.operationmodel)) exp.And(o => o.operationmodel.Contains(i.operationmodel));
            if (!string.IsNullOrEmpty(i.operating)) exp.And(o => o.operating.Contains(i.operating));
            if (!string.IsNullOrEmpty(i.operationlog)) exp.And(o => o.operationlog.Contains(i.operationlog));
            if (!string.IsNullOrEmpty(i.result)) exp.And(o => o.result.Contains(i.result));
            if (exp.ToExpression().ToString() == "it => True") return new SysOperationLogDal().Query(page, pageSize, ref totalNumber, ref totalPage);
            var data = new SysOperationLogDal().QueryDBobj(exp, page, pageSize, ref totalNumber, ref totalPage);
            return data;
        }
        #endregion


        ///// <summary>
        ///// [定制化功能] 模糊多条件查询得到的count
        ///// </summary>
        ///// <param name="user">user</param>
        ///// <param name="page">当前页码，默认为1</param>
        ///// <param name="pageSize">每页显示条数，默认为1000000</param>
        ///// <returns></returns>
        //public long QueryOperationLogExpFuzzyCount(sysoperationlog i, int page = 1, int pageSize = 1000000)
        //{
        //    Expressionable<sysoperationlog> exp = new Expressionable<sysoperationlog>();
        //    if (!string.IsNullOrEmpty(i.operationusers)) exp.And(o => o.operationusers.Contains(i.operationusers));
        //    if (!string.IsNullOrEmpty(i.operationip)) exp.And(o => o.operationip.Contains(i.operationip));
        //    if (!string.IsNullOrEmpty(i.operationmodel)) exp.And(o => o.operationmodel.Contains(i.operationmodel));
        //    if (!string.IsNullOrEmpty(i.operating)) exp.And(o => o.operating.Contains(i.operating));
        //    if (!string.IsNullOrEmpty(i.operationlog)) exp.And(o => o.operationlog.Contains(i.operationlog));
        //    if (!string.IsNullOrEmpty(i.result)) exp.And(o => o.result.Contains(i.result));
        //    if (exp.ToExpression().ToString() == "it => True") return new SysOperationLogDal().Query(page, pageSize).Count();
        //    var data = new SysOperationLogDal().QueryDBobj(exp, page, pageSize).Count();
        //    return data;
        //}
    }
}
