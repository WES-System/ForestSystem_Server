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
    public class PointSqlBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddPoint(pointinfo data)
        {
            return await new PointSqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddPointList(List<pointinfo> data)
        {
            return await new PointSqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public int DeletePoint(pointinfo data)
        {
            return new PointSqlDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public int DeletePointList(List<pointinfo> data)
        {
            return new PointSqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdatePoint(pointinfo data)
        {
            return new PointSqlDal().Update(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public int UpdatePointObj(Dictionary<string, object> data, string key, object val)
        {
            return new PointSqlDal().UpdateDBobj(data, "pointinfo", key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<pointinfo> QueryPoint(int page = 1, int pageSize = 1000000)
        {
            List<pointinfo> data = new PointSqlDal().Query(page, pageSize).OrderBy(o => o.id).ToList();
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
        public List<pointinfo> QueryPointObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new PointSqlDal().QueryDBobj("pointinfo", key, val, page, pageSize).OrderBy(o => o.id).ToList();
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="pi">点位参数</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<pointinfo> QueryPointExp(pointinfo pi, int page = 1, int pageSize = 1000000)
        {
            Expressionable<pointinfo> exp = new Expressionable<pointinfo>();
            if (pi.id != 0) exp.And(o => o.id == pi.id);
            if (!string.IsNullOrEmpty(pi.usercallcode)) exp.And(o => o.usercallcode == pi.usercallcode);
            if (!string.IsNullOrEmpty(pi.area)) exp.And(o => o.area == pi.area);
            if (!string.IsNullOrEmpty(pi.device)) exp.And(o => o.device == pi.device);
            if (!string.IsNullOrEmpty(pi.rack)) exp.And(o => o.rack == pi.rack);
            if (pi.status != 0) exp.And(o => o.status == pi.status);
            if (pi.occupy != 0) exp.And(o => o.occupy == pi.occupy);
            if (exp.ToExpression().ToString() == "it => True") return new List<pointinfo>();
            var data = new PointSqlDal().QueryDBobj(exp, page, pageSize).OrderBy(o => o.id).ToList();
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="pi">点位参数</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<pointinfo> QueryPointExpFuzzy(pointinfo pi, int page = 1, int pageSize = 1000000)
        {
            Expressionable<pointinfo> exp = new Expressionable<pointinfo>();
            if (pi.id != 0) exp.And(o => o.id == pi.id);
            if (!string.IsNullOrEmpty(pi.usercallcode)) exp.And(o => o.usercallcode.Contains(pi.usercallcode));
            if (!string.IsNullOrEmpty(pi.area)) exp.And(o => o.area.Contains(pi.area));
            if (!string.IsNullOrEmpty(pi.device)) exp.And(o => o.device.Contains(pi.device));
            if (!string.IsNullOrEmpty(pi.rack)) exp.And(o => o.rack.Contains(pi.rack));
            if (pi.status != 0) exp.And(o => o.status == pi.status);
            if (pi.occupy != 0) exp.And(o => o.occupy == pi.occupy);
            if (exp.ToExpression().ToString() == "it => True") return new PointSqlDal().Query(page, pageSize);
            var data = new PointSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        public List<pointinfo> QueryPointExpFuzzy(pointinfo pi, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            Expressionable<pointinfo> exp = new Expressionable<pointinfo>();
            if (pi.id != 0) exp.And(o => o.id == pi.id);
            if (!string.IsNullOrEmpty(pi.usercallcode)) exp.And(o => o.usercallcode.Contains(pi.usercallcode));
            if (!string.IsNullOrEmpty(pi.area)) exp.And(o => o.area.Contains(pi.area));
            if (!string.IsNullOrEmpty(pi.device)) exp.And(o => o.device.Contains(pi.device));
            if (!string.IsNullOrEmpty(pi.rack)) exp.And(o => o.rack.Contains(pi.rack));
            if (pi.status != 0) exp.And(o => o.status == pi.status);
            if (pi.occupy != 0) exp.And(o => o.occupy == pi.occupy);
            if (exp.ToExpression().ToString() == "it => True") return new PointSqlDal().Query(page, pageSize, ref totalNumber, ref totalPage);
            var data = new PointSqlDal().QueryDBobj(exp, page, pageSize, ref totalNumber, ref totalPage);
            return data;
        }
        #endregion


        /// <summary>
        /// [定制化功能] 模糊多条件查询得到的count
        /// </summary>
        /// <param name="pi">点位参数</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public long QueryPointExpFuzzyCount(pointinfo pi, int page = 1, int pageSize = 1000000)
        {
            Expressionable<pointinfo> exp = new Expressionable<pointinfo>();
            if (pi.id != 0) exp.And(o => o.id == pi.id);
            if (!string.IsNullOrEmpty(pi.usercallcode)) exp.And(o => o.usercallcode.Contains(pi.usercallcode));
            if (!string.IsNullOrEmpty(pi.area)) exp.And(o => o.area.Contains(pi.area));
            if (!string.IsNullOrEmpty(pi.device)) exp.And(o => o.device.Contains(pi.device));
            if (!string.IsNullOrEmpty(pi.rack)) exp.And(o => o.rack.Contains(pi.rack));
            if (pi.status != 0) exp.And(o => o.status == pi.status);
            if (pi.occupy != 0) exp.And(o => o.occupy == pi.occupy);
            if (exp.ToExpression().ToString() == "it => True") return new PointSqlDal().Query(page, pageSize).Count();
            var data = new PointSqlDal().QueryDBobj(exp, page, pageSize).Count();
            return data;
        }
    }
}
