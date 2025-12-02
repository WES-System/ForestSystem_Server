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
    public class UsnAllocationRecordSqlBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddUsnAllocationRecord(usnallocationrecord data)
        {
            return await new UsnAllocationRecordSqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddUsnAllocationRecordList(List<usnallocationrecord> data)
        {
            return await new UsnAllocationRecordSqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteUsnAllocationRecord(usnallocationrecord data)
        {
            return new UsnAllocationRecordSqlDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteUsnAllocationRecordList(List<usnallocationrecord> data)
        {
            return new UsnAllocationRecordSqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateUsnAllocationRecord(usnallocationrecord data)
        {
            return new UsnAllocationRecordSqlDal().Update(data);
        }
        public int UpdateUsnAllocationRecordList(List<usnallocationrecord> data)
        {
            return new UsnAllocationRecordSqlDal().UpdateList(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public int UpdateUsnAllocationRecordObj(Dictionary<string, object> data, string key, object val)
        {
            return new UsnAllocationRecordSqlDal().UpdateDBobj(data, "usnallocationrecord", key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<usnallocationrecord> QueryUsnAllocationRecord(int page = 1, int pageSize = 1000000)
        {
            List<usnallocationrecord> data = new UsnAllocationRecordSqlDal().Query(page, pageSize);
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
        public List<usnallocationrecord> QueryUsnAllocationRecordObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new UsnAllocationRecordSqlDal().QueryDBobj("usnallocationrecord", key, val, page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="uar">uar</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<usnallocationrecord> QueryUsnAllocationRecordExp(usnallocationrecord uar, int page = 1, int pageSize = 1000000)
        {
            Expressionable<usnallocationrecord> exp = new Expressionable<usnallocationrecord>();
            if (uar.id != 0) exp.And(o => o.id == uar.id);
            if (!string.IsNullOrEmpty(uar.usn)) exp.And(o => o.usn == uar.usn);
            if (!string.IsNullOrEmpty(uar.coordinaterack)) exp.And(o => o.coordinaterack == uar.coordinaterack);
            if (!string.IsNullOrEmpty(uar.coordinaterackcell)) exp.And(o => o.coordinaterackcell == uar.coordinaterackcell);
            if (!string.IsNullOrEmpty(uar.coordinatebox)) exp.And(o => o.coordinatebox == uar.coordinatebox);
            if (!string.IsNullOrEmpty(uar.coordinateboxcell)) exp.And(o => o.coordinateboxcell == uar.coordinateboxcell);
            if (!string.IsNullOrEmpty(uar.wxres)) exp.And(o => o.wxres == uar.wxres);
            if (!string.IsNullOrEmpty(uar.isec)) exp.And(o => o.isec == uar.isec);
            if (!string.IsNullOrEmpty(uar.status)) exp.And(o => o.status == uar.status);
            if (!string.IsNullOrEmpty(uar.error)) exp.And(o => o.error == uar.error);
            if (!string.IsNullOrEmpty(uar.wxisenable)) exp.And(o => o.wxisenable == uar.wxisenable);
            if (exp.ToExpression().ToString() == "it => True") return new List<usnallocationrecord>();
            var data = new UsnAllocationRecordSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="uar">uar</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<usnallocationrecord> QueryUsnAllocationRecordFuzzy(usnallocationrecord uar, int page = 1, int pageSize = 1000000)
        {
            Expressionable<usnallocationrecord> exp = new Expressionable<usnallocationrecord>();
            if (uar.id != 0) exp.And(o => o.id == uar.id);
            if (!string.IsNullOrEmpty(uar.usn)) exp.And(o => o.usn.Contains(uar.usn));
            if (!string.IsNullOrEmpty(uar.coordinaterack)) exp.And(o => o.coordinaterack.Contains(uar.coordinaterack));
            if (!string.IsNullOrEmpty(uar.coordinaterackcell)) exp.And(o => o.coordinaterackcell.Contains(uar.coordinaterackcell));
            if (!string.IsNullOrEmpty(uar.coordinatebox)) exp.And(o => o.coordinatebox.Contains(uar.coordinatebox));
            if (!string.IsNullOrEmpty(uar.coordinateboxcell)) exp.And(o => o.coordinateboxcell.Contains(uar.coordinateboxcell));
            if (!string.IsNullOrEmpty(uar.wxres)) exp.And(o => o.wxres.Contains(uar.wxres));
            if (!string.IsNullOrEmpty(uar.isec)) exp.And(o => o.isec.Contains(uar.isec));
            if (!string.IsNullOrEmpty(uar.status)) exp.And(o => o.status.Contains(uar.status));
            if (!string.IsNullOrEmpty(uar.error)) exp.And(o => o.error.Contains(uar.error));
            if (!string.IsNullOrEmpty(uar.wxisenable)) exp.And(o => o.wxisenable.Contains(uar.wxisenable));
            if (exp.ToExpression().ToString() == "it => True") return new UsnAllocationRecordSqlDal().Query(page, pageSize);
            var data = new UsnAllocationRecordSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        public List<usnallocationrecord> QueryUsnAllocationRecordFuzzy(usnallocationrecord uar, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            Expressionable<usnallocationrecord> exp = new Expressionable<usnallocationrecord>();
            if (uar.id != 0) exp.And(o => o.id == uar.id);
            if (!string.IsNullOrEmpty(uar.usn)) exp.And(o => o.usn.Contains(uar.usn));
            if (!string.IsNullOrEmpty(uar.coordinaterack)) exp.And(o => o.coordinaterack.Contains(uar.coordinaterack));
            if (!string.IsNullOrEmpty(uar.coordinaterackcell)) exp.And(o => o.coordinaterackcell.Contains(uar.coordinaterackcell));
            if (!string.IsNullOrEmpty(uar.coordinatebox)) exp.And(o => o.coordinatebox.Contains(uar.coordinatebox));
            if (!string.IsNullOrEmpty(uar.coordinateboxcell)) exp.And(o => o.coordinateboxcell.Contains(uar.coordinateboxcell));
            if (!string.IsNullOrEmpty(uar.wxres)) exp.And(o => o.wxres.Contains(uar.wxres));
            if (!string.IsNullOrEmpty(uar.isec)) exp.And(o => o.isec.Contains(uar.isec));
            if (!string.IsNullOrEmpty(uar.status)) exp.And(o => o.status.Contains(uar.status));
            if (!string.IsNullOrEmpty(uar.error)) exp.And(o => o.error.Contains(uar.error));
            if (!string.IsNullOrEmpty(uar.wxisenable)) exp.And(o => o.wxisenable.Contains(uar.wxisenable));
            if (exp.ToExpression().ToString() == "it => True") return new UsnAllocationRecordSqlDal().Query(page, pageSize, ref totalNumber, ref totalPage);
            var data = new UsnAllocationRecordSqlDal().QueryDBobj(exp, page, pageSize, ref totalNumber, ref totalPage);
            return data;
        }
        #endregion


        /// <summary>
        /// [定制化功能] 模糊多条件查询得到的count
        /// </summary>
        /// <param name="uar">uar</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public long QueryUsnAllocationRecordFuzzyCount(usnallocationrecord uar, int page = 1, int pageSize = 1000000)
        {
            Expressionable<usnallocationrecord> exp = new Expressionable<usnallocationrecord>();
            if (uar.id != 0) exp.And(o => o.id == uar.id);
            if (!string.IsNullOrEmpty(uar.usn)) exp.And(o => o.usn.Contains(uar.usn));
            if (!string.IsNullOrEmpty(uar.coordinaterack)) exp.And(o => o.coordinaterack.Contains(uar.coordinaterack));
            if (!string.IsNullOrEmpty(uar.coordinaterackcell)) exp.And(o => o.coordinaterackcell.Contains(uar.coordinaterackcell));
            if (!string.IsNullOrEmpty(uar.coordinatebox)) exp.And(o => o.coordinatebox.Contains(uar.coordinatebox));
            if (!string.IsNullOrEmpty(uar.coordinateboxcell)) exp.And(o => o.coordinateboxcell.Contains(uar.coordinateboxcell));
            if (!string.IsNullOrEmpty(uar.wxres)) exp.And(o => o.wxres.Contains(uar.wxres));
            if (!string.IsNullOrEmpty(uar.isec)) exp.And(o => o.isec.Contains(uar.isec));
            if (!string.IsNullOrEmpty(uar.status)) exp.And(o => o.status.Contains(uar.status));
            if (!string.IsNullOrEmpty(uar.error)) exp.And(o => o.error.Contains(uar.error));
            if (!string.IsNullOrEmpty(uar.wxisenable)) exp.And(o => o.wxisenable.Contains(uar.wxisenable));
            if (exp.ToExpression().ToString() == "it => True") return new UsnAllocationRecordSqlDal().Query(page, pageSize).Count();
            var data = new UsnAllocationRecordSqlDal().QueryDBobj(exp, page, pageSize).Count();
            return data;
        }

        /// <summary>
        /// [定制化功能] 根据uarList批量查询usnallocationrecord表里的数据
        /// </summary>
        /// <param name="usnList">usnallocationrecord的usns</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<usnallocationrecord> QueryUsnAllocationRecordFuzzyUsnList(List<string> usnList, int page = 1, int pageSize = 1000000)
        {
            Expressionable<usnallocationrecord> exp = new Expressionable<usnallocationrecord>();

            exp.And(o => usnList.Contains(o.usn));
            var data = new UsnAllocationRecordSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
    }
}
