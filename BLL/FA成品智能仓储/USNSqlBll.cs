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
    public class USNSqlBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddUSN(usninfo data)
        {
            return await new USNSqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddUSNList(List<usninfo> data)
        {
            return await new USNSqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteUSN(usninfo data)
        {
            return new USNSqlDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteUSNList(List<usninfo> data)
        {
            return new USNSqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateUSN(usninfo data)
        {
            return new USNSqlDal().Update(data);
        }
        public int UpdateUSNList(List<usninfo> data)
        {
            return new USNSqlDal().UpdateList(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public int UpdateUSNObj(Dictionary<string, object> data, string key, object val)
        {
            return new USNSqlDal().UpdateDBobj(data, "usninfo", key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<usninfo> QueryUSN(int page = 1, int pageSize = 1000000)
        {
            List<usninfo> data = new USNSqlDal().Query(page, pageSize);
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
        public List<usninfo> QueryUSNObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new USNSqlDal().QueryDBobj("usninfo", key, val, page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="usn">usn</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<usninfo> QueryUSNExp(usninfo usn, int page = 1, int pageSize = 1000000)
        {
            Expressionable<usninfo> exp = new Expressionable<usninfo>();
            if (usn.id != 0) exp.And(o => o.id == usn.id);
            if (!string.IsNullOrEmpty(usn.usn)) exp.And(o => o.usn == usn.usn);
            if (!string.IsNullOrEmpty(usn.so)) exp.And(o => o.so == usn.so);
            if (!string.IsNullOrEmpty(usn.motype)) exp.And(o => o.motype == usn.motype);
            if (!string.IsNullOrEmpty(usn.storeloc)) exp.And(o => o.storeloc == usn.storeloc);
            if (!string.IsNullOrEmpty(usn.upn)) exp.And(o => o.upn == usn.upn);
            if (!string.IsNullOrEmpty(usn.batchid)) exp.And(o => o.batchid == usn.batchid);
            if (!string.IsNullOrEmpty(usn.mcid)) exp.And(o => o.mcid == usn.mcid);
            if (!string.IsNullOrEmpty(usn.area)) exp.And(o => o.area == usn.area);
            if (!string.IsNullOrEmpty(usn.key)) exp.And(o => o.key == usn.key);
            if (!string.IsNullOrEmpty(usn.lastusnflag)) exp.And(o => o.lastusnflag == usn.lastusnflag);
            if (!string.IsNullOrEmpty(usn.onlyoneusnflag)) exp.And(o => o.onlyoneusnflag == usn.onlyoneusnflag);
            if (!string.IsNullOrEmpty(usn.packingslip)) exp.And(o => o.packingslip == usn.packingslip);
            if (!string.IsNullOrEmpty(usn.packingtype)) exp.And(o => o.packingtype == usn.packingtype);
            if (!string.IsNullOrEmpty(usn.cartonid)) exp.And(o => o.cartonid == usn.cartonid);
            if (usn.usnqtybycarton != 0) exp.And(o => o.usnqtybycarton == usn.usnqtybycarton);
            if (usn.qtyper != 0) exp.And(o => o.qtyper == usn.qtyper);
            if (!string.IsNullOrEmpty(usn.specialupnflag)) exp.And(o => o.specialupnflag == usn.specialupnflag);
            if (!string.IsNullOrEmpty(usn.line)) exp.And(o => o.line == usn.line);
            if (!string.IsNullOrEmpty(usn.mo)) exp.And(o => o.mo == usn.mo);
            if (!string.IsNullOrEmpty(usn.modelfamily)) exp.And(o => o.modelfamily == usn.modelfamily);
            if (!string.IsNullOrEmpty(usn.plant)) exp.And(o => o.plant == usn.plant);
            if (!string.IsNullOrEmpty(usn.forwms)) exp.And(o => o.forwms == usn.forwms);
            if (!string.IsNullOrEmpty(usn.boxcell)) exp.And(o => o.boxcell == usn.boxcell);
            if (exp.ToExpression().ToString() == "it => True") return new List<usninfo>();
            var data = new USNSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="usn">usn</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<usninfo> QueryUSNExpFuzzy(usninfo usn, int page = 1, int pageSize = 1000000)
        {
            Expressionable<usninfo> exp = new Expressionable<usninfo>();
            if (usn.id != 0) exp.And(o => o.id == usn.id);
            if (!string.IsNullOrEmpty(usn.usn)) exp.And(o => o.usn.Contains(usn.usn));
            if (!string.IsNullOrEmpty(usn.so)) exp.And(o => o.so.Contains(usn.so));
            if (!string.IsNullOrEmpty(usn.motype)) exp.And(o => o.motype.Contains(usn.motype));
            if (!string.IsNullOrEmpty(usn.storeloc)) exp.And(o => o.storeloc.Contains(usn.storeloc));
            if (!string.IsNullOrEmpty(usn.upn)) exp.And(o => o.upn.Contains(usn.upn));
            if (!string.IsNullOrEmpty(usn.batchid)) exp.And(o => o.batchid.Contains(usn.batchid));
            if (!string.IsNullOrEmpty(usn.mcid)) exp.And(o => o.mcid.Contains(usn.mcid));
            if (!string.IsNullOrEmpty(usn.area)) exp.And(o => o.area.Contains(usn.area));
            if (!string.IsNullOrEmpty(usn.key)) exp.And(o => o.key.Contains(usn.key));
            if (!string.IsNullOrEmpty(usn.lastusnflag)) exp.And(o => o.lastusnflag.Contains(usn.lastusnflag));
            if (!string.IsNullOrEmpty(usn.onlyoneusnflag)) exp.And(o => o.onlyoneusnflag.Contains(usn.onlyoneusnflag));
            if (!string.IsNullOrEmpty(usn.packingslip)) exp.And(o => o.packingslip.Contains(usn.packingslip));
            if (!string.IsNullOrEmpty(usn.packingtype)) exp.And(o => o.packingtype.Contains(usn.packingtype));
            if (!string.IsNullOrEmpty(usn.cartonid)) exp.And(o => o.cartonid.Contains(usn.cartonid));
            if (usn.usnqtybycarton != 0) exp.And(o => o.usnqtybycarton == usn.usnqtybycarton);
            if (usn.qtyper != 0) exp.And(o => o.qtyper == usn.qtyper);
            if (!string.IsNullOrEmpty(usn.specialupnflag)) exp.And(o => o.specialupnflag.Contains(usn.specialupnflag));
            if (!string.IsNullOrEmpty(usn.line)) exp.And(o => o.line.Contains(usn.line));
            if (!string.IsNullOrEmpty(usn.mo)) exp.And(o => o.mo.Contains(usn.mo));
            if (!string.IsNullOrEmpty(usn.modelfamily)) exp.And(o => o.modelfamily.Contains(usn.modelfamily));
            if (!string.IsNullOrEmpty(usn.plant)) exp.And(o => o.plant.Contains(usn.plant));
            if (!string.IsNullOrEmpty(usn.forwms)) exp.And(o => o.forwms.Contains(usn.forwms));
            if (!string.IsNullOrEmpty(usn.boxcell)) exp.And(o => o.boxcell.Contains(usn.boxcell));
            if (exp.ToExpression().ToString() == "it => True") return new USNSqlDal().Query(page, pageSize);
            var data = new USNSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        public List<usninfo> QueryUSNExpFuzzy(usninfo usn, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            Expressionable<usninfo> exp = new Expressionable<usninfo>();
            if (usn.id != 0) exp.And(o => o.id == usn.id);
            if (!string.IsNullOrEmpty(usn.usn)) exp.And(o => o.usn.Contains(usn.usn));
            if (!string.IsNullOrEmpty(usn.so)) exp.And(o => o.so.Contains(usn.so));
            if (!string.IsNullOrEmpty(usn.motype)) exp.And(o => o.motype.Contains(usn.motype));
            if (!string.IsNullOrEmpty(usn.storeloc)) exp.And(o => o.storeloc.Contains(usn.storeloc));
            if (!string.IsNullOrEmpty(usn.upn)) exp.And(o => o.upn.Contains(usn.upn));
            if (!string.IsNullOrEmpty(usn.batchid)) exp.And(o => o.batchid.Contains(usn.batchid));
            if (!string.IsNullOrEmpty(usn.mcid)) exp.And(o => o.mcid.Contains(usn.mcid));
            if (!string.IsNullOrEmpty(usn.area)) exp.And(o => o.area.Contains(usn.area));
            if (!string.IsNullOrEmpty(usn.key)) exp.And(o => o.key.Contains(usn.key));
            if (!string.IsNullOrEmpty(usn.lastusnflag)) exp.And(o => o.lastusnflag.Contains(usn.lastusnflag));
            if (!string.IsNullOrEmpty(usn.onlyoneusnflag)) exp.And(o => o.onlyoneusnflag.Contains(usn.onlyoneusnflag));
            if (!string.IsNullOrEmpty(usn.packingslip)) exp.And(o => o.packingslip.Contains(usn.packingslip));
            if (!string.IsNullOrEmpty(usn.packingtype)) exp.And(o => o.packingtype.Contains(usn.packingtype));
            if (!string.IsNullOrEmpty(usn.cartonid)) exp.And(o => o.cartonid.Contains(usn.cartonid));
            if (usn.usnqtybycarton != 0) exp.And(o => o.usnqtybycarton == usn.usnqtybycarton);
            if (usn.qtyper != 0) exp.And(o => o.qtyper == usn.qtyper);
            if (!string.IsNullOrEmpty(usn.specialupnflag)) exp.And(o => o.specialupnflag.Contains(usn.specialupnflag));
            if (!string.IsNullOrEmpty(usn.line)) exp.And(o => o.line.Contains(usn.line));
            if (!string.IsNullOrEmpty(usn.mo)) exp.And(o => o.mo.Contains(usn.mo));
            if (!string.IsNullOrEmpty(usn.modelfamily)) exp.And(o => o.modelfamily.Contains(usn.modelfamily));
            if (!string.IsNullOrEmpty(usn.plant)) exp.And(o => o.plant.Contains(usn.plant));
            if (!string.IsNullOrEmpty(usn.forwms)) exp.And(o => o.forwms.Contains(usn.forwms));
            if (!string.IsNullOrEmpty(usn.boxcell)) exp.And(o => o.boxcell.Contains(usn.boxcell));
            if (exp.ToExpression().ToString() == "it => True") return new USNSqlDal().Query(page, pageSize, ref totalNumber, ref totalPage);
            var data = new USNSqlDal().QueryDBobj(exp, page, pageSize, ref totalNumber, ref totalPage);
            return data;
        }
        #endregion


        ///// <summary>
        ///// [定制化功能] 模糊多条件查询得到的count
        ///// </summary>
        ///// <param name="usn">usn</param>
        ///// <param name="page">当前页码，默认为1</param>
        ///// <param name="pageSize">每页显示条数，默认为1000000</param>
        ///// <returns></returns>
        //public long QueryUSNExpFuzzyCount(usninfo usn, int page = 1, int pageSize = 1000000)
        //{
        //    Expressionable<usninfo> exp = new Expressionable<usninfo>();
        //    if (usn.id != 0) exp.And(o => o.id == usn.id);
        //    if (!string.IsNullOrEmpty(usn.usn)) exp.And(o => o.usn.Contains(usn.usn));
        //    if (!string.IsNullOrEmpty(usn.so)) exp.And(o => o.so.Contains(usn.so));
        //    if (!string.IsNullOrEmpty(usn.motype)) exp.And(o => o.motype.Contains(usn.motype));
        //    if (!string.IsNullOrEmpty(usn.storeloc)) exp.And(o => o.storeloc.Contains(usn.storeloc));
        //    if (!string.IsNullOrEmpty(usn.upn)) exp.And(o => o.upn.Contains(usn.upn));
        //    if (!string.IsNullOrEmpty(usn.batchid)) exp.And(o => o.batchid.Contains(usn.batchid));
        //    if (!string.IsNullOrEmpty(usn.mcid)) exp.And(o => o.mcid.Contains(usn.mcid));
        //    if (!string.IsNullOrEmpty(usn.area)) exp.And(o => o.area.Contains(usn.area));
        //    if (!string.IsNullOrEmpty(usn.key)) exp.And(o => o.key.Contains(usn.key));
        //    if (!string.IsNullOrEmpty(usn.lastusnflag)) exp.And(o => o.lastusnflag.Contains(usn.lastusnflag));
        //    if (!string.IsNullOrEmpty(usn.onlyoneusnflag)) exp.And(o => o.onlyoneusnflag.Contains(usn.onlyoneusnflag));
        //    if (!string.IsNullOrEmpty(usn.packingslip)) exp.And(o => o.packingslip.Contains(usn.packingslip));
        //    if (!string.IsNullOrEmpty(usn.packingtype)) exp.And(o => o.packingtype.Contains(usn.packingtype));
        //    if (!string.IsNullOrEmpty(usn.cartonid)) exp.And(o => o.cartonid.Contains(usn.cartonid));
        //    if (usn.usnqtybycarton != 0) exp.And(o => o.usnqtybycarton == usn.usnqtybycarton);
        //    if (usn.qtyper != 0) exp.And(o => o.qtyper == usn.qtyper);
        //    if (!string.IsNullOrEmpty(usn.specialupnflag)) exp.And(o => o.specialupnflag.Contains(usn.specialupnflag));
        //    if (!string.IsNullOrEmpty(usn.line)) exp.And(o => o.line.Contains(usn.line));
        //    if (!string.IsNullOrEmpty(usn.mo)) exp.And(o => o.mo.Contains(usn.mo));
        //    if (!string.IsNullOrEmpty(usn.modelfamily)) exp.And(o => o.modelfamily.Contains(usn.modelfamily));
        //    if (!string.IsNullOrEmpty(usn.plant)) exp.And(o => o.plant.Contains(usn.plant));
        //    if (!string.IsNullOrEmpty(usn.forwms)) exp.And(o => o.forwms.Contains(usn.forwms));
        //    if (!string.IsNullOrEmpty(usn.boxcell)) exp.And(o => o.boxcell.Contains(usn.boxcell));
        //    if (exp.ToExpression().ToString() == "it => True") return new USNSqlDal().Query(page, pageSize).Count();
        //    var data = new USNSqlDal().QueryDBobj(exp, page, pageSize).Count();
        //    return data;
        //}

        /// <summary>
        /// [定制化功能] 根据usnList批量查询usninfo表里的数据
        /// </summary>
        /// <param name="usnList">usninfo的usns</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<usninfo> QueryUSNExpUsnList(List<string> usnList, int page = 1, int pageSize = 1000000)
        {
            try {
            Expressionable<usninfo> exp = new Expressionable<usninfo>();

            exp.And(o => usnList.Contains(o.usn));
            var data = new USNSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
            }
            catch { return null; }
        }
    }
}
