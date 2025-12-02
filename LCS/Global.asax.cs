using BLL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Threading;

namespace LCS
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            #region

            /////////bool bb = new CheckSqlBll().CreatetDB_Tables(Path.Combine(AppContext.BaseDirectory + "bin", "Model.dll"));

            try
            {
                List<Model.configip> ciList = new ConfigIPSqlBll().QueryConfigIPFuzzy(new Model.configip { ipname = "out" });
                foreach (var item in ciList)
                {
                    new Socket_Client1().ConnectInit(item.ip, item.port, out Socket ss);
                    CallOther.Instance.clients.Add(item.ip + ":" + item.port, ss);
                }
                //List<Model.configip> tcpList = new ConfigIPSqlBll().QueryConfigIPFuzzy(new Model.configip { ipname = "out" });
                //foreach (var item in tcpList)
                //{

                //    CallOther.Instance.tcpclients.Add(item.ip + ":" + item.port,);
                //}
            }
            catch (Exception e)
            {
                new SysExceptionBll().AddException(new Model.sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            }

            try
            {
                RegularTimeBll.Instance.DingShiTask();

                ////RegularTimeBll.Instance.IsAutoPackingTask_New20250920();
                RegularTimeBll.Instance.AutoPackingTask_New20251008();
                RegularTimeBll.Instance.CallAutoPackingTask_New20251008();
            }
            catch (Exception e)
            {
                new SysExceptionBll().AddException(new Model.sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            }

            #endregion
        }
    }
}
