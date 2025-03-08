using ForestSystem_Server.Dao;
using ForestSystem_Server.Entities;
using ForestSystem_Server.Helper;
using ForestSystem_Server.Service;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace ForestSystem_Server.Controllers
{
    public class LogController : Controller
    {
        //接口调用日志
        public ActionResult APIinvokeLogView()
        {
            return View();
        }
        //接口发送日志
        public ActionResult APISendLogView()
        {
            return View();
        }
        //接口接收日志
        public ActionResult APIRecLogView()
        {
            return View();
        }
        /// <summary>
        ///  查询 接口调用日志
        /// </summary>
        /// <param name="data">
        /// 1.传入null 查询所有点位
        /// 2.传入ID、场景码、区域码、点位码 查询指定点位
        /// </param>
        /// <param name="page">页码</param>
        /// <param name="limit">每页显示的条数</param>
        /// <returns></returns>
        public async Task<string> SelectAPIinvokeLog(int page, int limit, string CallMethod = "", string IsSucceed = "", string LoginUser = "")
        {
            try
            {
                CallMethod = CallMethod.Trim();
                IsSucceed = IsSucceed.Trim();
                LoginUser = LoginUser.Trim();
                UserInfo user = await ManageUsers.Instance.SelectUserInfo(LoginUser);
                if (user == null || string.IsNullOrEmpty(user.Name))
                {
                    return JsonConvert.SerializeObject(new { code = 100, dateTime = DateTime.Now.ToString(), msg = $"未查询到登录用户:{LoginUser}" });
                }

                List<APIinvokeLog> InfoList = LogService.Instance.SelectAPIinvokeLogInfo(user.ScenarioCode, CallMethod, IsSucceed, page, limit);
                if (InfoList == null || InfoList.Count <= 0)
                {
                    LoggerHelper.Error($"查询 接口调用日志 未找到信息，内容:CallMethod={CallMethod},IsSucceed={IsSucceed},ScenarioCode={user.ScenarioCode}");
                    return JsonConvert.SerializeObject(new { code = 100, dateTime = DateTime.Now.ToString(), msg = $"未找到 {user.ScenarioCode}场景-调用的方法{CallMethod}-{IsSucceed}状态的信息", data = "" });
                }
                long count = LogService.Instance.SelectAPIinvokeLogCount(user.ScenarioCode, CallMethod, IsSucceed);
                return JsonConvert.SerializeObject(new { code = 0, count = count, msg = "Success", data = InfoList });
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"查询 接口调用日志 内容后台处理异常，内容:CallMethod={CallMethod},IsSucceed={IsSucceed},LoginUser={LoginUser}，异常：{ex.Message}");
                return JsonConvert.SerializeObject(new { code = 100, count = 0, msg = $"查询 接口调用日志 处理异常，内容:{LoginUser}-调用的方法{CallMethod}-{IsSucceed}状态", data = "" });
            }
        }
    }
}