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
    public class OutboundSingleTaskSqlBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddOutboundSingleTask(outboundsingletask data)
        {
            return await new OutboundSingleTaskSqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddOutboundSingleTaskList(List<outboundsingletask> data)
        {
            return await new OutboundSingleTaskSqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteOutboundSingleTask(outboundsingletask data)
        {
            return new OutboundSingleTaskSqlDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteOutboundSingleTaskList(List<outboundsingletask> data)
        {
            return new OutboundSingleTaskSqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateOutboundSingleTask(outboundsingletask data)
        {
            return new OutboundSingleTaskSqlDal().Update(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public int UpdateOutboundSingleTaskObj(Dictionary<string, object> data, string tableName, string key, object val)
        {
            return new OutboundSingleTaskSqlDal().UpdateDBobj(data, tableName, key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<outboundsingletask> QueryOutboundSingleTask(int page = 1, int pageSize = 1000000)
        {
            List<outboundsingletask> data = new OutboundSingleTaskSqlDal().Query(page, pageSize);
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
        public List<outboundsingletask> QueryOutboundSingleTaskObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new OutboundSingleTaskSqlDal().QueryDBobj("outboundsingletask", key, val, page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="ost">ost</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<outboundsingletask> QueryOutboundSingleTaskExp(outboundsingletask ost, int page = 1, int pageSize = 1000000)
        {
            Expressionable<outboundsingletask> exp = new Expressionable<outboundsingletask>();
            if (ost.id != 0) exp.And(o => o.id == ost.id);
            if (!string.IsNullOrEmpty(ost.ittaskcode)) exp.And(o => o.ittaskcode == ost.ittaskcode);
            if (!string.IsNullOrEmpty(ost.carriercodes)) exp.And(o => o.carriercodes == ost.carriercodes);
            if (!string.IsNullOrEmpty(ost.tlist)) exp.And(o => o.tlist == ost.tlist);
            if (!string.IsNullOrEmpty(ost.sendarms)) exp.And(o => o.sendarms == ost.sendarms);
            if (ost.count != 0) exp.And(o => o.count == ost.count);
            if (!string.IsNullOrEmpty(ost.tlistlog)) exp.And(o => o.tlistlog == ost.tlistlog);
            if (!string.IsNullOrEmpty(ost.executionarea)) exp.And(o => o.executionarea == ost.executionarea);
            if (exp.ToExpression().ToString() == "it => True") return new List<outboundsingletask>();
            var data = new OutboundSingleTaskSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="ost">ost</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<outboundsingletask> QueryOutboundSingleTaskFuzzy(outboundsingletask ost, int page = 1, int pageSize = 1000000)
        {
            Expressionable<outboundsingletask> exp = new Expressionable<outboundsingletask>();
            if (ost.id != 0) exp.And(o => o.id == ost.id);
            if (!string.IsNullOrEmpty(ost.ittaskcode)) exp.And(o => o.ittaskcode.Contains(ost.ittaskcode));
            if (!string.IsNullOrEmpty(ost.carriercodes)) exp.And(o => o.carriercodes.Contains(ost.carriercodes));
            if (!string.IsNullOrEmpty(ost.tlist)) exp.And(o => o.tlist.Contains(ost.tlist));
            if (!string.IsNullOrEmpty(ost.sendarms)) exp.And(o => o.sendarms.Contains(ost.sendarms));
            if (ost.count != 0) exp.And(o => o.count == ost.count);
            if (!string.IsNullOrEmpty(ost.tlistlog)) exp.And(o => o.tlistlog.Contains(ost.tlistlog));
            if (!string.IsNullOrEmpty(ost.executionarea)) exp.And(o => o.executionarea.Contains(ost.executionarea));
            if (exp.ToExpression().ToString() == "it => True") return new OutboundSingleTaskSqlDal().Query(page, pageSize);
            var data = new OutboundSingleTaskSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        #endregion


        /// <summary>
        /// [定制化功能] 模糊多条件查询得到的count
        /// </summary>
        /// <param name="ost">ost</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public long QueryOutboundSingleTaskFuzzyCount(outboundsingletask ost, int page = 1, int pageSize = 1000000)
        {
            Expressionable<outboundsingletask> exp = new Expressionable<outboundsingletask>();
            if (ost.id != 0) exp.And(o => o.id == ost.id);
            if (!string.IsNullOrEmpty(ost.ittaskcode)) exp.And(o => o.ittaskcode.Contains(ost.ittaskcode));
            if (!string.IsNullOrEmpty(ost.carriercodes)) exp.And(o => o.carriercodes.Contains(ost.carriercodes));
            if (!string.IsNullOrEmpty(ost.tlist)) exp.And(o => o.tlist.Contains(ost.tlist));
            if (!string.IsNullOrEmpty(ost.sendarms)) exp.And(o => o.sendarms.Contains(ost.sendarms));
            if (ost.count != 0) exp.And(o => o.count == ost.count);
            if (!string.IsNullOrEmpty(ost.tlistlog)) exp.And(o => o.tlistlog.Contains(ost.tlistlog));
            if (!string.IsNullOrEmpty(ost.executionarea)) exp.And(o => o.executionarea.Contains(ost.executionarea));
            if (exp.ToExpression().ToString() == "it => True") return new OutboundSingleTaskSqlDal().Query(page, pageSize).Count();
            var data = new OutboundSingleTaskSqlDal().QueryDBobj(exp, page, pageSize).Count();
            return data;
        }
    }
}
