using ForestSystem_Server.Entities;
using ForestSystem_Server.Helper;
using ForestSystem_Server.Dao;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ForestSystem_Server.Service;

namespace ForestSystem_Server.Controllers
{
    public class WarehouseController : Controller
    {
        #region 功能
        //初始化点位页面信息（场景、区域、厂别）
        public ActionResult InitView(string ScenarioCode)
        {
            try
            {
                List<string> AreaInfos = new List<string> { };
                List<string> BasicConfigInfos = new List<string> { };

                List<StorageAreaInfo> areaInfos = ManageStorage.Instance.SelectAreaInfo(null, null, ScenarioCode);
                List<BasicConfigInfo> basicConfigInfos = ManageStorage.Instance.SelectBasicConfigInfo();
                if (areaInfos != null && areaInfos.Count > 0)
                {
                    foreach (var item in areaInfos)
                    {
                        AreaInfos.Add(item.StorageCode);
                    }
                }
                if (basicConfigInfos != null && basicConfigInfos.Count > 0)
                {
                    foreach (var item in basicConfigInfos)
                    {
                        BasicConfigInfos.Add(item.ScenarioCode);
                    }
                }
                Hashtable data = new Hashtable();
                data.Add("code", "200");
                data.Add("storages", AreaInfos);
                data.Add("scenarios", BasicConfigInfos);
                return new JsonResult()
                {
                    Data = data,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"获取区域列表请求 内容后台处理异常，内容为{ScenarioCode}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{ScenarioCode} 后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }

        #region 区域管理
        //增加区域
        public ActionResult AddArea(string data)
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
                string res = ManageStorage.Instance.AddAreaInfo(entity.StorageCode, entity.StorageName, entity.ScenarioCode, entity.Enable);
                if (res.Contains("成功"))
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "新增成功" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "数据库异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"增加区域请求 内容后台处理异常，内容为{data.ToString()}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //删除区域
        public ActionResult DelArea(string data)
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
                LoggerHelper.Info($"用户:{entity?.LoginUser}，删除区域:{entity.StorageCode}!");
                int res = ManageStorage.Instance.DelAreaInfo(entity.ID, entity.StorageCode);

                if (res == 0)
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "删除区域成功" }, JsonRequestBehavior.AllowGet);
                else if (res == 2)
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "没有此区域" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "删除异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"删除区域请求 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data} 后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //批量删除区域//TODO
        public ActionResult BacthDelArea(string data)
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
                int res = ManageStorage.Instance.DelAreaInfo(entity.ID, entity.StorageCode);

                if (res == 0)
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "删除区域成功" }, JsonRequestBehavior.AllowGet);
                else if (res == 2)
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "没有此区域" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "删除异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"批量删除区域请求 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data} 后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //修改区域
        public ActionResult ChangeArea(string data)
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
                int res = ManageStorage.Instance.ChangeAreaInfo(entity.StorageCode, entity.StorageName, entity.ScenarioCode, entity.Enable);
                if (res == 0)
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "数据库操作异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改区域请求 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data}后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        /// <summary>
        /// 查询区域  
        /// </summary>
        /// <param name="data">
        /// 1.传入null 查询所有区域
        /// 2.传入场景码、区域码 查询指定区域
        /// </param>
        /// <returns></returns>
        public string SelectAreas(int page, int limit, string StorageCode = "", string ScenarioCode = "")
        {
            try
            {
                StorageCode = StorageCode.Trim();
                ScenarioCode = ScenarioCode.Trim();
                //获取区域信息
                List<StorageAreaInfo> InfoList = ManageStorage.Instance.SelectAreaInfo(StorageCode, null, ScenarioCode, page, limit);
                if (InfoList == null)
                {
                    LoggerHelper.Error($"查询区域 未找到信息，内容:StorageCode={StorageCode},ScenarioCode={ScenarioCode}");
                    return JsonConvert.SerializeObject(new { code = 100, dateTime = DateTime.Now.ToString(), msg = $"未找到{ScenarioCode}场景-{StorageCode}区域信息", data = "" });
                }
                long count = ManageStorage.Instance.SelectAreaInfoCount(StorageCode, null, ScenarioCode);
                return JsonConvert.SerializeObject(new { code = 0, msg = "Success", count = count, data = InfoList });
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"查询区域 请求内容后台处理异常，StorageCode={StorageCode},ScenarioCode={ScenarioCode}，异常：{ex.Message}");
                return JsonConvert.SerializeObject(new { code = 500, msg = $"后台处理异常！{ScenarioCode}场景-{StorageCode}区域" });
            }
        }
        /// <summary>
        /// 查询区域  
        /// </summary>
        /// <param name="data">
        /// 1.传入null 查询所有区域
        /// 2.传入场景码、区域码 查询指定区域
        /// </param>
        /// <returns></returns>
        public ActionResult SelectArea(string data = "{\"ScenarioCode\":\"LCM\"}")
        {
            try
            {
                string scenarioCode = null;
                string storageCode = null;
                if (!string.IsNullOrEmpty(data))
                {
                    MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
                    scenarioCode = entity.ScenarioCode;
                    storageCode = entity.StorageCode;
                }

                //获取区域信息
                List<StorageAreaInfo> InfoList = ManageStorage.Instance.SelectAreaInfo(storageCode, null, scenarioCode);
                List<Hashtable> Infos = new List<Hashtable>();
                if (InfoList == null)
                {
                    return Json(new { code = 100, dateTime = DateTime.Now.ToString(), msg = "未找到区域信息", data = "" }, JsonRequestBehavior.AllowGet);
                }
                foreach (StorageAreaInfo info in InfoList)
                {
                    Hashtable Info = new Hashtable();
                    Info.Add("StorageCode", info.StorageCode);
                    Info.Add("StorageName", info.StorageName);
                    Info.Add("ScenarioCode", info.ScenarioCode);
                    Info.Add("SiteArea", info.SiteArea);
                    Info.Add("Enable", info.Enable);
                    Infos.Add(Info);
                }
                Hashtable senddata = new Hashtable();
                senddata.Add("code", "0");
                senddata.Add("count", InfoList.Count);
                senddata.Add("data", Infos);
                return new JsonResult()
                {
                    Data = senddata,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"查询区域 请求内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"后台处理异常！请求内容{data}" }, JsonRequestBehavior.AllowGet);
            }
        }


        public JsonResult QueryMapName()
        {
            List<Hashtable> ht2 = new List<Hashtable>();
            List<string> list = new List<string>() { "EO1出货", "KFCS", "KF", "E03KF2", "PCBA", "成品下线", "CC2", "CC1A", "CC1B", "E03FA车间" };
            for (int i = 0; i < list.Count; i++)
            {
                Hashtable ht = new Hashtable();
                ht.Add("id", i + 1);                 //id
                ht.Add("mapname", list[i]);                  //地图简称
                ht2.Add(ht);
            }
            //foreach (var item in list)
            //{
            //}
            Hashtable h3 = new Hashtable();
            h3.Add("code", "0");
            h3.Add("count", "200");
            h3.Add("data", ht2);
            return new JsonResult()
            {
                Data = h3,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };
        }
        #endregion

        #region 点位管理
        //增加单个点位
        public ActionResult AddCoordinate(string data)
        {
            try
            {
                if (string.IsNullOrEmpty(data))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
                if (entity == null|| string.IsNullOrEmpty(entity.LocationCode))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                string LocationName = string.IsNullOrEmpty(entity.LocationName)? entity.LocationCode: entity.LocationName;
                string res = ManageStorage.Instance.AddCoordinateInfo(entity.LocationCode, LocationName, entity.ScenarioCode, entity.StorageCode, entity.Line, entity.Plant, entity.IsAutoSup, entity.X, entity.Y, entity.PointType, entity.Enable ? 1 : 3);
                if (res.Contains("成功"))
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "新增坐标点位出现错误" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"增加点位请求 内容后台处理异常，内容为{data.ToString()}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data} 后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //点位初始化 RCS获取增加点位
        public ActionResult InitGetCoordinate(string data)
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
                //TODO:根据RCS配置 转化场景
                string mapShortName = entity.StorageCode;
                string res = AGVOperateService.Instance.SyncRCSMapDatas(entity.ScenarioCode, mapShortName, null);
                if (res.Contains("成功"))
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = res }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"点位初始化 内容后台处理异常，内容为{data.ToString()}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data} 后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //删除点位
        public ActionResult DelCoordinate(string data)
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
                LoggerHelper.Info($"用户:{entity?.LoginUser}，删除点位:{entity.LocationCode}!");
                int res = ManageStorage.Instance.DelCoordinateInfo(entity.ID, entity.LocationCode);

                if (res == 0)
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "删除点位成功" }, JsonRequestBehavior.AllowGet);
                else if (res == 2)
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "没有此点位" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "删除异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"删除点位请求 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data} 后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //批量删除点位
        public ActionResult BacthDelCoordinate(string data)
        {
            try
            {
                List<MessageDataEntity> entity = JsonConvert.DeserializeObject<List<MessageDataEntity>>(data);
                if (entity.Count <= 0)
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = "输入字串不合法" }, JsonRequestBehavior.AllowGet);
                }
                int res = 1;//ManageStorage.Instance.BacthDelCoordinateInfo(item.ID, item.LocationCode);

                if (res == 0)
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "批量删除点位成功" }, JsonRequestBehavior.AllowGet);
                else if (res == 2)
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "没有此点位" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "删除异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"删除点位请求 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data} 后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //修改点位
        public ActionResult ChangeCoordinate(string data)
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

                int res = 0;
                if (entity.LocationCode.Contains(","))//批量修改厂别区域
                {
                    string[] LocationCodes = entity.LocationCode.Split(new char[2] { ',', '，' });
                    foreach (string code in LocationCodes)
                    {
                        if (!string.IsNullOrEmpty(code))
                            res = ManageStorage.Instance.ChangeCoordinateInfo(code, entity.ScenarioCode, entity.StorageCode, entity.Plant);
                        res += res;
                    }
                }
                else
                {
                    res = ManageStorage.Instance.ChangeCoordinateInfo(entity.LocationCode,entity.LocationName, entity.ScenarioCode, entity.StorageCode, entity.Line, entity.Plant, entity.IsAutoSup, entity.X, entity.Y, entity.Enable ? 1 : 3);
                }
                if (res == 0)
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "修改坐标点位出现错误" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"查询点位请求 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data}后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        /// <summary>
        ///  查询点位
        /// </summary>
        /// <param name="data">
        /// 1.传入null 查询所有点位
        /// 2.传入ID、场景码、区域码、点位码 查询指定点位
        /// </param>
        /// <param name="page">页码</param>
        /// <param name="limit">每页显示的条数</param>
        /// <returns></returns>
        public string SelectCoordinates(int page, int limit, string LocationCode = "", string StorageCode = "", string ScenarioCode = "")
        {
            try
            {
                LocationCode = LocationCode.Trim();
                StorageCode = StorageCode.Trim();
                ScenarioCode = ScenarioCode.Trim();
                List<StorageCoordinateInfo> InfoList = ManageStorage.Instance.SelectCoordinatesInfo(LocationCode, ScenarioCode, StorageCode, page, limit);
                if (InfoList == null)
                {
                    LoggerHelper.Error($"查询点位 未找到信息，内容:LocationCode={LocationCode},StorageCode={StorageCode},ScenarioCode={ScenarioCode}");
                    return JsonConvert.SerializeObject(new { code = 100, dateTime = DateTime.Now.ToString(), msg = $"未找到{StorageCode}区域-{ScenarioCode}场景-{LocationCode}点位的信息", data = "" });
                }
                long count = ManageStorage.Instance.SelectCoordinatesInfoCount(null, ScenarioCode, StorageCode);
                return JsonConvert.SerializeObject(new { code = 0, count = count, msg = "Success", data = InfoList });
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"查询点位请求 内容后台处理异常，内容:{StorageCode}区域-{ScenarioCode}场景-{LocationCode}点位，异常：{ex.Message}");
                return JsonConvert.SerializeObject(new { code = 100, count = 0, msg = $"查询点位请求 处理异常，内容:{StorageCode}区域-{ScenarioCode}场景-{LocationCode}点位", data = "" });
            }
        }
        /// <summary>
        ///  查询点位
        /// </summary>
        /// <param name="data">
        /// 1.传入null 查询所有点位
        /// 2.传入ID、场景码、区域码、点位码 查询指定点位
        /// </param>
        /// <param name="page">页码</param>
        /// <param name="limit">每页显示的条数</param>
        /// <returns></returns>
        public JsonResult SelectCoordinate(string data)
        {
            try
            {
                List<StorageCoordinateInfo> InfoList = new List<StorageCoordinateInfo>();
                List<Hashtable> Infos = new List<Hashtable>();
                Hashtable senddata = new Hashtable();
                //查询所有点位
                if (string.IsNullOrEmpty(data))
                {
                    InfoList = ManageStorage.Instance.SelectCoordinatesInfo(null, null, null);
                }
                else//查询指定点位
                {
                    MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
                    if (entity.ID > 0)  //按照ID查询
                    {
                        StorageCoordinateInfo Coordinate = ManageStorage.Instance.SelectCoordinateInfo(entity.ID);
                        if (Coordinate == null)
                        {
                            return Json(new { code = 100, dateTime = DateTime.Now.ToString(), msg = $"未找ID:{entity.ID}的点位信息" }, JsonRequestBehavior.AllowGet);
                        }
                        Hashtable Info = new Hashtable();
                        Info.Add("ID", Coordinate.ID);
                        Info.Add("LocationCode", Coordinate.LocationCode);
                        Info.Add("LocationName", Coordinate.LocationName);
                        Info.Add("ScenarioCode", Coordinate.ScenarioCode);
                        Info.Add("StorageCode", Coordinate.StorageCode);
                        Info.Add("Line", Coordinate.Line);
                        Info.Add("Plant", Coordinate.Plant);
                        Info.Add("IsAutoSup", Coordinate.IsAutoSup);
                        Info.Add("X", Coordinate.X);
                        Info.Add("Y", Coordinate.Y);
                        Info.Add("Enable", Coordinate.State == 3 ? false : true);
                        senddata.Add("code", "0");
                        senddata.Add("count", 1);
                        senddata.Add("data", Info);
                        return new JsonResult()
                        {
                            Data = senddata,
                            JsonRequestBehavior = JsonRequestBehavior.AllowGet
                        };
                    }
                    else if (!string.IsNullOrEmpty(entity.LocationCode))  //按照点位码查询
                    {
                        StorageCoordinateInfo Coordinate = ManageStorage.Instance.SelectCoordinateInfo(entity.LocationCode);
                        if (Coordinate == null)
                        {
                            return Json(new { code = 100, dateTime = DateTime.Now.ToString(), msg = $"未找点位{entity.LocationCode}的信息" }, JsonRequestBehavior.AllowGet);
                        }
                        Hashtable Info = new Hashtable();
                        Info.Add("ID", Coordinate.ID);
                        Info.Add("LocationCode", Coordinate.LocationCode);
                        Info.Add("LocationName", Coordinate.LocationName);
                        Info.Add("ScenarioCode", Coordinate.ScenarioCode);
                        Info.Add("StorageCode", Coordinate.StorageCode);
                        Info.Add("Line", Coordinate.Line);
                        Info.Add("Plant", Coordinate.Plant);
                        Info.Add("IsAutoSup", Coordinate.IsAutoSup);
                        Info.Add("X", Coordinate.X);
                        Info.Add("Y", Coordinate.Y);
                        Info.Add("Enable", Coordinate.State == 3 ? false : true);
                        senddata.Add("code", "0");
                        senddata.Add("count", 1);
                        senddata.Add("data", Info);
                        return new JsonResult()
                        {
                            Data = senddata,
                            JsonRequestBehavior = JsonRequestBehavior.AllowGet
                        };
                    }
                    else  //按照场景码、区域码查询
                    {
                        InfoList = ManageStorage.Instance.SelectCoordinatesInfo(null, entity.ScenarioCode, entity.StorageCode);
                    }
                }
                if (InfoList == null)
                {
                    return Json(new { code = 100, dateTime = DateTime.Now.ToString(), msg = "未找到点位信息", data = "" }, JsonRequestBehavior.AllowGet);
                }
                foreach (StorageCoordinateInfo info in InfoList)
                {
                    Hashtable Info = new Hashtable();
                    Info.Add("ID", info.ID);
                    Info.Add("LocationCode", info.LocationCode);
                    Info.Add("LocationName", info.LocationName);
                    Info.Add("StorageCode", info.StorageCode);
                    Info.Add("Line", info.Line);
                    Info.Add("Plant", info.Plant);
                    Info.Add("IsAutoSup", info.IsAutoSup);
                    Info.Add("X", info.X);
                    Info.Add("Y", info.Y);
                    Info.Add("State", info.State);
                    Info.Add("Enable", info.State == 3 ? false : true);
                    Infos.Add(Info);
                }
                senddata.Add("code", "0");
                senddata.Add("count", InfoList.Count);
                senddata.Add("data", Infos);
                return new JsonResult()
                {
                    Data = senddata,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"查询点位请求 内容后台处理异常，内容为“{data}”，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data}后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        #region 台车货架管理
        //增加台车货架
        public ActionResult AddCarrier(string data)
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

                int carrierState = string.IsNullOrEmpty(entity.CarrierState) ? 0 : Convert.ToInt32(entity.CarrierState);
                string res = ManageStorage.Instance.AddCarrierInfo(entity.CarrierCode, entity.ScenarioCode, entity.StorageCode, entity.MapPointCode, entity.Plant, entity.LocationCode, entity.CarrierType, carrierState, entity.Empty);
                //修改终点点位锁定状态
                res += ManageStorage.Instance.ChangeCoordinateInfo(entity.MapPointCode, entity.ScenarioCode, null, 4, false);
                if (res.Contains("成功"))
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = res }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"增加台车货架请求 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data}后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //删除台车货架
        public ActionResult DelCarrier(string data)
        {
            try
            {
                if (string.IsNullOrEmpty(data))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
                if (entity == null||string.IsNullOrEmpty(entity.CarrierCode))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                CarrierInfo carrier = ManageStorage.Instance.SelectCarrierInfo(entity.CarrierCode);
                if (carrier == null || carrier.CarrierState == 2)
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"{entity.CarrierCode},货架未找到/货架任务中" }, JsonRequestBehavior.AllowGet);
                }
                int res = ManageStorage.Instance.DelCarrierInfo(entity.CarrierCode);
                if (res == 0)
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else if (res == 2)
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "没有此台车货架" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "删除异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"删除台车货架请求 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data}后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //批量删除台车货架//TODO
        public ActionResult BacthDelCarrier(string data)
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
                int res = ManageStorage.Instance.DelCarrierInfo(entity.StorageCode);

                if (res == 0)
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "删除台车货架成功" }, JsonRequestBehavior.AllowGet);
                else if (res == 2)
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "没有此台车货架" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "删除异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"批量删除台车货架请求 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data} 后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //修改台车货架
        public ActionResult ChangeCarrier(string data)
        {
            try
            {
                if (string.IsNullOrEmpty(data))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
                if (entity == null||string.IsNullOrEmpty(entity.CarrierCode))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                int carrierState = string.IsNullOrEmpty(entity.CarrierState) ? 0 : Convert.ToInt32(entity.CarrierState);
                int res = ManageStorage.Instance.ChangeCarrierInfo(entity.CarrierCode, entity.ScenarioCode, entity.StorageCode, entity.MapPointCode, entity.Plant, entity.LocationCode, entity.CarrierType, entity.Empty, carrierState);
                if (res == 0)
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "数据库操作异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"查询台车货架请求 内容后台处理异常，内容为{data.ToString()}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data}后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //查询台车货架
        public string SelectCarriers(int page, int limit, string CarrierCode = "", string CarrierState = "",string CarrierType = "", string ScenarioCode = "")
        {
            try
            {
                CarrierCode = CarrierCode.Trim();
                CarrierState = CarrierState.Trim();
                ScenarioCode = ScenarioCode.Trim();
                int carrierState = string.IsNullOrEmpty(CarrierState) ? 0 : Convert.ToInt32(CarrierState);
                List<CarrierInfo> InfoList = ManageStorage.Instance.SelectCarrierInfo(CarrierCode, ScenarioCode, null, null, null, null, CarrierType, carrierState, page, limit);
                if (InfoList == null)
                {
                    LoggerHelper.Error($"查询货架 未找到信息，内容:CarrierState={CarrierState},CarrierState={CarrierState},ScenarioCode={ScenarioCode}");
                    return JsonConvert.SerializeObject(new { code = 100, msg = $"未找到{ScenarioCode}场景-状态{CarrierState}-{CarrierCode}货架的信息" });
                }
                long count = ManageStorage.Instance.SelectCarrierInfoCount(CarrierCode, ScenarioCode, null, null, null, null, CarrierType, carrierState);
                return JsonConvert.SerializeObject(new { code = 0, count = count, msg = "Success", data = InfoList });

            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"查询台车货架 请求内容后台处理异常，内容:CarrierState={CarrierState},CarrierState={CarrierState},ScenarioCode={ScenarioCode}，异常：{ex.Message}");
                return JsonConvert.SerializeObject(new { code = 500, msg = $"后台处理异常！{ScenarioCode}场景-状态{CarrierState}-{CarrierCode}货架" });
            }
        }
        //查询台车货架
        public ActionResult SelectCarrier(string data)
        {
            try
            {
                List<CarrierInfo> InfoList = new List<CarrierInfo>();
                List<Hashtable> Infos = new List<Hashtable>();
                Hashtable senddata = new Hashtable();
                if (string.IsNullOrEmpty(data))
                {
                    //查询所有货架信息
                    InfoList = ManageStorage.Instance.SelectCarrierInfo(null, null, null, null, null, null, null, 0);
                }
                else //查询指定货架
                {
                    MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
                    if (!string.IsNullOrEmpty(entity.CarrierCode))//按照货架查询
                    {
                        CarrierInfo carrier = ManageStorage.Instance.SelectCarrierInfo(entity.CarrierCode);
                        if (carrier == null)
                        {
                            return Json(new { code = 100, dateTime = DateTime.Now.ToString(), msg = $"未找货架:{entity.LocationCode}的信息" }, JsonRequestBehavior.AllowGet);
                        }
                        Hashtable Info = new Hashtable();
                        Info.Add("CarrierCode", carrier.CarrierCode);
                        Info.Add("ScenarioCode", carrier.ScenarioCode);
                        Info.Add("StorageCode", carrier.StorageCode);
                        Info.Add("Plant", carrier.Plant);
                        Info.Add("MapPointCode", carrier.MapPointCode);
                        Info.Add("LocationCode", carrier.LocationCode);
                        Info.Add("CarrierType", carrier.CarrierType);
                        Info.Add("CarrierState", carrier.CarrierState);
                        Info.Add("Empty", carrier.Empty);
                        senddata.Add("code", "0");
                        senddata.Add("count", 1);
                        senddata.Add("data", Info);
                        return new JsonResult()
                        {
                            Data = senddata,
                            JsonRequestBehavior = JsonRequestBehavior.AllowGet
                        };
                    }
                    else  //按照场景码、区域码查询
                    {
                        int carrierState = string.IsNullOrEmpty(entity.CarrierState) ? 0 : Convert.ToInt32(entity.CarrierState);
                        InfoList = ManageStorage.Instance.SelectCarrierInfo(entity.CarrierCode, entity.ScenarioCode, entity.StorageCode, entity.MapPointCode, entity.Plant, entity.LocationCode, entity.CarrierType, carrierState);
                    }
                }

                if (InfoList == null)
                {
                    return Json(new { code = 100, dateTime = DateTime.Now.ToString(), msg = "未找货架信息", data = "" }, JsonRequestBehavior.AllowGet);
                }
                foreach (CarrierInfo info in InfoList)
                {
                    Hashtable Info = new Hashtable();
                    Info.Add("CarrierCode", info.CarrierCode);
                    Info.Add("ScenarioCode", info.ScenarioCode);
                    Info.Add("StorageCode", info.StorageCode);
                    Info.Add("Plant", info.Plant);
                    Info.Add("MapPointCode", info.MapPointCode);
                    Info.Add("LocationCode", info.LocationCode);
                    Info.Add("CarrierType", info.CarrierType);
                    Info.Add("CarrierState", info.CarrierState);
                    Info.Add("Empty", info.Empty);
                    Infos.Add(Info);
                }
                senddata.Add("code", "0");
                senddata.Add("count", InfoList.Count);
                senddata.Add("data", Infos);
                return new JsonResult()
                {
                    Data = senddata,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"查询台车货架 请求内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"后台处理异常！请求内容{data}" }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        #region 工作台管理
        //增加工作台
        public ActionResult AddWorkStation(string data)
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
                string res = ManageStorage.Instance.AddWorkSationInfo(entity.WorkStationCode, entity.WorkStationName, entity.WorkStationType, entity.WorkStationIP, entity.Direction, entity.MaxQueue, entity.MainPointCode, entity.AwaitPointCode, entity.RevolvePointCode, entity.ScenarioCode,entity.Plant, entity.IsAutoSup);
                if (res.Contains("成功"))
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = res }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"增加工作台货架请求 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data}后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //删除工作台
        public ActionResult DelWorkStation(string data)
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
                int res = ManageStorage.Instance.DelWorkSationInfo(entity.ID, entity.WorkStationCode, entity.WorkStationIP);
                if (res == 0)
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "删除异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"删除工作台请求 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data}后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //批量删除工作台//TODO
        public ActionResult BacthDelWorkStation(string data)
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
                int res = ManageStorage.Instance.DelWorkSationInfo(entity.ID, entity.WorkStationCode, entity.WorkStationIP);
                if (res == 0)
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "删除工作台成功" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "删除异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"批量删除工作台请求 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data} 后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //修改工作台
        public ActionResult ChangeWorkStation(string data)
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
                int res = ManageStorage.Instance.ChangeWorkSationInfo(entity.ID, entity.WorkStationCode, entity.WorkStationName, entity.WorkStationType, entity.WorkStationIP, entity.Direction, entity.MainPointCode, entity.AwaitPointCode, entity.RevolvePointCode, entity.ScenarioCode,entity.Plant, entity.IsAutoSup, entity.MaxQueue);
                if (res == 0)
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "数据库操作异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"查询工作台请求 内容后台处理异常，内容为{data.ToString()}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data}后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //查询工作台
        public string SelectWorkStations(int page, int limit, string WorkStationCode = "", string ScenarioCode = "")
        {
            try
            {
                WorkStationCode = WorkStationCode.Trim();
                ScenarioCode = ScenarioCode.Trim();
                List<WorkStationInfo> InfoList = ManageStorage.Instance.SelectWorkSationInfo(WorkStationCode, null, null, null, null, -1, ScenarioCode, page, limit);
                if (InfoList == null)
                {
                    LoggerHelper.Error($"查询工作台 未找到信息，内容:WorkStationCode={WorkStationCode},ScenarioCode={ScenarioCode}");
                    return JsonConvert.SerializeObject(new { code = 100, msg = $"未找到{ScenarioCode}场景中{WorkStationCode}工作台信息" });
                }
                long count = ManageStorage.Instance.SelectWorkSationInfoCount(WorkStationCode, null, null, null, null, -1, ScenarioCode);
                return JsonConvert.SerializeObject(new { code = 0, count = count, msg = "Success", data = InfoList });
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"查询工作台 请求内容后台处理异常，内容:WorkStationCode={WorkStationCode},ScenarioCode={ScenarioCode}，异常：{ex.Message}");
                return JsonConvert.SerializeObject(new { code = 500, msg = $"后台处理异常！请求内容:工作台={WorkStationCode},场景={ScenarioCode}" });
            }
        }
        //查询工作台
        public ActionResult SelectWorkStation(string data)
        {
            try
            {
                List<WorkStationInfo> InfoList = new List<WorkStationInfo>();
                List<Hashtable> Infos = new List<Hashtable>();
                Hashtable senddata = new Hashtable();

                if (string.IsNullOrEmpty(data))
                {
                    //获取工作台信息
                    InfoList = ManageStorage.Instance.SelectWorkSationInfo(null, null, null, null, null, -1, null);
                }
                else
                {
                    MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
                    if (entity.ID > 0)
                    {
                        WorkStationInfo workStation = ManageStorage.Instance.SelectWorkSationInfo(entity.ID);
                        if (workStation == null)
                        {
                            return Json(new { code = 100, dateTime = DateTime.Now.ToString(), msg = $"未找ID-{entity.ID}的信息" }, JsonRequestBehavior.AllowGet);
                        }
                        Hashtable Info = new Hashtable();
                        Info.Add("ID", workStation.ID);
                        Info.Add("WorkStationCode", workStation.WorkStationCode);
                        Info.Add("WorkStationName", workStation.WorkStationName);
                        Info.Add("WorkStationType", workStation.WorkStationType);
                        Info.Add("WorkStationIP", workStation.WorkStationIP);
                        Info.Add("Direction", workStation.Direction);
                        Info.Add("MaxQueue", workStation.MaxQueue);
                        Info.Add("NowQueue", workStation.NowQueue);
                        Info.Add("MainPointCode", workStation.MainPointCode);
                        Info.Add("AwaitPointCode", workStation.AwaitPointCode);
                        Info.Add("RevolvePointCode", workStation.RevolvePointCode);
                        Info.Add("ScenarioCode", workStation.ScenarioCode);
                        Info.Add("IsAutoSup", workStation.IsAutoSup);
                        Info.Add("Plant", workStation.Plant);
                        senddata.Add("code", "0");
                        senddata.Add("count", 1);
                        senddata.Add("data", Info);
                        return new JsonResult()
                        {
                            Data = senddata,
                            JsonRequestBehavior = JsonRequestBehavior.AllowGet
                        };
                    }
                    else
                    {
                        InfoList = ManageStorage.Instance.SelectWorkSationInfo(entity.WorkStationCode, entity.WorkStationName, entity.WorkStationType, entity.WorkStationIP, entity.Direction, entity.MaxQueue, entity.ScenarioCode);
                    }
                }
                if (InfoList == null)
                {
                    return Json(new { code = 100, dateTime = DateTime.Now.ToString(), msg = "未找工作台信息", data = "" }, JsonRequestBehavior.AllowGet);
                }
                foreach (WorkStationInfo info in InfoList)
                {
                    Hashtable Info = new Hashtable();
                    Info.Add("ID", info.ID);
                    Info.Add("WorkStationCode", info.WorkStationCode);
                    Info.Add("WorkStationName", info.WorkStationName);
                    Info.Add("WorkStationType", info.WorkStationType);
                    Info.Add("WorkStationIP", info.WorkStationIP);
                    Info.Add("Direction", info.Direction);
                    Info.Add("MaxQueue", info.MaxQueue);
                    Info.Add("NowQueue", info.NowQueue);
                    Info.Add("MainPointCode", info.MainPointCode);
                    Info.Add("AwaitPointCode", info.AwaitPointCode);
                    Info.Add("ScenarioCode", info.ScenarioCode);
                    Info.Add("IsAutoSup", info.IsAutoSup);
                    Info.Add("Plant", info.Plant);
                    Infos.Add(Info);

                }
                senddata.Add("code", "0");
                senddata.Add("count", InfoList.Count);
                senddata.Add("data", Infos);
                return new JsonResult()
                {
                    Data = senddata,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"查询工作台 请求内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"后台处理异常！请求内容{data}" }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        #region 基础配置管理
        //删除基础配置
        public ActionResult DelBasicConfig(string data)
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
                int res = ManageStorage.Instance.DelBasicConfigInfo(entity.ScenarioCode);
                if (res == 0)
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "删除异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"删除工作台请求 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data}后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //修改基础配置
        public ActionResult ChangeBasicConfig(string data)
        {
            try
            {
                string res = "";
                if (string.IsNullOrEmpty(data))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
                if (entity == null)
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }

                int Threshold = string.IsNullOrEmpty(entity.Threshold) ? 0 : Convert.ToInt32(entity.Threshold);
                BasicConfigInfo config = ManageStorage.Instance.SelectBasicConfigInfo(entity.ScenarioCode);
                if (config == null || string.IsNullOrEmpty(config.ScenarioCode))
                {
                    res = ManageStorage.Instance.AddBasicConfigInfo(entity.ScenarioCode, entity.WorkShop, Threshold, entity.RCSServer.Trim(), entity.MergeTasks, entity.StoreDir, entity.TaskAlgo);
                }
                else
                {
                    res = ManageStorage.Instance.ChangeBasicConfigInfo(entity.ScenarioCode, entity.WorkShop, Threshold, entity.RCSServer.Trim(), entity.MergeTasks, entity.StoreDir, entity.TaskAlgo);
                }

                if (res.Contains("成功"))
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = res }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"查询工作台请求 内容后台处理异常，内容为{data.ToString()}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data}后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //查询基础配置
        public ActionResult SelectBasicConfig(string data)
        {
            try
            {
                if (string.IsNullOrEmpty(data))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
                if (entity == null || string.IsNullOrEmpty(entity.ScenarioCode))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                //获取基础配置信息
                BasicConfigInfo InfoList = ManageStorage.Instance.SelectBasicConfigInfo(entity.ScenarioCode);
                if (InfoList == null)
                {
                    return Json(new { code = 100, dateTime = DateTime.Now.ToString(), msg = "未找基础配置信息", data = "" }, JsonRequestBehavior.AllowGet);
                }

                Hashtable Info = new Hashtable();
                Info.Add("ScenarioCode", InfoList.ScenarioCode);
                Info.Add("WorkShop", InfoList.WorkShop);
                Info.Add("Threshold", InfoList.Threshold);
                Info.Add("RCSServer", InfoList.RCSServer);
                Info.Add("StoreDir", InfoList.StoreDir);
                Info.Add("MergeTasks", InfoList.MergeTasks);
                Info.Add("TaskAlgo", InfoList.TaskAlgo);
                Hashtable senddata = new Hashtable();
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
                LoggerHelper.Error($"查询工作台 请求内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"后台处理异常！请求内容{data}" }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        #region 库别厂别管理
        //增加库别厂别
        public ActionResult AddWarehouse(string data)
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
                string res = ManageStorage.Instance.AddWarehouseInfo(entity.WarehouseCode, entity.ScenarioCode, entity.WarehouseName, entity.Plant);
                if (res.Contains("成功"))
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "数据库异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"增加库别厂别请求 内容后台处理异常，内容为{data.ToString()}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //删除库别厂别
        public ActionResult DelWarehouse(string data)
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
                int res = ManageStorage.Instance.DelWarehouseInfo(entity.ID);

                if (res == 0)
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else if (res == 2)
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "没有此库别厂别" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "删除异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"删除库别厂别请求 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data} 后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //批量删除库别厂别//TODO
        public ActionResult BacthDelWarehouse(string data)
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
                int res = ManageStorage.Instance.DelWarehouseInfo(entity.ID);

                if (res == 0)
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else if (res == 2)
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "没有此区域" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "删除异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"批量删除库别厂别请求 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data} 后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //修改库别厂别
        public ActionResult ChangeWarehouse(string data)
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
                int res = ManageStorage.Instance.ChangeWarehouseInfo(entity.ID, entity.WarehouseCode, entity.ScenarioCode, entity.WarehouseName, entity.Plant);
                if (res == 0)
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "数据库操作异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改库别厂别请求 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data}后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        /// <summary>
        /// 查询库别厂别
        /// </summary>
        /// <param name="data">
        /// 1.传入null 查询所库别厂别
        /// 2.传入库别码，厂别码、场景码
        /// </param>
        /// <returns></returns>
        public string SelectWarehouses(int page, int limit, string WarehouseCode = "", string Plant = "", string ScenarioCode = "")
        {
            try
            {
                WarehouseCode = WarehouseCode.Trim();
                Plant = Plant.Trim();
                ScenarioCode = ScenarioCode.Trim();
                List<WarehouseInfo> InfoList = ManageStorage.Instance.SelectWarehouseInfo(WarehouseCode, ScenarioCode, Plant, page, limit);
                if (InfoList == null)
                {
                    LoggerHelper.Error($"查询库别厂别 未找到信息，内容为场景{ScenarioCode}-库别{WarehouseCode}-厂别{Plant}");
                    return JsonConvert.SerializeObject(new { code = 100, dateTime = DateTime.Now.ToString(), msg = $"未找到库别{WarehouseCode}-厂别{Plant}信息", data = "" });
                }
                long count = ManageStorage.Instance.SelectWarehouseInfoCount(WarehouseCode, ScenarioCode, Plant);
                return JsonConvert.SerializeObject(new { code = 0, count = count, msg = "Success", data = InfoList });
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"查询库别厂别 请求内容后台处理异常，内容为场景{ScenarioCode}-库别{WarehouseCode}-厂别{Plant}，异常：{ex.Message}");
                return JsonConvert.SerializeObject(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"后台处理异常！请求内容内容为场景{ScenarioCode}-库别{WarehouseCode}-厂别{Plant}" });
            }
        }
        #endregion

        #endregion
    }
}