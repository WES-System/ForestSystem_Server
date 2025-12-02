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
    public class CloseBoxQueuesSqlBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddCloseBoxQueues(closeboxqueues data)
        {
            return await new CloseBoxQueuesSqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddCloseBoxQueuesList(List<closeboxqueues> data)
        {
            return await new CloseBoxQueuesSqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteCloseBoxQueues(closeboxqueues data)
        {
            return new CloseBoxQueuesSqlDal().Delete(data);
        }
        public int DeleteCloseBoxQueuesObj(string key, object val)
        {
            return new CloseBoxQueuesSqlDal().DeleteDBObj("closeboxqueues", key, val);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteCloseBoxQueuesList(List<closeboxqueues> data)
        {
            return new CloseBoxQueuesSqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateCloseBoxQueues(closeboxqueues data)
        {
            return new CloseBoxQueuesSqlDal().Update(data);
        }
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateCloseBoxQueuesList(List<closeboxqueues> data)
        {
            return new CloseBoxQueuesSqlDal().UpdateList(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public int UpdateCloseBoxQueuesObj(Dictionary<string, object> data, string key, object val)
        {
            return new CloseBoxQueuesSqlDal().UpdateDBobj(data, "closeboxqueues", key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<closeboxqueues> QueryCloseBoxQueues(int page = 1, int pageSize = 1000000)
        {
            List<closeboxqueues> data = new CloseBoxQueuesSqlDal().Query(page, pageSize);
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
        public List<closeboxqueues> QueryCloseBoxQueuesObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new CloseBoxQueuesSqlDal().QueryDBobj("closeboxqueues", key, val, page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="cbq">cbq</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<closeboxqueues> QueryCloseBoxQueuesExp(closeboxqueues cbq, int page = 1, int pageSize = 1000000)
        {
            Expressionable<closeboxqueues> exp = new Expressionable<closeboxqueues>();
            if (cbq.id != 0) exp.And(o => o.id == cbq.id);
            if (!string.IsNullOrEmpty(cbq.box)) exp.And(o => o.box == cbq.box);
            if (!string.IsNullOrEmpty(cbq.line)) exp.And(o => o.line == cbq.line);
            if (!string.IsNullOrEmpty(cbq.flag)) exp.And(o => o.flag == cbq.flag);
            if (cbq.priority > 0) exp.And(o => o.priority == cbq.priority);
            if (!string.IsNullOrEmpty(cbq.cfd)) exp.And(o => o.cfd == cbq.cfd);
            if (exp.ToExpression().ToString() == "it => True") return new List<closeboxqueues>();
            var data = new CloseBoxQueuesSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="cbq">cbq</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<closeboxqueues> QueryCloseBoxQueuesFuzzy(closeboxqueues cbq, int page = 1, int pageSize = 1000000)
        {
            Expressionable<closeboxqueues> exp = new Expressionable<closeboxqueues>();
            if (cbq.id != 0) exp.And(o => o.id == cbq.id);
            if (!string.IsNullOrEmpty(cbq.box)) exp.And(o => o.box.Contains(cbq.box));
            if (!string.IsNullOrEmpty(cbq.line)) exp.And(o => o.line.Contains(cbq.line));
            if (!string.IsNullOrEmpty(cbq.flag)) exp.And(o => o.flag.Contains(cbq.flag));
            if (cbq.priority > 0) exp.And(o => o.priority == cbq.priority);
            if (!string.IsNullOrEmpty(cbq.cfd)) exp.And(o => o.cfd.Contains(cbq.cfd));
            if (exp.ToExpression().ToString() == "it => True") return new CloseBoxQueuesSqlDal().Query(page, pageSize);
            var data = new CloseBoxQueuesSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        public List<closeboxqueues> QueryCloseBoxQueuesFuzzy(closeboxqueues cbq, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            Expressionable<closeboxqueues> exp = new Expressionable<closeboxqueues>();
            if (cbq.id != 0) exp.And(o => o.id == cbq.id);
            if (!string.IsNullOrEmpty(cbq.box)) exp.And(o => o.box.Contains(cbq.box));
            if (!string.IsNullOrEmpty(cbq.line)) exp.And(o => o.line.Contains(cbq.line));
            if (!string.IsNullOrEmpty(cbq.flag)) exp.And(o => o.flag.Contains(cbq.flag));
            if (cbq.priority > 0) exp.And(o => o.priority == cbq.priority);
            if (!string.IsNullOrEmpty(cbq.cfd)) exp.And(o => o.cfd.Contains(cbq.cfd));
            if (exp.ToExpression().ToString() == "it => True") return new CloseBoxQueuesSqlDal().Query(page, pageSize, ref totalNumber, ref totalPage);
            var data = new CloseBoxQueuesSqlDal().QueryDBobj(exp, page, pageSize, ref totalNumber, ref totalPage);
            return data;
        }
        #endregion

        /// <summary>
        /// [定制化功能] 模糊多条件查询得到的count
        /// </summary>
        /// <param name="cbq">cbq</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public long QueryCloseBoxQueuesFuzzyCount(closeboxqueues cbq, int page = 1, int pageSize = 1000000)
        {
            Expressionable<closeboxqueues> exp = new Expressionable<closeboxqueues>();
            if (cbq.id != 0) exp.And(o => o.id == cbq.id);
            if (!string.IsNullOrEmpty(cbq.box)) exp.And(o => o.box.Contains(cbq.box));
            if (!string.IsNullOrEmpty(cbq.line)) exp.And(o => o.line.Contains(cbq.line));
            if (!string.IsNullOrEmpty(cbq.flag)) exp.And(o => o.flag.Contains(cbq.flag));
            if (cbq.priority > 0) exp.And(o => o.priority == cbq.priority);
            if (!string.IsNullOrEmpty(cbq.cfd)) exp.And(o => o.cfd.Contains(cbq.cfd));
            if (exp.ToExpression().ToString() == "it => True") return new CloseBoxQueuesSqlDal().Query(page, pageSize).Count();
            var data = new CloseBoxQueuesSqlDal().QueryDBobj(exp, page, pageSize).Count();
            return data;
        }
    }
}
