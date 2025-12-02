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
    public class OutWarehouseSqlBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddOutWarehouse(outwarehouse data)
        {
            return await new OutWarehouseSqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddOutWarehouseList(List<outwarehouse> data)
        {
            return await new OutWarehouseSqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteOutWarehouse(outwarehouse data)
        {
            return new OutWarehouseSqlDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteOutWarehouseList(List<outwarehouse> data)
        {
            return new OutWarehouseSqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateOutWarehouse(outwarehouse data)
        {
            return new OutWarehouseSqlDal().Update(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public int UpdateOutWarehouseObj(Dictionary<string, object> data, string tableName, string key, object val)
        {
            return new OutWarehouseSqlDal().UpdateDBobj(data, tableName, key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<outwarehouse> QueryOutWarehouse(int page = 1, int pageSize = 1000000)
        {
            List<outwarehouse> data = new OutWarehouseSqlDal().Query(page, pageSize);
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
        public List<outwarehouse> QueryOutWarehouseObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new OutWarehouseSqlDal().QueryDBobj("outwarehouse", key, val, page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="owh">owh</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<outwarehouse> QueryOutWarehouseExp(outwarehouse owh, int page = 1, int pageSize = 1000000)
        {
            Expressionable<outwarehouse> exp = new Expressionable<outwarehouse>();
            if (owh.id != 0) exp.And(o => o.id == owh.id);
            if (!string.IsNullOrEmpty(owh.robottaskcode)) exp.And(o => o.robottaskcode == owh.robottaskcode);
            if (!string.IsNullOrEmpty(owh.tlist)) exp.And(o => o.tlist == owh.tlist);
            if (owh.count != 0) exp.And(o => o.count == owh.count);
            if (!string.IsNullOrEmpty(owh.isdone)) exp.And(o => o.isdone == owh.isdone);
            if (exp.ToExpression().ToString() == "it => True") return new List<outwarehouse>();
            var data = new OutWarehouseSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="owh">owh</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<outwarehouse> QueryOutWarehouseFuzzy(outwarehouse owh, int page = 1, int pageSize = 1000000)
        {
            Expressionable<outwarehouse> exp = new Expressionable<outwarehouse>();
            if (owh.id != 0) exp.And(o => o.id == owh.id);
            if (!string.IsNullOrEmpty(owh.robottaskcode)) exp.And(o => o.robottaskcode.Contains(owh.robottaskcode));
            if (!string.IsNullOrEmpty(owh.tlist)) exp.And(o => o.tlist.Contains(owh.tlist));
            //if (owh.usnlist.Count() > 0) exp.And(o => o.usnlist.Contains(owh.usnlist));
            if (owh.count != 0) exp.And(o => o.count == owh.count);
            if (!string.IsNullOrEmpty(owh.isdone)) exp.And(o => o.isdone.Contains(owh.isdone));
            if (exp.ToExpression().ToString() == "it => True") return new OutWarehouseSqlDal().Query(page, pageSize);
            var data = new OutWarehouseSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        #endregion


        /// <summary>
        /// [定制化功能] 模糊多条件查询得到的count
        /// </summary>
        /// <param name="owh">owh</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public long QueryOutWarehouseFuzzyCount(outwarehouse owh, int page = 1, int pageSize = 1000000)
        {
            Expressionable<outwarehouse> exp = new Expressionable<outwarehouse>();
            if (owh.id != 0) exp.And(o => o.id == owh.id);
            if (!string.IsNullOrEmpty(owh.robottaskcode)) exp.And(o => o.robottaskcode.Contains(owh.robottaskcode));
            if (!string.IsNullOrEmpty(owh.tlist)) exp.And(o => o.tlist.Contains(owh.tlist));
            if (owh.count != 0) exp.And(o => o.count == owh.count);
            if (!string.IsNullOrEmpty(owh.isdone)) exp.And(o => o.isdone.Contains(owh.isdone));
            if (exp.ToExpression().ToString() == "it => True") return new OutWarehouseSqlDal().Query(page, pageSize).Count();
            var data = new OutWarehouseSqlDal().QueryDBobj(exp, page, pageSize).Count();
            return data;
        }
    }
}
