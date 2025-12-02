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
    public class CtuTaskSqlBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddCtuTask(ctutask data)
        {
            return await new CtuTaskSqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddCtuTaskList(List<ctutask> data)
        {
            return await new CtuTaskSqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteCtuTask(ctutask data)
        {
            return new CtuTaskSqlDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteCtuTaskList(List<ctutask> data)
        {
            return new CtuTaskSqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateCtuTask(ctutask data)
        {
            return new CtuTaskSqlDal().Update(data);
        }
        public int UpdateCtuTaskList(List<ctutask> data)
        {
            return new CtuTaskSqlDal().UpdateList(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public int UpdateCtuTaskObj(Dictionary<string, object> data, string key, object val)
        {
            return new CtuTaskSqlDal().UpdateDBobj(data, "ctutask", key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<ctutask> QueryCtuTask(int page = 1, int pageSize = 1000000)
        {
            List<ctutask> data = new CtuTaskSqlDal().Query(page, pageSize);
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
        public List<ctutask> QueryCtuTaskObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new CtuTaskSqlDal().QueryDBobj("ctutask", key, val, page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="ci">ci</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<ctutask> QueryCtuTaskExp(ctutask ci, int page = 1, int pageSize = 1000000)
        {
            Expressionable<ctutask> exp = new Expressionable<ctutask>();
            if (ci.id != 0) exp.And(o => o.id == ci.id);
            if (!string.IsNullOrEmpty(ci.ctu)) exp.And(o => o.ctu == ci.ctu);
            if (!string.IsNullOrEmpty(ci.taskcode)) exp.And(o => o.taskcode == ci.taskcode);
            if (!string.IsNullOrEmpty(ci.property)) exp.And(o => o.property == ci.property);
            if (!string.IsNullOrEmpty(ci.carriercode)) exp.And(o => o.carriercode == ci.carriercode);
            if (!string.IsNullOrEmpty(ci.line)) exp.And(o => o.line == ci.line);
            if (!string.IsNullOrEmpty(ci.isok)) exp.And(o => o.isok == ci.isok);
            if (exp.ToExpression().ToString() == "it => True") return new List<ctutask>();
            var data = new CtuTaskSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="ci">ci</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<ctutask> QueryCtuTaskFuzzy(ctutask ci, int page = 1, int pageSize = 1000000)
        {
            Expressionable<ctutask> exp = new Expressionable<ctutask>();
            if (ci.id != 0) exp.And(o => o.id == ci.id);
            if (!string.IsNullOrEmpty(ci.ctu)) exp.And(o => o.ctu.Contains(ci.ctu));
            if (!string.IsNullOrEmpty(ci.taskcode)) exp.And(o => o.taskcode.Contains(ci.taskcode));
            if (!string.IsNullOrEmpty(ci.property)) exp.And(o => o.property.Contains(ci.property));
            if (!string.IsNullOrEmpty(ci.carriercode)) exp.And(o => o.carriercode.Contains(ci.carriercode));
            if (!string.IsNullOrEmpty(ci.line)) exp.And(o => o.line.Contains(ci.line));
            if (!string.IsNullOrEmpty(ci.isok)) exp.And(o => o.isok.Contains(ci.isok));
            if (exp.ToExpression().ToString() == "it => True") return new CtuTaskSqlDal().Query(page, pageSize);
            var data = new CtuTaskSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        public List<ctutask> QueryCtuTaskFuzzy(ctutask ci, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            Expressionable<ctutask> exp = new Expressionable<ctutask>();
            if (ci.id != 0) exp.And(o => o.id == ci.id);
            if (!string.IsNullOrEmpty(ci.ctu)) exp.And(o => o.ctu.Contains(ci.ctu));
            if (!string.IsNullOrEmpty(ci.taskcode)) exp.And(o => o.taskcode.Contains(ci.taskcode));
            if (!string.IsNullOrEmpty(ci.property)) exp.And(o => o.property.Contains(ci.property));
            if (!string.IsNullOrEmpty(ci.carriercode)) exp.And(o => o.carriercode.Contains(ci.carriercode));
            if (!string.IsNullOrEmpty(ci.line)) exp.And(o => o.line.Contains(ci.line));
            if (!string.IsNullOrEmpty(ci.isok)) exp.And(o => o.isok.Contains(ci.isok));
            if (exp.ToExpression().ToString() == "it => True") return new CtuTaskSqlDal().Query(page, pageSize, ref totalNumber, ref totalPage);
            var data = new CtuTaskSqlDal().QueryDBobj(exp, page, pageSize, ref totalNumber, ref totalPage);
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
        public long QueryCtuTaskFuzzyCount(ctutask ci, int page = 1, int pageSize = 1000000)
        {
            Expressionable<ctutask> exp = new Expressionable<ctutask>();
            if (ci.id != 0) exp.And(o => o.id == ci.id);
            if (!string.IsNullOrEmpty(ci.ctu)) exp.And(o => o.ctu.Contains(ci.ctu));
            if (!string.IsNullOrEmpty(ci.taskcode)) exp.And(o => o.taskcode.Contains(ci.taskcode));
            if (!string.IsNullOrEmpty(ci.property)) exp.And(o => o.property.Contains(ci.property));
            if (!string.IsNullOrEmpty(ci.carriercode)) exp.And(o => o.carriercode.Contains(ci.carriercode));
            if (!string.IsNullOrEmpty(ci.line)) exp.And(o => o.line.Contains(ci.line));
            if (!string.IsNullOrEmpty(ci.isok)) exp.And(o => o.isok.Contains(ci.isok));
            if (exp.ToExpression().ToString() == "it => True") return new CtuTaskSqlDal().Query(page, pageSize).Count();
            var data = new CtuTaskSqlDal().QueryDBobj(exp, page, pageSize).Count();
            return data;
        }

        /// <summary>
        /// [定制化功能] 根据ctu批量查询ctutask列表里的数据
        /// </summary>
        /// <param name="ctuList">ctuList</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<ctutask> QueryCtuTaskExpListCtu(List<string> ctuList, int page = 1, int pageSize = 1000000)
        {
            Expressionable<ctutask> exp = new Expressionable<ctutask>();

            exp.And(o => ctuList.Contains(o.ctu));
            var data = new CtuTaskSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
    }
}
