using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ForestSystem_Server.Controllers
{
    /// <summary>
    /// CT控制器，CargoTracking，货物跟踪 控制器
    /// </summary>
    public class CTController : Controller
    {
        public JsonResult Test()
        {
            var ipAddress = GetCallerIP();

            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();

            return Json(new
            {
                code = 0,
                ipAddress = ipAddress,
                msg = "访问成功",
                time = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff"),
                data = data,
            }, JsonRequestBehavior.AllowGet);
        }

        #region 大纲
        //一、机台自动码垛入库

        // 料框5大紧急身份（急任务料框）
        // 1、满SO涉及到的所有料框（SFCS判定条件给到森林系统，立即触发）
        // 2、急出货的所有料框（LMS判定条件给到森林系统，立即触发）
        // 3、料框超出预警涉及料框（超出预警时间的料框，超时立即触发）
        // 4、手动Close料框涉及料框（手动触发掉料框，手动立即触发）
        // 5、码垛空料框小于安全值涉及料框（已经close料框但是不满6没有触发掉的先触发，如果没有就触发一个时间最久的料框--即便不满足close条件）

        // 料框非紧急情况
        // 1、满框(4pcs机台)正常触发搬運任务清單（料框满6触发）



        // 接受SN及分配的SO+PN+区等信息
        // 机械臂感应到机台到达

        // 森林系统判断入那个料框及料框架位编码（）
        // 手臂抓取机台到四合一料框

        // 料框是否close（上述close料框逻辑）
        // close料框（信息发往WMS ---- WMS分配货架信息）
        // 呼叫CTU搬运

        //二、机台OOB入库

        //接受SN及分配的SO+PN+区等信息

        #endregion

        public JsonResult aa()
        {
            var ipAddress = GetCallerIP();

            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();

            return Json(new
            {
                code = 0,
                ipAddress = ipAddress,
                msg = "访问成功",
                time = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff"),
                data = data,
            }, JsonRequestBehavior.AllowGet);
        }











        /// <summary>
        /// 获取调用方IP
        /// </summary>
        /// <returns></returns>
        public string GetCallerIP()
        {
            string ipAddress;
            if (System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null)
            {
                ipAddress = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            }
            else if (System.Web.HttpContext.Current.Request.UserHostAddress.Length > 0)
            {
                ipAddress = System.Web.HttpContext.Current.Request.UserHostAddress;
            }
            else
            {
                ipAddress = "无法获取";
            }

            return ipAddress;
        }
    }
}