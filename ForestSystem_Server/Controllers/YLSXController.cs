using ForestSystem_Server.Dao;
using ForestSystem_Server.Entities;
using ForestSystem_Server.Helper;
using ForestSystem_Server.Service;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace ForestSystem_Server.Controllers
{
    public class YLSXController : Controller
    {
        #region UI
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

        //任务操作
        public ActionResult EquipmentsView()
        {
            return View();
        }
        //AGV模板
        public ActionResult TemplateInfoView()
        {
            return View();
        }
        //AGV模板增加
        public ActionResult TemplateAddView()
        {
            return View();
        }
        //AGV模板修改
        public ActionResult TemplateChangeView(int id)
        {
            ViewData["ID"] = id;
            return View();
        }
        //AGV任务操作
        public ActionResult AGVOrdersOperateView()
        {
            return View();
        }
        //显示具体AGV任务信息
        public ActionResult AGVOrderInfoView(string Code)
        {
            ViewData["TaskCode"] = Code;
            return View();
        }

        //基础配置页
        public ActionResult BasicConfig()
        {
            return View();
        }
        //备料发车操作
        public ActionResult StartRunView()
        {
            return View();
        }
        //下料操作
        public ActionResult OperationView()
        {
            return View();
        }
        #endregion

        #region 功能
        //获取对应线别 的点位状态信息
        public ActionResult InitPointStateView(string Area)
        {
            try
            {
                List<StorageCoordinateInfo> PointInfos = new List<StorageCoordinateInfo> { };
                PointInfos = ManageStorage.Instance.SelectCoordinateInfoList("YLSX", Area, null, 0);
                foreach (StorageCoordinateInfo coordinateInfo in PointInfos)
                {
                    if (coordinateInfo.State == 4)
                    {
                        //查找该点位上的货架
                        CarrierInfo carrier = ManageStorage.Instance.SelectCarrierInfo(coordinateInfo.ScenarioCode, coordinateInfo.LocationCode, 0, null, true, false);
                        if (carrier == null || string.IsNullOrEmpty(carrier.CarrierCode))
                        {
                            LoggerHelper.Error($"点位{coordinateInfo.LocationCode}-状态（{coordinateInfo.State}）,未找到该点的货架！需要检查货架/点位数据！");
                            coordinateInfo.State = 10;
                            continue;
                        }
                        if (carrier.Empty) { coordinateInfo.State = 5; }
                        else { coordinateInfo.State = 6; }
                    }
                }
                Hashtable data = new Hashtable();
                data.Add("code", "200");
                data.Add("points", PointInfos);
                return new JsonResult()
                {
                    Data = data,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"获取点位信息请求 内容后台处理异常，区域:{Area}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"区域:{Area}获取点位信息请求 后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //获取对应线别 的点位状态信息
        public ActionResult InitPointView(string Area)
        {
            try
            {
                List<StorageCoordinateInfo> PointInfos = new List<StorageCoordinateInfo> { };
                PointInfos = ManageStorage.Instance.SelectCoordinateInfoList("YLSX", Area, null, 0);
                Hashtable data = new Hashtable();
                data.Add("code", "200");
                data.Add("points", PointInfos);
                return new JsonResult()
                {
                    Data = data,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"获取点位信息请求 内容后台处理异常，区域:{Area}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"区域:{Area}获取点位信息请求 后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }

        //下发任务
        public async Task<JsonResult> StartOrder(string data)
        {
            try
            {
                string res = "Success";
                if (string.IsNullOrEmpty(data))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
                if (entity == null || string.IsNullOrEmpty(entity?.StorageCode) || string.IsNullOrEmpty(entity?.LocationCode))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                await Task.Run(() =>
                {
                    LoggerHelper.Info($"原料上线下发任务请求 开始！Next->加载模板:{entity.TaskName},加载起点:{entity.LocationCode}！");
                    //TODO:判断点位集合与货架信息，下发任务
                    AGVTemplateInfo aGVTemplate = ManageAGV.Instance.SelectAGVTemplatInfo(entity.TaskName);
                    if (aGVTemplate == null || string.IsNullOrEmpty(aGVTemplate.TaskName))
                    {
                        LoggerHelper.Warn($"原料上线下发任务请求 查找模板:{entity.TaskName}-信息:{JsonConvert.SerializeObject(aGVTemplate)}");
                        res = $"未找到AGV任务模板-{entity.TaskName}";
                        return;
                    }
                    //判断起点
                    StorageCoordinateInfo startPoint = ManageStorage.Instance.SelectCoordinateInfo(entity.LocationCode);
                    if (startPoint == null || string.IsNullOrEmpty(startPoint.LocationCode))
                    {
                        res = $"未找到起点：{entity.LocationCode}！";
                        LoggerHelper.Warn($"原料上线下发任务请求 未找到起点：{entity.LocationCode}！");
                        return;
                    }
                    LoggerHelper.Info($"原料上线下发任务请求 ！加载起点:{entity.LocationCode},Next->加载货架！");
                    //判断AGV所在位置

                    //查询并改托盘状态为满
                    CarrierInfo carrier = ManageStorage.Instance.SelectCarrierInfo(aGVTemplate.ScenarioCode, startPoint.LocationCode, 0, null, true,false);
                    if (carrier == null || string.IsNullOrEmpty(carrier.CarrierCode))
                    {
                        res = $"未找到起点位置的货架：{entity.LocationCode}！";
                        LoggerHelper.Warn($"原料上线下发任务请求 未找到起点位置的货架：{entity.LocationCode}！");
                        return;
                    }
                    else
                    {
                        ManageStorage.Instance.ChangeCarrierInfo(carrier.CarrierCode, startPoint.LocationCode, carrier.Plant, false, true);
                    }
                    LoggerHelper.Info($"原料上线下发任务请求  加载货架:{carrier.CarrierCode},Next->判断线边仓空闲点位！");

                    //判断线边仓空闲点位
                    StorageCoordinateInfo LinePoint = new StorageCoordinateInfo();
                    List<StorageCoordinateInfo> coordinateInfos = ManageStorage.Instance.SelectCoordinateInfoList(aGVTemplate.ScenarioCode, entity.StorageCode, null, 1);
                    if (coordinateInfos == null || coordinateInfos.Count <= 0)
                    {
                        //线边仓无空闲点位时，判断线边仓的空托盘,将线边仓空货架搬运到楼下
                        coordinateInfos = ManageStorage.Instance.SelectCoordinateInfoList(aGVTemplate.ScenarioCode, entity.StorageCode, null, 0);
                        if (coordinateInfos == null || coordinateInfos.Count <= 0)
                        {
                            res = $"线边仓：{entity.StorageCode},未找到空闲点位！";
                            LoggerHelper.Warn($"原料上线下发任务请求 线边仓：{entity.StorageCode},未找到空闲点位！");
                        }
                        else
                        {
                            CarrierInfo carrier1 = new CarrierInfo();
                            foreach (StorageCoordinateInfo point in coordinateInfos)
                            {
                                carrier1 = ManageStorage.Instance.SelectCarrierInfo(aGVTemplate.ScenarioCode, point.LocationCode, 0, null, true, true);
                                if (carrier1 != null && carrier1?.MapPointCode == point.LocationCode && carrier1.Empty)
                                {
                                    LinePoint = point;
                                    break;
                                }
                            }
                            if (carrier1 == null || string.IsNullOrEmpty(carrier1.CarrierCode))
                            {
                                LoggerHelper.Info($"原料上线下发任务请求 线边仓：{entity.StorageCode},未找到空闲点位！");
                                res = $"线边仓：{entity.StorageCode},未找到空货架！";
                            }
                            else
                            {
                                StorageCoordinateInfo coordinateInfo1 = ManageStorage.Instance.SelectCoordinateInfo(carrier.ScenarioCode, aGVTemplate.StartArea, null);
                                if (coordinateInfo1 != null && !string.IsNullOrEmpty(coordinateInfo1.LocationCode) && coordinateInfo1.State == 1)
                                {
                                    //增加AGV任务(楼上->楼下)
                                    string AGVreqCode1 = MethodHelper.Instance.GetUUID();
                                    string[] runpath1 = new string[] { carrier1.MapPointCode, startPoint.LocationCode };
                                    int orderres1 = ManageOrder.Instance.AddAGVOrderInfo(AGVreqCode1, aGVTemplate.ScenarioCode, "", aGVTemplate.TaskName, aGVTemplate.SecendTaskType, null, carrier.CarrierCode, carrier.CarrierDir,
                                        runpath1, 0, null, aGVTemplate.Priority, "0", CommandType.AGVCarry.ToString(), 3);
                                    if (orderres1 != 0) { LoggerHelper.Info($"原料上线下发任务请求 增加AGV任务(楼上->楼下)失败！"); res = $"增加AGV任务(楼上->楼下)失败！"; }
                                }
                            }
                        }
                    }
                    else
                    {
                        LinePoint = coordinateInfos[0];
                    }

                    System.Threading.Thread.Sleep(100);
                    if (LinePoint == null || string.IsNullOrEmpty(LinePoint.LocationCode))
                    {
                        res = $"发送边仓任务，线边仓没有空闲点！";
                        LoggerHelper.Warn($"原料上线下发任务请求 发送边仓任务，线边仓没有空闲点！");
                        return;
                    }
                    //增加AGV任务(楼下->楼上)
                    string AGVreqCode = MethodHelper.Instance.GetUUID();
                    LoggerHelper.Info($"原料上线下发任务请求 信息准备完成！起点:{carrier.MapPointCode},终点:{LinePoint.LocationCode},货架:{carrier.CarrierCode};Next->增加AGV任务！");
                    string AGVTaskType = aGVTemplate.TaskType;
                    
                    string[] runpath = new string[] { carrier.MapPointCode, LinePoint.LocationCode };
                    int orderres = ManageOrder.Instance.AddAGVOrderInfo(AGVreqCode, aGVTemplate.ScenarioCode, "", aGVTemplate.TaskName, AGVTaskType, null, carrier.CarrierCode, carrier.CarrierDir,
                        runpath, 0, null, aGVTemplate.Priority, "0", CommandType.AGVCarry.ToString(), 3);
                    if (orderres != 0) { LoggerHelper.Info($"原料上线下发任务请求 增加AGV任务(楼下->楼上)失败！"); res = $"增加AGV任务(楼下->楼上)失败！"; }
                    else
                    {
                        //修改目标点位状态，改为任务状态
                        ManageStorage.Instance.ChangeCoordinateInfo(LinePoint.LocationCode, LinePoint.ScenarioCode, null, 2, true);
                    }

                });
                if (res.Contains("Success"))
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = res }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"原料上线下发任务请求 内容后台处理异常，，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $" 后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //下架操作//主要依据点位，如果没有货架码，则根据点位找位于该点上的货架
        public async Task<JsonResult> TakenOff(string data)
        {
            try
            {
                if (string.IsNullOrEmpty(data))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
                if (entity == null || string.IsNullOrEmpty(entity?.StorageCode) || string.IsNullOrEmpty(entity?.LocationCode) || string.IsNullOrEmpty(entity?.TaskName))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"缺少区域与点位信息" }, JsonRequestBehavior.AllowGet);
                }

                //改托盘状态为空
                string res = "Success";
                await Task.Run(() =>
                {
                    LoggerHelper.Info($"原料上线下架任务请求 开始！Next->加载模板:{entity.TaskName},加载点位:{entity.LocationCode},加载货架:{entity.CarrierCode}！");
                    StorageCoordinateInfo coordinateInfo = ManageStorage.Instance.SelectCoordinateInfo(entity.LocationCode);
                    if (coordinateInfo == null || string.IsNullOrEmpty(coordinateInfo.LocationCode))
                    {
                        res = $"未找到点位{entity.LocationCode}";
                    }
                    CarrierInfo carrier = new CarrierInfo();
                    //查询并改托盘状态为空
                    if (string.IsNullOrEmpty(entity.CarrierCode))
                    {
                        carrier = ManageStorage.Instance.SelectCarrierInfo(entity.ScenarioCode, entity.LocationCode, 1, null, false, false);
                    }
                    else
                    {
                        carrier = ManageStorage.Instance.SelectCarrierInfo(entity.CarrierCode);
                    }
                    if (carrier == null || string.IsNullOrEmpty(carrier.CarrierCode))
                    {
                        LoggerHelper.Warn($"原料上线下架任务请求 未找到位置:{entity.LocationCode}的货架:{entity.CarrierCode}！");
                        res = $"未找到位置:{entity.LocationCode}的货架:{entity.CarrierCode}！";
                    }
                    else
                    {
                        LoggerHelper.Info($"原料上线下架任务请求 Next->修改货架:{carrier.CarrierCode}-空货架！");
                        ManageStorage.Instance.ChangeCarrierInfo(carrier.CarrierCode, entity.LocationCode, carrier.Plant, true, true);
                        AGVTemplateInfo aGVTemplate = ManageAGV.Instance.SelectAGVTemplatInfo(entity.TaskName);
                        if (aGVTemplate == null || string.IsNullOrEmpty(aGVTemplate.TaskName))
                        {
                            LoggerHelper.Warn($"原料上线下发任务请求 查找模板:{entity.TaskName}-信息:{JsonConvert.SerializeObject(aGVTemplate)}");
                            res = $"未找到AGV任务模板-{entity.TaskName}";
                            return;
                        }
                        StorageCoordinateInfo coordinateInfo1 = ManageStorage.Instance.SelectCoordinateInfo(carrier.ScenarioCode, aGVTemplate.EndArea, null,1);
                        if (coordinateInfo1 != null && !string.IsNullOrEmpty(coordinateInfo1.LocationCode))
                        {
                            string AGVreqCode = MethodHelper.Instance.GetUUID();
                            LoggerHelper.Info($"原料上线下架任务请求 Next->增加任务:{AGVreqCode}-起点:{carrier.MapPointCode},终点:{coordinateInfo1.LocationCode},货架:{carrier.CarrierCode}！");
                            string[] runpath = new string[] { carrier.MapPointCode, coordinateInfo1.LocationCode };
                            ManageOrder.Instance.AddAGVOrderInfo(AGVreqCode, aGVTemplate.ScenarioCode, "", aGVTemplate.TaskName, aGVTemplate.TaskType, null, carrier.CarrierCode, carrier.CarrierDir,
                                runpath, 0, null, aGVTemplate.Priority, "0", CommandType.AGVCarry.ToString(), 3);
                        }
                        else
                        {
                            LoggerHelper.Info($"原料上线下架任务请求 区域:{aGVTemplate.EndArea}，未找到空点！");
                        }
                        LoggerHelper.Info($"原料上线下架任务请求 处理完成！");
                    }

                });
                if (res.Contains("Success"))
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = res }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"原料上线下架操作 内容后台处理异常，，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $" 后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }

        //上架操作
        public async Task<JsonResult> TakenOn(string data)
        {
            try
            {
                if (string.IsNullOrEmpty(data))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
                if (entity == null || string.IsNullOrEmpty(entity?.StorageCode) || string.IsNullOrEmpty(entity?.LocationCode))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"缺少区域与点位信息" }, JsonRequestBehavior.AllowGet);
                }

                //改托盘状态为空
                string res = "Success";
                await Task.Run(() =>
                {
                    StorageCoordinateInfo coordinateInfo = ManageStorage.Instance.SelectCoordinateInfo(entity.LocationCode);
                    if (coordinateInfo == null || string.IsNullOrEmpty(coordinateInfo.LocationCode))
                    {
                        res = $"未找到点位{entity.LocationCode}";
                    }
                    CarrierInfo carrier = new CarrierInfo();
                    //查询并改托盘状态为空
                    if (string.IsNullOrEmpty(entity.CarrierCode))
                    {
                        carrier = ManageStorage.Instance.SelectCarrierInfo(entity.ScenarioCode, entity.LocationCode, 0, null, true, false);
                    }
                    else
                    {
                        carrier = ManageStorage.Instance.SelectCarrierInfo(entity.CarrierCode);
                    }
                    if (carrier == null || string.IsNullOrEmpty(carrier.CarrierCode))
                    {
                        res = $"未找到位置:{entity.LocationCode}的货架:{entity.CarrierCode}！";
                    }
                    else
                    {
                        ManageStorage.Instance.ChangeCarrierInfo(carrier.CarrierCode, entity.LocationCode, carrier.Plant, false, true);
                    }

                });
                if (res.Contains("Success"))
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = res }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"原料上线上架操作 内容后台处理异常，，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $" 后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion
    }
}