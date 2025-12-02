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
    public class ScheduleTimeBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="json"></param>
        public void tt1(scheduletime t)
        {
            new ScheduleTimeDal().Insert(t);
        }

        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="json"></param>
        public void dd1(string json = "")
        {
            scheduletime t = JsonConvert.DeserializeObject<scheduletime>(json);
            new ScheduleTimeDal().Delete(t);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="json"></param>
        public void dd2(string json = "")
        {
            List<scheduletime> t = JsonConvert.DeserializeObject<List<scheduletime>>(json);
            new ScheduleTimeDal().DeleteList(t);
        }

        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="json"></param>
        public void uu1(scheduletime t)
        {
            new ScheduleTimeDal().Update(t);
        }
        /// <summary>
        /// 条件修改
        /// </summary>
        /// <param name="json"></param>
        public void uu2(scheduletime sche)
        {
            Dictionary<string, object> dc = new Dictionary<string, object>();
            //dc.Add("name", sche.name);
            //dc.Add("timemm", sche.timemm);
            dc.Add("lasttime", sche.lasttime);
            //dc.Add("tasktype", sche.tasktype);
            //dc.Add("pointcodepath", sche.pointcodepath);
            new ScheduleTimeDal().UpdateDBobj(dc, "scheduletime", "id", sche.id);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询整张表
        /// </summary>
        /// <returns></returns>
        public List<scheduletime> qq1(int page = 1, int limit = 1000000)
        {
            List<scheduletime> tt = new ScheduleTimeDal().Query(page, limit);
            return tt;
        }
        public long qq1Count()
        {
            long count = new ScheduleTimeDal().QueryCount();
            return count;
        }
        /// <summary>
        /// 条件查询
        /// </summary>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        /// <returns></returns>
        public List<scheduletime> qq21(string tableName, string key, object val, int page = 1, int limit = 1000000)
        {
            var data = new ScheduleTimeDal().QueryDBobj1(tableName, key, val, page, limit);
            return data;
        }
        public List<scheduletime> qq2(string tableName, string key, object val, int page = 1, int limit = 1000000)
        {
            var data = new ScheduleTimeDal().QueryDBobj(tableName, key, val, page, limit);
            return data;
        }
        public long qq2Count(string tableName, string key, string val)
        {
            long count = new ScheduleTimeDal().QueryDBobjCount(tableName, key, val);
            return count;
        }
        /// <summary>
        /// 条件查询
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public List<scheduletime> qq3(string json = "")
        {
            Test tt = new Test { Starttime = "2024/9/10 16:14:41", Updatetime = "2024/9/10 16:14:41" };
            string jsonString = JsonConvert.SerializeObject(tt);

            scheduletime test = JsonConvert.DeserializeObject<scheduletime>(jsonString);//(json);
            Expressionable<scheduletime> exp = new Expressionable<scheduletime>();
            if (test.id != 0) exp.And(o => o.id == test.id);
            if (!string.IsNullOrEmpty(test.name)) exp.And(o => o.name == test.name);
            if (test.timemm != 0) exp.And(o => o.timemm == test.timemm);
            if (!string.IsNullOrEmpty(test.tasktype)) exp.And(o => o.tasktype == test.tasktype);
            if (test.pointcodepath.Length != 0) exp.And(o => o.pointcodepath == test.pointcodepath);
            if (!string.IsNullOrEmpty(test.taskcode)) exp.And(o => o.taskcode == test.taskcode);

            var data = new ScheduleTimeDal().QueryDBobj(exp);
            return data;
        }
        /// <summary>
        /// 条件模糊查询
        /// </summary>
        /// <param name="test"></param>
        /// <returns></returns>
        public List<scheduletime> qq4(string json = "")
        {
            scheduletime tt = new scheduletime { name = "y" };
            string jsonString = JsonConvert.SerializeObject(tt);

            scheduletime test = JsonConvert.DeserializeObject<scheduletime>(json);
            Expressionable<scheduletime> exp = new Expressionable<scheduletime>();
            if (!string.IsNullOrEmpty(test.name)) exp.And(o => o.name.Contains(test.name));
            if (test.timemm != 0) exp.And(o => o.timemm == test.timemm);
            if (!string.IsNullOrEmpty(test.tasktype)) exp.And(o => o.tasktype.Contains(test.tasktype));
            if (!string.IsNullOrEmpty(test.taskcode)) exp.And(o => o.taskcode.Contains(test.taskcode));

            var data = new ScheduleTimeDal().QueryDBobj(exp);
            return data;
        }
        #endregion

    }
}
