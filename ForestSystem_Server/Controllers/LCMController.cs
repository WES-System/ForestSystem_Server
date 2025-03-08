using ForestSystem_Server.Entities;
using ForestSystem_Server.Helper;
using ForestSystem_Server.Dao;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Mvc;

namespace ForestSystem_Server.Controllers
{
    //区域点位、货架、储位、工作台操作
    public class LCMController : Controller
    {
        #region 视图
        // 视图
        public ActionResult MapView()
        {
            return View();
        }
        //库别厂别
        public ActionResult Warehouse()
        {
            return View();
        }
        //增加库别厂别
        public ActionResult WarehouseAdd()
        {
            return View();
        }
        //修改库别厂别
        public ActionResult WarehouseChange(int id)
        {
            WarehouseInfo Info = ManageStorage.Instance.SelectWarehouseInfo(id);
            if (Info != null)
            {
                ViewData["WarehouseCode"] = Info.WarehouseCode;
                ViewData["Plant"] = Info.Plant;
                ViewData["WarehouseName"] = Info.WarehouseName;
            }
            return View();
        }

        //区域
        public ActionResult Area()
        {

            return View();
        }
        //增加区域
        public ActionResult AreaAdd()
        {

            return View();
        }
        //修改区域
        public ActionResult AreaChange(string code)
        {
            StorageAreaInfo Info = ManageStorage.Instance.SelectAreaInfo(code);
            if (Info != null)
            {
                ViewData["storagecode"] = Info.StorageCode;
                ViewData["storagename"] = Info.StorageName;
                ViewData["enable"] = Info.Enable;
            }
            return View();
        }

        //点位
        public ActionResult Coordinate()
        {

            return View();
        }
        //增加点位
        public ActionResult CoordinateAdd()
        {

            return View();
        }
        //修改点位
        public ActionResult CoordinateChange(int id)
        {

            ViewData["ID"] = id;
            return View();
        }
        //批量设置点位信息
        public ActionResult CoordinateUpdate(string data = "")
        {
            ViewData["list"] = data;
            return View();
        }

        //台车货架
        public ActionResult Carrier()
        {

            return View();
        }
        //增加台车货架
        public ActionResult CarrierAdd()
        {

            return View();
        }
        //修改台车货架
        public ActionResult CarrierChange(string CarrierCode)
        {

            ViewData["CarrierCode"] = CarrierCode;
            return View();
        }

        //工作台
        public ActionResult WorkStation()
        {

            return View();
        }
        //增加工作台
        public ActionResult WorkStationAdd()
        {

            return View();
        }
        //修改工作台
        public ActionResult WorkStationChange(int id)
        {

            ViewData["ID"] = id;
            return View();
        }

        //基础配置页
        public ActionResult BasicConfig()
        {

            return View();
        }

        //手动操作
        public ActionResult LCMEquipmentsView()
        {
            return View();
        }
        //AGV模板
        public ActionResult LCMTemplateInfoView()
        {

            return View();
        }
        //AGV模板增加
        public ActionResult LCMTemplateAddView()
        {

            return View();
        }
        //AGV模板修改
        public ActionResult LCMTemplateChangeView(int id)
        {

            ViewData["ID"] = id;
            return View();
        }
        //AGV任务操作
        public ActionResult LCMAGVOrdersOperateView()
        {

            return View();
        }
        //IT任务操作
        public ActionResult LCMITOrdersOperateView()
        {

            return View();
        }

        //显示具体IT任务信息
        public ActionResult LCMITOrderInfoView(string Code)
        {

            ViewData["ITOrderCode"] = Code;
            return View();
        }
        //显示具体AGV任务信息
        public ActionResult LCMAGVOrderInfoView(string Code)
        {

            ViewData["TaskCode"] = Code;
            return View();
        }

        #endregion

    }


}