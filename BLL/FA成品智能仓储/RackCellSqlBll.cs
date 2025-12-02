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
    public class RackCellSqlBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddRackCell(rackcellinfo data)
        {
            return await new RackCellSqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddRackCellList(List<rackcellinfo> data)
        {
            return await new RackCellSqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteRackCell(rackcellinfo data)
        {
            return new RackCellSqlDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteRackCellList(List<rackcellinfo> data)
        {
            return new RackCellSqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateRackCell(rackcellinfo data)
        {
            return new RackCellSqlDal().Update(data);
        }
        /// <summary>
        /// 主键批量修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateRackCellList(List<rackcellinfo> data)
        {
            return new RackCellSqlDal().UpdateList(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public int UpdateRackCellObj(Dictionary<string, object> data, string key, object val)
        {
            return new RackCellSqlDal().UpdateDBobj(data, "rackcellinfo", key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<rackcellinfo> QueryRackCell(int page = 1, int pageSize = 1000000)
        {
            List<rackcellinfo> data = new RackCellSqlDal().Query(page, pageSize).OrderBy(o => o.id).ToList();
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
        public List<rackcellinfo> QueryRackCellObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new RackCellSqlDal().QueryDBobj("rackcellinfo", key, val, page, pageSize).OrderBy(o => o.id).ToList();
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="rci">rci</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<rackcellinfo> QueryRackCellExp(rackcellinfo rci, int page = 1, int pageSize = 1000000)
        {
            Expressionable<rackcellinfo> exp = new Expressionable<rackcellinfo>();
            if (rci.id != 0) exp.And(o => o.id == rci.id);
            if (!string.IsNullOrEmpty(rci.rackcell)) exp.And(o => o.rackcell == rci.rackcell);
            if (!string.IsNullOrEmpty(rci.rack)) exp.And(o => o.rack == rci.rack);
            if (!string.IsNullOrEmpty(rci.area)) exp.And(o => o.area == rci.area);
            if (!string.IsNullOrEmpty(rci.device)) exp.And(o => o.device == rci.device);
            if (!string.IsNullOrEmpty(rci.usercallcode)) exp.And(o => o.usercallcode == rci.usercallcode);
            if (rci.status != 0) exp.And(o => o.status == rci.status);
            if (rci.occupy != 0) exp.And(o => o.occupy == rci.occupy);
            if (exp.ToExpression().ToString() == "it => True") return new List<rackcellinfo>();
            var data = new RackCellSqlDal().QueryDBobj(exp, page, pageSize).OrderBy(o => o.id).ToList();
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="rci">rci</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<rackcellinfo> QueryRackCellExpFuzzy(rackcellinfo rci, int page = 1, int pageSize = 1000000)
        {
            Expressionable<rackcellinfo> exp = new Expressionable<rackcellinfo>();
            if (rci.id != 0) exp.And(o => o.id == rci.id);
            if (!string.IsNullOrEmpty(rci.rackcell)) exp.And(o => o.rackcell.Contains(rci.rackcell));
            if (!string.IsNullOrEmpty(rci.rack)) exp.And(o => o.rack.Contains(rci.rack));
            if (!string.IsNullOrEmpty(rci.area)) exp.And(o => o.area.Contains(rci.area));
            if (!string.IsNullOrEmpty(rci.device)) exp.And(o => o.device.Contains(rci.device));
            if (!string.IsNullOrEmpty(rci.usercallcode)) exp.And(o => o.usercallcode.Contains(rci.usercallcode));
            if (rci.status != 0) exp.And(o => o.status == rci.status);
            if (rci.occupy != 0) exp.And(o => o.occupy == rci.occupy);
            if (exp.ToExpression().ToString() == "it => True") return new RackCellSqlDal().Query(page, pageSize);
            var data = new RackCellSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        public List<rackcellinfo> QueryRackCellExpFuzzy(rackcellinfo rci, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            Expressionable<rackcellinfo> exp = new Expressionable<rackcellinfo>();
            if (rci.id != 0) exp.And(o => o.id == rci.id);
            if (!string.IsNullOrEmpty(rci.rackcell)) exp.And(o => o.rackcell.Contains(rci.rackcell));
            if (!string.IsNullOrEmpty(rci.rack)) exp.And(o => o.rack.Contains(rci.rack));
            if (!string.IsNullOrEmpty(rci.area)) exp.And(o => o.area.Contains(rci.area));
            if (!string.IsNullOrEmpty(rci.device)) exp.And(o => o.device.Contains(rci.device));
            if (!string.IsNullOrEmpty(rci.usercallcode)) exp.And(o => o.usercallcode.Contains(rci.usercallcode));
            if (rci.status != 0) exp.And(o => o.status == rci.status);
            if (rci.occupy != 0) exp.And(o => o.occupy == rci.occupy);
            if (exp.ToExpression().ToString() == "it => True") return new RackCellSqlDal().Query(page, pageSize, ref totalNumber, ref totalPage);
            var data = new RackCellSqlDal().QueryDBobj(exp, page, pageSize, ref totalNumber, ref totalPage);
            return data;
        }
        #endregion


        /// <summary>
        /// [定制化功能] 模糊多条件查询得到的count
        /// </summary>
        /// <param name="rci">rci</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public long QueryRackCellExpFuzzyCount(rackcellinfo rci, int page = 1, int pageSize = 1000000)
        {
            Expressionable<rackcellinfo> exp = new Expressionable<rackcellinfo>();
            if (rci.id != 0) exp.And(o => o.id == rci.id);
            if (!string.IsNullOrEmpty(rci.rackcell)) exp.And(o => o.rackcell.Contains(rci.rackcell));
            if (!string.IsNullOrEmpty(rci.rack)) exp.And(o => o.rack.Contains(rci.rack));
            if (!string.IsNullOrEmpty(rci.area)) exp.And(o => o.area.Contains(rci.area));
            if (!string.IsNullOrEmpty(rci.device)) exp.And(o => o.device.Contains(rci.device));
            if (!string.IsNullOrEmpty(rci.usercallcode)) exp.And(o => o.usercallcode.Contains(rci.usercallcode));
            if (rci.status != 0) exp.And(o => o.status == rci.status);
            if (rci.occupy != 0) exp.And(o => o.occupy == rci.occupy);
            if (exp.ToExpression().ToString() == "it => True") return new RackCellSqlDal().Query(page, pageSize).Count();
            var data = new RackCellSqlDal().QueryDBobj(exp, page, pageSize).Count();
            return data;
        }

        /// <summary>
        /// [定制化功能] 根据rackcell批量查询rackcell列表里的数据
        /// </summary>
        /// <param name="idList">menu的ids</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<rackcellinfo> QueryRackCellExpList(List<string> rackcellList, int page = 1, int pageSize = 1000000)
        {
            Expressionable<rackcellinfo> exp = new Expressionable<rackcellinfo>();

            exp.And(o => rackcellList.Contains(o.rackcell));
            var data = new RackCellSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        public List<rackcellinfo> QueryUserCallCodeExpList(List<string> usercallcodeList, int page = 1, int pageSize = 1000000)
        {
            Expressionable<rackcellinfo> exp = new Expressionable<rackcellinfo>();

            exp.And(o => usercallcodeList.Contains(o.usercallcode));
            var data = new RackCellSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
    }
}
