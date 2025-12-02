using DAL;
using Model;
using Newtonsoft.Json;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    /// <summary>
    /// 接口访问记录 BLL
    /// </summary>
    public class SysInterfaceBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddInterface(sysinterface data)
        {
            return await new SysInterfaceDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="uList"></param>
        public async Task<int> AddInterfaceList(List<sysinterface> data)
        {
            return await new SysInterfaceDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public void DeleteInterface(sysinterface data)
        {
            new SysInterfaceDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public void DeleteInterfaceList(List<sysinterface> data)
        {
            new SysInterfaceDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateInterface(sysinterface data)
        {
            return new SysInterfaceDal().Update(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public void UpdateInterfaceObj(Dictionary<string, object> data, string key, object val)
        {
            new SysInterfaceDal().UpdateDBobj(data, "sysinterface", key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<sysinterface> QueryInterface(ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            List<sysinterface> data = new SysInterfaceDal().Query(page, pageSize, ref totalNumber, ref totalPage);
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
        public List<sysinterface> QueryInterfaceObj(string key, object val, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            var data = new SysInterfaceDal().QueryDBobj("sysinterface", key, val, page, pageSize, ref totalNumber, ref totalPage);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="accountnumber">账号</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<sysinterface> QueryInterfaceExp(sysinterface i, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            Expressionable<sysinterface> exp = new Expressionable<sysinterface>();
            if (!string.IsNullOrEmpty(i.operationip)) exp.And(o => o.operationip == i.operationip);
            if (!string.IsNullOrEmpty(i.caller)) exp.And(o => o.caller == i.caller);
            if (!string.IsNullOrEmpty(i.provider)) exp.And(o => o.provider == i.provider);
            if (!string.IsNullOrEmpty(i.interfacename)) exp.And(o => o.interfacename == i.interfacename);
            if (!string.IsNullOrEmpty(i.methodparameters)) exp.And(o => o.methodparameters == i.methodparameters);
            if (!string.IsNullOrEmpty(i.responsecontent)) exp.And(o => o.responsecontent == i.responsecontent);
            if (!string.IsNullOrEmpty(i.result)) exp.And(o => o.result == i.result);
            if (exp.ToExpression().ToString() == "it => True") return new SysInterfaceDal().Query(page, pageSize, ref totalNumber, ref totalPage);
            var data = new SysInterfaceDal().QueryDBobj(exp, page, pageSize, ref totalNumber, ref totalPage);
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="user">user</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<sysinterface> QueryInterfaceExpFuzzy(sysinterface i, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            Expressionable<sysinterface> exp = new Expressionable<sysinterface>();
            if (!string.IsNullOrEmpty(i.operationip)) exp.And(o => o.operationip.Contains(i.operationip));
            if (!string.IsNullOrEmpty(i.caller)) exp.And(o => o.caller.Contains(i.caller));
            if (!string.IsNullOrEmpty(i.provider)) exp.And(o => o.provider.Contains(i.provider));
            if (!string.IsNullOrEmpty(i.interfacename)) exp.And(o => o.interfacename.Contains(i.interfacename));
            if (!string.IsNullOrEmpty(i.methodparameters)) exp.And(o => o.methodparameters.Contains(i.methodparameters));
            if (!string.IsNullOrEmpty(i.responsecontent)) exp.And(o => o.responsecontent.Contains(i.responsecontent));
            if (!string.IsNullOrEmpty(i.result)) exp.And(o => o.result.Contains(i.result));
            if (exp.ToExpression().ToString() == "it => True") return new SysInterfaceDal().Query(page, pageSize, ref totalNumber, ref totalPage);
            var data = new SysInterfaceDal().QueryDBobj(exp, page, pageSize, ref totalNumber, ref totalPage);
            return data;
        }
        #endregion


        ///// <summary>
        ///// [定制化功能] 精准多条件查询得到的count
        ///// </summary>
        ///// <param name="accountnumber">账号</param>
        ///// <param name="page">当前页码，默认为1</param>
        ///// <param name="pageSize">每页显示条数，默认为1000000</param>
        ///// <returns></returns>
        //public long QueryInterfaceExpCount(sysinterface i, int page = 1, int pageSize = 1000000)
        //{
        //    Expressionable<sysinterface> exp = new Expressionable<sysinterface>();
        //    if (!string.IsNullOrEmpty(i.operationip)) exp.And(o => o.operationip == i.operationip);
        //    if (!string.IsNullOrEmpty(i.caller)) exp.And(o => o.caller == i.caller);
        //    if (!string.IsNullOrEmpty(i.provider)) exp.And(o => o.provider == i.provider);
        //    if (!string.IsNullOrEmpty(i.interfacename)) exp.And(o => o.interfacename == i.interfacename);
        //    if (!string.IsNullOrEmpty(i.methodparameters)) exp.And(o => o.methodparameters == i.methodparameters);
        //    if (!string.IsNullOrEmpty(i.responsecontent)) exp.And(o => o.responsecontent == i.responsecontent);
        //    if (!string.IsNullOrEmpty(i.result)) exp.And(o => o.result == i.result);
        //    if (exp.ToExpression().ToString() == "it => True") return new SysInterfaceDal().Query(page, pageSize).Count();
        //    var data = new SysInterfaceDal().QueryDBobj(exp, page, pageSize).Count();
        //    return data;
        //}
        ///// <summary>
        ///// [定制化功能] 模糊多条件查询得到的count
        ///// </summary>
        ///// <param name="user">user</param>
        ///// <param name="page">当前页码，默认为1</param>
        ///// <param name="pageSize">每页显示条数，默认为1000000</param>
        ///// <returns></returns>
        //public long QueryInterfaceExpFuzzyCount(sysinterface i, int page = 1, int pageSize = 1000000)
        //{
        //    Expressionable<sysinterface> exp = new Expressionable<sysinterface>();
        //    if (!string.IsNullOrEmpty(i.operationip)) exp.And(o => o.operationip.Contains(i.operationip));
        //    if (!string.IsNullOrEmpty(i.caller)) exp.And(o => o.caller.Contains(i.caller));
        //    if (!string.IsNullOrEmpty(i.provider)) exp.And(o => o.provider.Contains(i.provider));
        //    if (!string.IsNullOrEmpty(i.interfacename)) exp.And(o => o.interfacename.Contains(i.interfacename));
        //    if (!string.IsNullOrEmpty(i.methodparameters)) exp.And(o => o.methodparameters.Contains(i.methodparameters));
        //    if (!string.IsNullOrEmpty(i.responsecontent)) exp.And(o => o.responsecontent.Contains(i.responsecontent));
        //    if (!string.IsNullOrEmpty(i.result)) exp.And(o => o.result.Contains(i.result));
        //    if (exp.ToExpression().ToString() == "it => True") return new SysInterfaceDal().Query(page, pageSize).Count();
        //    var data = new SysInterfaceDal().QueryDBobj(exp, page, pageSize).Count();
        //    return data;
        //}
    }
}
