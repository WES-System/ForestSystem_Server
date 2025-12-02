using DAL;
using Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class PlanTimeBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="json"></param>
        public void tt1(plantime t)
        {
            new PlanTimeDal().Insert(t);
        }

        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="json"></param>
        public void dd1(string json = "")
        {
            plantime t = JsonConvert.DeserializeObject<plantime>(json);
            new PlanTimeDal().Delete(t);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="json"></param>
        public void dd2(string json = "")
        {
            List<plantime> t = JsonConvert.DeserializeObject<List<plantime>>(json);
            new PlanTimeDal().DeleteList(t);
        }

        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="json"></param>
        public void uu1(plantime t)
        {
            new PlanTimeDal().Update(t);
        }
        /// <summary>
        /// 条件修改
        /// </summary>
        /// <param name="json"></param>
        public void uu2(plantime plan)
        {
            Dictionary<string, object> dc = new Dictionary<string, object>();
            dc.Add("datetime", plan.datetime);
            new PlanTimeDal().UpdateDBobj(dc, "plantime", "name", plan.name);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询整张表
        /// </summary>
        /// <returns></returns>
        public List<plantime> qq1(int page = 1, int limit = 1000000)
        {
            List<plantime> tt = new PlanTimeDal().Query();
            return tt;
        }
        public long qq1Count()
        {
            long count = new PlanTimeDal().QueryCount();
            return count;
        }
        #endregion

    }
}
