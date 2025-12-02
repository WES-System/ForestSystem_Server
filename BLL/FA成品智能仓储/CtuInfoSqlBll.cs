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
    public class CtuInfoSqlBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddCtuInfo(ctuinfo data)
        {
            return await new CtuInfoSqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddCtuInfoList(List<ctuinfo> data)
        {
            return await new CtuInfoSqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteCtuInfo(ctuinfo data)
        {
            return new CtuInfoSqlDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteCtuInfoList(List<ctuinfo> data)
        {
            return new CtuInfoSqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateCtuInfo(ctuinfo data)
        {
            return new CtuInfoSqlDal().Update(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public int UpdateCtuInfoObj(Dictionary<string, object> data, string key, object val)
        {
            return new CtuInfoSqlDal().UpdateDBobj(data, "ctuinfo", key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<ctuinfo> QueryCtuInfo(int page = 1, int pageSize = 1000000)
        {
            List<ctuinfo> data = new CtuInfoSqlDal().Query(page, pageSize);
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
        public List<ctuinfo> QueryCtuInfoObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new CtuInfoSqlDal().QueryDBobj("ctuinfo", key, val, page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="ci">ci</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<ctuinfo> QueryCtuInfoExp(ctuinfo ci, int page = 1, int pageSize = 1000000)
        {
            Expressionable<ctuinfo> exp = new Expressionable<ctuinfo>();
            if (ci.id != 0) exp.And(o => o.id == ci.id);
            if (!string.IsNullOrEmpty(ci.ctu)) exp.And(o => o.ctu == ci.ctu);
            if (!string.IsNullOrEmpty(ci.scene)) exp.And(o => o.scene == ci.scene);
            if (!string.IsNullOrEmpty(ci.line)) exp.And(o => o.line == ci.line);
            exp.And(o => o.disable == ci.disable);
            if (exp.ToExpression().ToString() == "it => True") return new List<ctuinfo>();
            var data = new CtuInfoSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="ci">ci</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<ctuinfo> QueryCtuInfoFuzzy(ctuinfo ci, int page = 1, int pageSize = 1000000)
        {
            Expressionable<ctuinfo> exp = new Expressionable<ctuinfo>();
            if (ci.id != 0) exp.And(o => o.id == ci.id);
            if (!string.IsNullOrEmpty(ci.ctu)) exp.And(o => o.ctu.Contains(ci.ctu));
            if (!string.IsNullOrEmpty(ci.scene)) exp.And(o => o.scene.Contains(ci.scene));
            if (!string.IsNullOrEmpty(ci.line)) exp.And(o => o.line.Contains(ci.line));
            if (ci.disable) exp.And(o => o.disable == ci.disable);
            if (exp.ToExpression().ToString() == "it => True") return new CtuInfoSqlDal().Query(page, pageSize);
            var data = new CtuInfoSqlDal().QueryDBobj(exp, page, pageSize);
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
        public long QueryCtuInfoFuzzyCount(ctuinfo ci, int page = 1, int pageSize = 1000000)
        {
            Expressionable<ctuinfo> exp = new Expressionable<ctuinfo>();
            if (ci.id != 0) exp.And(o => o.id == ci.id);
            if (!string.IsNullOrEmpty(ci.ctu)) exp.And(o => o.ctu.Contains(ci.ctu));
            if (!string.IsNullOrEmpty(ci.scene)) exp.And(o => o.scene.Contains(ci.scene));
            if (!string.IsNullOrEmpty(ci.line)) exp.And(o => o.line.Contains(ci.line));
            if (ci.disable) exp.And(o => o.disable == ci.disable);
            if (exp.ToExpression().ToString() == "it => True") return new CtuInfoSqlDal().Query(page, pageSize).Count();
            var data = new CtuInfoSqlDal().QueryDBobj(exp, page, pageSize).Count();
            return data;
        }
    }
}
