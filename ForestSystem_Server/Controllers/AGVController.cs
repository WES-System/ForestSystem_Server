using ForestSystem_Server.Entities;
using ForestSystem_Server.Helper;
using ForestSystem_Server.Dao;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using ForestSystem_Server.Service;

namespace ForestSystem_Server.Controllers
{
    public class AGVController : Controller
    {
        #region AGV操作
        //异常手动到位回调，模拟收到AGV返回信息
        public async Task<JsonResult> AGVCallbalkByManual(string taskCode)
        {
            if (string.IsNullOrEmpty(taskCode))
            {
                var stream = new System.IO.StreamReader(Request.InputStream);
                taskCode = stream.ReadToEnd();
            }
            string res = "";
            try
            {
                LoggerHelper.Info($"异常手动到位回调 0.信息内容:{taskCode}！");
                //1.解析数据
                if (string.IsNullOrEmpty(taskCode))
                {
                    LoggerHelper.Warn($"异常手动到位回调 请求内容字串不合法{taskCode}");
                    return Json(new { code = 101, msg = $"字串不合法{taskCode}" }, JsonRequestBehavior.AllowGet);
                }
                await Task.Run(() =>
                {
                    //1.查找AGV任务，判断任务条件
                    LoggerHelper.Info($"异常手动到位回调 返回：TaskCode任务:{taskCode}！");
                    AGVOrderInfo aGVOrder = ManageOrder.Instance.SelectAGVOrderInfo(taskCode, null);
                    LoggerHelper.Info($"异常手动到位回调 处理得到AGV任务码:{taskCode}--获得-AGV任务:{aGVOrder?.TaskCode}-CommandType:{aGVOrder?.CommandTyp}-任务单号:{aGVOrder?.JobOrderCode}！");
                    if (aGVOrder == null || string.IsNullOrEmpty(aGVOrder.TaskCode))
                    {
                        LoggerHelper.Warn($"异常手动到位回调 查询AGV任务为空，TaskCode:{taskCode}。");
                        res = $"查询任务单号为空,TaskCode:{taskCode}。";
                        return;
                    }
                    if (aGVOrder.ExecuteState == 1)
                    {
                        LoggerHelper.Warn($"异常手动到位回调 AGV任务:{aGVOrder.TaskCode}-已完成！步骤：{aGVOrder.ExecuteSteps}，状态:{aGVOrder.ExecuteState}。");
                        res = $"成功,AGV任务:{aGVOrder.TaskCode}-已完成!";
                    }
                    //准备模拟到位信息
                    else if (aGVOrder.ExecuteState == 2)
                    {
                        BasicConfigInfo configInfo = ManageStorage.Instance.SelectBasicConfigInfo(aGVOrder.ScenarioCode);
                        //手动到达给RCS发信息取消任务
                        AGVRequestEntity request = new AGVRequestEntity();
                        request.reqCode = MethodHelper.Instance.GetUUID();
                        request.reqTime = DateTime.Now.ToString("yyyy-MM-dd HH: mm:ss");
                        request.taskCode = taskCode;
                        request.clientCode = GlobalInfo.APPName;
                        request.forceCancel = "0";
                        request.agvCode = aGVOrder.AGVCode;
                        AGVResEntity resData = RcsDao.Instance.CancelTask(request, configInfo.RCSServer.Trim());

                        LoggerHelper.Info($"异常手动到位回调 AGV任务:{aGVOrder.TaskCode}-AGV模板:{aGVOrder.TemplateCode}-外部任务:{aGVOrder.JobOrderCode},执行AGV:{aGVOrder.AGVCode}！");

                        string startPoint = "";
                        string endPoint = "";
                        int ShelfState = 2;
                        //修改任务执行步骤
                        switch (aGVOrder.ExecuteSteps)
                        {
                            case "1"://任务开始->任务一结束
                                startPoint = aGVOrder.PositionCodePath[0];
                                endPoint = aGVOrder.PositionCodePath[1];
                                //修改起始点位状态，改为空闲状态
                                ManageStorage.Instance.ChangeCoordinateInfo(startPoint, aGVOrder.ScenarioCode, null, 1, false);
                                if (aGVOrder.PositionCodePath.Length == 2)
                                {
                                    //修改AGV任务-任务完成
                                    ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "10", aGVOrder.CommandTyp, 1);
                                    ShelfState = 1;
                                }
                                else if (aGVOrder.PositionCodePath.Length == 3 || aGVOrder.PositionCodePath.Length == 4)
                                {
                                    //修改AGV任务-任务一结束
                                    ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "3", aGVOrder.CommandTyp, 2);
                                }
                                break;
                            case "2"://任务一走出储位->任务一结束
                                startPoint = aGVOrder.PositionCodePath[0];
                                endPoint = aGVOrder.PositionCodePath[1];
                                if (aGVOrder.PositionCodePath.Length == 2)
                                {
                                    //修改AGV任务-任务完成
                                    ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "10", aGVOrder.CommandTyp, 1);
                                    ShelfState = 1;
                                }
                                else if (aGVOrder.PositionCodePath.Length == 3 || aGVOrder.PositionCodePath.Length == 4)
                                {
                                    //修改AGV任务-任务一结束
                                    ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "3", aGVOrder.CommandTyp, 2);
                                }
                                break;
                            case "4"://任务二开始->任务二结束
                                if (aGVOrder.PositionCodePath.Length == 3 || aGVOrder.PositionCodePath.Length == 4)
                                {
                                    startPoint = aGVOrder.PositionCodePath[1];
                                    endPoint = aGVOrder.PositionCodePath[2];
                                    ManageStorage.Instance.ChangeCoordinateInfo(startPoint, aGVOrder.ScenarioCode, null, 1, false);
                                    if (aGVOrder.PositionCodePath.Length == 3)
                                    {
                                        //修改AGV任务-任务完成
                                        ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "10", aGVOrder.CommandTyp, 1);
                                        ShelfState = 1;
                                    }
                                    else if (aGVOrder.PositionCodePath.Length == 4)
                                    {
                                        //修改AGV任务-任务二结束
                                        ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "6", aGVOrder.CommandTyp, 2);
                                    }
                                }
                                else
                                {
                                    LoggerHelper.Error($"异常手动到位回调 任务{aGVOrder.TaskCode}-执行步骤:{aGVOrder.ExecuteSteps};任务路径点数:{aGVOrder.PositionCodePath.Length}!");
                                }
                                break;
                            case "5"://任务二走出储位->任务二结束
                                if (aGVOrder.PositionCodePath.Length == 3 || aGVOrder.PositionCodePath.Length == 4)
                                {
                                    startPoint = aGVOrder.PositionCodePath[1];
                                    endPoint = aGVOrder.PositionCodePath[2];
                                    if (aGVOrder.PositionCodePath.Length == 3)
                                    {
                                        //修改AGV任务-任务完成
                                        ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "10", aGVOrder.CommandTyp, 1);
                                        ShelfState = 1;
                                    }
                                    else if (aGVOrder.PositionCodePath.Length == 4)
                                    {
                                        //修改AGV任务-任务二结束
                                        ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "6", aGVOrder.CommandTyp, 2);
                                    }
                                }
                                else
                                {
                                    LoggerHelper.Error($"异常手动到位回调 任务{aGVOrder.TaskCode}-执行步骤:{aGVOrder.ExecuteSteps};任务路径点数:{aGVOrder.PositionCodePath.Length}!");
                                }
                                break;
                            case "7"://任务三开始->任务三结束
                                if (aGVOrder.PositionCodePath.Length == 2 || aGVOrder.PositionCodePath.Length == 3)
                                {
                                    LoggerHelper.Error($"异常手动到位回调 任务{aGVOrder.TaskCode}-执行步骤:{aGVOrder.ExecuteSteps};任务路径点数:{aGVOrder.PositionCodePath.Length}!");
                                }
                                else if (aGVOrder.PositionCodePath.Length == 4)
                                {
                                    startPoint = aGVOrder.PositionCodePath[2];
                                    endPoint = aGVOrder.PositionCodePath[3];
                                    ManageStorage.Instance.ChangeCoordinateInfo(startPoint, aGVOrder.ScenarioCode, null, 1, false);
                                    //修改AGV任务-任务完成
                                    ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "10", aGVOrder.CommandTyp, 1);
                                    ShelfState = 1;
                                }
                                break;
                            case "8"://任务三走出储位->任务三结束
                                if (aGVOrder.PositionCodePath.Length == 2 || aGVOrder.PositionCodePath.Length == 3)
                                {
                                    LoggerHelper.Error($"异常手动到位回调 任务{aGVOrder.TaskCode}-执行步骤:{aGVOrder.ExecuteSteps};任务路径点数:{aGVOrder.PositionCodePath.Length}!");
                                }
                                else if (aGVOrder.PositionCodePath.Length == 4)
                                {
                                    startPoint = aGVOrder.PositionCodePath[2];
                                    endPoint = aGVOrder.PositionCodePath[3];
                                    //修改AGV任务-任务完成
                                    ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "10", aGVOrder.CommandTyp, 1);
                                    ShelfState = 1;
                                }
                                break;
                            case "11":
                                endPoint = aGVOrder.PositionCodePath[aGVOrder.PositionCodePath.Length - 1];
                                ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "11", aGVOrder.CommandTyp, 1);
                                ShelfState = 1;
                                break;

                            case "3"://任务结束->下一段任务开始
                                if (aGVOrder.PositionCodePath.Length > 2)
                                {
                                    LoggerHelper.Error($"异常手动到位回调 任务{aGVOrder.TaskCode}-执行步骤:{aGVOrder.ExecuteSteps};任务结束->等触发下一段任务开始!");
                                }
                                else
                                {
                                    startPoint = aGVOrder.PositionCodePath[0];
                                    endPoint = aGVOrder.PositionCodePath[1];
                                    ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "10", aGVOrder.CommandTyp, 1);
                                }
                                break;
                            case "6":
                                if (aGVOrder.PositionCodePath.Length > 3)
                                {
                                    LoggerHelper.Error($"异常手动到位回调 任务{aGVOrder.TaskCode}-执行步骤:{aGVOrder.ExecuteSteps};任务结束->等触发下一段任务开始!");
                                }
                                else
                                {
                                    startPoint = aGVOrder.PositionCodePath[1];
                                    endPoint = aGVOrder.PositionCodePath[2];
                                    ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "10", aGVOrder.CommandTyp, 1);
                                }
                                break;
                            case "9":
                                if (aGVOrder.PositionCodePath.Length > 4)
                                {
                                    LoggerHelper.Error($"异常手动到位回调 任务{aGVOrder.TaskCode}-执行步骤:{aGVOrder.ExecuteSteps};任务结束->等触发下一段任务开始!");
                                }
                                else
                                {
                                    startPoint = aGVOrder.PositionCodePath[2];
                                    endPoint = aGVOrder.PositionCodePath[3];
                                    ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "10", aGVOrder.CommandTyp, 1);
                                }
                                break;
                            default:
                                LoggerHelper.Warn($"异常手动到位回调 任务{aGVOrder.TaskCode}-执行步骤:{aGVOrder.ExecuteSteps};已完成任务/未知执行步骤，不处理!");
                                res = $"已完成任务/未知执行步骤，不处理!。执行步骤:{aGVOrder.ExecuteSteps}";
                                return;
                        }
                        if (!string.IsNullOrEmpty(endPoint))
                        {
                            //修改货架位置与状态
                            ManageStorage.Instance.ChangeCarrierInfo(aGVOrder.CtnrCode, endPoint, aGVOrder.PodDir, null, null, ShelfState);
                            LoggerHelper.Info($"异常手动到位回调 修改->货架{aGVOrder.CtnrCode}-货架状态{ShelfState}-当前位置{endPoint}！Next->处理点位信息。");
                            //修改终点点位锁定状态
                            ManageStorage.Instance.ChangeCoordinateInfo(endPoint, aGVOrder.ScenarioCode, null, 4, false);
                            LoggerHelper.Info($"异常手动到位回调 修改->点位{endPoint}-锁定！Next->回复外部程序流程。");
                            //绑定RCS货架与点位
                            res += AGVOperateService.Instance.BindPodAndShelf(aGVOrder.ScenarioCode, aGVOrder.CtnrCode, endPoint, "1");
                        }//货架-点位校准

                        //需要回复外部程序
                        res = AGVCallbackService.Instance.AGVArriveCallOtherSystem(aGVOrder, endPoint, aGVOrder.CtnrCode);

                    }
                    else
                    {
                        LoggerHelper.Warn($"异常手动到位回调 任务{aGVOrder.TaskCode}-任务状态:{aGVOrder.ExecuteState}，不做处理!");
                        res = $"任务状态:{aGVOrder.ExecuteState}，不做处理!";
                    }
                });
                LoggerHelper.Info($"异常手动到位回调 接口返回信息:code = {JsonConvert.SerializeObject(new { code = res.Contains("成功") ? 200 : 101, msg = res })}！");
                return Json(new { code = res.Contains("成功") ? 200 : 101, msg = res }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"异常手动到位回调 请求内容处理异常{ex.Message};内容为:{taskCode};");
                return Json(new { code = 500, msg = "" }, JsonRequestBehavior.AllowGet);
            }
        }
        //任务手动重发 TODO:
        public async Task<JsonResult> TaskReissue(string taskCode)
        {
            if (string.IsNullOrEmpty(taskCode))
            {
                var stream = new System.IO.StreamReader(Request.InputStream);
                taskCode = stream.ReadToEnd();
            }
            string res = "";
            try
            {
                LoggerHelper.Info($"任务手动重发 0.信息内容:{taskCode}！");
                //1.解析数据
                if (string.IsNullOrEmpty(taskCode))
                {
                    LoggerHelper.Warn($"任务手动重发 请求内容字串不合法{taskCode}");
                    return Json(new { code = 101, msg = $"字串不合法-{taskCode}" }, JsonRequestBehavior.AllowGet);
                }
                await Task.Run(() =>
                {
                    //1.查找AGV任务，判断任务条件
                    LoggerHelper.Info($"任务手动重发 返回：TaskCode任务:{taskCode}！");
                    AGVOrderInfo aGVOrder = ManageOrder.Instance.SelectAGVOrderInfo(taskCode, null);
                    LoggerHelper.Info($"任务手动重发 处理得到AGV任务码:{taskCode}--获得-AGV任务:{aGVOrder?.TaskCode}-CommandType:{aGVOrder?.CommandTyp}-任务单号:{aGVOrder?.JobOrderCode}！");
                    if (aGVOrder == null || string.IsNullOrEmpty(aGVOrder.TaskCode))
                    {
                        LoggerHelper.Warn($"任务手动重发 查询AGV任务为空，TaskCode:{taskCode}。");
                        res = $"查询任务单号为空,TaskCode:{taskCode}。";
                        return;
                    }
                    //准备重发任务信息
                    if (aGVOrder.ExecuteState == 2)
                    {
                        BasicConfigInfo configInfo = ManageStorage.Instance.SelectBasicConfigInfo(aGVOrder.ScenarioCode);
                        //手动到达给RCS发信息取消任务
                        AGVRequestEntity request = new AGVRequestEntity();
                        request.reqCode = MethodHelper.Instance.GetUUID();
                        request.reqTime = DateTime.Now.ToString("yyyy-MM-dd HH: mm:ss");
                        request.taskCode = taskCode;
                        request.clientCode = GlobalInfo.APPName;
                        request.forceCancel = "0";
                        request.agvCode = aGVOrder.AGVCode;
                        AGVResEntity resData = RcsDao.Instance.CancelTask(request, configInfo.RCSServer.Trim());

                        LoggerHelper.Info($"任务手动重发 AGV任务:{aGVOrder.TaskCode}-AGV模板:{aGVOrder.TemplateCode}-外部任务:{aGVOrder.JobOrderCode},执行AGV:{aGVOrder.AGVCode}！");

                        string startPoint = "";
                        string endPoint = "";
                        int ShelfState = 2;
                        //修改任务执行步骤
                        switch (aGVOrder.ExecuteSteps)
                        {
                            case "1"://任务开始->任务一结束
                                startPoint = aGVOrder.PositionCodePath[0];
                                endPoint = aGVOrder.PositionCodePath[1];
                                //修改起始点位状态，改为空闲状态
                                ManageStorage.Instance.ChangeCoordinateInfo(startPoint, aGVOrder.ScenarioCode, null, 1, false);
                                if (aGVOrder.PositionCodePath.Length == 2)
                                {
                                    //修改AGV任务-任务完成
                                    ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "10", aGVOrder.CommandTyp, 1);
                                    ShelfState = 1;
                                }
                                else if (aGVOrder.PositionCodePath.Length == 3 || aGVOrder.PositionCodePath.Length == 4)
                                {
                                    //修改AGV任务-任务一结束
                                    ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "3", aGVOrder.CommandTyp, 2);
                                }
                                break;
                            case "2"://任务一走出储位->任务一结束
                                startPoint = aGVOrder.PositionCodePath[0];
                                endPoint = aGVOrder.PositionCodePath[1];
                                if (aGVOrder.PositionCodePath.Length == 2)
                                {
                                    //修改AGV任务-任务完成
                                    ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "10", aGVOrder.CommandTyp, 1);
                                    ShelfState = 1;
                                }
                                else if (aGVOrder.PositionCodePath.Length == 3 || aGVOrder.PositionCodePath.Length == 4)
                                {
                                    //修改AGV任务-任务一结束
                                    ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "3", aGVOrder.CommandTyp, 2);
                                }
                                break;
                            case "4"://任务二开始->任务二结束
                                if (aGVOrder.PositionCodePath.Length == 3 || aGVOrder.PositionCodePath.Length == 4)
                                {
                                    startPoint = aGVOrder.PositionCodePath[1];
                                    endPoint = aGVOrder.PositionCodePath[2];
                                    ManageStorage.Instance.ChangeCoordinateInfo(startPoint, aGVOrder.ScenarioCode, null, 1, false);
                                    if (aGVOrder.PositionCodePath.Length == 3)
                                    {
                                        //修改AGV任务-任务完成
                                        ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "10", aGVOrder.CommandTyp, 1);
                                        ShelfState = 1;
                                    }
                                    else if (aGVOrder.PositionCodePath.Length == 4)
                                    {
                                        //修改AGV任务-任务二结束
                                        ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "6", aGVOrder.CommandTyp, 2);
                                    }
                                }
                                else
                                {
                                    LoggerHelper.Error($"异常手动到位回调 任务{aGVOrder.TaskCode}-执行步骤:{aGVOrder.ExecuteSteps};任务路径点数:{aGVOrder.PositionCodePath.Length}!");
                                }
                                break;
                            case "5"://任务二走出储位->任务二结束
                                if (aGVOrder.PositionCodePath.Length == 3 || aGVOrder.PositionCodePath.Length == 4)
                                {
                                    startPoint = aGVOrder.PositionCodePath[1];
                                    endPoint = aGVOrder.PositionCodePath[2];
                                    if (aGVOrder.PositionCodePath.Length == 3)
                                    {
                                        //修改AGV任务-任务完成
                                        ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "10", aGVOrder.CommandTyp, 1);
                                        ShelfState = 1;
                                    }
                                    else if (aGVOrder.PositionCodePath.Length == 4)
                                    {
                                        //修改AGV任务-任务二结束
                                        ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "6", aGVOrder.CommandTyp, 2);
                                    }
                                }
                                else
                                {
                                    LoggerHelper.Error($"异常手动到位回调 任务{aGVOrder.TaskCode}-执行步骤:{aGVOrder.ExecuteSteps};任务路径点数:{aGVOrder.PositionCodePath.Length}!");
                                }
                                break;
                            case "7"://任务三开始->任务三结束
                                if (aGVOrder.PositionCodePath.Length == 2 || aGVOrder.PositionCodePath.Length == 3)
                                {
                                    LoggerHelper.Error($"异常手动到位回调 任务{aGVOrder.TaskCode}-执行步骤:{aGVOrder.ExecuteSteps};任务路径点数:{aGVOrder.PositionCodePath.Length}!");
                                }
                                else if (aGVOrder.PositionCodePath.Length == 4)
                                {
                                    startPoint = aGVOrder.PositionCodePath[2];
                                    endPoint = aGVOrder.PositionCodePath[3];
                                    ManageStorage.Instance.ChangeCoordinateInfo(startPoint, aGVOrder.ScenarioCode, null, 1, false);
                                    //修改AGV任务-任务完成
                                    ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "10", aGVOrder.CommandTyp, 1);
                                    ShelfState = 1;
                                }
                                break;
                            case "8"://任务三走出储位->任务三结束
                                if (aGVOrder.PositionCodePath.Length == 2 || aGVOrder.PositionCodePath.Length == 3)
                                {
                                    LoggerHelper.Error($"异常手动到位回调 任务{aGVOrder.TaskCode}-执行步骤:{aGVOrder.ExecuteSteps};任务路径点数:{aGVOrder.PositionCodePath.Length}!");
                                }
                                else if (aGVOrder.PositionCodePath.Length == 4)
                                {
                                    startPoint = aGVOrder.PositionCodePath[2];
                                    endPoint = aGVOrder.PositionCodePath[3];
                                    //修改AGV任务-任务完成
                                    ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "10", aGVOrder.CommandTyp, 1);
                                    ShelfState = 1;
                                }
                                break;
                            case "11":
                                endPoint = aGVOrder.PositionCodePath[aGVOrder.PositionCodePath.Length - 1];
                                ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "11", aGVOrder.CommandTyp, 1);
                                ShelfState = 1;
                                break;

                            case "3"://任务结束->下一段任务开始
                                if (aGVOrder.PositionCodePath.Length > 2)
                                {
                                    LoggerHelper.Error($"异常手动到位回调 任务{aGVOrder.TaskCode}-执行步骤:{aGVOrder.ExecuteSteps};任务结束->等触发下一段任务开始!");
                                }
                                else
                                {
                                    startPoint = aGVOrder.PositionCodePath[0];
                                    endPoint = aGVOrder.PositionCodePath[1];
                                    ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "10", aGVOrder.CommandTyp, 1);
                                }
                                break;
                            case "6":
                                if (aGVOrder.PositionCodePath.Length > 3)
                                {
                                    LoggerHelper.Error($"异常手动到位回调 任务{aGVOrder.TaskCode}-执行步骤:{aGVOrder.ExecuteSteps};任务结束->等触发下一段任务开始!");
                                }
                                else
                                {
                                    startPoint = aGVOrder.PositionCodePath[1];
                                    endPoint = aGVOrder.PositionCodePath[2];
                                    ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "10", aGVOrder.CommandTyp, 1);
                                }
                                break;
                            case "9":
                                if (aGVOrder.PositionCodePath.Length > 4)
                                {
                                    LoggerHelper.Error($"异常手动到位回调 任务{aGVOrder.TaskCode}-执行步骤:{aGVOrder.ExecuteSteps};任务结束->等触发下一段任务开始!");
                                }
                                else
                                {
                                    startPoint = aGVOrder.PositionCodePath[2];
                                    endPoint = aGVOrder.PositionCodePath[3];
                                    ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "10", aGVOrder.CommandTyp, 1);
                                }
                                break;
                            default:
                                LoggerHelper.Warn($"异常手动到位回调 任务{aGVOrder.TaskCode}-执行步骤:{aGVOrder.ExecuteSteps};已完成任务/未知执行步骤，不处理!");
                                res = $"已完成任务/未知执行步骤，不处理!。执行步骤:{aGVOrder.ExecuteSteps}";
                                return;
                        }

                    }
                    else
                    {
                        LoggerHelper.Warn($"任务手动重发 任务{aGVOrder.TaskCode}-任务状态:{aGVOrder.ExecuteState}，不做处理!");
                        res = $"任务手动重发 任务状态:{aGVOrder.ExecuteState}，不做处理!";
                    }

                });
                LoggerHelper.Info($"任务手动重发 接口返回信息:code = {JsonConvert.SerializeObject(new { code = res.Contains("成功") ? 0 : 1, msg = res })}！");
                return Json(new { code = res.Contains("成功") ? 0 : 1, msg = res }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"任务手动重发 请求内容处理异常{ex.Message};内容为{taskCode};");
                return Json(new { code = 500, msg = "" }, JsonRequestBehavior.AllowGet);
            }
        }
        //手动回复信息(异常信息重抛)
        public async Task<JsonResult> ManualofRessage(string data)
        {
            if (string.IsNullOrEmpty(data))
            {
                var stream = new System.IO.StreamReader(Request.InputStream);
                data = stream.ReadToEnd();
            }
            string res = "Success";
            try
            {
                LoggerHelper.Info($"上抛信息重发 0.信息内容:{data}！");
                //1.解析数据
                if (string.IsNullOrEmpty(data))
                {
                    LoggerHelper.Warn($"异常手动到位回调 请求内容字串不合法{data}");
                    return Json(new { code = 101, msg = $"字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
                if (entity == null || string.IsNullOrEmpty(entity.JobOrderCode))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                await Task.Run(() =>
                {
                    //1.查找AGV任务，判断任务条件
                    LoggerHelper.Info($"上抛信息重发 返回：TaskCode任务:{entity.JobOrderCode}！");
                    List<OrdersTable> Orders = ManageOrder.Instance.SelectOrdersTable(null, entity.JobOrderCode);
                    if (Orders == null || Orders.Count <= 0)
                    {
                        LoggerHelper.Warn($"上抛信息重发 查询AGV任务为空，TaskCode:{entity.JobOrderCode}。");
                        res = $"查询任务单号为空,TaskCode:{entity.JobOrderCode}。";
                        return;
                    }

                    foreach (OrdersTable order in Orders)
                    {
                        AGVOrderInfo aGVOrder = ManageOrder.Instance.SelectAGVOrderInfo(order.AGVOrderCode, null);
                        if (aGVOrder == null || string.IsNullOrEmpty(aGVOrder.TaskCode))
                        {
                            LoggerHelper.Warn($"上抛信息重发 查询AGV任务为空，TaskCode:{order.AGVOrderCode}。");
                            continue;
                        }
                        if (aGVOrder.IsResError)
                        {
                            LoggerHelper.Info($"上抛信息重发 处理-AGV任务码:{order.AGVOrderCode}--获得-AGV任务:{aGVOrder?.TaskCode}-CommandType:{aGVOrder?.CommandTyp}-任务单号:{aGVOrder?.JobOrderCode}！");
                            //任务到达需要回复外部程序
                            string back = AGVCallbackService.Instance.AGVArriveCallOtherSystem(aGVOrder, aGVOrder.PositionCodePath[aGVOrder.PositionCodePath.Length - 1], aGVOrder.CtnrCode);
                            if (back.Contains("成功"))
                            {
                                ManageOrder.Instance.JobOrdeAddRemark(entity.JobOrderCode, null, "Y");
                            }
                        }
                    }
                    res = "Success";
                });
                LoggerHelper.Info($"上抛信息重发 接口返回信息:code = {JsonConvert.SerializeObject(new { code = res.Contains("Success") ? 200 : 101, msg = res })}！");
                return Json(new { code = res.Contains("Success") ? 200 : 101, msg = res }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"上抛信息重发 请求内容处理异常{ex.Message};内容为:{data};");
                return Json(new { code = 500, msg = "" }, JsonRequestBehavior.AllowGet);
            }
        }

        //获取地图点位信息
        public JsonResult GetAGVMapResEntity(string mapname)
        {
            //var stream = new System.IO.StreamReader(Request.InputStream);
            //var data = stream.ReadToEnd();
            //if (string.IsNullOrEmpty(data))
            //{
            //    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
            //}
            //MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
            MessageDataEntity entity = new MessageDataEntity { ScenarioCode = "LCM", StorageCode = "LCM库区" };
            //if (entity == null)
            //{
            //    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
            //}
            List<StorageCoordinateInfo> coordinateInfos = ManageStorage.Instance.SelectCoordinatesInfo(null, entity.ScenarioCode, entity.StorageCode);

            #region 获取地图数据
            //AGVRequestEntity aGVRequest = new AGVRequestEntity
            //{
            //    reqCode = "MapTest_" + DateTime.Now.ToString("yyyyMMddhhmmss"),
            //    mapShortName = mapname
            //};
            //AGVMapResEntity map = RcsDao.Instance.SyncMapDatas(aGVRequest);
            int[] offset = new int[2];
            Dictionary<string, int[]> dic = new Dictionary<string, int[]>();
            dic.Add("EO1出货", new int[] { 0, 0 });
            dic.Add("KF", new int[] { 0, 0 });
            dic.Add("CC1A", new int[] { 0, 0 });
            dic.Add("CC1B", new int[] { 0, 0 });
            dic.Add("CC2", new int[] { 0, 0 });
            dic.Add("KFCS", new int[] { 400, 400 });
            dic.Add("E03KF2", new int[] { 300, 300 });
            dic.Add("PCBA", new int[] { 350, 900 });
            dic.Add("成品下线", new int[] { 300, 300 });
            dic.Add("E03FA车间", new int[] { 1200, 1200 });
            foreach (var d in dic)
            {
                if (d.Key == mapname)
                {
                    offset = d.Value;
                    break;
                }
            }
            #endregion

            #region 获取AGV数据
            //string[] codestr = new string[] { };
            ////由于数组是非动态的，不能进行动态的添加，所有先将它转成list，操作
            //ArrayList arrayList = new ArrayList(codestr.ToList());

            ////我们在将list转换成String[]数组 
            //codestr = (string[])arrayList.ToArray(typeof(string));

            //string url2 = "http://10.60.209.53:8182/rcms/services/rest/hikRpcService/getAgvStatus";
            //Dictionary<string, string[]> data2 = new Dictionary<string, string[]>();
            //data2.Add("reqCode", new string[] { "Agv11Test_" + DateTime.Now.ToString("yyyyMMddhhmmss") });
            //data2.Add("robots", codestr);
            //string dataStr2 = JsonConvert.SerializeObject(data2);//转换为json
            //string str2 = RcsDao.Instance.GetAgvStatus(url2, dataStr2);
            //AgvInfo1 agv2 = Newtonsoft.Json.JsonConvert.DeserializeObject<AgvInfo1>(str2);
            #endregion

            return Json(new
            {
                code = 200,
                msg = "查询完成",
                data = coordinateInfos,/*map.data,*/
                offset = offset,
                //agvdata = agv2.data
            });
        }
        //任务启动
        public async Task<JsonResult> StartOrder(string data)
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
                if (string.IsNullOrEmpty(entity.TaskName) || string.IsNullOrEmpty(entity.LocationCodes))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"AGV模板、路径点，不能为空" }, JsonRequestBehavior.AllowGet);
                }
                //下发任务逻辑
                string res = "";
                await Task.Run(() =>
                {
                    //TODO:判断点位集合与货架信息，下发任务
                    entity.LocationCodes = entity.LocationCodes.Trim();
                    res = AGVOperateService.Instance.StartOrder(entity.ScenarioCode, entity.TaskName, entity.AGVCode, entity.CarrierCode, entity.Direction, entity.LocationCodes);
                });
                if (res.Contains("成功"))
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = res }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改AGV状态请求 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data}后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //任务取消
        public async Task<JsonResult> CancelOrder(string data)
        {
            try
            {
                if (string.IsNullOrEmpty(data))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
                if (entity == null || string.IsNullOrEmpty(entity.TaskCode))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                LoggerHelper.Info($"取消任务 AGV任务:{entity.TaskCode}！");
                string res = "";
                await Task.Run(() =>
                {
                    //取消任务逻辑
                    res = AGVOperateService.Instance.CancelOrder(entity.TaskCode);
                });
                if (res.Contains("成功"))
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = res }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"取消AGV任务请求 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data}后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //任务继续
        public async Task<JsonResult> ContinueOrder(string data)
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
                LoggerHelper.Info($"手动继续 AGV任务:{entity.TaskCode}-AGV编号:{entity.AGVCode},继续点位:{entity.LocationCode}！");

                string res = "";
                await Task.Run(() =>
                {
                    //TODO:判断点位集合与货架信息，下发任务
                    if (string.IsNullOrEmpty(entity.AGVCode))
                    {
                        res = AGVOperateService.Instance.ContinueOrder(entity.TaskCode, entity.LocationCode, entity.Enable);
                    }
                    else
                    {
                        res = AGVOperateService.Instance.ContinueOrder(entity.TaskCode, entity.AGVCode, entity.LocationCode);
                    }

                });
                if (res.Contains("成功"))
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = res }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"手动继续 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data}后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //货架与位置绑定 TODO：
        public async Task<JsonResult> BindPodAndBerth(string data)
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
                LoggerHelper.Info($"货架与位置绑定 AGV编号:{entity.AGVCode},继续点位:{entity.LocationCode}！");

                string res = "";
                await Task.Run(() =>
                {
                    //res = AGVOperateService.Instance.BindPodAndShelf(entity.TaskCode, entity.LocationCode, entity.Enable);
                });
                if (res.Contains("成功"))
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = res }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"货架与位置绑定 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data}后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //AGV停止
        public ActionResult StopAGV(string data)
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
                //给RCS发信息停止
                int res = AGVOperateService.Instance.StopAGV(entity.AGVCode);
                if (res == 0)
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "数据库操作异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改AGV状态请求 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data}后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //AGV继续
        public ActionResult KeepAGV(string data)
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
                //给RCS发信息恢复
                int res = AGVOperateService.Instance.KeepAGV(entity.AGVCode);

                if (res == 0)
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "数据库操作异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改AGV状态请求 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data}后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }


        #endregion

        #region AGV模板管理
        //增加
        public ActionResult AddAGVTemplate(string data)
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
                string res = ManageAGV.Instance.AddAGVTemplatInfo(entity.TaskName, entity.JobTaskType, entity.ScenarioCode, entity.AGVType, entity.CtnrType, entity.StartArea, entity.MidArea, entity.EndArea, entity.TaskMode, entity.TaskType, entity.SecendTaskType, entity.ThreeTaskType, entity.Priority);
                if (res.Contains("成功"))
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = res }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"增加AGV模板请求 内容后台处理异常，内容为{data.ToString()}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //删除AGV模板
        public ActionResult DelAGVTemplate(string data)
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
                int res = ManageAGV.Instance.DelAGVTemplatInfo(entity.ID, entity.TaskName, entity.ScenarioCode, entity.StartArea, entity.MidArea, entity.EndArea, entity.TaskType);

                if (res == 0)
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "删除区域成功" }, JsonRequestBehavior.AllowGet);
                else if (res == 2)
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "没有此区域" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "删除异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"删除AGV模板请求 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data} 后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //修改区域
        public ActionResult ChangeAGVTemplate(string data)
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
                int res = ManageAGV.Instance.ChangeAGVTemplatInfo(entity.TaskName, entity.ScenarioCode, entity.AGVType, entity.CtnrType, entity.StartArea, entity.MidArea, entity.EndArea, entity.TaskMode, entity.TaskType, entity.SecendTaskType, entity.ThreeTaskType, entity.Priority);
                if (res == 0)
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "数据库操作异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改AGV模板请求 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data}后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        /// <summary>
        /// 查询AGV模板
        /// </summary>
        /// <param name="data">
        /// 1.传入null 查询所有模板
        /// 2.传入场景码、区域码 查询条件查询
        /// </param>
        /// <param name="page">页码</param>
        /// <param name="limit">每页显示的条数</param>
        /// <returns></returns>
        public string SelectAGVTemplates(int page, int limit, string TaskName = "", string ScenarioCode = "")
        {
            try
            {
                List<AGVTemplateInfo> InfoList = ManageAGV.Instance.SelectAGVTemplatInfo(TaskName, ScenarioCode, null, null, null, null, null, null, null, null, page, limit);
                if (InfoList == null)
                {
                    return JsonConvert.SerializeObject(new { code = 100, msg = "未找AGV模板信息", data = "" });
                }
                long count = ManageAGV.Instance.SelectAGVTemplatInfoCount(TaskName, ScenarioCode, null, null, null, null, null, null, null, null);
                return JsonConvert.SerializeObject(new { code = 0, count = count, msg = "Success", data = InfoList });
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"查询AGV模板 请求内容后台处理异常，内容为TaskName：{TaskName}-ScenarioCode：{TaskName}，异常：{ex.Message}");
                return JsonConvert.SerializeObject(new { code = 500, msg = $"后台处理异常！请求内容TaskName：{TaskName}-ScenarioCode：{TaskName}" });
            }
        }
        /// <summary>
        /// 查询AGV模板
        /// </summary>
        /// <param name="data">
        /// 1.传入null 查询所有模板
        /// 2.传入场景码、区域码 查询条件查询
        /// </param>
        /// <param name="page">页码</param>
        /// <param name="limit">每页显示的条数</param>
        /// <returns></returns>
        public ActionResult SelectAGVTemplate(string data)
        {
            try
            {
                List<AGVTemplateInfo> InfoList = new List<AGVTemplateInfo>();
                List<Hashtable> Infos = new List<Hashtable>();
                Hashtable senddata = new Hashtable();

                if (string.IsNullOrEmpty(data))
                {
                    InfoList = ManageAGV.Instance.SelectAGVTemplatInfo(null, null, null, null, null, null, null, null, null, null);
                }
                else
                {
                    MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
                    if (entity.ID > 0)
                    {
                        AGVTemplateInfo AGVTemplate = ManageAGV.Instance.SelectAGVTemplatInfo(entity.ID);
                        if (AGVTemplate == null)
                        {
                            return Json(new { code = 100, dateTime = DateTime.Now.ToString(), msg = $"未找模板ID-{entity.ID}的信息" }, JsonRequestBehavior.AllowGet);
                        }
                        Hashtable Info = new Hashtable();
                        Info.Add("TaskName", AGVTemplate.TaskName);
                        Info.Add("ScenarioCode", AGVTemplate.ScenarioCode);
                        Info.Add("AGVType", AGVTemplate.AGVType);
                        Info.Add("CtnrType", AGVTemplate.CtnrType);
                        Info.Add("StartArea", AGVTemplate.StartArea);
                        Info.Add("MidArea", AGVTemplate.MidArea);
                        Info.Add("EndArea", AGVTemplate.EndArea);
                        Info.Add("TaskMode", AGVTemplate.TaskMode);
                        Info.Add("TaskType", AGVTemplate.TaskType);
                        Info.Add("SecendTaskType", AGVTemplate.SecendTaskType);
                        Info.Add("ThreeTaskType", AGVTemplate.ThreeTaskType);
                        Info.Add("Priority", AGVTemplate.Priority);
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
                        InfoList = ManageAGV.Instance.SelectAGVTemplatInfo(entity.TaskName, entity.ScenarioCode, entity.AGVType, entity.CtnrType, entity.StartArea, entity.MidArea, entity.EndArea, entity.TaskMode, entity.TaskType, entity.Priority);
                    }
                }
                if (InfoList == null)
                {
                    return Json(new { code = 100, dateTime = DateTime.Now.ToString(), msg = "未找AGV模板信息", data = "" }, JsonRequestBehavior.AllowGet);
                }
                foreach (AGVTemplateInfo info in InfoList)
                {
                    Hashtable Info = new Hashtable();
                    Info.Add("TaskName", info.TaskName);
                    Info.Add("ScenarioCode", info.ScenarioCode);
                    Info.Add("AGVType", info.AGVType);
                    Info.Add("CtnrType", info.CtnrType);
                    Info.Add("StartArea", info.StartArea);
                    Info.Add("MidArea", info.MidArea);
                    Info.Add("EndArea", info.EndArea);
                    Info.Add("TaskMode", info.TaskMode);
                    Info.Add("TaskType", info.TaskType);
                    Info.Add("SecendTaskType", info.SecendTaskType);
                    Info.Add("ThreeTaskType", info.ThreeTaskType);
                    Info.Add("Priority", info.Priority);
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
                LoggerHelper.Error($"查询AGV模板 请求内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"后台处理异常！请求内容{data}" }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        #region AGV状态
        //增加AGV
        public ActionResult AddAGVState(string data)
        {
            try
            {
                if (string.IsNullOrEmpty(data))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                MessageDataEntity entity = JsonConvert.DeserializeObject<MessageDataEntity>(data);
                if (entity == null || string.IsNullOrEmpty(entity?.AGVCode))
                {
                    return Json(new { code = 102, dateTime = DateTime.Now.ToString(), msg = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                string res = ManageAGV.Instance.AddAGVStateInfo(entity.AGVCode, entity.ScenarioCode);
                if (res.Contains("成功"))
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = res }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"增加AGV状态请求 内容后台处理异常，内容为{data.ToString()}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        //删除AGV
        public ActionResult DelAGVState(string data)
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
                int res = 3;
                AGVStateInfo aGVInfo = ManageAGV.Instance.SelectAGVStateInfo(entity.AGVCode, entity.ScenarioCode);
                if (aGVInfo != null && string.IsNullOrEmpty(aGVInfo.AGVCode))
                    res = ManageAGV.Instance.DelAGVStateInfo(entity.AGVCode, entity.ScenarioCode);
                else
                    res = 2;

                if (res == 0)
                    return Json(new { code = 200, dateTime = DateTime.Now.ToString(), msg = "Success!" }, JsonRequestBehavior.AllowGet);
                else if (res == 2)
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "没有此AGV" }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { code = 501, dateTime = DateTime.Now.ToString(), msg = "删除异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"删除AGV状态请求 内容后台处理异常，内容为{data}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{data} 后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// 查询AGV
        /// </summary>
        /// <param name="data">
        /// 1.传入null 查询所有模板
        /// 2.传入场景码、区域码 查询条件查询
        /// </param>
        /// <param name="page">页码</param>
        /// <param name="limit">每页显示的条数</param>
        /// <returns></returns>
        public string SelectAGVState(int page, int limit, string AGVCode = "", string ScenarioCode = "")
        {
            try
            {
                List<AGVStateInfo> InfoList = ManageAGV.Instance.SelectAGVStateInfo(AGVCode, ScenarioCode, null, page, limit);
                if (InfoList == null)
                {
                    return JsonConvert.SerializeObject(new { code = 100, dateTime = DateTime.Now.ToString(), msg = "未找AGV信息", data = "" });
                }
                long count = ManageAGV.Instance.SelectAGVStateInfoCount(AGVCode, ScenarioCode, null);
                return JsonConvert.SerializeObject(new { code = 0, count = count, msg = "Success", data = InfoList });
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"查询AGV状态 请求内容后台处理异常，内容为AGVCode:{AGVCode}-ScenarioCode:{ScenarioCode}，异常：{ex.Message}");
                return JsonConvert.SerializeObject(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"后台处理异常！请求内容{ScenarioCode}" });
            }
        }
        /// <summary>
        /// AGV手动UI基础信息初始化
        /// </summary>
        /// <param name="ScenarioCode">按照场景</param>
        /// <returns></returns>
        public ActionResult InitEQView(string ScenarioCode)
        {
            try
            {
                List<string> aGVs = new List<string> { };
                List<string> Works = new List<string> { };
                List<AGVStateInfo> aGVInfos = ManageAGV.Instance.SelectAGVStateInfo(null, ScenarioCode, null);
                if (aGVInfos != null && aGVInfos.Count > 0)
                {
                    foreach (var item in aGVInfos)
                    {
                        aGVs.Add(item.AGVCode);
                    }
                }
                List<WorkStationInfo> stationInfos = ManageStorage.Instance.SelectWorkSationInfo(null, null, null, null, null, 0, ScenarioCode);
                if (stationInfos != null && stationInfos.Count > 0)
                {
                    foreach (var item in stationInfos)
                    {
                        Works.Add(item.WorkStationCode);
                    }
                }
                Hashtable data = new Hashtable();
                data.Add("code", "200");
                data.Add("aGVs", aGVs);
                data.Add("Works", Works);
                return new JsonResult()
                {
                    Data = data,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"获取AGV信息 后台处理异常，内容为{ScenarioCode}，异常：{ex.Message}");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), msg = $"请求内容{ScenarioCode} 后台处理异常！" }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion
    }
}