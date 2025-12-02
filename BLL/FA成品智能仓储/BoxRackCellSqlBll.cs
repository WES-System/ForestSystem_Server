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
    public class BoxRackCellSqlBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddBoxRackCell(boxrackcell data)
        {
            return await new BoxRackCellSqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddBoxRackCellList(List<boxrackcell> data)
        {
            return await new BoxRackCellSqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteBoxRackCell(boxrackcell data)
        {
            return new BoxRackCellSqlDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteBoxRackCellList(List<boxrackcell> data)
        {
            return new BoxRackCellSqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateBoxRackCell(boxrackcell data)
        {
            return new BoxRackCellSqlDal().Update(data);
        }
        public int UpdateBoxRackCellList(List<boxrackcell> data)
        {
            return new BoxRackCellSqlDal().UpdateList(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public int UpdateBoxRackCellObj(Dictionary<string, object> data, string key, object val)
        {
            return new BoxRackCellSqlDal().UpdateDBobj(data, "boxrackcell", key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<boxrackcell> QueryBoxRackCell(int page = 1, int pageSize = 1000000)
        {
            List<boxrackcell> data = new BoxRackCellSqlDal().Query(page, pageSize);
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
        public List<boxrackcell> QueryBoxRackCellObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new BoxRackCellSqlDal().QueryDBobj("boxrackcell", key, val, page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="brcname">角色名称</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<boxrackcell> QueryBoxRackCellExp(boxrackcell brc, int page = 1, int pageSize = 1000000)
        {
            Expressionable<boxrackcell> exp = new Expressionable<boxrackcell>();
            if (brc.id != 0) exp.And(o => o.id == brc.id);
            if (!string.IsNullOrEmpty(brc.box)) exp.And(o => o.box == brc.box);
            if (!string.IsNullOrEmpty(brc.rackcell)) exp.And(o => o.rackcell == brc.rackcell);
            if (brc.isok) exp.And(o => o.isok == brc.isok);
            if (exp.ToExpression().ToString() == "it => True") return new List<boxrackcell>();
            var data = new BoxRackCellSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="brc">brc</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<boxrackcell> QueryBoxRackCellExpFuzzy(boxrackcell brc, int page = 1, int pageSize = 1000000)
        {
            Expressionable<boxrackcell> exp = new Expressionable<boxrackcell>();
            if (brc.id != 0) exp.And(o => o.id == brc.id);
            if (!string.IsNullOrEmpty(brc.box)) exp.And(o => o.box.Contains(brc.box));
            if (!string.IsNullOrEmpty(brc.rackcell)) exp.And(o => o.rackcell.Contains(brc.rackcell));
            if (brc.isok) exp.And(o => o.isok == brc.isok);
            if (exp.ToExpression().ToString() == "it => True") return new BoxRackCellSqlDal().Query(page, pageSize);
            var data = new BoxRackCellSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        public List<boxrackcell> QueryBoxRackCellExpFuzzy(boxrackcell brc, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            Expressionable<boxrackcell> exp = new Expressionable<boxrackcell>();
            if (brc.id != 0) exp.And(o => o.id == brc.id);
            if (!string.IsNullOrEmpty(brc.box)) exp.And(o => o.box.Contains(brc.box));
            if (!string.IsNullOrEmpty(brc.rackcell)) exp.And(o => o.rackcell.Contains(brc.rackcell));
            if (brc.isok) exp.And(o => o.isok == brc.isok);
            if (exp.ToExpression().ToString() == "it => True") return new BoxRackCellSqlDal().Query(page, pageSize, ref totalNumber, ref totalPage);
            var data = new BoxRackCellSqlDal().QueryDBobj(exp, page, pageSize, ref totalNumber, ref totalPage);
            return data;
        }
        public List<boxrackcell> QueryBoxRackCellExpFuzzy1(boxrackcell brc, int page = 1, int pageSize = 1000000)
        {
            Expressionable<boxrackcell> exp = new Expressionable<boxrackcell>();
            if (brc.id != 0) exp.And(o => o.id == brc.id);
            if (!string.IsNullOrEmpty(brc.box)) exp.And(o => o.box.Contains(brc.box));
            if (!string.IsNullOrEmpty(brc.rackcell)) exp.And(o => o.rackcell.Contains(brc.rackcell));
            exp.And(o => o.isok == brc.isok);
            if (exp.ToExpression().ToString() == "it => True") return new BoxRackCellSqlDal().Query(page, pageSize);
            var data = new BoxRackCellSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        #endregion

        /// <summary>
        /// [定制化功能] 模糊多条件查询得到的count
        /// </summary>
        /// <param name="brc">brc</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public long QueryBoxRackCellExpFuzzyCount(boxrackcell brc, int page = 1, int pageSize = 1000000)
        {
            Expressionable<boxrackcell> exp = new Expressionable<boxrackcell>();
            if (brc.id != 0) exp.And(o => o.id == brc.id);
            if (!string.IsNullOrEmpty(brc.box)) exp.And(o => o.box.Contains(brc.box));
            if (!string.IsNullOrEmpty(brc.rackcell)) exp.And(o => o.rackcell.Contains(brc.rackcell));
            if (brc.isok) exp.And(o => o.isok == brc.isok);
            if (exp.ToExpression().ToString() == "it => True") return new BoxRackCellSqlDal().Query(page, pageSize).Count();
            var data = new BoxRackCellSqlDal().QueryDBobj(exp, page, pageSize).Count();
            return data;
        }


        /// <summary>
        /// [定制化功能] 模糊查询time不为空且isok=true，按时间先后顺序排序
        /// </summary>
        /// <param name="brc">brc</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<boxrackcell> QueryBoxRackCellByTime(int page = 1, int pageSize = 1000000)
        {
            Expressionable<boxrackcell> exp = new Expressionable<boxrackcell>();
            exp.And(o => !string.IsNullOrEmpty(o.time));
            exp.And(o => o.isok == true);
            var data = new BoxRackCellSqlDal().QueryDBobj_Time(exp, page, pageSize);
            return data;
        }


        /// <summary>
        /// [定制化功能] 根据box批量查询boxrackcell列表里的数据
        /// </summary>
        /// <param name="boxList">boxList</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<boxrackcell> QueryBoxRackCellExpList(List<string> boxList, int page = 1, int pageSize = 1000000)
        {
            Expressionable<boxrackcell> exp = new Expressionable<boxrackcell>();

            exp.And(o => boxList.Contains(o.box));
            var data = new BoxRackCellSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }

        /// <summary>
        /// [定制化功能] 根据rackcell批量查询boxrackcell列表里的数据
        /// </summary>
        /// <param name="rackcellList">rackcellList</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<boxrackcell> QueryBoxRackCellExpListr(List<string> rackcellList, int page = 1, int pageSize = 1000000)
        {
            Expressionable<boxrackcell> exp = new Expressionable<boxrackcell>();

            exp.And(o => rackcellList.Contains(o.rackcell));
            var data = new BoxRackCellSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
    }
}
