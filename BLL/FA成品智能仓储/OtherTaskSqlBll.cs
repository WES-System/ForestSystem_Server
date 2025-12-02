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
    public class OtherTaskSqlBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddOtherTask(othertaskinfo data)
        {
            return await new OtherTaskSqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddOtherTaskList(List<othertaskinfo> data)
        {
            return await new OtherTaskSqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteOtherTask(othertaskinfo data)
        {
            return new OtherTaskSqlDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteOtherTaskList(List<othertaskinfo> data)
        {
            return new OtherTaskSqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateOtherTask(othertaskinfo data)
        {
            return new OtherTaskSqlDal().Update(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public int UpdateOtherTaskObj(Dictionary<string, object> data, string tableName, string key, object val)
        {
            return new OtherTaskSqlDal().UpdateDBobj(data, tableName, key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<othertaskinfo> QueryOtherTask(int page = 1, int pageSize = 1000000)
        {
            List<othertaskinfo> data = new OtherTaskSqlDal().Query(page, pageSize);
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
        public List<othertaskinfo> QueryOtherTaskObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new OtherTaskSqlDal().QueryDBobj("othertaskinfo", key, val, page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="oti">oti</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<othertaskinfo> QueryOtherTaskExp(othertaskinfo oti, int page = 1, int pageSize = 1000000)
        {
            Expressionable<othertaskinfo> exp = new Expressionable<othertaskinfo>();
            if (oti.id != 0) exp.And(o => o.id == oti.id);
            if (!string.IsNullOrEmpty(oti.ittaskcode)) exp.And(o => o.ittaskcode == oti.ittaskcode);
            if (!string.IsNullOrEmpty(oti.scene)) exp.And(o => o.scene == oti.scene);
            if (!string.IsNullOrEmpty(oti.system)) exp.And(o => o.system == oti.system);
            if (!string.IsNullOrEmpty(oti.tasktype)) exp.And(o => o.tasktype == oti.tasktype);
            if (!string.IsNullOrEmpty(oti.workstation)) exp.And(o => o.workstation == oti.workstation);
            if (!string.IsNullOrEmpty(oti.upn)) exp.And(o => o.upn == oti.upn);
            if (!string.IsNullOrEmpty(oti.plant)) exp.And(o => o.plant == oti.plant);
            if (!string.IsNullOrEmpty(oti.rack)) exp.And(o => o.rack == oti.rack);
            if (!string.IsNullOrEmpty(oti.isdone)) exp.And(o => o.isdone == oti.isdone);
            if (!string.IsNullOrEmpty(oti.remark)) exp.And(o => o.remark == oti.remark);
            if (exp.ToExpression().ToString() == "it => True") return new List<othertaskinfo>();
            var data = new OtherTaskSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="oti">oti</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<othertaskinfo> QueryOtherTaskExpFuzzy(othertaskinfo oti, int page = 1, int pageSize = 1000000)
        {
            Expressionable<othertaskinfo> exp = new Expressionable<othertaskinfo>();
            if (oti.id != 0) exp.And(o => o.id == oti.id);
            if (!string.IsNullOrEmpty(oti.ittaskcode)) exp.And(o => o.ittaskcode.Contains(oti.ittaskcode));
            if (!string.IsNullOrEmpty(oti.scene)) exp.And(o => o.scene.Contains(oti.scene));
            if (!string.IsNullOrEmpty(oti.system)) exp.And(o => o.system.Contains(oti.system));
            if (!string.IsNullOrEmpty(oti.tasktype)) exp.And(o => o.tasktype.Contains(oti.tasktype));
            if (!string.IsNullOrEmpty(oti.workstation)) exp.And(o => o.workstation.Contains(oti.workstation));
            if (!string.IsNullOrEmpty(oti.upn)) exp.And(o => o.upn.Contains(oti.upn));
            if (!string.IsNullOrEmpty(oti.plant)) exp.And(o => o.plant.Contains(oti.plant));
            if (!string.IsNullOrEmpty(oti.rack)) exp.And(o => o.rack.Contains(oti.rack));
            if (!string.IsNullOrEmpty(oti.isdone)) exp.And(o => o.isdone.Contains(oti.isdone));
            if (!string.IsNullOrEmpty(oti.remark)) exp.And(o => o.remark.Contains(oti.remark));
            if (exp.ToExpression().ToString() == "it => True") return new OtherTaskSqlDal().Query(page, pageSize);
            var data = new OtherTaskSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        public List<othertaskinfo> QueryOtherTaskExpFuzzy(othertaskinfo oti, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            Expressionable<othertaskinfo> exp = new Expressionable<othertaskinfo>();
            if (oti.id != 0) exp.And(o => o.id == oti.id);
            if (!string.IsNullOrEmpty(oti.ittaskcode)) exp.And(o => o.ittaskcode.Contains(oti.ittaskcode));
            if (!string.IsNullOrEmpty(oti.scene)) exp.And(o => o.scene.Contains(oti.scene));
            if (!string.IsNullOrEmpty(oti.system)) exp.And(o => o.system.Contains(oti.system));
            if (!string.IsNullOrEmpty(oti.tasktype)) exp.And(o => o.tasktype.Contains(oti.tasktype));
            if (!string.IsNullOrEmpty(oti.workstation)) exp.And(o => o.workstation.Contains(oti.workstation));
            if (!string.IsNullOrEmpty(oti.upn)) exp.And(o => o.upn.Contains(oti.upn));
            if (!string.IsNullOrEmpty(oti.plant)) exp.And(o => o.plant.Contains(oti.plant));
            if (!string.IsNullOrEmpty(oti.rack)) exp.And(o => o.rack.Contains(oti.rack));
            if (!string.IsNullOrEmpty(oti.isdone)) exp.And(o => o.isdone.Contains(oti.isdone));
            if (!string.IsNullOrEmpty(oti.remark)) exp.And(o => o.remark.Contains(oti.remark));
            if (exp.ToExpression().ToString() == "it => True") return new OtherTaskSqlDal().Query(page, pageSize, ref totalNumber, ref totalPage);
            var data = new OtherTaskSqlDal().QueryDBobj(exp, page, pageSize, ref totalNumber, ref totalPage);
            return data;
        }
        #endregion


        /// <summary>
        /// [定制化功能] 模糊多条件查询得到的count
        /// </summary>
        /// <param name="oti">oti</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public long QueryOtherTaskExpFuzzyCount(othertaskinfo oti, int page = 1, int pageSize = 1000000)
        {
            Expressionable<othertaskinfo> exp = new Expressionable<othertaskinfo>();
            if (oti.id != 0) exp.And(o => o.id == oti.id);
            if (!string.IsNullOrEmpty(oti.ittaskcode)) exp.And(o => o.ittaskcode.Contains(oti.ittaskcode));
            if (!string.IsNullOrEmpty(oti.scene)) exp.And(o => o.scene.Contains(oti.scene));
            if (!string.IsNullOrEmpty(oti.system)) exp.And(o => o.system.Contains(oti.system));
            if (!string.IsNullOrEmpty(oti.tasktype)) exp.And(o => o.tasktype.Contains(oti.tasktype));
            if (!string.IsNullOrEmpty(oti.workstation)) exp.And(o => o.workstation.Contains(oti.workstation));
            if (!string.IsNullOrEmpty(oti.upn)) exp.And(o => o.upn.Contains(oti.upn));
            if (!string.IsNullOrEmpty(oti.plant)) exp.And(o => o.plant.Contains(oti.plant));
            if (!string.IsNullOrEmpty(oti.rack)) exp.And(o => o.rack.Contains(oti.rack));
            if (!string.IsNullOrEmpty(oti.isdone)) exp.And(o => o.isdone.Contains(oti.isdone));
            if (!string.IsNullOrEmpty(oti.remark)) exp.And(o => o.remark.Contains(oti.remark));
            if (exp.ToExpression().ToString() == "it => True") return new OtherTaskSqlDal().Query(page, pageSize).Count();
            var data = new OtherTaskSqlDal().QueryDBobj(exp, page, pageSize).Count();
            return data;
        }
    }
}
