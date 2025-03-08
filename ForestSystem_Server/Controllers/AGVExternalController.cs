using ForestSystem_Server.Dao;
using ForestSystem_Server.Entities;
using ForestSystem_Server.Helper;
using ForestSystem_Server.Service;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace ForestSystem_Server.Controllers
{
    [Route("[controller]/[action]")]
    public class AGVExternalController : Controller
    {
        /// <summary>
        /// 外部请求AGV任务 API
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task<JsonResult> ReceiveCommands()
        {
            string res = "";
            try
            {
                var stream = new System.IO.StreamReader(Request.InputStream);
                var data = stream.ReadToEnd();
                LoggerHelper.Info($"外部请求AGV任务 API接口接收数据:{data}！");
                //1.解析数据
                if (string.IsNullOrEmpty(data))
                {
                    return Json(new { code = 1, Flag = false, Message = $"请求内容不合法-{data}" }, JsonRequestBehavior.AllowGet);
                }
                AGVExternalEntity entity = JsonConvert.DeserializeObject<AGVExternalEntity>(data);
                if (entity == null)
                {
                    LoggerHelper.Warn($"）请求内容格式不正确，内容为{data.ToString()}");
                    return Json(new { code = 1, Flag = false, Message = $"请求内容格式不正确，为{data}" }, JsonRequestBehavior.AllowGet);
                }
                await Task.Run(() =>
                {
                    try
                    {
                        switch (entity.TaskType)
                        {
                            case TaskType.AGVBinInit://初始化货架
                                if (entity.CommandType == CommandType.AGVCarryIn)
                                {
                                    res = AGVExternalService.Instance.LCMInitShelves(entity.TaskId, entity.TaskType, entity.CommandType, entity.WorkStation, entity.Plant, entity.Data, entity.UserId);
                                }
                                else if (entity.CommandType == CommandType.CANCEL)
                                {
                                    res = AGVExternalService.Instance.ExternalOrders_Cancel(entity.TaskId, entity.TaskType, entity.CommandType, entity.WorkStation, entity.Plant, entity.Data, entity.UserId);
                                }
                                else
                                {
                                    res = $"CommandType指令不正确，任务类型{entity.TaskType}-不存在指令{entity.CommandType}";
                                }
                                break;
                            case TaskType.AGVBinDeInit://货架删除
                                res = AGVExternalService.Instance.LCMDelShelve(entity.TaskId, entity.WorkStation, entity.Plant, entity.Data, entity.UserId);
                                break;
                            case TaskType.AGV_MOStoreIn://工单入库
                                if (entity.CommandType == CommandType.AGVCarryIn)
                                {
                                    res = AGVExternalService.Instance.LCMInCarry(entity.TaskId, entity.TaskType, entity.CommandType, entity.WorkStation, entity.Plant, entity.Data, entity.UserId);
                                }
                                else if (entity.CommandType == CommandType.CANCEL)
                                {
                                    res = AGVExternalService.Instance.ExternalOrders_Cancel(entity.TaskId, entity.TaskType, entity.CommandType, entity.WorkStation, entity.Plant, entity.Data, entity.UserId);
                                }
                                else
                                {
                                    res = $"CommandType指令不正确，任务类型{entity.TaskType}-不存在指令{entity.CommandType}";
                                }
                                break;
                            case TaskType.AGVTicketGR://出库搬运
                            case TaskType.AGVTicketGI:
                            case TaskType.AGVTicketTransfer:
                            case TaskType.AGV_DN_ShipOut:
                            case TaskType.AGV_DN_PGIReverse:
                            case TaskType.AGV_MOGI:
                            case TaskType.AGVCycleCount:
                                if (entity.CommandType == CommandType.AGVCarryOut)
                                {
                                    res = AGVExternalService.Instance.LCMOutCarry(entity.TaskId, entity.TaskType, entity.CommandType, entity.WorkStation, entity.Plant, entity.Data, entity.UserId);
                                }
                                else if (entity.CommandType == CommandType.AGVRevolve)
                                {
                                    res = AGVExternalService.Instance.LCMContinueTask_Revolve(entity.TaskId, entity.TaskType, entity.CommandType, entity.WorkStation, entity.Plant, entity.Data, entity.UserId);
                                }
                                else if (entity.CommandType == CommandType.AGVBack)
                                {
                                    res = AGVExternalService.Instance.LCMContinueTask_Back(entity.TaskId, entity.TaskType, entity.CommandType, entity.WorkStation, entity.Plant, entity.Data, entity.UserId);
                                }
                                else if (entity.CommandType == CommandType.CANCEL)
                                {
                                    res = AGVExternalService.Instance.ExternalOrders_Cancel(entity.TaskId, entity.TaskType, entity.CommandType, entity.WorkStation, entity.Plant, entity.Data, entity.UserId);
                                }
                                else
                                {
                                    res = $"CommandType指令不正确，任务类型{entity.TaskType}-不存在指令{entity.CommandType}";
                                }
                                break;
                            case TaskType.AGVBinToBinTransfer://理货
                                if (entity.CommandType == CommandType.AGVCarryOut)
                                {
                                    res = AGVExternalService.Instance.LCMTally(entity.TaskId, entity.TaskType, entity.CommandType, entity.WorkStation, entity.Plant, entity.Data, entity.UserId);
                                }
                                else if (entity.CommandType == CommandType.AGVBack)
                                {
                                    res = AGVExternalService.Instance.LCMTally_Back(entity.TaskId, entity.TaskType, entity.CommandType, entity.WorkStation, entity.Plant, entity.Data, entity.UserId);
                                }
                                else if (entity.CommandType == CommandType.CANCEL)
                                {
                                    res = AGVExternalService.Instance.ExternalOrders_Cancel(entity.TaskId, entity.TaskType, entity.CommandType, entity.WorkStation, entity.Plant, entity.Data, entity.UserId);
                                }
                                else
                                {
                                    res = $"CommandType指令不正确，任务类型{entity.TaskType}-不存在指令{entity.CommandType}";
                                }
                                break;
                            case TaskType.AGVPreparationOnline://备料上线
                                res = AGVExternalService.Instance.PreparationOnline(entity.TaskId, entity.TaskType, entity.CommandType, entity.WorkStation, entity.Data, entity.UserId);
                                break;
                            default: res = $"TaskType指令不正确，未定义{entity.TaskType}"; break;
                        }
                    }
                    catch (Exception ex1)
                    {
                        LoggerHelper.Error($"外部请求AGV任务 判断流程异常:{ex1.Message}！入参：entity.TaskType={entity.TaskType},entity.CommandType={entity.CommandType}");
                        res = $"{ex1.Message}！入参：TaskType={entity.TaskType},CommandType={entity.CommandType}";
                    }
                });
                LoggerHelper.Info($"外部请求AGV任务 API接口返回数据:code = {JsonConvert.SerializeObject(new { code = res.Contains("成功") ? 0 : 1, Flag = res.Contains("成功") ? true : false, message = res })}！");
                return Json(new { code = res.Contains("成功") ? 0 : 1, Flag = res.Contains("成功") ? true : false, message = res }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"外部请求AGV任务 API接口数据处理异常:{ex.Message}！");
                return Json(new { code = 500, Flag = false, message = "接口处理发生异常" }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// LCM货架旋转√  SFCS
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task<JsonResult> LCMShelfRevolve()
        {
            string res = "";
            try
            {
                var stream = new System.IO.StreamReader(Request.InputStream);
                var data = stream.ReadToEnd();
                //1.解析数据
                if (string.IsNullOrEmpty(data))
                {
                    return Json(new { code = 101, message = $"输入字串不合法{data}" }, JsonRequestBehavior.AllowGet);
                }
                LCMShelfRevolveEntity entity = JsonConvert.DeserializeObject<LCMShelfRevolveEntity>(data);
                if (entity == null)
                {
                    LoggerHelper.Warn($"LCM货架旋转 请求内容格式不正确，内容为{data}");
                    return Json(new { code = 101, message = $"请求内容格式不正确，为{data}" }, JsonRequestBehavior.AllowGet);
                }
                LoggerHelper.Info($"接收到-旋转货架-数据！{data}");
                await Task<string>.Run(() =>
                {
                    TaskType taskType = TaskType.AGVSFCSRevolve;
                    res = AGVExternalService.Instance.LCMShelfRevolve(entity.reqCode, taskType, entity.data.podCode, entity.data.wlCode, entity.data.plantCode, "SFCS");
                });
                return Json(new { code = res.Contains("成功") ? 0 : 1, message = res }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"LCM货架旋转 API接口数据处理异常:{ex.Message}！");
                return Json(new { code = 500, dateTime = DateTime.Now.ToString(), message = "接口数据处理异常" }, JsonRequestBehavior.AllowGet);
            }
        }



    }
}