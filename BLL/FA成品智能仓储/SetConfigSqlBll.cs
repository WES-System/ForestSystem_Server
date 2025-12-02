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
    public class SetConfigSqlBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddSetConfig(setconfig data)
        {
            return await new SetConfigSqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddSetConfigList(List<setconfig> data)
        {
            return await new SetConfigSqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteSetConfig(setconfig data)
        {
            return new SetConfigSqlDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteSetConfigList(List<setconfig> data)
        {
            return new SetConfigSqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateSetConfig(setconfig data)
        {
            return new SetConfigSqlDal().Update(data);
        }
        /// <summary>
        /// 主键批量修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateSetConfigList(List<setconfig> data)
        {
            return new SetConfigSqlDal().UpdateList(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public int UpdateSetConfigObj(Dictionary<string, object> data, string key, object val)
        {
            return new SetConfigSqlDal().UpdateDBobj(data, "setconfig", key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<setconfig> QuerySetConfig(int page = 1, int pageSize = 1000000)
        {
            List<setconfig> data = new SetConfigSqlDal().Query(page, pageSize).OrderBy(o => o.id).ToList();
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
        public List<setconfig> QuerySetConfigObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new SetConfigSqlDal().QueryDBobj("setconfig", key, val, page, pageSize).OrderBy(o => o.id).ToList();
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="rci">rci</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<setconfig> QuerySetConfigExp(setconfig rci, int page = 1, int pageSize = 1000000)
        {
            Expressionable<setconfig> exp = new Expressionable<setconfig>();
            if (rci.id != 0) exp.And(o => o.id == rci.id);
            if (!string.IsNullOrEmpty( rci.outarea)) exp.And(o => o.outarea == rci.outarea);
            if (!string.IsNullOrEmpty(rci.gripper)) exp.And(o => o.gripper == rci.gripper);
            if (exp.ToExpression().ToString() == "it => True") return new List<setconfig>();
            var data = new SetConfigSqlDal().QueryDBobj(exp, page, pageSize).OrderBy(o => o.id).ToList();
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="rci">rci</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<setconfig> QuerySetConfigFuzzy(setconfig rci, int page = 1, int pageSize = 1000000)
        {
            Expressionable<setconfig> exp = new Expressionable<setconfig>();
            if (rci.id != 0) exp.And(o => o.id == rci.id);
            if (!string.IsNullOrEmpty(rci.outarea)) exp.And(o => o.outarea == rci.outarea);
            if (!string.IsNullOrEmpty(rci.gripper)) exp.And(o => o.gripper == rci.gripper);
            if (exp.ToExpression().ToString() == "it => True") return new SetConfigSqlDal().Query(page, pageSize);
            var data = new SetConfigSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        public List<setconfig> QuerySetConfigFuzzy(setconfig rci, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            Expressionable<setconfig> exp = new Expressionable<setconfig>();
            if (rci.id != 0) exp.And(o => o.id == rci.id);
            if (!string.IsNullOrEmpty(rci.outarea)) exp.And(o => o.outarea == rci.outarea);
            if (!string.IsNullOrEmpty(rci.gripper)) exp.And(o => o.gripper == rci.gripper);
            if (exp.ToExpression().ToString() == "it => True") return new SetConfigSqlDal().Query(page, pageSize, ref totalNumber, ref totalPage);
            var data = new SetConfigSqlDal().QueryDBobj(exp, page, pageSize, ref totalNumber, ref totalPage);
            return data;
        }
        #endregion
    }
}
