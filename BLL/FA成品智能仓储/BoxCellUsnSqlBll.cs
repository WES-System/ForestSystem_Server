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
    public class BoxCellUsnSqlBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddBoxCellUsn(boxcellusn data)
        {
           return await new BoxCellUsnSqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddBoxCellUsnList(List<boxcellusn> data)
        {
            return await new BoxCellUsnSqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteBoxCellUsn(boxcellusn data)
        {
            return new BoxCellUsnSqlDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteBoxCellUsnList(List<boxcellusn> data)
        {
            return new BoxCellUsnSqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateBoxCellUsn(boxcellusn data)
        {
            return new BoxCellUsnSqlDal().Update(data);
        }
        public int UpdateBoxCellUsnList(List<boxcellusn> data)
        {
            return new BoxCellUsnSqlDal().UpdateList(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public int UpdateBoxCellUsnObj(Dictionary<string, object> data, string key, object val)
        {
            return new BoxCellUsnSqlDal().UpdateDBobj(data, "boxcellusn", key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<boxcellusn> QueryBoxCellUsn(int page = 1, int pageSize = 1000000)
        {
            List<boxcellusn> data = new BoxCellUsnSqlDal().Query(page, pageSize);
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
        public List<boxcellusn> QueryBoxCellUsnObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new BoxCellUsnSqlDal().QueryDBobj("boxcellusn", key, val, page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="bcuname">角色名称</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<boxcellusn> QueryBoxCellUsnExp(boxcellusn bcu, int page = 1, int pageSize = 1000000)
        {
            Expressionable<boxcellusn> exp = new Expressionable<boxcellusn>();
            if (bcu.id != 0) exp.And(o => o.id == bcu.id);
            if (!string.IsNullOrEmpty(bcu.boxcell)) exp.And(o => o.boxcell == bcu.boxcell);
            if (!string.IsNullOrEmpty(bcu.usn)) exp.And(o => o.usn == bcu.usn);
            if (!string.IsNullOrEmpty(bcu.box)) exp.And(o => o.box == bcu.box);
            if (exp.ToExpression().ToString() == "it => True") return new List<boxcellusn>();
            var data = new BoxCellUsnSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="bcu">bcu</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<boxcellusn> QueryBoxCellUsnExpFuzzy(boxcellusn bcu, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            Expressionable<boxcellusn> exp = new Expressionable<boxcellusn>();
            if (bcu.id != 0) exp.And(o => o.id == bcu.id);
            if (!string.IsNullOrEmpty(bcu.boxcell)) exp.And(o => o.boxcell.Contains(bcu.boxcell));
            if (!string.IsNullOrEmpty(bcu.usn)) exp.And(o => o.usn.Contains(bcu.usn));
            if (!string.IsNullOrEmpty(bcu.box)) exp.And(o => o.box.Contains(bcu.box));
            if (exp.ToExpression().ToString() == "it => True") return new BoxCellUsnSqlDal().Query(page, pageSize, ref totalNumber, ref totalPage);
            var data = new BoxCellUsnSqlDal().QueryDBobj(exp, page, pageSize, ref totalNumber, ref totalPage);
            return data;
        }
        #endregion


        ///// <summary>
        ///// [定制化功能] 模糊多条件查询得到的count
        ///// </summary>
        ///// <param name="bcu">bcu</param>
        ///// <param name="page">当前页码，默认为1</param>
        ///// <param name="pageSize">每页显示条数，默认为1000000</param>
        ///// <returns></returns>
        //public long QueryBoxCellUsnExpFuzzyCount(boxcellusn bcu, int page = 1, int pageSize = 1000000)
        //{
        //    Expressionable<boxcellusn> exp = new Expressionable<boxcellusn>();
        //    if (bcu.id != 0) exp.And(o => o.id == bcu.id);
        //    if (!string.IsNullOrEmpty(bcu.boxcell)) exp.And(o => o.boxcell.Contains(bcu.boxcell));
        //    if (!string.IsNullOrEmpty(bcu.usn)) exp.And(o => o.usn.Contains(bcu.usn));
        //    if (!string.IsNullOrEmpty(bcu.box)) exp.And(o => o.box.Contains(bcu.box));
        //    if (exp.ToExpression().ToString() == "it => True") return new BoxCellUsnSqlDal().Query(page, pageSize).Count();
        //    var data = new BoxCellUsnSqlDal().QueryDBobj(exp, page, pageSize).Count();
        //    return data;
        //}

        /// <summary>
        /// [定制化功能] 根据box编号批量查询BoxCellUsn表里的数据
        /// </summary>
        /// <param name="boxList">boxcellusn的boxs</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<boxcellusn> QueryBoxCellUsnExpBoxList(List<string> boxList, int page = 1, int pageSize = 1000000)
        {
            Expressionable<boxcellusn> exp = new Expressionable<boxcellusn>();

            exp.And(o => boxList.Contains(o.box));
            var data = new BoxCellUsnSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }

        /// <summary>
        /// [定制化功能] 根据usn批量查询BoxCellUsn表里的数据
        /// </summary>
        /// <param name="usnList">boxcellusn的usns</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<boxcellusn> QueryBoxCellUsnExpUsnList(List<string> usnList, int page = 1, int pageSize = 1000000)
        {
            Expressionable<boxcellusn> exp = new Expressionable<boxcellusn>();

            exp.And(o => usnList.Contains(o.usn));
            var data = new BoxCellUsnSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
    }
}
