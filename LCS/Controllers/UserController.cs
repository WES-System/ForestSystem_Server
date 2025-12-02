using BLL;
using LCS.Models;
using Model;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace LCS.Controllers
{
    public class UserController : Controller
    {
        // GET: User
        public ActionResult Index()
        {
            Model.sysuser su = Session["LoggedInUser"] as Model.sysuser;
            if (su == null) return RedirectToAction("Login", "User");

            ViewBag.Username = su.name;
            return View();
        }

        /// <summary>
        /// 注册界面
        /// </summary>
        /// <returns></returns>
        public ActionResult Register()
        {
            return View();
        }

        /// <summary>
        /// 登录界面
        /// </summary>
        /// <returns></returns>
        [OutputCache(Duration = 5, VaryByParam = "none")]
        public ActionResult Login()
        {
            return View();
        }
        /// <summary>
        /// 首页界面
        /// </summary>
        /// <returns></returns>
        public ActionResult Welcome()
        {
            return View();
        }



        #region 新版登录
        public async Task<JsonResult> SignIn(string username, string password, string captcha = "")
        {
            string message = "";
            int icode = 200;

            string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"]; // 处理代理转发
            if (string.IsNullOrWhiteSpace(ip))
            {
                ip = Request.UserHostAddress; // 直接获取客户端IP
            }

            try
            {
                string userid = string.Empty;
                string name = string.Empty;

                (userid, name) = await new SysUserBll().SignIn(new sysuser { accountnumber = username, ip = ip, password = password });
                if (userid == "账号不存在" || userid == "密码不正确")
                {
                    await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = username, operationip = ip, operationmodel = "门户", operating = "登录", operationlog = $"用户登录,{userid}", result = "失败", operatingtime = DateTime.UtcNow });
                    return Json(new { Result = true, code = 111, msg = userid, data = "" });
                }
                else
                {
                    int id = 0; int.TryParse(userid, out id);
                    //session保存登录的信息
                    var currentUser = new sysuser()
                    {
                        userid = id,
                        accountnumber = username,
                        name = name,
                        password = password,
                    };
                    base.HttpContext.Session["LoggedInUser"] = currentUser;
                    //Session.Timeout = 1;
                    base.HttpContext.Session.Timeout = 30;//minute  session过期等于Abandon，过期日期是滑动时间,即是每次访问都会在当前访问的时间上面增加10分钟
                }
            }
            catch (DbException dbEx)
            {
                // 处理特定类型的数据库异常，如SqlConnectionException
                Console.WriteLine($"Encountered a database error: {dbEx.Message}");
            }
            catch (Exception ex)
            {
                message = ex.Message;
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = ex.Message, stacktrace = ex.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                //new ExceptionBll().Insert(new exceptionrecord { excmessage = ex.Message, stacktrace = ex.StackTrace, thentime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });
                throw;
            }
            sysuser su = Session["LoggedInUser"] as sysuser;
            int i = await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = su.accountnumber, operationip = ip, operationmodel = "门户", operating = "登录", operationlog = $"用户登录,用户账号:{su.accountnumber},用户名:{su.name}", result = "成功", operatingtime = DateTime.UtcNow });
            return Json(new { Result = true, code = icode, msg = "验证通过", data = "" });
        }
        #endregion
        public string ApiInit()
        {
            Model.sysuser su = Session["LoggedInUser"] as Model.sysuser;
            if (su == null)
            {
                return null;
            }
            // 根据userid查询用户角色表   此操作确定用户对应的角色（登录时可以同样查询后判断角色是否被禁用）
            sysusersysrole ur = new SysUserToSysRoleBll().QueryUserToRoleObj("userid", su.userid).First();
            // 确定用户角色后，查询角色菜单表以获取该角色对应的菜单id
            List<sysrolesysmenu> rmList = new SysRoleToSysMenuBll().QueryRoleToMenuObj("roleid", ur.roleid);
            // 在根据菜单id查询菜单表，此查询出来的菜单信息按照前端所需格式加载即可
            List<int> menuids = rmList.Select(sysrolesysmenu => sysrolesysmenu.menuid).ToList();
            List<sysmenu> mList = new SysMenuBll().QueryMenuExpList(menuids).OrderBy(o => o.menuid).ToList();


            SysInfo sysinit = new SysInfo();
            sysinit.homeInfo = new HomeInfo { title = "首页", href = "/User/Welcome" };
            sysinit.logoInfo = new LogoInfo { title = "wistron", image = "../Resources/images/wistron.png", href = "" };

            #region 主要任务
            MenuChild menuChild1 = new MenuChild(); menuChild1.title = "日志管理"; menuChild1.href = ""; menuChild1.icon = "fa fa-star"; menuChild1.target = "_self";
            menuChild1.child = new List<Child>();
            MenuChild menuChild2 = new MenuChild(); menuChild2.title = "日常操作"; menuChild2.href = ""; menuChild2.icon = "fa fa-cube"; menuChild2.target = "_self";
            menuChild2.child = new List<Child>();
            MenuChild menuChild3 = new MenuChild(); menuChild3.title = "数据库查询"; menuChild3.href = ""; menuChild3.icon = "fa fa-cube"; menuChild3.target = "_self";
            menuChild3.child = new List<Child>();

            foreach (var item in mList)
            {
                if (item.menumain == "日志管理")
                {
                    Child child = new Child { title = item.menuname, href = item.href, icon = item.icon, target = item.target };
                    menuChild1.child.Add(child);
                }
                if (item.menumain == "日常操作")
                {
                    Child child = new Child { title = item.menuname, href = item.href, icon = item.icon, target = item.target };
                    menuChild2.child.Add(child);
                }
                if (item.menumain == "数据库查询")
                {
                    Child child = new Child { title = item.menuname, href = item.href, icon = item.icon, target = item.target };
                    menuChild3.child.Add(child);
                }
            }


            MenuInfo menuBox = new MenuInfo();
            menuBox.title = "FA成品智能仓储";
            menuBox.icon = "fa fa-desktop";
            menuBox.href = "";
            menuBox.target = "_self";
            menuBox.child = new List<MenuChild>();

            if (menuChild1.child.Count > 0) menuBox.child.Add(menuChild1);
            if (menuChild2.child.Count > 0) menuBox.child.Add(menuChild2);
            if (menuChild3.child.Count > 0) menuBox.child.Add(menuChild3);
            #endregion

            sysinit.menuInfo = new List<MenuInfo>();
            sysinit.menuInfo.Add(menuBox);
            //sysinit.menuInfo.Add(menuUser);
            string str = Newtonsoft.Json.JsonConvert.SerializeObject(sysinit);
            return str;
        }


        public async Task<JsonResult> Logout()
        {
            try
            {
                // 步骤1：清除身份验证票据
                FormsAuthentication.SignOut();

                // 步骤2：终止当前会话
                Session.Clear();    // 清空所有会话数据
                Session.Abandon();  // 使当前会话失效

                return Json(new
                {
                    code = 200,
                    msg = "退出登录成功"
                });
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                return Json(new
                {
                    code = 111,
                    msg = e.Message
                });
            }
        }

        public ActionResult MaintenInfo()
        {
            Model.sysuser su = Session["LoggedInUser"] as Model.sysuser;
            if (su == null) return RedirectToAction("Login", "User");
            List<sysuser> uList = new SysUserBll().QueryUserExp(su);
            ViewBag.userinfo = uList.First();
            return View();
        }

        public ActionResult UpdatePWD()
        {
            Model.sysuser su = Session["LoggedInUser"] as Model.sysuser;
            if (su == null) return RedirectToAction("Login", "User");

            ViewBag.userinfo = su;
            return View();
        }

        public JsonResult UpdateUserInfo(int userid, string accountnumber, string username, string ip, string emailaddress, string department)
        {
            try
            {
                Dictionary<string, object> dict = new Dictionary<string, object>();
                dict.Add("accountnumber", accountnumber);
                dict.Add("username", username);
                dict.Add("ip", ip);
                dict.Add("emailaddress", emailaddress);
                dict.Add("department", department);
                int i = new SysUserBll().UpdateUserObj(dict, "sysuser", "userid", userid);
                if (i == 1)
                {
                    Session["LoggedInUser"] = new SysUserBll().QueryUserExp(new sysuser { userid = userid });
                }
                return Json(new { code = 200, msg = $"修改了{i}条数据" });
            }
            catch (Exception e)
            {
                new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                return Json(new { code = 111, msg = e.Message });
            }
        }

        public JsonResult UpdatePwdInfo(int userid = -1, string accountnumber = "-1", string oldpassword = "-1", string newpassword = "-1")
        {
            List<sysuser> uList = new SysUserBll().QueryUserExp(new sysuser { userid = userid, accountnumber = accountnumber, password = oldpassword });
            if (uList.Count > 0)
            {
                Dictionary<string, object> dict = new Dictionary<string, object>();
                dict.Add("accountnumber", accountnumber);
                dict.Add("password", newpassword);
                int i = new SysUserBll().UpdateUserObj(dict, "sysuser", "userid", userid);
                if (i == 1)
                {
                    Session["LoggedInUser"] = new SysUserBll().QueryUserExp(new sysuser { userid = userid });
                }
                return Json(new { code = 200, msg = $"修改了{i}条数据" });
            }
            else
            {
                return Json(new { code = 111, msg = $"请检查用户名或旧密码" });
            }
        }
    }
}