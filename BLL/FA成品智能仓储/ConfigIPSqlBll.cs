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
    public class ConfigIPSqlBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddConfigIP(configip data)
        {
            return await new ConfigIPSqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddConfigIPList(List<configip> data)
        {
            return await new ConfigIPSqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteConfigIP(configip data)
        {
            return new ConfigIPSqlDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteConfigIPList(List<configip> data)
        {
            return new ConfigIPSqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateConfigIP(configip data)
        {
            return new ConfigIPSqlDal().Update(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public int UpdateConfigIPObj(Dictionary<string, object> data, string key, object val)
        {
            return new ConfigIPSqlDal().UpdateDBobj(data, "configip", key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<configip> QueryConfigIP(int page = 1, int pageSize = 1000000)
        {
            List<configip> data = new ConfigIPSqlDal().Query(page, pageSize);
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
        public List<configip> QueryConfigIPObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new ConfigIPSqlDal().QueryDBobj("configip", key, val, page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="ci">ci</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<configip> QueryConfigIPExp(configip ci, int page = 1, int pageSize = 1000000)
        {
            Expressionable<configip> exp = new Expressionable<configip>();
            if (ci.id != 0) exp.And(o => o.id == ci.id);
            if (!string.IsNullOrEmpty(ci.ipname)) exp.And(o => o.ipname == ci.ipname);
            if (!string.IsNullOrEmpty(ci.ip)) exp.And(o => o.ip == ci.ip);
            if (ci.port != 0) exp.And(o => o.port == ci.port);
            if (!string.IsNullOrEmpty(ci.interfacename)) exp.And(o => o.interfacename == ci.interfacename);
            if (!string.IsNullOrEmpty(ci.ipdetails)) exp.And(o => o.ipdetails == ci.ipdetails);
            if (exp.ToExpression().ToString() == "it => True") return new List<configip>();
            var data = new ConfigIPSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="ci">ci</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<configip> QueryConfigIPFuzzy(configip ci, int page = 1, int pageSize = 1000000)
        {
            Expressionable<configip> exp = new Expressionable<configip>();
            if (ci.id != 0) exp.And(o => o.id == ci.id);
            if (!string.IsNullOrEmpty(ci.ipname)) exp.And(o => o.ipname.Contains(ci.ipname));
            if (!string.IsNullOrEmpty(ci.ip)) exp.And(o => o.ip.Contains(ci.ip));
            if (ci.port != 0) exp.And(o => o.port.ToString().Contains(ci.port.ToString()));
            if (!string.IsNullOrEmpty(ci.interfacename)) exp.And(o => o.interfacename.Contains(ci.interfacename));
            if (!string.IsNullOrEmpty(ci.ipdetails)) exp.And(o => o.ipdetails.Contains(ci.ipdetails));
            if (exp.ToExpression().ToString() == "it => True") return new ConfigIPSqlDal().Query(page, pageSize);
            var data = new ConfigIPSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        public List<configip> QueryConfigIPFuzzy(configip ci, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            Expressionable<configip> exp = new Expressionable<configip>();
            if (ci.id != 0) exp.And(o => o.id == ci.id);
            if (!string.IsNullOrEmpty(ci.ipname)) exp.And(o => o.ipname.Contains(ci.ipname));
            if (!string.IsNullOrEmpty(ci.ip)) exp.And(o => o.ip.Contains(ci.ip));
            if (ci.port != 0) exp.And(o => o.port.ToString().Contains(ci.port.ToString()));
            if (!string.IsNullOrEmpty(ci.interfacename)) exp.And(o => o.interfacename.Contains(ci.interfacename));
            if (!string.IsNullOrEmpty(ci.ipdetails)) exp.And(o => o.ipdetails.Contains(ci.ipdetails));
            if (exp.ToExpression().ToString() == "it => True") return new ConfigIPSqlDal().Query(page, pageSize, ref totalNumber, ref totalPage);
            var data = new ConfigIPSqlDal().QueryDBobj(exp, page, pageSize, ref totalNumber, ref totalPage);
            return data;
        }
        #endregion

        /// <summary>
        /// [定制化功能] 模糊多条件查询得到的count
        /// </summary>
        /// <param name="ci">ci</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public long QueryConfigIPFuzzyCount(configip ci, int page = 1, int pageSize = 1000000)
        {
            Expressionable<configip> exp = new Expressionable<configip>();
            if (ci.id != 0) exp.And(o => o.id == ci.id);
            if (!string.IsNullOrEmpty(ci.ipname)) exp.And(o => o.ipname.Contains(ci.ipname));
            if (!string.IsNullOrEmpty(ci.ip)) exp.And(o => o.ip.Contains(ci.ip));
            if (ci.port != 0) exp.And(o => o.port.ToString().Contains(ci.port.ToString()));
            if (!string.IsNullOrEmpty(ci.interfacename)) exp.And(o => o.interfacename.Contains(ci.interfacename));
            if (!string.IsNullOrEmpty(ci.ipdetails)) exp.And(o => o.ipdetails.Contains(ci.ipdetails));
            if (exp.ToExpression().ToString() == "it => True") return new ConfigIPSqlDal().Query(page, pageSize).Count();
            var data = new ConfigIPSqlDal().QueryDBobj(exp, page, pageSize).Count();
            return data;
        }
    }
}
