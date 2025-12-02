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
    public class OutboundReturnSqlBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddOutboundReturn(outboundreturn data)
        {
            return await new OutboundReturnSqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddOutboundReturnList(List<outboundreturn> data)
        {
            return await new OutboundReturnSqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteOutboundReturn(outboundreturn data)
        {
            return new OutboundReturnSqlDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteOutboundReturnList(List<outboundreturn> data)
        {
            return new OutboundReturnSqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateOutboundReturn(outboundreturn data)
        {
            return new OutboundReturnSqlDal().Update(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public int UpdateOutboundReturnObj(Dictionary<string, object> data, string tableName, string key, object val)
        {
            return new OutboundReturnSqlDal().UpdateDBobj(data, tableName, key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<outboundreturn> QueryOutboundReturn(int page = 1, int pageSize = 1000000)
        {
            List<outboundreturn> data = new OutboundReturnSqlDal().Query(page, pageSize);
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
        public List<outboundreturn> QueryOutboundReturnObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new OutboundReturnSqlDal().QueryDBobj("outboundreturn", key, val, page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="or">or</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<outboundreturn> QueryOutboundReturnExp(outboundreturn or, int page = 1, int pageSize = 1000000)
        {
            Expressionable<outboundreturn> exp = new Expressionable<outboundreturn>();
            if (or.id != 0) exp.And(o => o.id == or.id);
            if (!string.IsNullOrEmpty(or.carriertype)) exp.And(o => o.carriertype == or.carriertype);
            if (!string.IsNullOrEmpty(or.carriercode)) exp.And(o => o.carriercode == or.carriercode);
            if (!string.IsNullOrEmpty(or.isok)) exp.And(o => o.isok == or.isok);
            if (!string.IsNullOrEmpty(or.tlist)) exp.And(o => o.tlist == or.tlist);
            if (or.count != 0) exp.And(o => o.count == or.count);
            if (!string.IsNullOrEmpty(or.tlistlog)) exp.And(o => o.tlistlog == or.tlistlog);
            if (!string.IsNullOrEmpty(or.isdone)) exp.And(o => o.isdone == or.isdone);
            if (!string.IsNullOrEmpty(or.ittaskcode)) exp.And(o => o.ittaskcode == or.ittaskcode);
            if (!string.IsNullOrEmpty(or.cfd)) exp.And(o => o.cfd == or.cfd);
            if (!string.IsNullOrEmpty(or.taskcode)) exp.And(o => o.taskcode == or.taskcode);
            if (exp.ToExpression().ToString() == "it => True") return new List<outboundreturn>();
            var data = new OutboundReturnSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="or">or</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<outboundreturn> QueryOutboundReturnFuzzy(outboundreturn or, int page = 1, int pageSize = 1000000)
        {
            Expressionable<outboundreturn> exp = new Expressionable<outboundreturn>();
            if (or.id != 0) exp.And(o => o.id == or.id);
            if (!string.IsNullOrEmpty(or.carriertype)) exp.And(o => o.carriertype.Contains(or.carriertype));
            if (!string.IsNullOrEmpty(or.carriercode)) exp.And(o => o.carriercode.Contains(or.carriercode));
            if (!string.IsNullOrEmpty(or.isok)) exp.And(o => o.isok.Contains(or.isok));
            if (!string.IsNullOrEmpty(or.tlist)) exp.And(o => o.tlist.Contains(or.tlist));
            if (or.count != 0) exp.And(o => o.count == or.count);
            if (!string.IsNullOrEmpty(or.tlistlog)) exp.And(o => o.tlistlog.Contains(or.tlistlog));
            if (!string.IsNullOrEmpty(or.isdone)) exp.And(o => o.isdone.Contains(or.isdone));
            if (!string.IsNullOrEmpty(or.ittaskcode)) exp.And(o => o.ittaskcode.Contains(or.ittaskcode));
            if (!string.IsNullOrEmpty(or.cfd)) exp.And(o => o.cfd.Contains(or.cfd));
            if (!string.IsNullOrEmpty(or.taskcode)) exp.And(o => o.taskcode.Contains(or.taskcode));
            if (exp.ToExpression().ToString() == "it => True") return new OutboundReturnSqlDal().Query(page, pageSize);
            var data = new OutboundReturnSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        public List<outboundreturn> QueryOutboundReturnFuzzy(outboundreturn or, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            Expressionable<outboundreturn> exp = new Expressionable<outboundreturn>();
            if (or.id != 0) exp.And(o => o.id == or.id);
            if (!string.IsNullOrEmpty(or.carriertype)) exp.And(o => o.carriertype.Contains(or.carriertype));
            if (!string.IsNullOrEmpty(or.carriercode)) exp.And(o => o.carriercode.Contains(or.carriercode));
            if (!string.IsNullOrEmpty(or.isok)) exp.And(o => o.isok.Contains(or.isok));
            if (!string.IsNullOrEmpty(or.tlist)) exp.And(o => o.tlist.Contains(or.tlist));
            if (or.count != 0) exp.And(o => o.count == or.count);
            if (!string.IsNullOrEmpty(or.tlistlog)) exp.And(o => o.tlistlog.Contains(or.tlistlog));
            if (!string.IsNullOrEmpty(or.isdone)) exp.And(o => o.isdone.Contains(or.isdone));
            if (!string.IsNullOrEmpty(or.ittaskcode)) exp.And(o => o.ittaskcode.Contains(or.ittaskcode));
            if (!string.IsNullOrEmpty(or.cfd)) exp.And(o => o.cfd.Contains(or.cfd));
            if (!string.IsNullOrEmpty(or.taskcode)) exp.And(o => o.taskcode.Contains(or.taskcode));
            if (exp.ToExpression().ToString() == "it => True") return new OutboundReturnSqlDal().Query(page, pageSize, ref totalNumber, ref totalPage);
            var data = new OutboundReturnSqlDal().QueryDBobj(exp, page, pageSize, ref totalNumber, ref totalPage);
            return data;
        }
        #endregion


        /// <summary>
        /// [定制化功能] 模糊多条件查询得到的count
        /// </summary>
        /// <param name="or">or</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public long QueryOutboundReturnFuzzyCount(outboundreturn or, int page = 1, int pageSize = 1000000)
        {
            Expressionable<outboundreturn> exp = new Expressionable<outboundreturn>();
            if (or.id != 0) exp.And(o => o.id == or.id);
            if (!string.IsNullOrEmpty(or.carriertype)) exp.And(o => o.carriertype.Contains(or.carriertype));
            if (!string.IsNullOrEmpty(or.carriercode)) exp.And(o => o.carriercode.Contains(or.carriercode));
            if (!string.IsNullOrEmpty(or.isok)) exp.And(o => o.isok.Contains(or.isok));
            if (!string.IsNullOrEmpty(or.tlist)) exp.And(o => o.tlist.Contains(or.tlist));
            if (or.count != 0) exp.And(o => o.count == or.count);
            if (!string.IsNullOrEmpty(or.tlistlog)) exp.And(o => o.tlistlog.Contains(or.tlistlog));
            if (!string.IsNullOrEmpty(or.isdone)) exp.And(o => o.isdone.Contains(or.isdone));
            if (!string.IsNullOrEmpty(or.ittaskcode)) exp.And(o => o.ittaskcode.Contains(or.ittaskcode));
            if (!string.IsNullOrEmpty(or.cfd)) exp.And(o => o.cfd.Contains(or.cfd));
            if (!string.IsNullOrEmpty(or.taskcode)) exp.And(o => o.taskcode.Contains(or.taskcode));
            if (exp.ToExpression().ToString() == "it => True") return new OutboundReturnSqlDal().Query(page, pageSize).Count();
            var data = new OutboundReturnSqlDal().QueryDBobj(exp, page, pageSize).Count();
            return data;
        }
    }
}
