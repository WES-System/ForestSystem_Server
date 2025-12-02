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
    public class TaskQueuesSqlBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddTaskQueues(taskqueues data)
        {
            return await new TaskQueuesSqlDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="data"></param>
        public async Task<int> AddTaskQueuesList(List<taskqueues> data)
        {
            return await new TaskQueuesSqlDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteTaskQueues(taskqueues data)
        {
            return new TaskQueuesSqlDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public int DeleteTaskQueuesList(List<taskqueues> data)
        {
            return new TaskQueuesSqlDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public int UpdateTaskQueues(taskqueues data)
        {
            return new TaskQueuesSqlDal().Update(data);
        }
        public int UpdateTaskQueuesList(List<taskqueues> data)
        {
            return new TaskQueuesSqlDal().UpdateList(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public int UpdateTaskQueuesObj(Dictionary<string, object> data, string key, object val)
        {
            return new TaskQueuesSqlDal().UpdateDBobj(data, "taskqueues", key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<taskqueues> QueryTaskQueues(int page = 1, int pageSize = 1000000)
        {
            List<taskqueues> data = new TaskQueuesSqlDal().Query(page, pageSize).ToList(); ;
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
        public List<taskqueues> QueryTaskQueuesObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new TaskQueuesSqlDal().QueryDBobj("taskqueues", key, val, page, pageSize).ToList(); ;
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="tq"></param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<taskqueues> QueryTaskQueuesExp(taskqueues tq, int page = 1, int pageSize = 1000000)
        {
            Expressionable<taskqueues> exp = new Expressionable<taskqueues>();
            if (tq.id != 0) exp.And(o => o.id == tq.id);
            if (!string.IsNullOrEmpty(tq.taskcode)) exp.And(o => o.taskcode == tq.taskcode);
            if (!string.IsNullOrEmpty(tq.tasktype)) exp.And(o => o.tasktype == tq.tasktype);
            if (!string.IsNullOrEmpty(tq.startpoint)) exp.And(o => o.startpoint == tq.startpoint);
            if (!string.IsNullOrEmpty(tq.endpoint)) exp.And(o => o.endpoint == tq.endpoint);
            if (!string.IsNullOrEmpty(tq.cfd)) exp.And(o => o.cfd == tq.cfd);
            if (!string.IsNullOrEmpty(tq.line)) exp.And(o => o.line == tq.line);
            //if (!string.IsNullOrEmpty(tq.lane)) exp.And(o => o.lane == tq.lane);
            if (!string.IsNullOrEmpty(tq.carriercode)) exp.And(o => o.carriercode == tq.carriercode);
            if (!string.IsNullOrEmpty(tq.ittaskcode)) exp.And(o => o.ittaskcode == tq.ittaskcode);
            if (!string.IsNullOrEmpty(tq.ittasktype)) exp.And(o => o.ittasktype == tq.ittasktype);
            if (!string.IsNullOrEmpty(tq.starttime)) exp.And(o => o.starttime == tq.starttime);
            if (!string.IsNullOrEmpty(tq.flag)) exp.And(o => o.flag == tq.flag);
            if (!string.IsNullOrEmpty(tq.isarrive)) exp.And(o => o.isarrive == tq.isarrive);
            if (!string.IsNullOrEmpty(tq.issendmb)) exp.And(o => o.issendmb == tq.issendmb);
            if (!string.IsNullOrEmpty(tq.outflag)) exp.And(o => o.outflag==tq.outflag);
            if (tq.priority != 0) exp.And(o => o.priority == tq.priority);
            if (exp.ToExpression().ToString() == "it => True") return new List<taskqueues>();
            var data = new TaskQueuesSqlDal().QueryDBobj(exp, page, pageSize).ToList();
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="tq">tq</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<taskqueues> QueryTaskQueuesFuzzy(taskqueues tq, int page = 1, int pageSize = 1000000)
        {
            Expressionable<taskqueues> exp = new Expressionable<taskqueues>();
            if (tq.id != 0) exp.And(o => o.id == tq.id);
            if (!string.IsNullOrEmpty(tq.taskcode)) exp.And(o => o.taskcode.Contains(tq.taskcode));
            if (!string.IsNullOrEmpty(tq.tasktype)) exp.And(o => o.tasktype.Contains(tq.tasktype));
            if (!string.IsNullOrEmpty(tq.ittaskcode)) exp.And(o => o.ittaskcode.Contains(tq.ittaskcode));
            if (!string.IsNullOrEmpty(tq.ittasktype)) exp.And(o => o.ittasktype.Contains(tq.ittasktype));
            if (!string.IsNullOrEmpty(tq.tasktype)) exp.And(o => o.tasktype.Contains(tq.tasktype));
            if (!string.IsNullOrEmpty(tq.startpoint)) exp.And(o => o.startpoint.Contains(tq.startpoint));
            if (!string.IsNullOrEmpty(tq.endpoint)) exp.And(o => o.endpoint.Contains(tq.endpoint));
            if (!string.IsNullOrEmpty(tq.cfd)) exp.And(o => o.cfd.Contains(tq.cfd));
            if (!string.IsNullOrEmpty(tq.line)) exp.And(o => o.line.Contains(tq.line));
            //if (!string.IsNullOrEmpty(tq.lane)) exp.And(o => o.lane.Contains(tq.lane));
            if (!string.IsNullOrEmpty(tq.carriercode)) exp.And(o => o.carriercode.Contains(tq.carriercode));
            if (!string.IsNullOrEmpty(tq.flag)) exp.And(o => o.flag.Contains(tq.flag));
            if (!string.IsNullOrEmpty(tq.outflag)) exp.And(o => o.outflag.Contains(tq.outflag));
            if (tq.priority != 0) exp.And(o => o.priority == tq.priority);
            if (exp.ToExpression().ToString() == "it => True") return new TaskQueuesSqlDal().Query(page, pageSize);
            var data = new TaskQueuesSqlDal().QueryDBobj(exp, page, pageSize).ToList();
            return data;
        }
        public List<taskqueues> QueryTaskQueuesFuzzy(taskqueues tq, ref int totalNumber, ref int totalPage, int page = 1, int pageSize = 1000000)
        {
            Expressionable<taskqueues> exp = new Expressionable<taskqueues>();
            if (tq.id != 0) exp.And(o => o.id == tq.id);
            if (!string.IsNullOrEmpty(tq.taskcode)) exp.And(o => o.taskcode.Contains(tq.taskcode));
            if (!string.IsNullOrEmpty(tq.tasktype)) exp.And(o => o.tasktype.Contains(tq.tasktype));
            if (!string.IsNullOrEmpty(tq.ittaskcode)) exp.And(o => o.ittaskcode.Contains(tq.ittaskcode));
            if (!string.IsNullOrEmpty(tq.ittasktype)) exp.And(o => o.ittasktype.Contains(tq.ittasktype));
            if (!string.IsNullOrEmpty(tq.tasktype)) exp.And(o => o.tasktype.Contains(tq.tasktype));
            if (!string.IsNullOrEmpty(tq.startpoint)) exp.And(o => o.startpoint.Contains(tq.startpoint));
            if (!string.IsNullOrEmpty(tq.endpoint)) exp.And(o => o.endpoint.Contains(tq.endpoint));
            if (!string.IsNullOrEmpty(tq.cfd)) exp.And(o => o.cfd.Contains(tq.cfd));
            if (!string.IsNullOrEmpty(tq.line)) exp.And(o => o.line.Contains(tq.line));
            //if (!string.IsNullOrEmpty(tq.lane)) exp.And(o => o.lane.Contains(tq.lane));
            if (!string.IsNullOrEmpty(tq.carriercode)) exp.And(o => o.carriercode.Contains(tq.carriercode));
            if (!string.IsNullOrEmpty(tq.flag)) exp.And(o => o.flag.Contains(tq.flag));
            if (!string.IsNullOrEmpty(tq.outflag)) exp.And(o => o.outflag.Contains(tq.outflag));
            if (tq.priority != 0) exp.And(o => o.priority == tq.priority);
            if (exp.ToExpression().ToString() == "it => True") return new TaskQueuesSqlDal().Query(page, pageSize, ref totalNumber, ref totalPage);
            var data = new TaskQueuesSqlDal().QueryDBobj(exp, page, pageSize, ref totalNumber, ref totalPage).ToList();
            return data;
        }
        #endregion


        /// <summary>
        /// [定制化功能] 模糊多条件查询得到的count
        /// </summary>
        /// <param name="tq">tq</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public long QueryTaskQueuesFuzzyCount(taskqueues tq, int page = 1, int pageSize = 1000000)
        {
            Expressionable<taskqueues> exp = new Expressionable<taskqueues>();
            if (tq.id != 0) exp.And(o => o.id == tq.id);
            if (!string.IsNullOrEmpty(tq.taskcode)) exp.And(o => o.taskcode.Contains(tq.taskcode));
            if (!string.IsNullOrEmpty(tq.tasktype)) exp.And(o => o.tasktype.Contains(tq.tasktype));
            if (!string.IsNullOrEmpty(tq.ittaskcode)) exp.And(o => o.ittaskcode.Contains(tq.ittaskcode));
            if (!string.IsNullOrEmpty(tq.ittasktype)) exp.And(o => o.ittasktype.Contains(tq.ittasktype));
            if (!string.IsNullOrEmpty(tq.tasktype)) exp.And(o => o.tasktype.Contains(tq.tasktype));
            if (!string.IsNullOrEmpty(tq.startpoint)) exp.And(o => o.startpoint.Contains(tq.startpoint));
            if (!string.IsNullOrEmpty(tq.endpoint)) exp.And(o => o.endpoint.Contains(tq.endpoint));
            if (!string.IsNullOrEmpty(tq.cfd)) exp.And(o => o.cfd.Contains(tq.cfd));
            if (!string.IsNullOrEmpty(tq.line)) exp.And(o => o.line.Contains(tq.line));
            //if (!string.IsNullOrEmpty(tq.lane)) exp.And(o => o.lane.Contains(tq.lane));
            if (!string.IsNullOrEmpty(tq.carriercode)) exp.And(o => o.carriercode.Contains(tq.carriercode));
            if (!string.IsNullOrEmpty(tq.flag)) exp.And(o => o.flag.Contains(tq.flag));
            if (!string.IsNullOrEmpty(tq.outflag)) exp.And(o => o.outflag.Contains(tq.outflag));
            if (tq.priority != 0) exp.And(o => o.priority == tq.priority);
            if (exp.ToExpression().ToString() == "it => True") return new TaskQueuesSqlDal().Query(page, pageSize).Count();
            var data = new TaskQueuesSqlDal().QueryDBobj(exp, page, pageSize).ToList().Count();
            return data;
        }
    }
}
