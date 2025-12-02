using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using Newtonsoft.Json;

namespace LCS
{
    public class LoginFilter : IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext filterContext)
        {

        }
        public void OnActionExecuting(ActionExecutingContext filterContext)
        {

            string[] ExclsControl = { "User", "AGVExternal", "RCS", "External", "Wincc", "RobotDispatch", "ReportFrom" };//白名单
            string conName = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName;
            if (!ExclsControl.Contains(conName) && filterContext.HttpContext.Session["LoggedInUser"] == null)
            {
                //filterContext.HttpContext.Response.Write("<script>window.parent.parent.location.href='/User/Login/?error=login_timeout!'</script>");
                //filterContext.HttpContext.Response.End();
                //filterContext.Result = new RedirectResult("/User/Login");

                var request = filterContext.HttpContext.Request;

                if (request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
                request.ContentType == "application/json")
                {
                    filterContext.Result = new ContentResult
                    {
                        Content = "{\"code\":401,\"msg\":\"Session expired, please log in again.\"}",
                        ContentType = "application/json"
                    };
                }
                else
                {
                    filterContext.Result = new RedirectResult("/User/Login");
                }
            }
        }
    }
}