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
    public class ConfigTimeoutSqlBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddConfigTimeout(configtimeout data)
        {
            return await new ConfigTimeoutSqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddConfigTimeoutList(List<configtimeout> data)
        {
            return await new ConfigTimeoutSqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteConfigTimeout(configtimeout data)
        {
            return new ConfigTimeoutSqlDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteConfigTimeoutList(List<configtimeout> data)
        {
            return new ConfigTimeoutSqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateConfigTimeout(configtimeout data)
        {
            return new ConfigTimeoutSqlDal().Update(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public int UpdateConfigTimeoutObj(Dictionary<string, object> data, string key, object val)
        {
            return new ConfigTimeoutSqlDal().UpdateDBobj(data, "configtimeout", key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<configtimeout> QueryConfigTimeout(int page = 1, int pageSize = 1000000)
        {
            List<configtimeout> data = new ConfigTimeoutSqlDal().Query(page, pageSize);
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
        public List<configtimeout> QueryConfigTimeoutObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new ConfigTimeoutSqlDal().QueryDBobj("configtimeout", key, val, page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="cto">cto</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<configtimeout> QueryConfigTimeoutExp(configtimeout cto, int page = 1, int pageSize = 1000000)
        {
            Expressionable<configtimeout> exp = new Expressionable<configtimeout>();
            if (cto.id != 0) exp.And(o => o.id == cto.id);
            if (!string.IsNullOrEmpty(cto.timeoutname)) exp.And(o => o.timeoutname == cto.timeoutname);
            if (!string.IsNullOrEmpty(cto.timeoutminute)) exp.And(o => o.timeoutminute == cto.timeoutminute);
            if (!string.IsNullOrEmpty(cto.timeoutdetails)) exp.And(o => o.timeoutdetails == cto.timeoutdetails);
            if (exp.ToExpression().ToString() == "it => True") return new List<configtimeout>();
            var data = new ConfigTimeoutSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="cto">cto</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<configtimeout> QueryConfigTimeoutFuzzy(configtimeout cto, int page = 1, int pageSize = 1000000)
        {
            Expressionable<configtimeout> exp = new Expressionable<configtimeout>();
            if (cto.id != 0) exp.And(o => o.id == cto.id);
            if (!string.IsNullOrEmpty(cto.timeoutname)) exp.And(o => o.timeoutname.Contains(cto.timeoutname));
            if (!string.IsNullOrEmpty(cto.timeoutminute)) exp.And(o => o.timeoutminute.Contains(cto.timeoutminute));
            if (!string.IsNullOrEmpty(cto.timeoutdetails)) exp.And(o => o.timeoutdetails.Contains(cto.timeoutdetails));
            if (exp.ToExpression().ToString() == "it => True") return new ConfigTimeoutSqlDal().Query(page, pageSize);
            var data = new ConfigTimeoutSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        #endregion

        /// <summary>
        /// [定制化功能] 模糊多条件查询得到的count
        /// </summary>
        /// <param name="cto">cto</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public long QueryConfigTimeoutFuzzyCount(configtimeout cto, int page = 1, int pageSize = 1000000)
        {
            Expressionable<configtimeout> exp = new Expressionable<configtimeout>();
            if (cto.id != 0) exp.And(o => o.id == cto.id);
            if (!string.IsNullOrEmpty(cto.timeoutname)) exp.And(o => o.timeoutname.Contains(cto.timeoutname));
            if (!string.IsNullOrEmpty(cto.timeoutminute)) exp.And(o => o.timeoutminute.Contains(cto.timeoutminute));
            if (!string.IsNullOrEmpty(cto.timeoutdetails)) exp.And(o => o.timeoutdetails.Contains(cto.timeoutdetails));
            if (exp.ToExpression().ToString() == "it => True") return new ConfigTimeoutSqlDal().Query(page, pageSize).Count();
            var data = new ConfigTimeoutSqlDal().QueryDBobj(exp, page, pageSize).Count();
            return data;
        }
    }
}
