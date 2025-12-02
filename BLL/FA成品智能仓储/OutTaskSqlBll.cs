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
    public class OutTaskSqlBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddOutTask(outtaskinfo data)
        {
            return await new OutTaskSqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddOutTaskList(List<outtaskinfo> data)
        {
            return await new OutTaskSqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteOutTask(outtaskinfo data)
        {
            return new OutTaskSqlDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteOutTaskList(List<outtaskinfo> data)
        {
            return new OutTaskSqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateOutTask(outtaskinfo data)
        {
            try
            {
                return new OutTaskSqlDal().Update(data);
            }
            catch { return 0; }
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public int UpdateOutTaskObj(Dictionary<string, object> data, string tableName, string key, object val)
        {
            return new OutTaskSqlDal().UpdateDBobj(data, tableName, key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<outtaskinfo> QueryOutTask(int page = 1, int pageSize = 1000000)
        {
            List<outtaskinfo> data = new OutTaskSqlDal().Query(page, pageSize);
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
        public List<outtaskinfo> QueryOutTaskObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new OutTaskSqlDal().QueryDBobj("outtaskinfo", key, val, page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="oti">oti</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<outtaskinfo> QueryOutTaskExp(outtaskinfo oti, int page = 1, int pageSize = 1000000)
        {
            try
            {
                Expressionable<outtaskinfo> exp = new Expressionable<outtaskinfo>();
                if (oti.id != 0) exp.And(o => o.id == oti.id);
                if (!string.IsNullOrEmpty(oti.subtaskid)) exp.And(o => o.subtaskid == oti.subtaskid);
                if (!string.IsNullOrEmpty(oti.ittasktype)) exp.And(o => o.ittasktype == oti.ittasktype);
                if (!string.IsNullOrEmpty(oti.tasktype)) exp.And(o => o.tasktype == oti.tasktype);
                if (!string.IsNullOrEmpty(oti.ittaskcode)) exp.And(o => o.ittaskcode == oti.ittaskcode);
                if (!string.IsNullOrEmpty(oti.carriertype)) exp.And(o => o.carriertype == oti.carriertype);
                if (!string.IsNullOrEmpty(oti.carriercode)) exp.And(o => o.carriercode == oti.carriercode);
                if (!string.IsNullOrEmpty(oti.subtaskinfo)) exp.And(o => o.subtaskinfo == oti.subtaskinfo);
                if (!string.IsNullOrEmpty(oti.system)) exp.And(o => o.system == oti.system);
                if (!string.IsNullOrEmpty(oti.isdone)) exp.And(o => o.isdone == oti.isdone);
                if (!string.IsNullOrEmpty(oti.usncount)) exp.And(o => o.usncount == oti.usncount);
                if (exp.ToExpression().ToString() == "it => True") return new List<outtaskinfo>();
                var data = new OutTaskSqlDal().QueryDBobj(exp, page, pageSize);
                return data;
            }
            catch
            {
                return null;
            }
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="oti">oti</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<outtaskinfo> QueryOutTaskFuzzy(outtaskinfo oti, int page = 1, int pageSize = 1000000)
        {
            Expressionable<outtaskinfo> exp = new Expressionable<outtaskinfo>();
            if (oti.id != 0) exp.And(o => o.id == oti.id);
            if (!string.IsNullOrEmpty(oti.subtaskid)) exp.And(o => o.subtaskid.Contains(oti.subtaskid));
            if (!string.IsNullOrEmpty(oti.ittasktype)) exp.And(o => o.ittasktype.Contains(oti.ittasktype));
            if (!string.IsNullOrEmpty(oti.tasktype)) exp.And(o => o.tasktype.Contains(oti.tasktype));
            if (!string.IsNullOrEmpty(oti.ittaskcode)) exp.And(o => o.ittaskcode.Contains(oti.ittaskcode));
            if (!string.IsNullOrEmpty(oti.carriertype)) exp.And(o => o.carriertype.Contains(oti.carriertype));
            if (!string.IsNullOrEmpty(oti.carriercode)) exp.And(o => o.carriercode.Contains(oti.carriercode));
            if (!string.IsNullOrEmpty(oti.subtaskinfo)) exp.And(o => o.subtaskinfo.Contains(oti.subtaskinfo));
            if (!string.IsNullOrEmpty(oti.system)) exp.And(o => o.system.Contains(oti.system));
            if (!string.IsNullOrEmpty(oti.isdone)) exp.And(o => o.isdone.Contains(oti.isdone));
            if (!string.IsNullOrEmpty(oti.usncount)) exp.And(o => o.usncount.Contains(oti.usncount));
            if (exp.ToExpression().ToString() == "it => True") return new OutTaskSqlDal().Query(page, pageSize);
            var data = new OutTaskSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        public List<outtaskinfo> QueryOutTaskFuzzy(outtaskinfo oti, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            Expressionable<outtaskinfo> exp = new Expressionable<outtaskinfo>();
            if (oti.id != 0) exp.And(o => o.id == oti.id);
            if (!string.IsNullOrEmpty(oti.subtaskid)) exp.And(o => o.subtaskid.Contains(oti.subtaskid));
            if (!string.IsNullOrEmpty(oti.ittasktype)) exp.And(o => o.ittasktype.Contains(oti.ittasktype));
            if (!string.IsNullOrEmpty(oti.tasktype)) exp.And(o => o.tasktype.Contains(oti.tasktype));
            if (!string.IsNullOrEmpty(oti.ittaskcode)) exp.And(o => o.ittaskcode.Contains(oti.ittaskcode));
            if (!string.IsNullOrEmpty(oti.carriertype)) exp.And(o => o.carriertype.Contains(oti.carriertype));
            if (!string.IsNullOrEmpty(oti.carriercode)) exp.And(o => o.carriercode.Contains(oti.carriercode));
            if (!string.IsNullOrEmpty(oti.subtaskinfo)) exp.And(o => o.subtaskinfo.Contains(oti.subtaskinfo));
            if (!string.IsNullOrEmpty(oti.system)) exp.And(o => o.system.Contains(oti.system));
            if (!string.IsNullOrEmpty(oti.isdone)) exp.And(o => o.isdone.Contains(oti.isdone));
            if (!string.IsNullOrEmpty(oti.usncount)) exp.And(o => o.usncount.Contains(oti.usncount));
            if (exp.ToExpression().ToString() == "it => True") return new OutTaskSqlDal().Query(page, pageSize, ref totalNumber, ref totalPage);
            var data = new OutTaskSqlDal().QueryDBobj(exp, page, pageSize, ref totalNumber, ref totalPage);
            return data;
        }
        #endregion

        /// <summary>
        /// [定制化功能] 按照时间查询
        /// </summary>
        /// <param name="oti">oti</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<outtaskinfo> QueryOutTaskByTime(DateTime starttime1, DateTime starttime2, int page = 1, int pageSize = 1000000)
        {
            try
            {
                Expressionable<outtaskinfo> exp = new Expressionable<outtaskinfo>();
                exp.And(o => o.starttime >= starttime1);
                exp.And(o => o.starttime <= starttime2);
                if (exp.ToExpression().ToString() == "it => True") return new List<outtaskinfo>();
                var data = new OutTaskSqlDal().QueryDBobj(exp, page, pageSize);
                return data;
            }
            catch { return null; }
        }
        /// <summary>
        /// [定制化功能] 精准单条件查询，且优先级降序及id升序
        /// </summary>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<outtaskinfo> QueryOutTaskObjSort(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new OutTaskSqlDal().QueryDBobj("outtaskinfo", key, val, page, pageSize)
                .OrderByDescending(x => x.priority)  // 第一优先级降序
                .ThenBy(x => x.id)                  // 第二优先级升序;
                .ToList();
            return data;
        }

    }
}
