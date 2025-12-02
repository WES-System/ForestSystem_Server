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
    /// 系统报错记录 BLL
    /// </summary>
    public class SysExceptionBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddException(sysexceptionrecord data)
        {
            return await new SysExceptionDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="uList"></param>
        public async Task<int> AddExceptionList(List<sysexceptionrecord> data)
        {
            return await new SysExceptionDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public void DeleteException(sysexceptionrecord data)
        {
            new SysExceptionDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public void DeleteExceptionList(List<sysexceptionrecord> data)
        {
            new SysExceptionDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateException(sysexceptionrecord data)
        {
            return new SysExceptionDal().Update(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public void UpdateExceptionObj(Dictionary<string, object> data, string key, object val)
        {
            new SysExceptionDal().UpdateDBobj(data, "sysexceptionrecord", key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<sysexceptionrecord> QueryException(ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            List<sysexceptionrecord> data = new SysExceptionDal().Query(page, pageSize, ref totalNumber, ref totalPage);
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
        public List<sysexceptionrecord> QueryExceptionObj(string key, object val, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            var data = new SysExceptionDal().QueryDBobj("sysexceptionrecord", key, val, page, pageSize, ref totalNumber, ref totalPage);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="accountnumber">账号</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<sysexceptionrecord> QueryExceptionExp(sysexceptionrecord e, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            Expressionable<sysexceptionrecord> exp = new Expressionable<sysexceptionrecord>();
            if (e.excid != 0) exp.And(o => o.excid == e.excid);
            if (!string.IsNullOrEmpty(e.excmessage)) exp.And(o => o.excmessage == e.excmessage);
            if (!string.IsNullOrEmpty(e.stacktrace)) exp.And(o => o.stacktrace == e.stacktrace);
            if (!string.IsNullOrEmpty(e.thentime)) exp.And(o => o.thentime == e.thentime);
            if (exp.ToExpression().ToString() == "it => True") return new SysExceptionDal().Query(page, pageSize, ref totalNumber, ref totalPage);
            var data = new SysExceptionDal().QueryDBobj(exp, page, pageSize, ref totalNumber, ref totalPage);
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="user">user</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<sysexceptionrecord> QueryExceptionExpFuzzy(sysexceptionrecord e, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            Expressionable<sysexceptionrecord> exp = new Expressionable<sysexceptionrecord>();
            if (!string.IsNullOrEmpty(e.excmessage)) exp.And(o => o.excmessage.Contains(e.excmessage));
            if (!string.IsNullOrEmpty(e.stacktrace)) exp.And(o => o.stacktrace.Contains(e.stacktrace));
            if (!string.IsNullOrEmpty(e.thentime)) exp.And(o => o.thentime.Contains(e.thentime));
            if (exp.ToExpression().ToString() == "it => True") return new SysExceptionDal().Query(page, pageSize, ref totalNumber, ref totalPage);
            var data = new SysExceptionDal().QueryDBobj(exp, page, pageSize, ref totalNumber, ref totalPage);
            return data;
        }
        #endregion


        ///// <summary>
        ///// [定制化功能] 精准多条件查询得到的count
        ///// </summary>
        ///// <param name="accountnumber">账号</param>
        ///// <param name="page">当前页码，默认为1</param>
        ///// <param name="pageSize">每页显示条数，默认为1000000</param>
        ///// <returns></returns>
        //public long QueryExceptionExpCount(sysexceptionrecord e, int page = 1, int pageSize = 1000000)
        //{
        //    Expressionable<sysexceptionrecord> exp = new Expressionable<sysexceptionrecord>();
        //    if (e.excid != 0) exp.And(o => o.excid == e.excid);
        //    if (!string.IsNullOrEmpty(e.excmessage)) exp.And(o => o.excmessage == e.excmessage);
        //    if (!string.IsNullOrEmpty(e.stacktrace)) exp.And(o => o.stacktrace == e.stacktrace);
        //    if (!string.IsNullOrEmpty(e.thentime)) exp.And(o => o.thentime == e.thentime);
        //    if (exp.ToExpression().ToString() == "it => True") return new SysExceptionDal().Query(page, pageSize).Count();
        //    var data = new SysExceptionDal().QueryDBobj(exp, page, pageSize).Count();
        //    return data;
        //}
        ///// <summary>
        ///// [定制化功能] 模糊多条件查询得到的count
        ///// </summary>
        ///// <param name="user">user</param>
        ///// <param name="page">当前页码，默认为1</param>
        ///// <param name="pageSize">每页显示条数，默认为1000000</param>
        ///// <returns></returns>
        //public long QueryExceptionExpFuzzyCount(sysexceptionrecord e, int page = 1, int pageSize = 1000000)
        //{
        //    Expressionable<sysexceptionrecord> exp = new Expressionable<sysexceptionrecord>();
        //    if (!string.IsNullOrEmpty(e.excmessage)) exp.And(o => o.excmessage.Contains(e.excmessage));
        //    if (!string.IsNullOrEmpty(e.stacktrace)) exp.And(o => o.stacktrace.Contains(e.stacktrace));
        //    if (!string.IsNullOrEmpty(e.thentime)) exp.And(o => o.thentime.Contains(e.thentime));
        //    if (exp.ToExpression().ToString() == "it => True") return new SysExceptionDal().Query(page, pageSize).Count();
        //    var data = new SysExceptionDal().QueryDBobj(exp, page, pageSize).Count();
        //    return data;
        //}
    }
}
