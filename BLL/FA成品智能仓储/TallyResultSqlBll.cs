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
    public class TallyResultSqlBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddTallyResult(tallyresult data)
        {
            return await new TallyResultSqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddTallyResultList(List<tallyresult> data)
        {
            return await new TallyResultSqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteTallyResult(tallyresult data)
        {
            return new TallyResultSqlDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteTallyResultList(List<tallyresult> data)
        {
            return new TallyResultSqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateTallyResult(tallyresult data)
        {
            return new TallyResultSqlDal().Update(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public int UpdateTallyResultObj(Dictionary<string, object> data, string key, object val)
        {
            return new TallyResultSqlDal().UpdateDBobj(data, "tallyresult", key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<tallyresult> QueryTallyResult(int page = 1, int pageSize = 1000000)
        {
            List<tallyresult> data = new TallyResultSqlDal().Query(page, pageSize);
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
        public List<tallyresult> QueryTallyResultObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new TallyResultSqlDal().QueryDBobj("tallyresult", key, val, page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="tr">tr</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<tallyresult> QueryTallyResultExp(tallyresult tr, int page = 1, int pageSize = 1000000)
        {
            Expressionable<tallyresult> exp = new Expressionable<tallyresult>();
            if (tr.id != 0) exp.And(o => o.id == tr.id);
            if (!string.IsNullOrEmpty(tr.usn)) exp.And(o => o.usn == tr.usn);
            if (!string.IsNullOrEmpty(tr.oldbox)) exp.And(o => o.oldbox == tr.oldbox);
            if (!string.IsNullOrEmpty(tr.oldboxcell)) exp.And(o => o.oldboxcell == tr.oldboxcell);
            if (!string.IsNullOrEmpty(tr.oldrack)) exp.And(o => o.oldrack == tr.oldrack);
            if (!string.IsNullOrEmpty(tr.oldrackcell)) exp.And(o => o.oldrackcell == tr.oldrackcell);
            if (!string.IsNullOrEmpty(tr.newbox)) exp.And(o => o.newbox == tr.newbox);
            if (!string.IsNullOrEmpty(tr.newboxcell)) exp.And(o => o.newboxcell == tr.newboxcell);
            if (!string.IsNullOrEmpty(tr.newrack)) exp.And(o => o.newrack == tr.newrack);
            if (!string.IsNullOrEmpty(tr.newrackcell)) exp.And(o => o.newrackcell == tr.newrackcell);
            if (exp.ToExpression().ToString() == "it => True") return new List<tallyresult>();
            var data = new TallyResultSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="tr">tr</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<tallyresult> QueryTallyResultFuzzy(tallyresult tr, int page = 1, int pageSize = 1000000)
        {
            Expressionable<tallyresult> exp = new Expressionable<tallyresult>();
            if (tr.id != 0) exp.And(o => o.id == tr.id);
            if (!string.IsNullOrEmpty(tr.usn)) exp.And(o => o.usn.Contains(tr.usn));
            if (!string.IsNullOrEmpty(tr.oldbox)) exp.And(o => o.oldbox.Contains(tr.oldbox));
            if (!string.IsNullOrEmpty(tr.oldboxcell)) exp.And(o => o.oldboxcell.Contains(tr.oldboxcell));
            if (!string.IsNullOrEmpty(tr.oldrack)) exp.And(o => o.oldrack.Contains(tr.oldrack));
            if (!string.IsNullOrEmpty(tr.oldrackcell)) exp.And(o => o.oldrackcell.Contains(tr.oldrackcell));
            if (!string.IsNullOrEmpty(tr.newbox)) exp.And(o => o.newbox.Contains(tr.newbox));
            if (!string.IsNullOrEmpty(tr.newboxcell)) exp.And(o => o.newboxcell.Contains(tr.newboxcell));
            if (!string.IsNullOrEmpty(tr.newrack)) exp.And(o => o.newrack.Contains(tr.newrack));
            if (!string.IsNullOrEmpty(tr.newrackcell)) exp.And(o => o.newrackcell.Contains(tr.newrackcell));
            if (exp.ToExpression().ToString() == "it => True") return new TallyResultSqlDal().Query(page, pageSize);
            var data = new TallyResultSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        #endregion

        /// <summary>
        /// [定制化功能] 模糊多条件查询得到的count
        /// </summary>
        /// <param name="tr">tr</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public long QueryTallyResultFuzzyCount(tallyresult tr, int page = 1, int pageSize = 1000000)
        {
            Expressionable<tallyresult> exp = new Expressionable<tallyresult>();
            if (tr.id != 0) exp.And(o => o.id == tr.id);
            if (!string.IsNullOrEmpty(tr.usn)) exp.And(o => o.usn.Contains(tr.usn));
            if (!string.IsNullOrEmpty(tr.oldbox)) exp.And(o => o.oldbox.Contains(tr.oldbox));
            if (!string.IsNullOrEmpty(tr.oldboxcell)) exp.And(o => o.oldboxcell.Contains(tr.oldboxcell));
            if (!string.IsNullOrEmpty(tr.oldrack)) exp.And(o => o.oldrack.Contains(tr.oldrack));
            if (!string.IsNullOrEmpty(tr.oldrackcell)) exp.And(o => o.oldrackcell.Contains(tr.oldrackcell));
            if (!string.IsNullOrEmpty(tr.newbox)) exp.And(o => o.newbox.Contains(tr.newbox));
            if (!string.IsNullOrEmpty(tr.newboxcell)) exp.And(o => o.newboxcell.Contains(tr.newboxcell));
            if (!string.IsNullOrEmpty(tr.newrack)) exp.And(o => o.newrack.Contains(tr.newrack));
            if (!string.IsNullOrEmpty(tr.newrackcell)) exp.And(o => o.newrackcell.Contains(tr.newrackcell));
            if (exp.ToExpression().ToString() == "it => True") return new TallyResultSqlDal().Query(page, pageSize).Count();
            var data = new TallyResultSqlDal().QueryDBobj(exp, page, pageSize).Count();
            return data;
        }
    }
}
