using ForestSystem_Server.Dao;
using ForestSystem_Server.Entities;
using ForestSystem_Server.Helper;
using ForestSystem_Server.Service;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace ForestSystem_Server.Controllers
{
    public class AGVCallBackController : Controller
    {
        #region AGV回调
        /// <summary>
        /// AGV回调函数 √
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> AGVCallback()
        {
            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();
            string res = "";
            try
            {
                LoggerHelper.Info($"AGV回调函数 0.信息内容:{data}！");
                //1.解析数据
                if (string.IsNullOrEmpty(data))
                {
                    LoggerHelper.Warn($"AGV回调函数 请求内容字串不合法{data}");
                    return Json(new { code = 1, reqCode = "", message = $"字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                AGVCallbackEntity entity = JsonConvert.DeserializeObject<AGVCallbackEntity>(data);
                if (entity == null && string.IsNullOrEmpty(entity.method))
                {
                    LoggerHelper.Warn($"AGV回调函数 请求内容格式不正确，内容为{data.ToString()}");
                    return Json(new { code = 1, reqCode = entity.reqCode, message = $"请求内容格式不正确，为{data}" }, JsonRequestBehavior.AllowGet);
                }
                await Task.Run(() =>
                {
                    //查找AGV任务
                    LoggerHelper.Info($"AGV回调函数 收到AGV返回：TaskCode任务:{entity.taskCode}-货架：{entity.podCode}-方法：{entity.method}！");
                    string[] orders = entity.taskCode.Split(new char[1] { '_' });
                    entity.taskCode = orders[0];
                    AGVOrderInfo aGVOrder = ManageOrder.Instance.SelectAGVOrderInfo(entity.taskCode, entity.podCode);
                    LoggerHelper.Info($"AGV回调函数 处理得到AGV任务码:{entity.taskCode}--获得-AGV任务:{aGVOrder?.TaskCode}-CommandType:{aGVOrder?.CommandTyp}-任务单号:{aGVOrder?.JobOrderCode}！");
                    if (aGVOrder == null || string.IsNullOrEmpty(aGVOrder.TaskCode))
                    {
                        LoggerHelper.Warn($"AGV回调函数 查询AGV任务为空，TaskCode:{entity.taskCode}，货架码:{entity.podCode}。");
                        res = $"查询任务单号为空,TaskCode:{entity.taskCode}，货架码:{entity.podCode}。";
                        return;
                    }
                    else if (aGVOrder.ExecuteState == 1)
                    {
                        LoggerHelper.Warn($"AGV回调函数 AGV任务:{aGVOrder.TaskCode}-已完成！步骤：{aGVOrder.ExecuteSteps}，状态:{aGVOrder.ExecuteState}。");
                        res = $"成功,AGV任务:{aGVOrder.TaskCode}-已完成!";
                    }
                    else
                    {
                        string ShelfCode = string.IsNullOrEmpty(aGVOrder.CtnrCode) ? entity.podCode : aGVOrder.CtnrCode;
                        switch (entity.method)
                        {
                            case "outbin"://走出储位
                            case "OUTBIN"://走出储位
                                try
                                {
                                    //3.修改AGV任务状态 走出储位
                                    LoggerHelper.Info($"AGV走出储位 AGV任务:{aGVOrder.TaskCode}-当前任务步骤:{aGVOrder.ExecuteSteps}-AGV模板:{aGVOrder.TemplateCode},执行AGV：{entity.robotCode}！");
                                    string executeSteps = "";
                                    string StartPoint = "";
                                    if (aGVOrder.ExecuteSteps == "1")
                                    {//任务一开始
                                        executeSteps = "2";
                                        StartPoint = aGVOrder.PositionCodePath[0];
                                    }
                                    else if (aGVOrder.ExecuteSteps == "4")
                                    {//任务二开始
                                        executeSteps = "5";
                                        StartPoint = aGVOrder.PositionCodePath[1];
                                    }
                                    else if (aGVOrder.ExecuteSteps == "7")
                                    {//任务三开始
                                        executeSteps = "8";
                                        StartPoint = aGVOrder.PositionCodePath[2];
                                    }
                                    //修改出发点，空闲---任务步骤修改
                                    if (!string.IsNullOrEmpty(executeSteps) && !string.IsNullOrEmpty(StartPoint) && !aGVOrder.TemplateCode.Contains("旋转"))
                                    {
                                        ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, executeSteps, entity.robotCode);
                                        //修改起始点位状态，改为空闲状态
                                        int re = ManageStorage.Instance.ChangeCoordinateInfo(StartPoint, aGVOrder.ScenarioCode, null, 1, false);
                                        LoggerHelper.Info($"AGV走出储位 修改->点位{aGVOrder.PositionCodePath[0]}-空闲！");
                                    }
                                    if (string.IsNullOrEmpty(aGVOrder.CtnrCode))
                                    {
                                        //当AGV任务没有货架码，走出储位时，AGV返回信息带货架码，增加到任务中
                                        ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, null, null, null, entity.podCode, null, null, -1, null, null, null, null, -1);
                                    }
                                    LoggerHelper.Info($"AGV走出储位 改变完成-AGV任务:{aGVOrder.TaskCode}-AGV：{entity.robotCode} 走出储位！");
                                }
                                catch (Exception ex)
                                {
                                    LoggerHelper.Error($"AGV走出储位 发生异常！-AGV任务:{aGVOrder.TaskCode}-异常：{ex.Message}！");
                                }
                                break;
                            case "end"://完成、到达工作台
                            case "END"://完成、到达工作台
                                LoggerHelper.Info($"AGV完成回调 AGV任务:{aGVOrder.TaskCode}-AGV模板:{aGVOrder.TemplateCode}-外部任务:{aGVOrder.JobOrderCode},执行AGV:{entity.robotCode}！");
                                //修改任务使用AGV
                                ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, null, entity.robotCode);
                                try
                                {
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
                                        case "4"://任务二开始->任务三结束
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
                                                LoggerHelper.Error($"AGV完成回调 ！任务{aGVOrder.TaskCode}-执行步骤:{aGVOrder.ExecuteSteps};任务路径点数:{aGVOrder.PositionCodePath.Length}!任务步骤与点数不匹配！");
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
                                                LoggerHelper.Error($"AGV完成回调 ！任务{aGVOrder.TaskCode}-执行步骤:{aGVOrder.ExecuteSteps};任务路径点数:{aGVOrder.PositionCodePath.Length}!任务步骤与点数不匹配！");
                                            }
                                            break;
                                        case "7"://任务三开始->任务二结束
                                            if (aGVOrder.PositionCodePath.Length == 2 || aGVOrder.PositionCodePath.Length == 3)
                                            {
                                                LoggerHelper.Error($"AGV完成回调 ！任务{aGVOrder.TaskCode}-执行步骤:{aGVOrder.ExecuteSteps};任务路径点数:{aGVOrder.PositionCodePath.Length}!任务步骤与点数不匹配！");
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
                                                LoggerHelper.Error($"AGV完成回调 ！任务{aGVOrder.TaskCode}-执行步骤:{aGVOrder.ExecuteSteps};任务路径点数:{aGVOrder.PositionCodePath.Length}!任务步骤与点数不匹配！");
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
                                                LoggerHelper.Error($"AGV完成回调 ！任务{aGVOrder.TaskCode}-执行步骤:{aGVOrder.ExecuteSteps};任务结束->等触发下一段任务开始!");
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
                                                LoggerHelper.Error($"AGV完成回调 ！任务{aGVOrder.TaskCode}-执行步骤:{aGVOrder.ExecuteSteps};任务结束->等触发下一段任务开始!");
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
                                                LoggerHelper.Error($"AGV完成回调 ！任务{aGVOrder.TaskCode}-执行步骤:{aGVOrder.ExecuteSteps};任务结束->等触发下一段任务开始!");
                                            }
                                            else
                                            {
                                                startPoint = aGVOrder.PositionCodePath[2];
                                                endPoint = aGVOrder.PositionCodePath[3];
                                                ManageOrder.Instance.ChangeAGVOrderInfo(aGVOrder.TaskCode, aGVOrder.ScenarioCode, "10", aGVOrder.CommandTyp, 1);
                                            }
                                            break;
                                        default:
                                            LoggerHelper.Error($"AGV完成回调 ！任务{aGVOrder.TaskCode}-执行步骤:{aGVOrder.ExecuteSteps};已完成任务/未知执行步骤，不处理!");
                                            return;
                                    }
                                    if (!string.IsNullOrEmpty(endPoint))
                                    {
                                        //修改货架位置与状态
                                        ManageStorage.Instance.ChangeCarrierInfo(ShelfCode, endPoint, entity.podDir, null, null, ShelfState);
                                        LoggerHelper.Info($"AGV完成回调 修改->货架{ShelfCode}-货架状态{ShelfState}-当前位置{endPoint}！Next->处理点位信息。");
                                        //修改终点点位锁定状态
                                        ManageStorage.Instance.ChangeCoordinateInfo(endPoint, aGVOrder.ScenarioCode, null, 4, false);
                                        LoggerHelper.Info($"AGV完成回调 修改->点位{endPoint}-锁定！Next->外部程序流程。");
                                    }//货架-点位校准
                                    aGVOrder.PodDir = ((aGVOrder.PodDir != entity.podDir) && entity.podDir.Contains("0")) ? entity.podDir : aGVOrder.PodDir;//货架-方向校准
                                    //任务到达需要回复外部程序
                                    res = AGVCallbackService.Instance.AGVArriveCallOtherSystem(aGVOrder, endPoint, ShelfCode);
                                    //原料上线，涉及电梯随梯，在第一段任务结束后，自动发送第二段任务


                                }
                                catch (Exception ex)
                                {
                                    LoggerHelper.Error($"AGV完成回调 发生异常！-AGV任务:{aGVOrder.TaskCode}-异常：{ex.Message}！");
                                }
                                break;
                            case "cancel"://TODO:20241016
                            case "CANCEL"://TODO:20241016
                                break;
                            default: break;
                        }
                        res = "成功";
                    }

                });
                LoggerHelper.Info($"AGV回调函数 接口返回信息:code = {JsonConvert.SerializeObject(new { code = res.Contains("成功") ? 0 : 1, reqCode = entity.reqCode, message = res })}！");
                return Json(new { code = res.Contains("成功") ? 0 : 1, reqCode = entity.reqCode, message = res }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"AGV回调函数 请求内容处理异常{ex.Message};内容为{data.ToString()};");
                return Json(new { code = 500, reqCode = "", message = "" }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion
    }
}