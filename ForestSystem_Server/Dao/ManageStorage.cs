using ForestSystem_Server.Entities;
using ForestSystem_Server.Helper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Dao
{
    /// <summary>
    /// 场景.区域.点位.货架管理 业务逻辑处理中心
    /// </summary>
    public class ManageStorage
    {
        public static ManageStorage Instance = new ManageStorage();

        #region 库别厂别操作
        /// <summary>
        /// 新增库别厂别数据
        /// </summary>
        public string AddWarehouseInfo(string warehouseCode, string scenarioCode, string warehouseName, string plant)
        {
            string res = "";
            try
            {
                WarehouseInfo Info = new WarehouseInfo() { WarehouseCode = warehouseCode, ScenarioCode = scenarioCode, WarehouseName = warehouseName, Plant = plant };
                //DatabaseOperation.Insert<UserInfo>(userInfo);
                res = DB.Instance.Insert(typeof(WarehouseInfo), Info);
                return res;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"新增库别厂别数据出现错误！{ex.Message}");
                if (ex.Message.Contains("23505:"))
                {
                    res = "增加数据主键重复";
                }
                else
                {
                    res = "数据库异常";
                }
                return res;
            }
        }
        /// <summary>
        /// 删除库别厂别数据
        /// </summary>
        public int DelWarehouseInfo(int id)
        {
            try
            {
                WarehouseInfo Info = new WarehouseInfo() { ID = id };
                string res = DB.Instance.Delete(typeof(WarehouseInfo), Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"删除库别厂别数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 修改库别厂别信息
        /// </summary>
        public int ChangeWarehouseInfo(int id, string warehouseCode, string scenarioCode, string warehouseName, string plant)
        {
            try
            {
                List<WarehouseInfo> Infos = DB.Instance.WarehouseSelect(new WarehouseInfo { ID = id });
                if (Infos == null || Infos.Count <= 0)
                    return 2;
                if (!string.IsNullOrEmpty(warehouseCode))
                    Infos[0].WarehouseCode = warehouseCode;
                if (!string.IsNullOrEmpty(warehouseName))
                    Infos[0].WarehouseName = warehouseName;
                if (!string.IsNullOrEmpty(scenarioCode))
                    Infos[0].ScenarioCode = scenarioCode;
                if (!string.IsNullOrEmpty(plant))
                    Infos[0].Plant = plant;
                string res = DB.Instance.Update(typeof(WarehouseInfo), Infos[0]);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改库别厂别信息出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 加载指定 库别厂别
        /// </summary>
        public WarehouseInfo SelectWarehouseInfo(int id)
        {
            try
            {
                List<WarehouseInfo> Infos = DB.Instance.WarehouseSelect(new WarehouseInfo { ID = id });
                if (Infos != null && Infos.Count > 0)
                    return Infos[0];
                else
                    return null;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取ID={id}的库别厂别数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 加载数据库中所有库别厂别
        /// </summary>
        public List<WarehouseInfo> SelectWarehouseInfo(string warehouseCode, string scenarioCode, string plant, int page = 1, int limit = 10000)
        {
            try
            {
                WarehouseInfo info = new WarehouseInfo();
                if (!string.IsNullOrEmpty(warehouseCode))
                    info.WarehouseCode = warehouseCode;
                if (!string.IsNullOrEmpty(plant))
                    info.Plant = plant;
                if (!string.IsNullOrEmpty(scenarioCode))
                    info.ScenarioCode = scenarioCode;
                List<WarehouseInfo> Infos = DB.Instance.WarehouseSelect(info, page, limit);
                return Infos;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取库别厂别数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 加载数据库中所有库别厂别
        /// </summary>
        public long SelectWarehouseInfoCount(string warehouseCode, string scenarioCode, string plant)
        {
            try
            {
                WarehouseInfo info = new WarehouseInfo();
                if (!string.IsNullOrEmpty(warehouseCode))
                    info.WarehouseCode = warehouseCode;
                if (!string.IsNullOrEmpty(plant))
                    info.Plant = plant;
                if (!string.IsNullOrEmpty(scenarioCode))
                    info.ScenarioCode = scenarioCode;
                long count = DB.Instance.WarehouseSelectCount(info);
                return count;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取库别厂别数量，异常！{ex.Message}");
                return 0;
            }
        }
        #endregion

        #region 区域操作
        /// <summary>
        /// 新增区域数据
        /// </summary>
        public string AddAreaInfo(string code, string name, string scenare, bool enable)
        {
            string res = "";
            try
            {
                StorageAreaInfo Info = new StorageAreaInfo() { StorageCode = code, StorageName = name, ScenarioCode = scenare, Enable = enable };
                //DatabaseOperation.Insert<UserInfo>(userInfo);
                res = DB.Instance.Insert(typeof(StorageAreaInfo), Info);
                return res;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"新增场景数据出现错误！{ex.Message}");
                if (ex.Message.Contains("23505:"))
                {
                    res = "增加数据主键重复";
                }
                else
                {
                    res = "数据库异常";
                }
                return res;
            }
        }
        /// <summary>
        /// 删除区域数据
        /// </summary>
        public int DelAreaInfo(int id, string code)
        {
            try
            {
                StorageAreaInfo Info = new StorageAreaInfo() { StorageCode = code };
                string res = DB.Instance.Delete(typeof(StorageAreaInfo), Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"删除区域数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 修改区域信息
        /// </summary>
        public int ChangeAreaInfo(string code, string name, string scenare, bool enable)
        {
            try
            {
                List<StorageAreaInfo> Infos = DB.Instance.StorageAreaSelect(new StorageAreaInfo { StorageCode = code });
                if (Infos == null || Infos.Count <= 0)
                    return 2;
                if (!string.IsNullOrEmpty(name))
                    Infos[0].StorageName = name;
                if (!string.IsNullOrEmpty(scenare))
                    Infos[0].ScenarioCode = scenare;
                if (Infos[0].Enable != enable)
                    Infos[0].Enable = enable;
                string res = DB.Instance.Update(typeof(StorageAreaInfo), Infos[0]);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改区域数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 加载指定区域信息
        /// </summary>
        public StorageAreaInfo SelectAreaInfo(string storagecode)
        {
            try
            {
                List<StorageAreaInfo> Infos = DB.Instance.StorageAreaSelect(new StorageAreaInfo() { StorageCode = storagecode });
                if (Infos != null && Infos.Count > 0)
                    return Infos[0];
                else
                    return null;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取区域数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 加载数据库中所有区域
        /// </summary>
        public List<StorageAreaInfo> SelectAreaInfo(string code, string name, string scenare, int page = 1, int limit = 10000)
        {
            try
            {
                StorageAreaInfo info = new StorageAreaInfo();
                if (!string.IsNullOrEmpty(code))
                    info.StorageCode = code;
                if (!string.IsNullOrEmpty(name))
                    info.StorageName = name;
                if (!string.IsNullOrEmpty(scenare))
                    info.ScenarioCode = scenare;
                List<StorageAreaInfo> Infos = DB.Instance.StorageAreaSelect(info, page, limit);
                return Infos.OrderBy(x => x.StorageCode).ToList();
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取区域数据，异常！{ex.Message}");
                return null;
            }
        }
        public long SelectAreaInfoCount(string code, string name, string scenare)
        {
            try
            {
                StorageAreaInfo info = new StorageAreaInfo();
                if (!string.IsNullOrEmpty(code))
                    info.StorageCode = code;
                if (!string.IsNullOrEmpty(name))
                    info.StorageName = name;
                if (!string.IsNullOrEmpty(scenare))
                    info.ScenarioCode = scenare;
                long count = DB.Instance.StorageAreaSelectCount(info);
                return count;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取区域数量，异常！{ex.Message}");
                return 0;
            }
        }

        #endregion

        #region 点位.坐标操作
        /// <summary>
        /// 新增坐标点位数据
        /// </summary>
        public string AddCoordinateInfo(string locationCode,string locationname, string scenarioCode, string storageCode, string line, string plant, bool isAutoSup, string x, string y, string type, int state)
        {
            string res = "";
            try
            {
                StorageCoordinateInfo Info = new StorageCoordinateInfo()
                {
                    LocationCode = locationCode,
                    LocationName = locationname,
                    ScenarioCode = scenarioCode,
                    StorageCode = storageCode,
                    Line = line,
                    Plant = plant,
                    IsAutoSup = isAutoSup,
                    X = x,
                    Y = y,
                    Type = type,
                    State = state
                };
                //DatabaseOperation.Insert<UserInfo>(userInfo);
                res = DB.Instance.Insert(typeof(StorageCoordinateInfo), Info);
                //写入缓存
                bool cacheres = GlobalInfo.Coordinates.TryAdd(locationCode, Info);
                return res;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"新增坐标点位数据出现错误！{ex.Message}");
                if (ex.Message.Contains("23505:"))
                {
                    res = "增加数据主键重复";
                }
                else
                {
                    res = "数据库异常";
                }
                return res;
            }
        }
        /// <summary>
        /// 删除坐标点位数据
        /// </summary>
        public int DelCoordinateInfo(int id, string locationCode)
        {
            try
            {
                StorageCoordinateInfo Info = new StorageCoordinateInfo() { ID = id, LocationCode = locationCode };
                string res = DB.Instance.Delete(typeof(StorageCoordinateInfo), Info);
                //删除缓存
                GlobalInfo.Coordinates.TryRemove(locationCode, out Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"删除坐标点位数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// UI修改点位坐标信息
        /// </summary>
        public int ChangeCoordinateInfo(string locationCode,string locationName, string scenarioCode, string storageCode, string line, string plant, bool isAutoSup, string x, string y, int state, bool allowChange = false)
        {
            try
            {
                StorageCoordinateInfo Info = new StorageCoordinateInfo();
                StorageCoordinateInfo outInfo = new StorageCoordinateInfo();
                if (!GlobalInfo.Coordinates.TryGetValue(locationCode, out outInfo))
                {
                    List<StorageCoordinateInfo> Infos = DB.Instance.StorageLocationSelect(new StorageCoordinateInfo { LocationCode = locationCode, ScenarioCode = scenarioCode, StorageCode = storageCode });
                    if (Infos == null || Infos.Count <= 0)
                        return 2;
                    Info = Infos[0];
                }
                else { Info = outInfo; }
                if (!string.IsNullOrEmpty(locationName))
                    Info.LocationName = locationName;
                if (!string.IsNullOrEmpty(storageCode))
                    Info.StorageCode = storageCode;
                if (!string.IsNullOrEmpty(scenarioCode))
                    Info.ScenarioCode = scenarioCode;
                if (!string.IsNullOrEmpty(line))
                    Info.Line = line;
                if (!string.IsNullOrEmpty(plant))
                    Info.Plant = plant;
                if (Info.IsAutoSup != isAutoSup)
                    Info.IsAutoSup = isAutoSup;
                if (!string.IsNullOrEmpty(x))
                    Info.X = x;
                if (!string.IsNullOrEmpty(y))
                    Info.Y = y;
                if (Info.State == 1 || Info.State == 3 || allowChange)
                    Info.State = state;

                //修改缓存
                GlobalInfo.Coordinates.AddOrUpdate(locationCode, Info, (xx, xxx) => Info);
                //修改数据库
                string res = DB.Instance.Update(typeof(StorageCoordinateInfo), Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改坐标点位数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// UI修改点位厂别，区域
        /// </summary>
        public int ChangeCoordinateInfo(string locationCode, string scenarioCode, string storageCode, string plant)
        {
            try
            {
                StorageCoordinateInfo Info = new StorageCoordinateInfo();
                StorageCoordinateInfo outInfo = new StorageCoordinateInfo();
                if (!GlobalInfo.Coordinates.TryGetValue(locationCode, out outInfo))
                {
                    List<StorageCoordinateInfo> Infos = DB.Instance.StorageLocationSelect(new StorageCoordinateInfo { LocationCode = locationCode, ScenarioCode = scenarioCode, StorageCode = storageCode });
                    if (Infos == null || Infos.Count <= 0)
                        return 2;
                    Info = Infos[0];
                }
                else { Info = outInfo; }
                if (!string.IsNullOrEmpty(storageCode))
                    Info.StorageCode = storageCode;
                if (!string.IsNullOrEmpty(scenarioCode))
                    Info.ScenarioCode = scenarioCode;
                if (!string.IsNullOrEmpty(plant))
                    Info.Plant = plant;

                //修改缓存
                GlobalInfo.Coordinates.AddOrUpdate(locationCode, Info, (xx, xxx) => Info);
                //修改数据库
                string res = DB.Instance.Update(typeof(StorageCoordinateInfo), Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改坐标点位数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 点位绑定货架
        /// </summary>
        public int CoordinateBind(string locationCode, string scenarioCode, string storageCode, string shelfBind)
        {
            try
            {
                StorageCoordinateInfo Info = new StorageCoordinateInfo();
                StorageCoordinateInfo outInfo = new StorageCoordinateInfo();
                if (!GlobalInfo.Coordinates.TryGetValue(locationCode, out outInfo))
                {
                    List<StorageCoordinateInfo> Infos = DB.Instance.StorageLocationSelect(new StorageCoordinateInfo { LocationCode = locationCode, ScenarioCode = scenarioCode, StorageCode = storageCode });
                    if (Infos == null || Infos.Count <= 0)
                        return 2;
                    Info = Infos[0];
                }
                else { Info = outInfo; }
                if (!string.IsNullOrEmpty(storageCode))
                    Info.StorageCode = storageCode;
                if (!string.IsNullOrEmpty(scenarioCode))
                    Info.ScenarioCode = scenarioCode;
                if (!string.IsNullOrEmpty(shelfBind))
                    Info.ShelfBind = shelfBind;

                //修改缓存
                GlobalInfo.Coordinates.AddOrUpdate(locationCode, Info, (xx, xxx) => Info);
                //修改数据库
                string res = DB.Instance.Update(typeof(StorageCoordinateInfo), Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"点位与货架绑定 出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 修改点位的状态
        /// </summary>
        public int ChangeCoordinateInfo(string locationCode, string scenarioCode, string storageCode, int state, bool isNewOrder)
        {
            try
            {
                StorageCoordinateInfo Info = new StorageCoordinateInfo();
                StorageCoordinateInfo outInfo = new StorageCoordinateInfo();
                if (!GlobalInfo.Coordinates.TryGetValue(locationCode, out outInfo))
                {
                    List<StorageCoordinateInfo> Infos = DB.Instance.StorageLocationSelect(new StorageCoordinateInfo { LocationCode = locationCode, ScenarioCode = scenarioCode, StorageCode = storageCode });
                    if (Infos == null || Infos.Count <= 0)
                    {
                        LoggerHelper.Error($"修改坐标点位数据 未找到点位:{locationCode}-场景：{scenarioCode}-区域：{storageCode}!");
                        return 2;
                    }
                    Info = Infos[0];
                }
                else { Info = outInfo; }
                if (!isNewOrder && Info.State == 4 && state != 4)
                {
                    //点位锁定，且任务不是新建的下发AGV任务（AGV到达回复调用时），不修改状态
                }
                else
                {
                    if (state != 0 && Info.State != state)
                    {
                        Info.State = state;
                    }
                    //修改数据库
                    string res = DB.Instance.Update(typeof(StorageCoordinateInfo), Info);
                    if (!res.Contains("成功"))
                    {
                        LoggerHelper.Error($"修改坐标点位数据出现错误！修改：{JsonConvert.SerializeObject(Info)}");
                    }
                    //修改缓存
                    GlobalInfo.Coordinates.AddOrUpdate(locationCode, Info, (x, xx) => Info);
                }

                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改坐标点位数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 按照ID读取指定点位坐标
        /// </summary>
        public StorageCoordinateInfo SelectCoordinateInfo(int id)
        {
            try
            {
                StorageCoordinateInfo ResInfo = new StorageCoordinateInfo();
                List<StorageCoordinateInfo> Infos = DB.Instance.StorageLocationSelect(new StorageCoordinateInfo { ID = id });
                if (Infos != null && Infos.Count > 0)
                    ResInfo = Infos[0];
                return ResInfo;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取坐标点位数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 按照点位码读取指定点位坐标
        /// </summary>
        public StorageCoordinateInfo SelectCoordinateInfo(string locationCode)
        {
            try
            {
                StorageCoordinateInfo ResInfo = new StorageCoordinateInfo();
                StorageCoordinateInfo outInfo = new StorageCoordinateInfo();
                if (!GlobalInfo.Coordinates.TryGetValue(locationCode, out outInfo))
                {
                    List<StorageCoordinateInfo> Infos = DB.Instance.StorageLocationSelect(new StorageCoordinateInfo { LocationCode = locationCode });
                    if (Infos != null && Infos.Count > 0)
                        ResInfo = Infos[0];
                    else
                        return null;
                }
                else { ResInfo = outInfo; }
                return ResInfo;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取坐标点位数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 读取上包材区的同线别 点位信息
        /// </summary>
        public StorageCoordinateInfo SelectCoordinateInfo(string scenarioCode, string storageCode, string line)
        {
            try
            {

                StorageCoordinateInfo info = new StorageCoordinateInfo();
                if (!string.IsNullOrEmpty(scenarioCode))
                    info.ScenarioCode = scenarioCode;
                if (!string.IsNullOrEmpty(storageCode))
                    info.StorageCode = storageCode;
                if (!string.IsNullOrEmpty(line))
                    info.Line = line;
                List<StorageCoordinateInfo> Infos = DB.Instance.StorageLocationSelect(info);

                if (Infos != null && Infos.Count > 0)
                    return Infos[0];
                else
                    return null;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取坐标点位数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 寻找区域指定状态点位
        /// </summary>
        public StorageCoordinateInfo SelectCoordinateInfo(string scenarioCode, string storageCode, string plant, int state)
        {
            try
            {
                StorageCoordinateInfo info = new StorageCoordinateInfo
                {
                    ScenarioCode = scenarioCode,
                    StorageCode = storageCode,
                    Plant = plant,
                    State = state,
                };
                List<StorageCoordinateInfo> Infos = DB.Instance.StorageLocationSelect(info);
                if (Infos != null && Infos.Count > 0)
                    return Infos[0];
                else
                    return null;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取坐标点位数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 寻找区域指定状态点位列表
        /// </summary>
        public List<StorageCoordinateInfo> SelectCoordinateInfoList(string scenarioCode, string storageCode, string plant, int state)
        {
            try
            {
                StorageCoordinateInfo info = new StorageCoordinateInfo
                {
                    ScenarioCode = scenarioCode,
                    StorageCode = storageCode,
                    Plant = plant,
                    State = state,
                };
                List<StorageCoordinateInfo> Infos = DB.Instance.StorageLocationSelect(info);
                if (Infos != null && Infos.Count > 0)
                {
                    //return Infos.OrderBy(i => i.Y).ThenBy(i => i.X).ToList();
                    return Infos.OrderBy(i => i.LocationCode).ToList();
                }
                else
                    return null;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取坐标点位数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 加载自动补充 的点位坐标
        /// </summary>
        public List<StorageCoordinateInfo> SelectCoordinatesInfo(bool isAutoSup, int state)
        {
            try
            {
                StorageCoordinateInfo info = new StorageCoordinateInfo() { IsAutoSup = isAutoSup, State = state };
                List<StorageCoordinateInfo> Infos = DB.Instance.StorageLocationSelect(info);
                return Infos;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取坐标点位数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 加载指定点位坐标list
        /// </summary>
        public List<StorageCoordinateInfo> SelectCoordinatesInfo(string locationCode, string scenarioCode, string storageCode, int page = 1, int limit = 10000)
        {
            try
            {
                StorageCoordinateInfo info = new StorageCoordinateInfo();
                if (!string.IsNullOrEmpty(locationCode))
                    info.LocationCode = locationCode;
                if (!string.IsNullOrEmpty(scenarioCode))
                    info.ScenarioCode = scenarioCode;
                if (!string.IsNullOrEmpty(storageCode))
                    info.StorageCode = storageCode;

                List<StorageCoordinateInfo> Infos = DB.Instance.StorageLocationSelect(info, page, limit);
                return Infos;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取坐标点位数据，异常！{ex.Message}");
                return null;
            }
        }
        public long SelectCoordinatesInfoCount(string locationCode, string scenarioCode, string storageCode)
        {
            try
            {
                StorageCoordinateInfo info = new StorageCoordinateInfo();
                if (!string.IsNullOrEmpty(locationCode))
                    info.LocationCode = locationCode;
                if (!string.IsNullOrEmpty(scenarioCode))
                    info.ScenarioCode = scenarioCode;
                if (!string.IsNullOrEmpty(storageCode))
                    info.StorageCode = storageCode;
                long count = DB.Instance.StorageLocationSelectCount(info);
                return count;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取区域数据，异常！{ex.Message}");
                return 0;
            }
        }
        #endregion

        #region 台车货架操作
        /// <summary>
        /// 新增台车货架数据
        /// </summary>
        public string AddCarrierInfo(string carrierCode, string scenarioCode, string storageCode, string mapPointCode, string plant, string locationCode, string carrierType, int carrierState, bool empty)
        {
            string res = "";
            try
            {
                CarrierInfo Info = new CarrierInfo()
                {
                    CarrierCode = carrierCode,
                    ScenarioCode = scenarioCode,
                    StorageCode = storageCode,
                    MapPointCode = mapPointCode,
                    Plant = plant,
                    LocationCode = locationCode,
                    CarrierType = carrierType,
                    CarrierState = carrierState,
                    Empty = empty
                };
                //DatabaseOperation.Insert<UserInfo>(userInfo);
                res = DB.Instance.Insert(typeof(CarrierInfo), Info);
                //写入缓存
                bool cacheres = GlobalInfo.Carriers.TryAdd(carrierCode, Info);
                return res;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"新增台车货架数据出现错误！{ex.Message}");
                if (ex.Message.Contains("23505:"))
                {
                    res = "增加数据主键重复";
                }
                else
                {
                    res = "数据库异常";
                }
                return res;
            }
        }
        /// <summary>
        /// 删除台车货架数据
        /// </summary>
        public int DelCarrierInfo(string carrierCode)
        {
            try
            {
                CarrierInfo Info = new CarrierInfo() { CarrierCode = carrierCode };
                string res = DB.Instance.Delete(typeof(CarrierInfo), Info);
                //删除缓存
                GlobalInfo.Carriers.TryRemove(carrierCode, out Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"删除台车货架数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 接收到IT回库任务时 修改台车货架 厂别|是否为空状态
        /// </summary>
        public int ChangeCarrierInfo(string carrierCode, string mapPointCode, string plant, bool empty, bool isChangeEmpty)
        {
            try
            {
                CarrierInfo Info = new CarrierInfo();
                CarrierInfo outInfo = new CarrierInfo();
                if (!GlobalInfo.Carriers.TryGetValue(carrierCode, out outInfo))
                {
                    List<CarrierInfo> Infos = DB.Instance.CarrierInfoSelect(new CarrierInfo { CarrierCode = carrierCode });
                    if (Infos == null || Infos.Count <= 0)
                        return 2;
                    Info = Infos[0];
                }
                else { Info = outInfo; }
                if (!string.IsNullOrEmpty(mapPointCode))
                    Info.MapPointCode = mapPointCode;
                if (!string.IsNullOrEmpty(plant))
                    Info.Plant = plant;
                if ((isChangeEmpty) && (Info.Empty != empty))
                    Info.Empty = empty;
                //修改数据库
                string res = DB.Instance.Update(typeof(CarrierInfo), Info);
                //修改缓存
                GlobalInfo.Carriers.AddOrUpdate(carrierCode, Info, (x, xx) => Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改台车货架数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 修改台车货架任务状态已经当前位置
        /// </summary>
        public int ChangeCarrierInfo(string carrierCode, string mapPointCode, string carrierDir, string plant, string taskCode, int carrierState = 100)
        {
            try
            {
                CarrierInfo Info = new CarrierInfo();
                CarrierInfo outInfo = new CarrierInfo();
                if (!GlobalInfo.Carriers.TryGetValue(carrierCode, out outInfo))
                {
                    List<CarrierInfo> Infos = DB.Instance.CarrierInfoSelect(new CarrierInfo { CarrierCode = carrierCode });
                    if (Infos == null || Infos.Count <= 0)
                        return 2;
                    Info = Infos[0];
                }
                else { Info = outInfo; }
                if (!string.IsNullOrEmpty(mapPointCode))
                    Info.MapPointCode = mapPointCode;
                if (!string.IsNullOrEmpty(carrierDir))
                    Info.CarrierDir = carrierDir;
                if (!string.IsNullOrEmpty(plant))
                    Info.Plant = plant;
                if (carrierState != 100 || Info.CarrierState != carrierState)//100代表不用更新
                    Info.CarrierState = carrierState;
                if (carrierState == 2 || !string.IsNullOrEmpty(taskCode))
                    Info.TaskCode = taskCode;
                //修改数据库
                string res = DB.Instance.Update(typeof(CarrierInfo), Info);
                //修改缓存
                GlobalInfo.Carriers.AddOrUpdate(carrierCode, Info, (x, xx) => Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改台车货架数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 修改台车货架信息（基础信息）
        /// </summary>
        public int ChangeCarrierInfo(string carrierCode, string scenarioCode, string storageCode, string mapPointCode, string plant, string locationCode, string carrierType, bool empty, int carrierState = 100)
        {
            try
            {
                CarrierInfo Info = new CarrierInfo();
                CarrierInfo outInfo = new CarrierInfo();
                if (!GlobalInfo.Carriers.TryGetValue(carrierCode, out outInfo))
                {
                    List<CarrierInfo> Infos = DB.Instance.CarrierInfoSelect(new CarrierInfo { CarrierCode = carrierCode });
                    if (Infos == null || Infos.Count <= 0)
                        return 2;
                    Info = Infos[0];
                }
                else { Info = outInfo; }
                if (!string.IsNullOrEmpty(scenarioCode))
                    Info.ScenarioCode = scenarioCode;
                if (!string.IsNullOrEmpty(storageCode))
                    Info.StorageCode = storageCode;
                if (!string.IsNullOrEmpty(mapPointCode))
                    Info.MapPointCode = mapPointCode;
                if (!string.IsNullOrEmpty(plant))
                    Info.Plant = plant;
                if (!string.IsNullOrEmpty(locationCode))
                    Info.LocationCode = locationCode;
                if (!string.IsNullOrEmpty(carrierType))
                    Info.CarrierType = carrierType;
                if (carrierState != 100 || Info.CarrierState != carrierState)//100代表不用更新
                    Info.CarrierState = carrierState;
                if (Info.Empty != empty)
                    Info.Empty = empty;

                //修改数据库
                string res = DB.Instance.Update(typeof(CarrierInfo), Info);
                //修改缓存
                GlobalInfo.Carriers.AddOrUpdate(carrierCode, Info, (x, xx) => Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改台车货架数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 加载指定台车货架码的信息
        /// </summary>
        public CarrierInfo SelectCarrierInfo(string carrierCode = "")
        {
            try
            {
                CarrierInfo ResInfo = new CarrierInfo();
                CarrierInfo outInfo = new CarrierInfo();
                if (!GlobalInfo.Carriers.TryGetValue(carrierCode, out outInfo))
                {
                    List<CarrierInfo> Infos = DB.Instance.CarrierInfoSelect(new CarrierInfo { CarrierCode = carrierCode });
                    if (Infos != null && Infos.Count > 0)
                        ResInfo = Infos[0];
                    else
                        return null;
                }
                else { ResInfo = outInfo; }
                return ResInfo;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取台车货架数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 加载指定点位的货架台车
        /// </summary>
        public CarrierInfo SelectCarrierInfo(string scenarioCode, string mapPointCode, int carrierState, string plant, bool empty, bool isuseEmpty = true)
        {
            try
            {
                CarrierInfo info = new CarrierInfo() { ScenarioCode = scenarioCode, MapPointCode = mapPointCode, CarrierState = carrierState, Empty = empty, Plant = plant };
                List<CarrierInfo> Infos = DB.Instance.CarrierInfoSelect(info, isuseEmpty);
                if (Infos != null && Infos.Count > 0)
                    return Infos[0];
                else
                    return null;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取台车货架数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 加载指定状态、厂别的货架台车
        /// </summary>
        public List<CarrierInfo> SelectCarrierInfos(string scenarioCode, string carrierType, int carrierState, string plant, bool empty)
        {
            try
            {
                CarrierInfo info = new CarrierInfo() { ScenarioCode = scenarioCode, CarrierType = carrierType, CarrierState = carrierState, Empty = empty, Plant = plant };
                List<CarrierInfo> Infos = DB.Instance.CarrierInfoSelect(info, true);
                if (Infos != null && Infos.Count > 0)
                    return Infos;
                else
                    return null;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取台车货架数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 加载指定的台车货架,为空则查找所有货架
        /// </summary>
        public List<CarrierInfo> SelectCarrierInfo(string carrierCode, string scenarioCode, string storageCode, string mapPointCode, string plant, string locationCode, string carrierType, int carrierState, int page = 1, int limit = 10000)
        {
            try
            {
                CarrierInfo info = new CarrierInfo();
                if (!string.IsNullOrEmpty(carrierCode))
                    info.CarrierCode = carrierCode;
                if (!string.IsNullOrEmpty(scenarioCode))
                    info.ScenarioCode = scenarioCode;
                if (!string.IsNullOrEmpty(storageCode))
                    info.StorageCode = storageCode;
                if (!string.IsNullOrEmpty(mapPointCode))
                    info.MapPointCode = mapPointCode;
                if (!string.IsNullOrEmpty(plant))
                    info.Plant = plant;
                if (!string.IsNullOrEmpty(locationCode))
                    info.LocationCode = locationCode;
                if (!string.IsNullOrEmpty(carrierType))
                    info.CarrierType = carrierType;
                if (carrierState != 0)
                    info.CarrierState = carrierState;
                List<CarrierInfo> Infos = DB.Instance.CarrierInfoSelect(info, false, page, limit);
                return Infos;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取台车货架数据，异常！{ex.Message}");
                return null;
            }
        }
        public long SelectCarrierInfoCount(string carrierCode, string scenarioCode, string storageCode, string mapPointCode, string plant, string locationCode, string carrierType, int carrierState, bool empty = true, bool useEmpty = false)
        {
            try
            {
                CarrierInfo info = new CarrierInfo();
                if (!string.IsNullOrEmpty(carrierCode))
                    info.CarrierCode = carrierCode;
                if (!string.IsNullOrEmpty(scenarioCode))
                    info.ScenarioCode = scenarioCode;
                if (!string.IsNullOrEmpty(storageCode))
                    info.StorageCode = storageCode;
                if (!string.IsNullOrEmpty(mapPointCode))
                    info.MapPointCode = mapPointCode;
                if (!string.IsNullOrEmpty(plant))
                    info.Plant = plant;
                if (!string.IsNullOrEmpty(locationCode))
                    info.LocationCode = locationCode;
                if (!string.IsNullOrEmpty(carrierType))
                    info.CarrierType = carrierType;
                if (carrierState != 0)
                    info.CarrierState = carrierState;
                if (useEmpty)
                    info.Empty = empty;
                long count = DB.Instance.CarrierInfoSelectCount(info, useEmpty);
                return count;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取台车货架数量，异常！{ex.Message}");
                return 0;
            }
        }

        #endregion

        #region 储位操作
        /// <summary>
        /// 新增储位数据
        /// </summary>
        public string AddBinInfo(string bin, string scenarioCode, string storageCode, string carrierCode, string sn, string pn, int quantity)
        {
            string res = "";
            try
            {
                StorageBin Info = new StorageBin()
                {
                    Bin = bin,
                    ScenarioCode = scenarioCode,
                    StorageCode = storageCode,
                    CarrierCode = carrierCode,
                    SN = sn,
                    PN = pn,
                    Quantity = quantity
                };
                res = DB.Instance.Insert(typeof(StorageBin), Info);
                return res;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"新增新增储位数据出现错误！{ex.Message}");
                if (ex.Message.Contains("23505:"))
                {
                    res = "增加数据主键重复";
                }
                else
                {
                    res = "数据库异常";
                }
                return res;
            }
        }
        /// <summary>
        /// 批量新增储位数据
        /// </summary>
        public string BacthDelAddBinInfo(string[] bins, string scenarioCode, string storageCode, string carrierCode, int quantity)
        {
            string res = "";
            try
            {
                foreach (string locationCode in bins)
                {
                    StorageBin Info = new StorageBin()
                    {
                        Bin = locationCode,
                        ScenarioCode = scenarioCode,
                        StorageCode = storageCode,
                        CarrierCode = carrierCode,
                        Quantity = quantity
                    };
                    res = DB.Instance.Insert(typeof(StorageBin), Info);
                }
                return res;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"新增新增储位数据出现错误！{ex.Message}");
                if (ex.Message.Contains("23505:"))
                {
                    res = "增加数据主键重复";
                }
                else
                {
                    res = "数据库异常";
                }
                return res;
            }
        }
        /// <summary>
        /// 删除储位数据
        /// </summary>
        public int DelBinInfo(string bin)
        {
            try
            {
                StorageBin Info = new StorageBin() { Bin = bin };
                string res = DB.Instance.Delete(typeof(StorageBin), Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"删除{bin}储位数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 按照货架 批量删除储位数据
        /// </summary>
        public int BacthDelBinInfo(string carrierCode)
        {
            try
            {
                StorageBin Info = new StorageBin() { CarrierCode = carrierCode };
                List<StorageBin> bins = DB.Instance.StorageBinSelect(Info);
                if (bins != null && bins.Count > 0)
                {
                    foreach (StorageBin bin in bins)
                    {
                        DB.Instance.Delete(typeof(StorageBin), bin);
                    }
                }
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"按照货架 批量删除储位数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 修改储位信息
        /// </summary>
        public int ChangeBinInfo(string bin, string scenarioCode, string storageCode, string carrierCode, string sn, string pn, int quantity)
        {
            try
            {
                List<StorageBin> Infos = DB.Instance.StorageBinSelect(new StorageBin { Bin = bin });
                if (Infos.Count == 0)
                    return 2;
                if (!string.IsNullOrEmpty(storageCode))
                    Infos[0].StorageCode = storageCode;
                if (!string.IsNullOrEmpty(scenarioCode))
                    Infos[0].ScenarioCode = scenarioCode;
                if (!string.IsNullOrEmpty(carrierCode))
                    Infos[0].CarrierCode = carrierCode;
                if (!string.IsNullOrEmpty(sn))
                    Infos[0].SN = sn;
                if (!string.IsNullOrEmpty(pn))
                    Infos[0].PN = pn;
                if (Infos[0].Quantity != quantity)
                    Infos[0].Quantity = quantity;
                string res = DB.Instance.Update(typeof(StorageBin), Infos[0]); //DatabaseOperation.Update<UserInfo>(userInfo);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改坐标点位数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 加载储位
        /// </summary>
        public List<StorageBin> SelectBinInfo(string bin, string scenarioCode, string storageCode)
        {
            try
            {
                StorageBin info = new StorageBin();
                if (!string.IsNullOrEmpty(bin))
                    info.Bin = bin;
                if (!string.IsNullOrEmpty(scenarioCode))
                    info.ScenarioCode = scenarioCode;
                if (!string.IsNullOrEmpty(storageCode))
                    info.StorageCode = storageCode;

                List<StorageBin> Infos = DB.Instance.StorageBinSelect(info);//DatabaseOperation.Select<UserInfo>(a => true);
                return Infos;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取储位数据，异常！{ex.Message}");
                return null;
            }
        }

        #endregion

        #region 工作台操作
        /// <summary>
        /// 新增工作台
        /// </summary>
        public string AddWorkSationInfo(string workStationCode, string workStationName, string workStationType, string workStationIP, string direction, int maxQueue, string mainPointCode, string awaitPointCode, string revolvePointCode, string scenarioCode, string plant, bool isAutoSup)
        {
            string res = "";
            try
            {
                workStationCode = workStationCode.ToUpper();
                WorkStationInfo Info = new WorkStationInfo()
                {
                    WorkStationCode = workStationCode,
                    WorkStationName = workStationName,
                    WorkStationType = workStationType,
                    WorkStationIP = workStationIP,
                    Direction = direction,
                    MaxQueue = maxQueue,
                    MainPointCode = mainPointCode,
                    AwaitPointCode = awaitPointCode,
                    ScenarioCode = scenarioCode,
                    RevolvePointCode = revolvePointCode,
                    Plant = plant,
                    IsAutoSup = isAutoSup
                };

                //DatabaseOperation.Insert<UserInfo>(userInfo);
                res = DB.Instance.Insert(typeof(WorkStationInfo), Info);
                //写入缓存
                bool cacheres = GlobalInfo.WorkStations.TryAdd(workStationCode, Info);
                return res;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"新增工作台数据出现错误！{ex.Message}");
                if (ex.Message.Contains("23505:"))
                {
                    res = "增加数据主键重复";
                }
                else
                {
                    res = "数据库异常";
                }
                return res;
            }
        }
        /// <summary>
        /// 删除工作台数据
        /// </summary>
        public int DelWorkSationInfo(int id, string workStationCode, string workStationIP)
        {
            try
            {
                workStationCode = workStationCode.ToUpper();
                WorkStationInfo Info = new WorkStationInfo()
                {
                    ID = id,
                    WorkStationCode = workStationCode,
                    WorkStationIP = workStationIP,
                };
                string res = DB.Instance.Delete(typeof(WorkStationInfo), Info);
                //删除缓存
                GlobalInfo.WorkStations.TryRemove(workStationCode, out Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"删除工作台数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 修改工作台当前排队数量
        /// </summary>
        public int ChangeWorkSationInfo(string workStationCode, string scenarioCode, int Queue)
        {
            try
            {
                workStationCode = workStationCode.ToUpper();
                WorkStationInfo Info = new WorkStationInfo();
                WorkStationInfo outInfo = new WorkStationInfo();
                if (!GlobalInfo.WorkStations.TryGetValue(workStationCode, out outInfo))
                {
                    List<WorkStationInfo> Infos = DB.Instance.WorkStationSelect(new WorkStationInfo { WorkStationCode = workStationCode, ScenarioCode = scenarioCode });
                    if (Infos == null || Infos.Count <= 0)
                        return 2;
                    Info = Infos[0];
                }
                else { Info = outInfo; }
                if ((Info.NowQueue > 0 && Queue < 0) || Queue > 0)
                {
                    Info.NowQueue += Queue;
                }
                //修改数据库
                string res = DB.Instance.Update(typeof(WorkStationInfo), Info);
                //修改缓存
                GlobalInfo.WorkStations.AddOrUpdate(workStationCode, Info, (x, xx) => Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改工作台-{workStationCode} 作业数-出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 手动修改工作台信息
        /// </summary>
        public int ChangeWorkSationInfo(int id, string workStationCode, string workStationName, string workStationType, string workStationIP, string direction, string mainPointCode, string awaitPointCode, string revolvePointCode, string scenarioCode, string plant, bool isAutoSup, int maxQueue = -1)
        {
            try
            {
                workStationCode = workStationCode.ToUpper();
                WorkStationInfo Info = new WorkStationInfo();
                WorkStationInfo outInfo = new WorkStationInfo();
                if (!GlobalInfo.WorkStations.TryGetValue(workStationCode, out outInfo))
                {
                    List<WorkStationInfo> Infos = DB.Instance.WorkStationSelect(new WorkStationInfo { ID = id, ScenarioCode = scenarioCode });
                    if (Infos == null || Infos.Count <= 0)
                        return 2;
                    Info = Infos[0];
                }
                else { Info = outInfo; }
                if (!string.IsNullOrEmpty(workStationCode))
                    Info.WorkStationCode = workStationCode;
                if (!string.IsNullOrEmpty(workStationName))
                    Info.WorkStationName = workStationName;
                if (!string.IsNullOrEmpty(workStationType))
                    Info.WorkStationType = workStationType;
                if (!string.IsNullOrEmpty(workStationIP))
                    Info.WorkStationIP = workStationIP;
                if (!string.IsNullOrEmpty(direction))
                    Info.Direction = direction;
                if (!string.IsNullOrEmpty(mainPointCode))
                    Info.MainPointCode = mainPointCode;
                if (!string.IsNullOrEmpty(awaitPointCode))
                    Info.AwaitPointCode = awaitPointCode;
                if (!string.IsNullOrEmpty(revolvePointCode))
                    Info.RevolvePointCode = revolvePointCode;
                if (maxQueue >= 0 && Info.MaxQueue != maxQueue)
                    Info.MaxQueue = maxQueue;
                if (!string.IsNullOrEmpty(scenarioCode))
                    Info.ScenarioCode = scenarioCode;
                if (!string.IsNullOrEmpty(plant))
                    Info.Plant = plant;
                if (Info.IsAutoSup != isAutoSup)
                    Info.IsAutoSup = isAutoSup;

                //修改数据库
                string res = DB.Instance.Update(typeof(WorkStationInfo), Info);
                //修改缓存
                GlobalInfo.WorkStations.AddOrUpdate(workStationCode, Info, (x, xx) => Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改工作台数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 根据ID加载指定工作台
        /// </summary>
        public WorkStationInfo SelectWorkSationInfo(int id)
        {
            try
            {
                List<WorkStationInfo> Infos = DB.Instance.WorkStationSelect(new WorkStationInfo() { ID = id });
                if (Infos != null && Infos.Count > 0)
                    return Infos[0];
                else
                    return null;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取工作台数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 加载指定工作台
        /// </summary>
        public WorkStationInfo SelectWorkSationInfo(string workStationCode)
        {
            try
            {
                workStationCode = workStationCode.ToUpper();
                WorkStationInfo ResInfo = new WorkStationInfo();
                if (!GlobalInfo.WorkStations.TryGetValue(workStationCode, out ResInfo))
                {
                    List<WorkStationInfo> Infos = DB.Instance.WorkStationSelect(new WorkStationInfo() { WorkStationCode = workStationCode });
                    if (Infos != null && Infos.Count > 0)
                        ResInfo = Infos[0];
                    else
                        return null;
                }
                return ResInfo;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取工作台数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 根据点位加类型 加载指定工作台
        /// </summary>
        public WorkStationInfo SelectWorkSationInfo(string workStationType, string locationCode)
        {
            try
            {
                WorkStationInfo ResInfo = new WorkStationInfo();
                List<WorkStationInfo> Infos = DB.Instance.WorkStationSelect(new WorkStationInfo() { WorkStationType = workStationType, MainPointCode = locationCode });
                if (Infos != null && Infos.Count > 0)
                    ResInfo = Infos[0];
                else
                    return null;

                return ResInfo;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"根据点位加类型 加载指定工作台数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 加载工作台信息
        /// </summary>
        public List<WorkStationInfo> SelectWorkSationInfo(string workStationCode, string workStationName, string workStationType, string workStationIP, string direction, int maxQueue, string scenarioCode, int page = 1, int limit = 10000)
        {
            try
            {
                WorkStationInfo info = new WorkStationInfo();
                if (!string.IsNullOrEmpty(workStationCode))
                {
                    workStationCode = workStationCode.ToUpper();
                    info.WorkStationCode = workStationCode;
                }
                if (!string.IsNullOrEmpty(workStationName))
                    info.WorkStationName = workStationName;
                if (!string.IsNullOrEmpty(workStationType))
                    info.WorkStationType = workStationType;
                if (!string.IsNullOrEmpty(workStationIP))
                    info.WorkStationIP = workStationIP;
                if (!string.IsNullOrEmpty(direction))
                    info.Direction = direction;
                if (maxQueue >= 0 && info.MaxQueue != maxQueue)
                    info.MaxQueue = maxQueue;
                if (!string.IsNullOrEmpty(scenarioCode))
                    info.ScenarioCode = scenarioCode;
                List<WorkStationInfo> Infos = DB.Instance.WorkStationSelect(info, false, page, limit);
                return Infos;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取工作台数据，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 加载所有自动补充的工作台信息
        /// </summary>
        public List<WorkStationInfo> SelectWorkSationInfo(string scenarioCode, bool isAutoSup)
        {
            try
            {
                WorkStationInfo info = new WorkStationInfo();
                if (!string.IsNullOrEmpty(scenarioCode))
                {
                    info.ScenarioCode = scenarioCode;
                }
                info.IsAutoSup = isAutoSup;
                List<WorkStationInfo> Infos = DB.Instance.WorkStationSelect(info, true);
                return Infos;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取工作台数据，异常！{ex.Message}");
                return null;
            }
        }
        public long SelectWorkSationInfoCount(string workStationCode, string workStationName, string workStationType, string workStationIP, string direction, int maxQueue, string scenarioCode)
        {
            try
            {
                WorkStationInfo info = new WorkStationInfo();
                if (!string.IsNullOrEmpty(workStationCode))
                {
                    workStationCode = workStationCode.ToUpper();
                    info.WorkStationCode = workStationCode;
                }
                if (!string.IsNullOrEmpty(workStationName))
                    info.WorkStationName = workStationName;
                if (!string.IsNullOrEmpty(workStationType))
                    info.WorkStationType = workStationType;
                if (!string.IsNullOrEmpty(workStationIP))
                    info.WorkStationIP = workStationIP;
                if (!string.IsNullOrEmpty(direction))
                    info.Direction = direction;
                if (maxQueue >= 0 && info.MaxQueue != maxQueue)
                    info.MaxQueue = maxQueue;
                if (!string.IsNullOrEmpty(scenarioCode))
                    info.ScenarioCode = scenarioCode;
                long count = DB.Instance.WorkStationSelectCount(info);
                return count;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取工作台数据，异常！{ex.Message}");
                return 0;
            }
        }
        #endregion

        #region 基础信息操作
        /// <summary>
        /// 新增基础信息
        /// </summary>
        public string AddBasicConfigInfo(string scenarioCode, string workShop, int threshold, string rcsServer, bool mergeTasks, string storeDir, string taskAlgo)
        {
            string res = "";
            try
            {
                BasicConfigInfo Info = new BasicConfigInfo()
                {
                    ScenarioCode = scenarioCode,
                    Threshold = threshold,
                    RCSServer = rcsServer,
                    MergeTasks = mergeTasks,
                    WorkShop = workShop,
                    StoreDir = storeDir,
                    TaskAlgo = taskAlgo
                };

                //DatabaseOperation.Insert<UserInfo>(userInfo);
                res = DB.Instance.Insert(typeof(BasicConfigInfo), Info);
                //写入缓存
                bool cacheres = GlobalInfo.BasicConfigs.TryAdd(scenarioCode, Info);
                return res;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"新增基础信息出现错误！{ex.Message}");
                if (ex.Message.Contains("23505:"))
                {
                    res = "增加数据主键重复";
                }
                else
                {
                    res = "数据库异常";
                }
                return res;
            }
        }
        /// <summary>
        /// 删除基础信息
        /// </summary>
        public int DelBasicConfigInfo(string scenarioCode)
        {
            try
            {
                BasicConfigInfo Info = new BasicConfigInfo() { ScenarioCode = scenarioCode };
                string res = DB.Instance.Delete(typeof(BasicConfigInfo), Info);
                //删除缓存
                GlobalInfo.BasicConfigs.TryRemove(scenarioCode, out Info);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"删除基础信息出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 修改基础信息
        /// </summary>
        public string ChangeBasicConfigInfo(string scenarioCode, string workShop, int threshold, string rcsServer, bool mergeTasks, string storeDir, string taskAlgo)
        {
            try
            {
                BasicConfigInfo Info = new BasicConfigInfo();
                BasicConfigInfo outInfo = new BasicConfigInfo();
                if (!GlobalInfo.BasicConfigs.TryGetValue(scenarioCode, out outInfo))
                {
                    List<BasicConfigInfo> Infos = DB.Instance.BasicConfigInfoSelect(new BasicConfigInfo { ScenarioCode = scenarioCode });
                    if (Infos == null || Infos.Count <= 0)
                        return "未找到配置信息";
                    Info = Infos[0];
                }
                else { Info = outInfo; }

                if (!string.IsNullOrEmpty(workShop))
                    Info.WorkShop = workShop;
                if (threshold >= 0)
                    Info.Threshold = threshold;
                if (!string.IsNullOrEmpty(rcsServer))
                    Info.RCSServer = rcsServer;
                if (Info.MergeTasks != mergeTasks)
                    Info.MergeTasks = mergeTasks;
                if (!string.IsNullOrEmpty(taskAlgo))
                    Info.TaskAlgo = taskAlgo;
                if (!string.IsNullOrEmpty(storeDir))
                    Info.StoreDir = storeDir;
                //修改缓存
                GlobalInfo.BasicConfigs.AddOrUpdate(scenarioCode, Info, (x, xx) => Info);
                //修改数据库
                string res = DB.Instance.Update(typeof(BasicConfigInfo), Info);
                return "成功";
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改基础信息出现错误！{ex.Message}");
                return $"修改异常{ex.Message}";
            }
        }
        /// <summary>
        /// 加载指定场景基础信息
        /// </summary>
        public BasicConfigInfo SelectBasicConfigInfo(string scenarioCode)
        {
            try
            {
                BasicConfigInfo ResInfo = new BasicConfigInfo();
                BasicConfigInfo outInfo = new BasicConfigInfo();
                if (!GlobalInfo.BasicConfigs.TryGetValue(scenarioCode, out outInfo))
                {
                    List<BasicConfigInfo> Infos = DB.Instance.BasicConfigInfoSelect(new BasicConfigInfo { ScenarioCode = scenarioCode });
                    if (Infos != null && Infos.Count > 0)
                        ResInfo = Infos[0];
                }
                else { ResInfo = outInfo; }
                return ResInfo;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取基础信息，异常！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 加载数据库中所有基础信息
        /// </summary>
        public List<BasicConfigInfo> SelectBasicConfigInfo()
        {
            try
            {
                BasicConfigInfo info = new BasicConfigInfo();
                List<BasicConfigInfo> Infos = DB.Instance.BasicConfigInfoSelect(info);
                return Infos;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"读取基础信息，异常！{ex.Message}");
                return null;
            }
        }

        #endregion

    }
}