using BLL;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace LCS.Controllers
{
    public class ReportFromController : Controller
    {
        /// <summary>
        /// 出库详情显示
        /// </summary>
        /// <returns></returns>
        public ActionResult OutMessageView()
        {
            return View();
        }








        /// <summary>
        /// 首页统计数据
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public ActionResult WelcomeViewData()
        {
            try
            {
                List<outtaskinfo> Alltask = new OutTaskSqlBll().QueryOutTaskByTime(DateTime.Today, DateTime.Today.AddDays(1));
                List<usninfo> Allusn = new USNSqlBll().QueryUSNExpFuzzy(new usninfo { boxcell = "K" });
                FristViewInfo viewInfo = new FristViewInfo();

                viewInfo.OutOrderTotal = Alltask.Where(o => o.tasktype == "OUT").Count();
                viewInfo.OutOrderUnfinished = Alltask.Where(o => o.tasktype == "OUT" && o.endtime < DateTime.Today).Count();
                viewInfo.INOrderTotal = Alltask.Where(o => o.tasktype == "IN").Count();
                viewInfo.INOrderUnfinished = Alltask.Where(o => o.tasktype == "IN" && o.endtime < DateTime.Today).Count();
                viewInfo.TallyOrderTotal = Alltask.Where(o => o.tasktype == "TALLY").Count();
                viewInfo.TallyOrderUnfinished = Alltask.Where(o => o.tasktype == "TALLY" && o.endtime < DateTime.Today).Count();
                viewInfo.InventoryTotal = Allusn.Count;
                viewInfo.Inventory = Allusn.Count;

                return Json(new { code = 200, msg = $"Success!", data = viewInfo }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"后台处理异常！请求内容" }, JsonRequestBehavior.AllowGet);
            }
        }
    }
    public class FristViewInfo
    {
        /// <summary>
        /// 出库任务总数
        /// </summary>
        public int OutOrderTotal { get; set; }
        /// <summary>
        /// 入库任务总数
        /// </summary>
        public int INOrderTotal { get; set; }
        /// <summary>
        /// 理货任务总数
        /// </summary>
        public int TallyOrderTotal { get; set; }
        /// <summary>
        /// 库存总数
        /// </summary>
        public int InventoryTotal { get; set; }
        /// <summary>
        /// 出库任务未完成
        /// </summary>
        public int OutOrderUnfinished { get; set; }
        /// <summary>
        /// 入库任务未完成
        /// </summary>
        public int INOrderUnfinished { get; set; }
        /// <summary>
        /// 理货任务未完成
        /// </summary>
        public int TallyOrderUnfinished { get; set; }
        /// <summary>
        /// 库存
        /// </summary>
        public int Inventory { get; set; }

    }
}