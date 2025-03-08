using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ForestSystem_Server
{
    public class LoginFilter : IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext filterContext) { }
        public void OnActionExecuting(ActionExecutingContext filterContext)
        {
            string ExclsControl = "User,AGV,AGVExternal,Warehouse,AGVCallBack,CT,External";//白名单
            string conName = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName;
            if (!ExclsControl.Contains(conName) && filterContext.HttpContext.Session["LoggedInUser"] == null)
            {
                filterContext.HttpContext.Response.Write("<script>window.location.href='/User/Login/'</script>");
                filterContext.HttpContext.Response.End();
            }
        }
    }
}