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
    public class BoxAvailabilitySqlBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddBoxAvailability(boxavailability data)
        {
            return await new BoxAvailabilitySqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddBoxAvailabilityList(List<boxavailability> data)
        {
            return await new BoxAvailabilitySqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteBoxAvailability(boxavailability data)
        {
            return new BoxAvailabilitySqlDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteBoxAvailabilityList(List<boxavailability> data)
        {
            return new BoxAvailabilitySqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateBoxAvailability(boxavailability data)
        {
            return new BoxAvailabilitySqlDal().Update(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public int UpdateBoxAvailabilityObj(Dictionary<string, object> data, string key, object val)
        {
            return new BoxAvailabilitySqlDal().UpdateDBobj(data, "boxavailability", key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<boxavailability> QueryBoxAvailability(int page = 1, int pageSize = 1000000)
        {
            List<boxavailability> data = new BoxAvailabilitySqlDal().Query(page, pageSize);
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
        public List<boxavailability> QueryBoxAvailabilityObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new BoxAvailabilitySqlDal().QueryDBobj("boxavailability", key, val, page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="ba">ba</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<boxavailability> QueryBoxAvailabilityExp(boxavailability ba, int page = 1, int pageSize = 1000000)
        {
            Expressionable<boxavailability> exp = new Expressionable<boxavailability>();
            if (ba.id != 0) exp.And(o => o.id == ba.id);
            if (!string.IsNullOrEmpty(ba.emptybox)) exp.And(o => o.emptybox == ba.emptybox);
            if (!string.IsNullOrEmpty(ba.existbox)) exp.And(o => o.existbox == ba.existbox);
            if (!string.IsNullOrEmpty(ba.onepcsbox)) exp.And(o => o.onepcsbox == ba.onepcsbox);
            if (!string.IsNullOrEmpty(ba.twopcsbox)) exp.And(o => o.twopcsbox == ba.twopcsbox);
            if (!string.IsNullOrEmpty(ba.threepcsbox)) exp.And(o => o.threepcsbox == ba.threepcsbox);
            if (!string.IsNullOrEmpty(ba.fullbox)) exp.And(o => o.fullbox == ba.fullbox);
            if (!string.IsNullOrEmpty(ba.nullbox)) exp.And(o => o.nullbox == ba.nullbox);
            if (!string.IsNullOrEmpty(ba.line)) exp.And(o => o.line == ba.line);
            if (!string.IsNullOrEmpty(ba.recordtime)) exp.And(o => o.recordtime == ba.recordtime);
            if (exp.ToExpression().ToString() == "it => True") return new List<boxavailability>();
            var data = new BoxAvailabilitySqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="ba">ba</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<boxavailability> QueryBoxAvailabilityFuzzy(boxavailability ba, int page = 1, int pageSize = 1000000)
        {
            Expressionable<boxavailability> exp = new Expressionable<boxavailability>();
            if (ba.id != 0) exp.And(o => o.id == ba.id);
            if (!string.IsNullOrEmpty(ba.emptybox)) exp.And(o => o.emptybox.Contains(ba.emptybox));
            if (!string.IsNullOrEmpty(ba.existbox)) exp.And(o => o.existbox.Contains(ba.existbox));
            if (!string.IsNullOrEmpty(ba.onepcsbox)) exp.And(o => o.onepcsbox.Contains(ba.onepcsbox));
            if (!string.IsNullOrEmpty(ba.twopcsbox)) exp.And(o => o.twopcsbox.Contains(ba.twopcsbox));
            if (!string.IsNullOrEmpty(ba.threepcsbox)) exp.And(o => o.threepcsbox.Contains(ba.threepcsbox));
            if (!string.IsNullOrEmpty(ba.fullbox)) exp.And(o => o.fullbox.Contains(ba.fullbox));
            if (!string.IsNullOrEmpty(ba.nullbox)) exp.And(o => o.nullbox.Contains(ba.nullbox));
            if (!string.IsNullOrEmpty(ba.line)) exp.And(o => o.line.Contains(ba.line));
            if (!string.IsNullOrEmpty(ba.recordtime)) exp.And(o => o.recordtime.Contains(ba.recordtime));
            if (exp.ToExpression().ToString() == "it => True") return new BoxAvailabilitySqlDal().Query(page, pageSize);
            var data = new BoxAvailabilitySqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        public List<boxavailability> QueryBoxAvailabilityFuzzy(boxavailability ba, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            Expressionable<boxavailability> exp = new Expressionable<boxavailability>();
            if (ba.id != 0) exp.And(o => o.id == ba.id);
            if (!string.IsNullOrEmpty(ba.emptybox)) exp.And(o => o.emptybox.Contains(ba.emptybox));
            if (!string.IsNullOrEmpty(ba.existbox)) exp.And(o => o.existbox.Contains(ba.existbox));
            if (!string.IsNullOrEmpty(ba.onepcsbox)) exp.And(o => o.onepcsbox.Contains(ba.onepcsbox));
            if (!string.IsNullOrEmpty(ba.twopcsbox)) exp.And(o => o.twopcsbox.Contains(ba.twopcsbox));
            if (!string.IsNullOrEmpty(ba.threepcsbox)) exp.And(o => o.threepcsbox.Contains(ba.threepcsbox));
            if (!string.IsNullOrEmpty(ba.fullbox)) exp.And(o => o.fullbox.Contains(ba.fullbox));
            if (!string.IsNullOrEmpty(ba.nullbox)) exp.And(o => o.nullbox.Contains(ba.nullbox));
            if (!string.IsNullOrEmpty(ba.line)) exp.And(o => o.line.Contains(ba.line));
            if (!string.IsNullOrEmpty(ba.recordtime)) exp.And(o => o.recordtime.Contains(ba.recordtime));
            if (exp.ToExpression().ToString() == "it => True") return new BoxAvailabilitySqlDal().Query(page, pageSize, ref totalNumber, ref totalPage);
            var data = new BoxAvailabilitySqlDal().QueryDBobj(exp, page, pageSize, ref totalNumber, ref totalPage);
            return data;
        }
        #endregion

    }
}
