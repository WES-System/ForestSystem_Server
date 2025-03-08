using ForestSystem_Server.Entities;
using ForestSystem_Server.Helper;
using ForestSystem_Server.Dao;
using ForestSystem_Server.Service;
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
    public class HomeController : Controller
    {
        // 首页框视图
        public ActionResult Index()
        {
            ViewData["user"] = Session["LoggedInUser"];
            return View();
        }
        // 首页视图
        public ActionResult Frist()
        {
            return View();
        }
        // 404界面视图
        public ActionResult Error()
        {
            return View();
        }
        // 所有空货架视图
        public ActionResult EmptyShelfView()
        {
            return View();
        }
        public string ApiInit()
        {
            //try { } catch () { }
            var userInfo = HttpContext.Session["LoggedInUser"]; //获取到session里的账号数据，查询等级，匹配功能模块。
            UserInfo user = (UserInfo)userInfo;
            UserInfo User = ManageUsers.Instance.SelectUserInfo(user.Name).Result;

            SysInfo sysinit = new SysInfo();
            sysinit.homeInfo = new HomeInfo { title = "首页", href = "/Home/Frist" };
            sysinit.logoInfo = new LogoInfo { title = "森林系统", image = "../Resource/images/logo.png", href = "" };
            sysinit.menuInfo = new List<MenuInfo>();

            if (string.IsNullOrEmpty(User.ScenarioCode) || User.ScenarioCode == "LCM")
            {
                MenuInfo menuLCM = new MenuInfo();

                Child LCM_data11 = new Child { title = "控制干预", href = "/LCM/LCMEquipmentsView", icon = "fa fa-bicycle", target = "_self" };
                Child LCM_data12 = new Child { title = "模板管理", href = "/LCM/LCMTemplateInfoView", icon = "fa fa-files-o", target = "_self" };
                MenuChild menuChild1 = new MenuChild();
                menuChild1.title = "AGV设置";
                menuChild1.href = "";
                menuChild1.icon = "fa fa-car";
                menuChild1.target = "_self";
                menuChild1.child = new List<Child>();
                menuChild1.child.Add(LCM_data11);
                menuChild1.child.Add(LCM_data12);

                Child b_data21 = new Child { title = "IT任务", href = "/LCM/LCMITOrdersOperateView", icon = "fa fa-tachometer", target = "_self" };
                Child b_data22 = new Child { title = "AGV任务", href = "/LCM/LCMAGVOrdersOperateView", icon = "fa fa-tachometer", target = "_self" };
                MenuChild menuChild2 = new MenuChild();
                menuChild2.title = "任务信息";
                menuChild2.href = "";
                menuChild2.icon = "fa fa-bars";
                menuChild2.target = "_self";
                menuChild2.child = new List<Child>();
                menuChild2.child.Add(b_data21);
                menuChild2.child.Add(b_data22);

                Child b_data31 = new Child { title = "区域管理", href = "/LCM/Area", icon = "fa fa-bullseye", target = "_self" };
                Child b_data32 = new Child { title = "点位管理", href = "/LCM/Coordinate", icon = "fa fa-street-view", target = "_self" };
                Child b_data33 = new Child { title = "货架管理", href = "/LCM/Carrier", icon = "fa fa-inbox", target = "_self" };
                Child b_data34 = new Child { title = "工作台管理", href = "/LCM/WorkStation", icon = "fa fa-shield", target = "_self" };
                MenuChild menuChild3 = new MenuChild();
                menuChild3.title = "库区信息";
                menuChild3.href = "";
                menuChild3.icon = "fa fa-institution";
                menuChild3.target = "_self";
                menuChild3.child = new List<Child>();
                menuChild3.child.Add(b_data31);
                menuChild3.child.Add(b_data32);
                menuChild3.child.Add(b_data33);
                menuChild3.child.Add(b_data34);

                Child b_data41 = new Child { title = "库别", href = "/LCM/Warehouse", icon = "fa fa-square", target = "_self" };
                MenuChild menuChild4 = new MenuChild();
                menuChild4.title = "其它配置";
                menuChild4.href = "";
                menuChild4.icon = "fa fa-edit";
                menuChild4.target = "_self";
                menuChild4.child = new List<Child>();
                menuChild4.child.Add(b_data41);

                Child b_data51 = new Child { title = "接口调用日志", href = "/Log/APIinvokeLogView", icon = "fa fa-upload", target = "_self" };
                Child b_data52 = new Child { title = "接收信息", href = "/Log/APIRecLogView", icon = "fa fa-sign-in", target = "_self" };
                Child b_data53 = new Child { title = "发送信息", href = "/Log/APISendLogView", icon = "fa fa-sign-out", target = "_self" };
                MenuChild menuChild5 = new MenuChild();
                menuChild5.title = "日志管理";
                menuChild5.href = "";
                menuChild5.icon = "fa fa-file-text-o";
                menuChild5.target = "_self";
                menuChild5.child = new List<Child>();
                menuChild5.child.Add(b_data51);
                menuChild5.child.Add(b_data52);
                menuChild5.child.Add(b_data53);


                menuLCM.title = "LCM智能仓储";
                menuLCM.icon = "fa fa-desktop";
                menuLCM.href = "";
                menuLCM.target = "_self";
                menuLCM.child = new List<MenuChild>();

                if (string.IsNullOrEmpty(User.Department) || User.Department.Contains("自动化"))
                {
                    menuLCM.child.Add(new MenuChild { title = "地图信息", href = "/LCM/MapView", icon = "fa fa-home", target = "_self" });
                    menuLCM.child.Add(menuChild1);
                    menuLCM.child.Add(new MenuChild { title = "基础设置", href = "/LCM/BasicConfig", icon = "fa fa-gears", target = "_self" });
                }
                menuLCM.child.Add(menuChild2);
                if (User.Role == "工程师" || User.Role == "管理员")
                {
                    menuLCM.child.Add(menuChild3);
                }
                menuLCM.child.Add(menuChild4);
                menuLCM.child.Add(menuChild5);
                if (User.Role == "工程师" || User.Role == "管理员")
                {
                    menuLCM.child.Add(new MenuChild { title = "用户管理", href = "/User/UsersView", icon = "fa fa-users", target = "_self" });
                }

                sysinit.menuInfo.Add(menuLCM);
            }
            if (string.IsNullOrEmpty(User.ScenarioCode) || User.ScenarioCode == "YLSX")
            {
                MenuInfo menuYLSX = new MenuInfo();
                menuYLSX.title = "原料上线";
                menuYLSX.icon = "fa fa-desktop";
                menuYLSX.href = "";
                menuYLSX.target = "_self";
                menuYLSX.child = new List<MenuChild>();

                Child b_data31 = new Child { title = "区域管理", href = "/YLSX/Area", icon = "fa fa-bullseye", target = "_self" };
                Child b_data32 = new Child { title = "点位管理", href = "/YLSX/Coordinate", icon = "fa fa-street-view", target = "_self" };
                Child b_data33 = new Child { title = "货架管理", href = "/YLSX/Carrier", icon = "fa fa-inbox", target = "_self" };
                MenuChild menuChild3 = new MenuChild();
                menuChild3.title = "库区信息";
                menuChild3.href = "";
                menuChild3.icon = "fa fa-institution";
                menuChild3.target = "_self";
                menuChild3.child = new List<Child>();
                menuChild3.child.Add(b_data31);
                menuChild3.child.Add(b_data32);
                menuChild3.child.Add(b_data33);

                Child b_data51 = new Child { title = "接口调用日志", href = "/Log/APIinvokeLogView", icon = "fa fa-upload", target = "_self" };
                Child b_data52 = new Child { title = "接收信息", href = "/Log/APIRecLogView", icon = "fa fa-sign-in", target = "_self" };
                Child b_data53 = new Child { title = "发送信息", href = "/Log/APISendLogView", icon = "fa fa-sign-out", target = "_self" };
                MenuChild menuChild5 = new MenuChild();
                menuChild5.title = "日志管理";
                menuChild5.href = "";
                menuChild5.icon = "fa fa-file-text-o";
                menuChild5.target = "_self";
                menuChild5.child = new List<Child>();
                menuChild5.child.Add(b_data51);
                menuChild5.child.Add(b_data52);
                menuChild5.child.Add(b_data53);

                menuYLSX.child.Add(new MenuChild { title = "备料发车", href = "/YLSX/StartRunView", icon = "fa fa-desktop", target = "_self" });
                menuYLSX.child.Add(new MenuChild { title = "下架操作", href = "/YLSX/OperationView", icon = "fa fa-desktop", target = "_self" });
                if (User.Role.Contains("管理员") || User.Role.Contains("工程师"))
                {
                    menuYLSX.child.Add(new MenuChild { title = "控制干预", href = "/YLSX/EquipmentsView", icon = "fa fa-bicycle", target = "_self" });
                    menuYLSX.child.Add(new MenuChild { title = "模板管理", href = "/YLSX/TemplateInfoView", icon = "fa fa-files-o", target = "_self" });
                    menuYLSX.child.Add(new MenuChild { title = "任务信息", href = "/YLSX/AGVOrdersOperateView", icon = "fa fa-tachometer", target = "_self" });
                    menuYLSX.child.Add(menuChild3);
                    menuYLSX.child.Add(menuChild5);
                    menuYLSX.child.Add(new MenuChild { title = "基础设置", href = "/YLSX/BasicConfig", icon = "fa fa-gears", target = "_self" });
                }
                if (User.Role == "工程师" || User.Role == "管理员")
                {
                    menuYLSX.child.Add(new MenuChild { title = "用户管理", href = "/User/UsersView", icon = "fa fa-users", target = "_self" });
                }

                sysinit.menuInfo.Add(menuYLSX);
            }

            string str = Newtonsoft.Json.JsonConvert.SerializeObject(sysinit);
            return str;
        }
        /// <summary>
        /// 首页统计数据
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public ActionResult FristViewData(string data)
        {
            try
            {
                var stream = new System.IO.StreamReader(Request.InputStream);
                var data1 = stream.ReadToEnd();

                FristViewInfo viewInfo = new FristViewInfo()
                {
                    PointCount = GlobalInfo.Coordinates.Count,
                    CarrierCount = GlobalInfo.Carriers.Count,
                    CarrierEmptyCount = (int)ManageStorage.Instance.SelectCarrierInfoCount(null, null, null, null, null, null, null, 1, true, true),
                    F715CarrierEmptyCount = (int)ManageStorage.Instance.SelectCarrierInfoCount(null, null, null, null, "F715", null, null, 1, true, true),
                    F716CarrierEmptyCount = (int)ManageStorage.Instance.SelectCarrierInfoCount(null, null, null, null, "F716", null, null, 1, true, true),
                    AGVCount = GlobalInfo.AGVStatus.Count,
                };
                return Json(new { code = 200, msg = $"Success!", data = viewInfo }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"查询工作台 请求内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"后台处理异常！请求内容{data}" }, JsonRequestBehavior.AllowGet);
            }
        }

        //查询台车货架
        public string SelectCarriers(int page, int limit, string Plant = "", string ScenarioCode = "", string CarrierType = "", string CarrierState = "")
        {
            try
            {
                Plant = Plant.Trim();
                CarrierState = CarrierState.Trim();
                ScenarioCode = ScenarioCode.Trim();
                CarrierType = CarrierType.Trim();
                int carrierState = string.IsNullOrEmpty(CarrierState) ? 0 : Convert.ToInt32(CarrierState);
                List<CarrierInfo> InfoList = ManageStorage.Instance.SelectCarrierInfos(ScenarioCode, CarrierType, carrierState, Plant, true);
                if (InfoList == null)
                {
                    LoggerHelper.Error($"查询货架 未找到信息，内容:Plant={Plant},ScenarioCode={ScenarioCode},CarrierType={CarrierType},CarrierState={CarrierState}");
                    return JsonConvert.SerializeObject(new { code = 100, msg = $"未找到{ScenarioCode}场景-状态{CarrierState}-厂别{Plant}-类型{CarrierType}货架的信息" });
                }
                return JsonConvert.SerializeObject(new { code = 0, count = InfoList?.Count, msg = "Success", data = InfoList });
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"查询货架 请求内容后台处理异常，内容:Plant={Plant},ScenarioCode={ScenarioCode},CarrierType={CarrierType},CarrierState={CarrierState}，异常：{ex.Message}");
                return JsonConvert.SerializeObject(new { code = 500, msg = $"后台处理异常！{ScenarioCode}场景-状态{CarrierState}-厂别{Plant}-类型{CarrierType}" });
            }
        }
    }
}
