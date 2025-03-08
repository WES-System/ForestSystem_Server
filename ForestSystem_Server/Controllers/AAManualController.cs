using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ForestSystem_Server.Controllers
{
    public class ManualController : Controller
    {
        /// <summary>
        /// 初始化UI
        /// </summary>
        /// <returns></returns>
        public ActionResult Init()
        {
            return View();
        }

        /// <summary>
        /// [正常码垛] 手动码垛UI
        /// 人為Cover手臂正常碼垛作業時, USN及料框綁定UI for正常碼垛
        /// </summary>
        /// <returns></returns>
        public ActionResult Palletizing()
        {
            return View();
        }

        /// <summary>
        /// 手动Close料框UI
        /// 用於手動觸發料框Close同時觸發搬運任務
        /// </summary>
        /// <returns></returns>
        public ActionResult BoxClosing()
        {
            return View();
        }

        /// <summary>
        /// 多合一手动绑定料框UI
        /// 人為Cover正常碼垛手臂作業, USN及料框綁定UI for多合一
        /// </summary>
        /// <returns></returns>
        public ActionResult BoxBinding()
        {
            return View();
        }

        /// <summary>
        /// OOB手动绑定料框UI
        /// 人為Cover掃描門作業, USN及料框綁定UI forOOB機台
        /// </summary>
        /// <returns></returns>
        public ActionResult OOBBoxBinding()
        {
            return View();
        }


        /// <summary>
        /// [正常码垛] 手动码垛UI
        /// </summary>
        /// <param name="usn"></param>
        /// <param name="rackcell"></param>
        /// <returns></returns>
        public JsonResult PalletizFunc(string usn, string rackcell = "")
        {
            string code = string.Empty;
            if (string.IsNullOrEmpty(rackcell))                 //rack为空，刷到usn显示图像
            {
                //查询数据库里USN的料框储位-料框

                //查询料框的货架仓位-货架

                //构建图表并返回前端
                code = "200";
            }
            else
            {
                //查询数据库里USN的料框储位-料框

                //判断料框储位 == rackcell
                code = "111";
            }
            return Json(new {
                code = code
            }, JsonRequestBehavior.AllowGet);
        }

    }
}