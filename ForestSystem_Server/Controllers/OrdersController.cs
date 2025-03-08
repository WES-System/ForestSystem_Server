using ForestSystem_Server.Dao;
using ForestSystem_Server.Entities;
using ForestSystem_Server.Helper;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ForestSystem_Server.Controllers
{
    public class OrdersController : Controller
    {
        //查询IT任务 table
        public ActionResult SelectITorders(int page, int limit, string ITOrderCode = "", string Plant = "", string ScenarioCode = "")
        {
            try
            {
                List<Hashtable> Infos = new List<Hashtable>();
                Hashtable senddata = new Hashtable();
                List<JobOrderInfo> InfoList = ManageOrder.Instance.SelectJobOrderInfo(ITOrderCode, ScenarioCode, Plant, null);
                if (InfoList == null)
                {
                    LoggerHelper.Warn($"查询未完成的IT任务 未找到信息，内容:ITOrderCode={ITOrderCode},Plant={Plant},ScenarioCode={ScenarioCode}");
                    return Json(new { code = 100, dateTime = DateTime.Now.ToString(), msg = $"未找到{ScenarioCode}场景下未完成的任务信息-单号{ITOrderCode}-厂别{Plant}" }, JsonRequestBehavior.AllowGet);
                }
                for (int i = (page - 1) * limit; i < page * limit; i++)
                {
                    if ((InfoList.Count - 1) >= i)
                    {
                        Hashtable Info = new Hashtable();
                        Info.Add("ITOrderCode", InfoList[i].ITOrderCode);
                        Info.Add("ScenarioCode", InfoList[i].ScenarioCode);
                        Info.Add("SystemCall", InfoList[i].SystemCall);
                        //if (Enum.IsDefined(typeof(TaskType), InfoList[i].JobType))
                        //{
                        //    TaskType e = (TaskType)Enum.Parse(typeof(TaskType), InfoList[i].JobType);
                        //    InfoList[i].JobType = MethodHelper.GetEnumDes(e);
                        //}
                        Info.Add("JobType", InfoList[i].JobType);
                        Info.Add("WorkStation", InfoList[i].WorkStation);
                        Info.Add("PN", InfoList[i].PN);
                        Info.Add("Plant", InfoList[i].Plant);
                        Info.Add("CarriersCode", InfoList[i].CarriersCode);
                        Info.Add("MachineCount", InfoList[i].MachineCount);
                        Info.Add("IsDone", InfoList[i].IsDone);
                        Info.Add("Remark", InfoList[i].Remark);
                        Info.Add("StartTime", InfoList[i].StartTime.ToString("yyyy/MM/dd HH:mm:ss"));
                        if (InfoList[i].StartTime == InfoList[i].EndTime) { Info.Add("EndTime", ""); }
                        else { Info.Add("EndTime", InfoList[i].EndTime.ToString("yyyy/MM/dd HH:mm:ss")); }
                        Infos.Add(Info);
                    }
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
                LoggerHelper.Error($"查询IT任务 请求内容后台处理异常，内容:ITOrderCode={ITOrderCode},Plant={Plant},ScenarioCode={ScenarioCode}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"后台处理异常！任务单号={ITOrderCode}" }, JsonRequestBehavior.AllowGet);
            }
        }
        //查询IT任务
        public ActionResult SelectITorder(string data)
        {
            try
            {
                List<JobOrderInfo> InfoList = new List<JobOrderInfo>();
                List<Hashtable> Infos = new List<Hashtable>();
                Hashtable senddata = new Hashtable();

                if (string.IsNullOrEmpty(data))
                {
                    return Json(new { code = 1, dateTime = DateTime.Now.ToString(), msg = $"请求内容不正确，为{data}" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
                    if (!string.IsNullOrEmpty(entity.ITOrderCode))
                    {
                        JobOrderInfo orderInfo = ManageOrder.Instance.SelectJobOrderInfo(entity.ITOrderCode);
                        if (orderInfo == null)
                        {
                            return Json(new { code = 100, dateTime = DateTime.Now.ToString(), msg = $"未找任务-{entity.ITOrderCode}的信息" }, JsonRequestBehavior.AllowGet);
                        }
                        Hashtable Info = new Hashtable();
                        Info.Add("ITOrderCode", orderInfo.ITOrderCode);
                        Info.Add("ScenarioCode", orderInfo.ScenarioCode);
                        Info.Add("SystemCall", orderInfo.SystemCall);
                        //if (Enum.IsDefined(typeof(TaskType), orderInfo.JobType))
                        //{
                        //    TaskType e = (TaskType)Enum.Parse(typeof(TaskType), orderInfo.JobType);
                        //    orderInfo.JobType = MethodHelper.GetEnumDes(e);
                        //}
                        Info.Add("JobType", orderInfo.JobType);
                        Info.Add("WorkStation", orderInfo.WorkStation);
                        Info.Add("PN", orderInfo.PN);
                        Info.Add("Plant", orderInfo.Plant);
                        Info.Add("CarriersCode", orderInfo.CarriersCode);
                        Info.Add("MachineCount", orderInfo.MachineCount);
                        Info.Add("IsDone", orderInfo.IsDone);
                        Info.Add("Remark", orderInfo.Remark);
                        Info.Add("StartTime", orderInfo.StartTime.ToString("yyyy/MM/dd HH:mm:ss"));
                        if (orderInfo.StartTime == orderInfo.EndTime) { Info.Add("EndTime", ""); }
                        else { Info.Add("EndTime", orderInfo.EndTime.ToString("yyyy/MM/dd HH:mm:ss")); }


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
                        InfoList = ManageOrder.Instance.SelectJobOrderInfo(entity.ITOrderCode, entity.ScenarioCode, entity.Plant, null);
                    }

                }
                if (InfoList == null)
                {
                    return Json(new { code = 100, dateTime = DateTime.Now.ToString(), msg = "未找IT任务信息", data = "" }, JsonRequestBehavior.AllowGet);
                }
                foreach (JobOrderInfo info in InfoList)
                {
                    Hashtable Info = new Hashtable();
                    Info.Add("ITOrderCode", info.ITOrderCode);
                    Info.Add("ScenarioCode", info.ScenarioCode);
                    Info.Add("SystemCall", info.SystemCall);
                    if (Enum.IsDefined(typeof(TaskType), info.JobType))
                    {
                        TaskType e = (TaskType)Enum.Parse(typeof(TaskType), info.JobType);
                        info.JobType = MethodHelper.GetEnumDes(e);
                    }
                    Info.Add("JobType", info.JobType);
                    Info.Add("WorkStation", info.WorkStation);
                    Info.Add("PN", info.PN);
                    Info.Add("Plant", info.Plant);
                    Info.Add("CarriersCode", info.CarriersCode);
                    Info.Add("MachineCount", info.MachineCount);
                    Info.Add("IsDone", info.IsDone);
                    Info.Add("Remark", info.Remark);
                    Info.Add("StartTime", info.StartTime.ToString("yyyy/MM/dd HH:mm:ss"));
                    if (info.StartTime == info.EndTime) { Info.Add("EndTime", ""); }
                    else { Info.Add("EndTime", info.EndTime.ToString("yyyy/MM/dd HH:mm:ss")); }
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
                LoggerHelper.Error($"查询IT任务 请求内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"后台处理异常！请求内容{data}" }, JsonRequestBehavior.AllowGet);
            }
        }
        //查询AGV任务 table
        public ActionResult SelectAGVorders(int page, int limit, string TaskCode = "", string JobOrderCode = "", string ExecuteState = "", string Carrier = "", string ScenarioCode = "")
        {
            try
            {
                List<Hashtable> Infos = new List<Hashtable>();
                Hashtable senddata = new Hashtable();
                int state = string.IsNullOrEmpty(ExecuteState) ? 0 : Convert.ToInt32(ExecuteState);
                List<AGVOrderInfo> InfoList = ManageOrder.Instance.SelectAGVOrderInfo(ScenarioCode, TaskCode, JobOrderCode, Carrier, state);
                if (InfoList == null)
                {
                    LoggerHelper.Warn($"查询AGV任务 未找到信息，内容:TaskCode={TaskCode},JobOrderCode={JobOrderCode},Plant={ExecuteState},ScenarioCode={ScenarioCode}");
                    return Json(new { code = 100, dateTime = DateTime.Now.ToString(), msg = $"未找到AGV任务信息,{TaskCode}-{JobOrderCode}-{ExecuteState}-{ScenarioCode}", data = "" }, JsonRequestBehavior.AllowGet);
                }
                for (int i = (page - 1) * limit; i < page * limit; i++)
                {
                    if ((InfoList.Count - 1) >= i)
                    {
                        string executeSteps = "未知";
                        switch (InfoList[i].ExecuteSteps)
                        {
                            case "0":
                                executeSteps = "任务已创建"; break;
                            case "1":
                                executeSteps = "任务1开始"; break;
                            case "2":
                                executeSteps = "任务1走出位置"; break;
                            case "3":
                                executeSteps = "任务1结束"; break;
                            case "4":
                                executeSteps = "任务2开始"; break;
                            case "5":
                                executeSteps = "任务2走出位置"; break;
                            case "6":
                                executeSteps = "任务2结束"; break;
                            case "7":
                                executeSteps = "任务3开始"; break;
                            case "8":
                                executeSteps = "任务3走出位置"; break;
                            case "9":
                                executeSteps = "任务3结束"; break;
                            case "10":
                                executeSteps = "任务完成"; break;
                            case "11":
                                executeSteps = "任务取消"; break;
                        }
                        string executeState = "未知";
                        switch (InfoList[i].ExecuteState)
                        {
                            case 1:
                                executeState = "已完成"; break;
                            case 2:
                                executeState = "执行中"; break;
                            case 3:
                                executeState = "排队中"; break;
                        }
                        Hashtable Info = new Hashtable();
                        Info.Add("TaskCode", InfoList[i].TaskCode);
                        Info.Add("ScenarioCode", InfoList[i].ScenarioCode);
                        Info.Add("TaskType", InfoList[i].TaskType);
                        Info.Add("Priority", InfoList[i].Priority);
                        Info.Add("JobOrderCode", InfoList[i].JobOrderCode);
                        Info.Add("ExecuteSteps", executeSteps);
                        Info.Add("ExecuteState", executeState);
                        Info.Add("AGVCode", InfoList[i].AGVCode);
                        Info.Add("TemplateCode", InfoList[i].TemplateCode);
                        Info.Add("CtnrCode", InfoList[i].CtnrCode);
                        Info.Add("IsMain", InfoList[i].IsMain);
                        Info.Add("PodDir", InfoList[i].PodDir);
                        Info.Add("PositionCodePath", InfoList[i].PositionCodePath);
                        Info.Add("MachineCount", InfoList[i].MachineCount);
                        Info.Add("PN", InfoList[i].PN);
                        Info.Add("StartTime", InfoList[i].StartTime.ToString("yyyy/MM/dd HH:mm:ss"));
                        if (InfoList[i].StartTime == InfoList[i].EndTime) { Info.Add("EndTime", ""); }
                        else { Info.Add("EndTime", InfoList[i].EndTime.ToString("yyyy/MM/dd HH:mm:ss")); }
                        Infos.Add(Info);
                    }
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
                LoggerHelper.Error($"查询AGV任务 请求内容后台处理异常，内容:TaskCode={TaskCode},JobOrderCode={JobOrderCode},ExecuteState={ExecuteState},ScenarioCode={ScenarioCode}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"后台处理异常！任务码={TaskCode}" }, JsonRequestBehavior.AllowGet);
            }
        }
        //查询AGV任务
        public ActionResult SelectAGVorder(string data)
        {
            try
            {
                List<AGVOrderInfo> InfoList = new List<AGVOrderInfo>();
                List<Hashtable> Infos = new List<Hashtable>();
                Hashtable senddata = new Hashtable();

                if (string.IsNullOrEmpty(data))
                {
                    //获取信息
                    InfoList = ManageOrder.Instance.SelectAGVOrderInfo(null);
                }
                else
                {
                    MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
                    if (!string.IsNullOrEmpty(entity.TaskCode))
                    {
                        AGVOrderInfo orderInfo = ManageOrder.Instance.SelectAGVOrderInfo(entity.TaskCode, null);
                        if (orderInfo == null)
                        {
                            return Json(new { code = 100, dateTime = DateTime.Now.ToString(), msg = $"未找任务-{entity.TaskCode}的信息" }, JsonRequestBehavior.AllowGet);
                        }
                        string executeSteps = "未知";
                        switch (orderInfo.ExecuteSteps)
                        {
                            case "0":
                                executeSteps = "任务已创建"; break;
                            case "1":
                                executeSteps = "任务1开始"; break;
                            case "2":
                                executeSteps = "任务1走出位置"; break;
                            case "3":
                                executeSteps = "任务1结束"; break;
                            case "4":
                                executeSteps = "任务2开始"; break;
                            case "5":
                                executeSteps = "任务2走出位置"; break;
                            case "6":
                                executeSteps = "任务2结束"; break;
                            case "7":
                                executeSteps = "任务3开始"; break;
                            case "8":
                                executeSteps = "任务3走出位置"; break;
                            case "9":
                                executeSteps = "任务3结束"; break;
                            case "10":
                                executeSteps = "任务完成"; break;
                            case "11":
                                executeSteps = "任务取消"; break;
                        }
                        string executeState = "未知";
                        switch (orderInfo.ExecuteState)
                        {
                            case 1:
                                executeState = "已完成"; break;
                            case 2:
                                executeState = "执行中"; break;
                            case 3:
                                executeState = "排队中"; break;
                        }

                        Hashtable Info = new Hashtable();
                        Info.Add("TaskCode", orderInfo.TaskCode);
                        Info.Add("ScenarioCode", orderInfo.ScenarioCode);
                        Info.Add("TaskType", orderInfo.TaskType);
                        Info.Add("Priority", orderInfo.Priority);
                        Info.Add("JobOrderCode", orderInfo.JobOrderCode);
                        Info.Add("ExecuteSteps", executeSteps);
                        Info.Add("ExecuteState", executeState);
                        Info.Add("AGVCode", orderInfo.AGVCode);
                        Info.Add("TemplateCode", orderInfo.TemplateCode);
                        Info.Add("CtnrCode", orderInfo.CtnrCode);
                        Info.Add("IsMain", orderInfo.IsMain);
                        Info.Add("PodDir", orderInfo.PodDir);
                        Info.Add("PositionCodePath", orderInfo.PositionCodePath);
                        Info.Add("MachineCount", orderInfo.MachineCount);
                        Info.Add("PN", orderInfo.PN);
                        Info.Add("StartTime", orderInfo.StartTime.ToString("yyyy/MM/dd HH:mm:ss"));
                        if (orderInfo.StartTime == orderInfo.EndTime) { Info.Add("EndTime", ""); }
                        else { Info.Add("EndTime", orderInfo.EndTime.ToString("yyyy/MM/dd HH:mm:ss")); }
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
                        InfoList = ManageOrder.Instance.SelectAGVOrderInfo(entity.ScenarioCode);
                    }
                }
                if (InfoList == null)
                {
                    return Json(new { code = 100, dateTime = DateTime.Now.ToString(), msg = "未找AGV任务信息", data = "" }, JsonRequestBehavior.AllowGet);
                }
                foreach (AGVOrderInfo info in InfoList)
                {
                    string executeSteps = "未知";
                    switch (info.ExecuteSteps)
                    {
                        case "1":
                            executeSteps = "任务已下发"; break;
                        case "2":
                            executeSteps = "任务开始执行"; break;
                        case "3":
                            executeSteps = "走出储位"; break;
                        case "4":
                            executeSteps = "到达工作台"; break;
                        case "5":
                            executeSteps = "旋转完成"; break;
                        case "6":
                            executeSteps = "回库任务下发"; break;
                        case "10":
                            executeSteps = "任务完成"; break;
                    }
                    string executeState = "未知";
                    switch (info.ExecuteState)
                    {
                        case 1:
                            executeState = "已完成"; break;
                        case 2:
                            executeState = "执行中"; break;
                        case 3:
                            executeState = "排队中"; break;
                    }
                    Hashtable Info = new Hashtable();
                    Info.Add("TaskCode", info.TaskCode);
                    Info.Add("ScenarioCode", info.ScenarioCode);
                    Info.Add("TaskType", info.TaskType);
                    Info.Add("Priority", info.Priority);
                    Info.Add("JobOrderCode", info.JobOrderCode);
                    Info.Add("ExecuteSteps", executeSteps);
                    Info.Add("ExecuteState", executeState);
                    Info.Add("AGVCode", info.AGVCode);
                    Info.Add("TemplateCode", info.TemplateCode);
                    Info.Add("CtnrCode", info.CtnrCode);
                    Info.Add("IsMain", info.IsMain);
                    Info.Add("PodDir", info.PodDir);
                    Info.Add("PositionCodePath", info.PositionCodePath);
                    Info.Add("MachineCount", info.MachineCount);
                    Info.Add("PN", info.PN);
                    Info.Add("StartTime", info.StartTime.ToString("yyyy/MM/dd HH:mm:ss"));
                    if (info.StartTime == info.EndTime) { Info.Add("EndTime", ""); }
                    else { Info.Add("EndTime", info.EndTime.ToString("yyyy/MM/dd HH:mm:ss")); }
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

    }
}