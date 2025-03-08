using ForestSystem_Server.Entities;
using ForestSystem_Server.Helper;
using ForestSystem_Server.Dao;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Collections;

namespace ForestSystem_Server.Controllers
{
    public class UserController : Controller
    {
        #region 视图
        // 外部注册视图
        public ActionResult Register()
        {
            return View();
        }
        // 登录视图
        public ActionResult Login()
        {
            return View();
        }
        // 用户信息视图
        public ActionResult UsersView()
        {

            return View();
        }
        // 用户资料信息视图
        public ActionResult UserSetting(string user)
        {

            ViewData["user"] = user;
            return View();
        }
        // 用户修改密码视图
        public ActionResult UserPassword()
        {
            return View();
        }
        // 增加用户视图
        public ActionResult UserAdd()
        {

            return View();
        }

        #endregion

        #region 功能
        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> SignIn(string username, string password)
        {
            if (string.IsNullOrEmpty(username))
            {
                return Json(new { code = 101, msg = "用户名不能为空" });
            }
            if (string.IsNullOrEmpty(password))
            {
                return Json(new { code = 101, msg = "密码不能为空" });
            }
            try
            {
                int i = await ManageUsers.Instance.SignIn(username, password);
                if (i == 1)
                {
                    var currentUser = new UserInfo()
                    {
                        Name = username,
                        Password = password
                    };
                    base.HttpContext.Session["LoggedInUser"] = currentUser;
                    base.HttpContext.Session.Timeout = 30;//minute  session过期等于Abandon，过期日期是滑动时间,即是每次访问都会在当前访问的时间上面增加30分钟

                    return Json(new { code = 200, msg = "登录成功！" });

                }
                if (i == 2)
                    return Json(new { code = 101, msg = "账号为空！" });
                if (i == 3)
                    return Json(new { code = 102, msg = "密码错误！" });
                if (i == 4)
                    return Json(new { code = 102, msg = "账号被禁用！" });
                if (i == 404)
                    return Json(new { code = 102, msg = "数据库异常！" });
                else
                    return Json(new { code = 12, msg = "异常！" });
            }
            catch (Exception e)
            {
                return Json(new { code = 404, msg = e.Message });
            }
        }

        /// <summary>
        /// 修改密码
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> ChangePassWord(string username, string Oldpassword, string Newpassword)
        {
            if (string.IsNullOrEmpty(username))
            {
                return Json(new { code = 101, msg = "用户名不能为空" });
            }
            if (string.IsNullOrEmpty(Oldpassword) || string.IsNullOrEmpty(Newpassword))
            {
                return Json(new { code = 101, msg = "密码不能为空" });
            }
            try
            {
                UserInfo user = await ManageUsers.Instance.SelectUserInfo(username);
                if (user == null)
                    return Json(new { code = 101, msg = "没有此用户！" });
                else if (user.Password == Oldpassword)
                {
                    int res = ManageUsers.Instance.ChangeUserInfo(user, Newpassword);
                    return Json(new { code = res == 0 ? 200 : 201, msg = res == 0 ? "Success！" : "修改信息异常！" });
                }
                else if (user.Password != Oldpassword)
                    return Json(new { code = 101, msg = "密码错误！" });
                else
                    return Json(new { code = 101, msg = "发生异常！" });
            }
            catch (Exception e)
            {
                return Json(new { code = 404, msg = e.Message });
            }
        }
        //对比用户信息权限
        [HttpPost]
        public async Task<JsonResult> CompareUser(string data)
        {
            try
            {
                if (string.IsNullOrEmpty(data))
                {
                    return Json(new { code = 102, msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
                if (entity == null)
                {
                    return Json(new { code = 102, msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }

                UserInfo loginUser = await ManageUsers.Instance.SelectUserInfo(entity.LoginUser);
                UserInfo User = await ManageUsers.Instance.SelectUserInfo(entity.Name);
                if (loginUser.Department == User.Department || string.IsNullOrEmpty(loginUser.Department))
                {
                    int LoginUserRole = 0;
                    int UserRole = 0;
                    switch (loginUser.Role)
                    {
                        case "管理员": LoginUserRole = 3; break;
                        case "工程师": LoginUserRole = 2; break;
                        default: LoginUserRole = 1; break;
                    }
                    switch (User.Role)
                    {
                        case "管理员": UserRole = 3; break;
                        case "工程师": UserRole = 2; break;
                        default: UserRole = 1; break;
                    }
                    if (LoginUserRole > UserRole)
                    {
                        return Json(new { code = 200, msg = "Success!" }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new { code = 201, msg = "登录账户权限不足" }, JsonRequestBehavior.AllowGet);
                    }
                }
                else { return Json(new { code = 201, msg = "不允许修改其他部门账户的信息" }, JsonRequestBehavior.AllowGet); }

            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"对比用户信息权限 请求内容处理异常，内容为{data.ToString()}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //UesrSetting 用户信息初始化
        public async Task<JsonResult> InitUserInfo(string data)
        {
            try
            {
                if (string.IsNullOrEmpty(data))
                {
                    return Json(new { code = 102, msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
                if (entity == null)
                {
                    return Json(new { code = 102, msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                List<string> Roles = new List<string>();
                List<string> ScenarioCodes = new List<string>();
                List<string> Departments = new List<string>();
                Hashtable senddata = new Hashtable();

                List<BasicConfigInfo> bs = ManageStorage.Instance.SelectBasicConfigInfo();
                foreach (BasicConfigInfo item in bs)
                {
                    if (!string.IsNullOrEmpty(item.ScenarioCode))
                        ScenarioCodes.Add(item.ScenarioCode);
                }
                UserInfo loginUserInfo = await ManageUsers.Instance.SelectUserInfo(entity.LoginUser);
                UserInfo userInfo = await ManageUsers.Instance.SelectUserInfo(entity.Name);
                if (userInfo == null || loginUserInfo == null)
                {
                    return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"用户:{userInfo?.Name}-登录用户:{loginUserInfo?.Name}-信息缺失！" }, JsonRequestBehavior.AllowGet);
                }
                switch (loginUserInfo.Role)
                {
                    case "管理员":
                        Roles.Add("管理员"); Roles.Add("工程师"); Roles.Add("操作员");
                        break;
                    case "工程师":
                        Roles.Add("工程师"); Roles.Add("操作员");
                        break;
                    default:
                        Roles.Add("操作员");
                        break;
                }
                if (string.IsNullOrEmpty(loginUserInfo.Department))
                {
                    Departments.Add("自动化"); Departments.Add("库房");
                }
                else { Departments.Add(loginUserInfo.Department); }

                Hashtable Info = new Hashtable();
                Info.Add("Name", userInfo.Name);
                Info.Add("ScenarioCode", userInfo.ScenarioCode);
                Info.Add("Phone", userInfo.Phone);
                Info.Add("UserName", userInfo.UserName);
                Info.Add("Role", userInfo.Role);
                Info.Add("Enable", userInfo.Enable);
                Info.Add("Department", userInfo.Department);
                Info.Add("Roles", Roles);
                Info.Add("ScenarioCodes", ScenarioCodes);
                Info.Add("Departments", Departments);
                senddata.Add("code", "0");
                senddata.Add("count", 1);
                senddata.Add("data", Info);
                return new JsonResult()
                {
                    Data = senddata,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"用户信息初始化 请求内容处理异常，内容为{data.ToString()}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }

        //密码重置
        public async Task<JsonResult> PasswordReset(string Name)
        {
            try
            {
                if (string.IsNullOrEmpty(Name))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{Name}" }, JsonRequestBehavior.AllowGet);
                }
                UserInfo user = await ManageUsers.Instance.SelectUserInfo(Name);
                if (user == null || string.IsNullOrEmpty(user.Name))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"未找到用户{Name}信息" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    int res = ManageUsers.Instance.ChangeUserInfo(user, "000000");
                    return Json(new { code = res == 0 ? 200 : 201, msg = res == 0 ? "Success！" : "重置密码失败！" });
                }
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"密码重置 请求内容处理异常，内容为{Name}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }

        //增加用户√
        public async Task<JsonResult> AddUser(string data)
        {
            try
            {
                if (string.IsNullOrEmpty(data))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
                if (entity == null)
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                bool Enable = false;
                if (string.IsNullOrEmpty(entity.useEnable))
                {
                    Enable = entity.Enable;
                }
                else
                {
                    entity.useEnable = entity.useEnable.ToUpper();
                    Enable = entity.useEnable.Contains("ON") ? true : false;
                }

                string res = await ManageUsers.Instance.AddUsersInfo(entity.Name, entity.Password, entity.UserName, entity.Role, Enable, entity.ScenarioCode, entity.Department, entity.Phone);
                if (res.Contains("成功"))
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = res }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"增加用户 请求内容处理异常，内容为{data.ToString()}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //删除用户
        public async Task<JsonResult> DelUser(string data)
        {
            try
            {
                if (string.IsNullOrEmpty(data))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
                if (entity == null)
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                UserInfo loginUser = await ManageUsers.Instance.SelectUserInfo(entity.LoginUser);
                UserInfo User = await ManageUsers.Instance.SelectUserInfo(entity.Name);
                if (loginUser.Department == User.Department)
                {
                    int LoginUserRole = 0;
                    int UserRole = 0;
                    switch (loginUser.Role)
                    {
                        case "管理员": LoginUserRole = 3; break;
                        case "工程师": LoginUserRole = 2; break;
                        default: LoginUserRole = 1; break;
                    }
                    switch (User.Role)
                    {
                        case "管理员": UserRole = 3; break;
                        case "工程师": UserRole = 2; break;
                        default: UserRole = 1; break;
                    }
                    if (LoginUserRole > UserRole)
                    {
                        int res = ManageUsers.Instance.DelUsersInfo(entity.Name);
                        if (res == 0)
                            return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                        else if (res == 2)
                            return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "没有此用户" }, JsonRequestBehavior.AllowGet);
                        else
                            return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "删除异常" }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new { code = 201, msg = "登录账户权限不足" }, JsonRequestBehavior.AllowGet);
                    }
                }
                else { return Json(new { code = 201, msg = "不允许修改其他部门账户的信息" }, JsonRequestBehavior.AllowGet); }
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"主从交互删除用户 请求内容处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //批量删除用户
        public async Task<JsonResult> BacthDelUser(string data)
        {
            try
            {
                if (string.IsNullOrEmpty(data))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
                if (entity == null)
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                int res = ManageUsers.Instance.DelUsersInfo(entity.Name);
                if (res == 0)
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else if (res == 2)
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "没有此用户" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "删除异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"主从交互删除用户 请求内容处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), Result = "N", msg = $"处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //修改用户√
        public async Task<JsonResult> ChangeUser(string data)
        {
            try
            {
                if (string.IsNullOrEmpty(data))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
                if (entity == null)
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                bool Enable = false;
                if (string.IsNullOrEmpty(entity.useEnable))
                {
                    Enable = entity.Enable;
                }
                else
                {
                    entity.useEnable = entity.useEnable.ToUpper();
                    Enable = entity.useEnable.Contains("ON") ? true : false;
                }

                int res = ManageUsers.Instance.ChangeUserInfo(entity.Name, entity.Password, entity.UserName, entity.Role, Enable, entity.ScenarioCode, entity.Department, entity.Phone);
                if (res == 0)
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "数据库写入异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改用户信息 处理异常，内容为{data.ToString()}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data}处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //查询用户√
        public async Task<JsonResult> SelectUser(string LoginName)
        {
            try
            {
                List<Hashtable> Infos = new List<Hashtable>();
                Hashtable senddata = new Hashtable();
                if (!string.IsNullOrEmpty(LoginName))
                {
                    List<UserInfo> userInfos = new List<UserInfo>();
                    UserInfo user = await ManageUsers.Instance.SelectUserInfo(LoginName);
                    userInfos.Add(user);
                    if (user.Role.Contains("管理员"))
                    {
                        //获取所有用户信息//Message//SelectUser
                        userInfos = userInfos.Concat(ManageUsers.Instance.SelectUsersInfo("操作员", user.ScenarioCode, user.Department)).ToList();
                        userInfos = userInfos.Concat(ManageUsers.Instance.SelectUsersInfo("工程师", user.ScenarioCode, user.Department)).ToList();
                    }
                    else if (user.Role.Contains("工程师"))
                    {
                        userInfos = userInfos.Concat(ManageUsers.Instance.SelectUsersInfo("操作员", user.ScenarioCode, user.Department)).ToList();
                    }

                    foreach (UserInfo userInfo in userInfos)
                    {
                        Hashtable Info = new Hashtable();
                        Info.Add("Name", userInfo.Name);
                        Info.Add("ScenarioCode", userInfo.ScenarioCode);
                        Info.Add("UserName", userInfo.UserName);
                        Info.Add("Department", userInfo.Department);
                        Info.Add("Phone", userInfo.Phone);
                        Info.Add("Role", userInfo.Role);
                        Info.Add("Enable", userInfo.Enable);
                        Infos.Add(Info);
                    }
                    senddata.Add("code", "0");
                    senddata.Add("count", userInfos.Count);
                    senddata.Add("data", Infos);
                    return new JsonResult()
                    {
                        Data = senddata,
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet
                    };
                }
                return Json(new { code = 201, dateTime = DateTime.Now.ToString(), msg = $"请求内容{LoginName}当前登录用户为空！" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"主从交互查询用户 请求内容处理异常，内容为“{LoginName}”，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{LoginName}处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion
    }
}