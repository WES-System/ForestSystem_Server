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
        public void AddRackCell(rackcellinfo data)
        {
            new RackCellSqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public int AddRackCellList(List<rackcellinfo> data)
        {
            return new RackCellSqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public void DeleteRackCell(rackcellinfo data)
        {
            new RackCellSqlDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public void DeleteRackCellList(List<rackcellinfo> data)
        {
            new RackCellSqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public void UpdateRackCell(rackcellinfo data)
        {
            new RackCellSqlDal().Update(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public void UpdateRackCellObj(Dictionary<string, object> data, string tableName, string key, object val)
        {
            new RackCellSqlDal().UpdateDBobj(data, tableName, key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为10000</param>
        /// <returns></returns>
        public List<rackcellinfo> QueryRackCell(int page = 1, int pageSize = 10000)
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
        /// <param name="pageSize">每页显示条数，默认为10000</param>
        /// <returns></returns>
        public List<rackcellinfo> QueryRackCellObj(string key, object val, int page = 1, int pageSize = 10000)
        {
            var data = new RackCellSqlDal().QueryDBobj("rackcellinfo", key, val, page, pageSize).OrderBy(o => o.id).ToList();
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="rolename">角色名称</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为10000</param>
        /// <returns></returns>
        public List<rackcellinfo> QueryRackCellExp(rackcellinfo rci, int page = 1, int pageSize = 10000)
        {
            Expressionable<rackcellinfo> exp = new Expressionable<rackcellinfo>();
            if (!string.IsNullOrEmpty(rci.rackcell)) exp.And(o => o.rackcell == rci.rackcell);
            if (!string.IsNullOrEmpty(rci.rack)) exp.And(o => o.rack == rci.rack);
            if (!string.IsNullOrEmpty(rci.area)) exp.And(o => o.area == rci.area);
            if (!string.IsNullOrEmpty(rci.device)) exp.And(o => o.device == rci.device);
            if (!string.IsNullOrEmpty(rci.usercallcode)) exp.And(o => o.usercallcode == rci.usercallcode);
            var data = new RackCellSqlDal().QueryDBobj(exp, page, pageSize).OrderBy(o => o.id).ToList();
            return data;
        }
        ///// <summary>
        ///// 模糊多条件查询
        ///// </summary>
        ///// <param name="role">role</param>
        ///// <param name="page">当前页码，默认为1</param>
        ///// <param name="pageSize">每页显示条数，默认为10000</param>
        ///// <returns></returns>
        //public List<rackcellinfo> QueryRoleExpFuzzy(rackcellinfo role, int page = 1, int pageSize = 10000)
        //{
        //    Expressionable<rackcellinfo> exp = new Expressionable<rackcellinfo>();
        //    if (role.roleid != 0) exp.And(o => o.roleid == role.roleid);
        //    if (!string.IsNullOrEmpty(role.rolename)) exp.And(o => o.rolename.Contains(role.rolename));
        //    if (!string.IsNullOrEmpty(role.rolestatus)) exp.And(o => o.rolestatus.Contains(role.rolestatus));

        //    var data = new RackCellSqlDal().QueryDBobj(exp, page, pageSize);
        //    return data;
        //}
        #endregion
    }
}
