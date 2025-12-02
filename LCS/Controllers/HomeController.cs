using BLL;
using Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LCS.Controllers
{

    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 操作日志
        /// </summary>
        /// <returns></returns>
        public ActionResult SysOperationLogRevise()
        {
            return View();
        }
        public ActionResult SysInterfaceRevise()
        {
            return View();
        }
        public ActionResult SysExceptionRevise()
        {
            return View();
        }

        /// <summary>
        /// 操作日志的显示方法
        /// </summary>
        /// <param name="page"></param>
        /// <param name="limit"></param>
        /// <param name="operationusers"></param>
        /// <param name="operationip"></param>
        /// <param name="operationmodel"></param>
        /// <param name="operating"></param>
        /// <param name="operationlog"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public string SysOperationLogSelect(int page, int limit, string operationusers = "", string operationip = "", string operationmodel = "", string operating = "", string operationlog = "", string result = "")
        {
            int totalNumber = 0, totalPage = 0;

            List<sysoperationlog> soList = new SysOperationLogBll().QueryOperationLogExpFuzzy(
                new sysoperationlog { operationusers = operationusers, operationip = operationip, operationmodel = operationmodel, operating = operating, operationlog = operationlog, result = result },
                ref totalNumber, ref totalPage,
                page, limit);
            var data = soList.Select(item => new
            {
                id = item.id,
                operationusers = item.operationusers,
                operationip = item.operationip,
                operationmodel = item.operationmodel,
                operating = item.operating,
                operationlog = item.operationlog,
                result = item.result,
                operatingtime = item.operatingtime.AddHours(8).ToString("yyyy-MM-dd HH:mm:ss")
            });
            //long count = new SysOperationLogBll().QueryOperationLogExpFuzzyCount(new sysoperationlog { operationusers = operationusers, operationip = operationip, operationmodel = operationmodel, operating = operating, operationlog = operationlog, result = result });
            //long count = data.Count();
            return JsonConvert.SerializeObject(new { code = 0, msg = "", count = totalNumber, data = data });
        }
        public string SysInterfaceSelect(int page, int limit, string operationip = "", string caller = "", string provider = "", string interfacename = "", string methodparameters = "", string responsecontent = "", string result = "")
        {
            int totalNumber = 0, totalPage = 0;

            List<sysinterface> siList = new SysInterfaceBll().QueryInterfaceExpFuzzy(
                new sysinterface { operationip = operationip, caller = caller, provider = provider, interfacename = interfacename, methodparameters = methodparameters, responsecontent = responsecontent, result = result },
                ref totalNumber, ref totalPage,
                page, limit);
            var data = siList.Select(item => new
            {
                id = item.id,
                operationip = item.operationip,
                caller = item.caller,
                provider = item.provider,
                interfacename = item.interfacename,
                methodparameters = item.methodparameters,
                responsecontent = item.responsecontent,
                result = item.result,
                starttime = item.starttime.AddHours(8).ToString("yyyy-MM-dd HH:mm:ss"),
                timeconsuming = item.timeconsuming,
            });
            //long count = new SysInterfaceBll().QueryInterfaceExpFuzzyCount(new sysinterface { operationip = operationip, caller = caller, provider = provider, interfacename = interfacename, methodparameters = methodparameters, responsecontent = responsecontent, result = result });
            return JsonConvert.SerializeObject(new { code = 0, msg = "", count = totalNumber, data = data });
        }
        public string SysExceptionSelect(int page, int limit, string excmessage = "", string stacktrace = "", string thentime = "", string interfacename = "", string methodparameters = "", string result = "")
        {
            int totalNumber = 0, totalPage = 0;

            List<sysexceptionrecord> data = new SysExceptionBll().QueryExceptionExpFuzzy(
                new sysexceptionrecord { excmessage = excmessage, stacktrace = stacktrace, thentime = thentime },
                ref totalNumber, ref totalPage,
                page, limit);
            //long count = new SysExceptionBll().QueryExceptionExpFuzzyCount(new sysexceptionrecord { excmessage = excmessage, stacktrace = stacktrace, thentime = thentime });
            return JsonConvert.SerializeObject(new { code = 0, msg = "", count = totalNumber, data = data });
        }
    }
}