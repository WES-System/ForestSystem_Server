using BLL;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LCS.Controllers
{
    public class InitController : Controller
    {

        //public JsonResult init()
        //{
        //    #region 料框初始数据导入
        //    List<boxcellusn> bcuList = new List<boxcellusn>();
        //    string bin = string.Empty;          //料框，成品料框为K
        //    string num = string.Empty;          //编号
        //    string cell = string.Empty;         //第几格
        //    bin = "K";
        //    for (int a = 1; a < 471; a++)
        //    {
        //        num = a < 10 ? "0000" + a : a < 100 ? "000" + a : "00" + a;
        //        for (int b = 1; b < 5; b++)
        //        {
        //            cell = "0" + b;
        //            var boxcell = bin + num + cell;
        //            var box = bin+ num;
        //            bcuList.Add(new boxcellusn { boxcell = boxcell, box = box });
        //        }
        //    }
        //    #endregion
        //    new BoxCellUsnSqlBll().AddBoxCellUsnList(bcuList);

        //    #region 货架初始数据导入
        //    List<rackcellinfo> rciList = new List<rackcellinfo>();
        //    string shelf = string.Empty;        //货架，存储台车为H，码垛料架为M
        //    string code = string.Empty;         //编号
        //    string type = string.Empty;         //货架类型，P5代表5层的，P6代表6层的货架
        //    string side = string.Empty;         //几面，FA成品智能仓储默认都是1面的
        //    string row = string.Empty;          //第几行
        //    string column = string.Empty;       //第几列

        //    shelf = "H"; type = "P5"; side = "1";
        //    for (int c = 1; c < 31; c++)
        //    {
        //        code = (c < 10 ? "0000" + c : "000" + c);
        //        for (int b = 1; b < 6; b++)
        //        {
        //            row = "0" + b;
        //            for (int a = 1; a < 4; a++)
        //            {
        //                column = a < 10 ? "0" + a : a.ToString();
        //                var rackcell = shelf + code + type + side + row + column;
        //                var rack = shelf + code;
        //                rciList.Add(new rackcellinfo { rackcell = rackcell, rack = rack });
        //            }
        //        }
        //    }

        //    shelf = "M"; type = "P6"; side = "1";
        //    for (int c = 1; c < 2; c++)
        //    {
        //        code = (c < 10 ? "0000" + c : "000" + c);
        //        for (int b = 1; b < 7; b++)
        //        {
        //            row = "0" + b;
        //            for (int a = 1; a < 15; a++)
        //            {
        //                column = a < 10 ? "0" + a : a.ToString();
        //                var rackcell = shelf + code + type + side + row + column;
        //                var rack = shelf + code;
        //                rciList.Add(new rackcellinfo { rackcell = rackcell, rack = rack });
        //            }
        //        }
        //    }
        //    #endregion
        //    new RackCellSqlBll().AddRackCellList(rciList);

        //    #region sysuser批量初始化
        //    List<sysuser> uList = new List<sysuser>();
        //    uList.Add(new sysuser { userid = 1, accountnumber = "admin", name = "究极管理员", password = "123456", ip = "", emailaddress = "", department = "" });
        //    uList.Add(new sysuser { userid = 2, accountnumber = "Q23120600", name = "郑豫川", password = "Wcq0987654321", ip = "", emailaddress = "Q23120600@wistron.com", department = "JME3R0" });
        //    uList.Add(new sysuser { userid = 3, accountnumber = "Q08032740", name = "smart", password = "165924", ip = "10.60.87.72", emailaddress = "Q08032740@wistron.com", department = "KH0D00" });
        //    uList.Add(new sysuser { userid = 4, accountnumber = "Q1111P600", name = "ABin", password = "000000", ip = "10.60.87.26", emailaddress = "Q1111P600@wistron.com", department = "KH3W00" });
        //    #endregion
        //    new SysUserBll().AddUserList(uList);

        //    #region sysuserTOsysrole批量初始化
        //    List<sysusersysrole> urList = new List<sysusersysrole>();
        //    urList.Add(new sysusersysrole { userid = 1, roleid = 1 });
        //    urList.Add(new sysusersysrole { userid = 2, roleid = 2 });
        //    #endregion
        //    new SysUserToSysRoleBll().AddUserToRoleList(urList);

        //    #region sysrole批量初始化
        //    List<sysrole> rList = new List<sysrole>();
        //    rList.Add(new sysrole { roleid = 1, rolename = "究极管理员" });

        //    rList.Add(new sysrole { roleid = 2, rolename = "超级管理员" });

        //    rList.Add(new sysrole { roleid = 15, rolename = "系统维护人员" });

        //    rList.Add(new sysrole { roleid = 99, rolename = "默认用户角色" });
        //    #endregion
        //    new SysRoleBll().AddRoleList(rList);

        //    #region sysroleTOsysmenu批量初始化
        //    List<sysrolesysmenu> rmList = new List<sysrolesysmenu>();
        //    #region 究极管理员（全菜单）
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 1 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 2 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 3 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 4 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 5 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 6 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 7 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 8 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 9 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 10 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 11 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 12 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 13 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 14 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 15 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 16 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 17 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 18 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 19 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 20 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 21 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 22 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 23 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 24 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 25 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 26 });
        //    rmList.Add(new sysrolesysmenu { roleid = 1, menuid = 27 });
        //    #endregion

        //    #region 超级管理员（用户管理最高到自身下一级）
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 1 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 2 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 3 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 4 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 5 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 6 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 7 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 8 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 9 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 10 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 11 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 12 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 13 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 14 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 15 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 16 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 17 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 18 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 19 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 20 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 21 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 22 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 23 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 24 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 25 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 26 });
        //    rmList.Add(new sysrolesysmenu { roleid = 2, menuid = 27 });
        //    #endregion

        //    #endregion
        //    new SysRoleToSysMenuBll().AddRoleToMenuList(rmList);

        //    #region menumaininfo 批量初始化
        //    List<menumaininfo> mmiList = new List<menumaininfo>();
        //    mmiList.Add(new menumaininfo { menumainid = 1, menumain = "日志管理", href = "", icon = "fa fa-star", target = "_self" });
        //    mmiList.Add(new menumaininfo { menumainid = 2, menumain = "日常操作", href = "", icon = "fa fa-cube", target = "_self" });
        //    mmiList.Add(new menumaininfo { menumainid = 3, menumain = "数据库查询", href = "", icon = "fa fa-cube", target = "_self" });
        //    #endregion
        //    new MenuMainBll().AddMenuList(mmiList);

        //    #region sysmenu 批量初始化
        //    List<sysmenu> mList = new List<sysmenu>();
        //    mList.Add(new sysmenu { menuid = 1, menuname = "操作日志", menumain = "日志管理", href = "/Home/SysOperationLogRevise", icon = "fa fa-plus", target = "_self", menustatus = true });
        //    mList.Add(new sysmenu { menuid = 2, menuname = "接口访问日志", menumain = "日志管理", href = "/Home/SysInterfaceRevise", icon = "fa fa-plus", target = "_self", menustatus = true });

        //    mList.Add(new sysmenu { menuid = 3, menuname = "货架料框初始化", menumain = "日常操作", href = "/Manual/Init", icon = "fa fa-plus", target = "_self", menustatus = true });
        //    mList.Add(new sysmenu { menuid = 4, menuname = "手动码垛", menumain = "日常操作", href = "/Manual/Palletizing", icon = "fa fa-pencil", target = "_self", menustatus = true });
        //    mList.Add(new sysmenu { menuid = 5, menuname = "手动Close料框", menumain = "日常操作", href = "/Manual/BoxClosing", icon = "fa fa-pencil", target = "_self", menustatus = true });
        //    mList.Add(new sysmenu { menuid = 6, menuname = "多合一手动绑定料框UI", menumain = "日常操作", href = "/Manual/BoxBinding", icon = "fa fa-pencil", target = "_self", menustatus = true });
        //    mList.Add(new sysmenu { menuid = 7, menuname = "OOB手动绑定料框UI", menumain = "日常操作", href = "/Manual/OOBBoxBinding", icon = "fa fa-pencil", target = "_self", menustatus = true });

        //    mList.Add(new sysmenu { menuid = 8, menuname = "usninfo", menumain = "数据库查询", href = "/TabelSql/UsnRevise", icon = "fa fa-pencil", target = "_self", menustatus = true });
        //    mList.Add(new sysmenu { menuid = 9, menuname = "boxcellusn", menumain = "数据库查询", href = "/TabelSql/BoxCellUsnRevise", icon = "fa fa-pencil", target = "_self", menustatus = true });
        //    mList.Add(new sysmenu { menuid = 10, menuname = "boxrackcell", menumain = "数据库查询", href = "/TabelSql/BoxRackCellRevise", icon = "fa fa-pencil", target = "_self", menustatus = true });
        //    mList.Add(new sysmenu { menuid = 11, menuname = "rackcellinfo", menumain = "数据库查询", href = "/TabelSql/RackCellRevise", icon = "fa fa-pencil", target = "_self", menustatus = true });
        //    mList.Add(new sysmenu { menuid = 12, menuname = "pointinfo", menumain = "数据库查询", href = "/TabelSql/PointRevise", icon = "fa fa-pencil", target = "_self", menustatus = true });

        //    #endregion
        //    new SysMenuBll().AddMenuList(mList);

        //    return Json(new
        //    {
        //        code = 0,
        //        msg = "",
        //        date = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff"),
        //    }, JsonRequestBehavior.AllowGet);
        //}
    }
}