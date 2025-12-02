using DAL;
using Model;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    /// <summary>
    /// RCS交互模块
    /// </summary>
    public class RCSBll
    {
        public static ConcurrentDictionary<string, AGVResEntity> ReqCodeList = new ConcurrentDictionary<string, AGVResEntity>();

        ////抛出处理
        //public delegate void GenAgvSchedulingDelegate(string str);
        ////控制层添加事件
        //public event GenAgvSchedulingDelegate GenAgvSchedulingHandler;

        /// <summary>
        /// 创建任务
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        public async Task<AGVResEntity> CreateTask(AGVRequestEntity request)
        {
            try
            {
                AGVResEntity resData = await new RCSDal().GenAgvSchedulingTask(request);
                return resData;
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                throw;
            }
        }
        /// <summary>
        /// 继续任务
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        public async Task<string> ContinueTask(AGVRequestEntity request)
        {
            try
            {
                AGVResEntity resData = await new RCSDal().ContinueTask(request);
                return (resData.Code == "0" ? "请求编号：" + resData.reqCode + "继续任务成功" : "请求编号：" + resData.reqCode + "的结果为：" + resData.message);
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                return "请求编号：" + request.reqCode + "继续任务出现异常：" + e.Message;
            }
        }
        /// <summary>
        /// 取消任务
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        public async Task<string> CancelTask(AGVRequestEntity request)
        {
            try
            {
                AGVResEntity resData = await new RCSDal().CancelTask(request);
                return (resData.Code == "0" ? "请求编号：" + resData.reqCode + "取消任务成功" : "请求编号：" + resData.reqCode + "的结果为：" + resData.message);
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                return "请求编号：" + request.reqCode + "取消任务出现异常：" + e.Message;
            }
        }
        /// <summary>
        /// 任务优先级设置
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        public async Task<string> SetTaskPriority(AGVRequestEntity request)
        {
            try
            {
                AGVResEntity resData = await new RCSDal().SetTaskPriority(request);
                return (resData.Code == "0" ? "请求编号：" + resData.reqCode + "任务优先级设置成功" : "请求编号：" + resData.reqCode + "的结果为：" + resData.message);
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                return "请求编号：" + request.reqCode + "任务优先级设置出现异常：" + e.Message;
            }
        }
        /// <summary>
        /// 货架与位置绑定、解绑
        /// </summary>
        /// <param name="request">请求参数</param>
        public async Task<string> BindPodAndBerth(AGVRequestEntity request)
        {
            try
            {
                AGVResEntity resData = await new RCSDal().BindPodAndBerth(request);
                return (resData.Code == "0" ? "请求编号：" + resData.reqCode + "货架与位置设置成功" : "请求编号：" + resData.reqCode + "的结果为：" + resData.message);
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                return "请求编号：" + request.reqCode + "货架与位置设置出现异常：" + e.Message;
            }
        }
        /// <summary>
        /// 货架与物料绑定、解绑
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        public async Task<string> BindPodAndMat(AGVRequestEntity request)
        {
            try
            {
                AGVResEntity resData = await new RCSDal().BindPodAndMat(request);
                return (resData.Code == "0" ? "请求编号：" + resData.reqCode + "货架与物料设置成功" : "请求编号：" + resData.reqCode + "的结果为：" + resData.message);
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                return "请求编号：" + request.reqCode + "货架与物料设置出现异常：" + e.Message;
            }
        }
        /// <summary>
        /// 位置禁用与启用
        /// </summary>
        /// <param name="request">请求参数</param>
        public async Task<string> LockPosition(AGVRequestEntity request)
        {
            try
            {
                AGVResEntity resData = await new RCSDal().LockPosition(request);
                return (resData.Code == "0" ? "请求编号：" + resData.reqCode + "位置禁用/启用设置成功" : "请求编号：" + resData.reqCode + "的结果为：" + resData.message);
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                return "请求编号：" + request.reqCode + "位置禁用/启用设置出现异常：" + e.Message;
            }
        }
        /// <summary>
        /// 地图位置信息同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MapInfo> SyncMapData(AGVRequestEntity request)
        {
            try
            {
                MapInfo resData = await new RCSDal().SyncMapDatas(request);
                return resData;
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                throw e;
            }
        }
        /// <summary>
        /// 查询货架储位与物料批次关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PodBerthAndMatInfo> QueryPodBerthAndMat(AGVRequestEntity request)
        {
            try
            {
                PodBerthAndMatInfo resData = await new RCSDal().QueryPodBerthAndMat(request);
                return resData;
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                throw e;
            }
        }
        /// <summary>
        /// 仓位禁用与启用
        /// </summary>
        /// <param name="request"></param>
        public async Task<string> BlockStgBin(AGVRequestEntity request)
        {
            try
            {
                AGVResEntity resData = await new RCSDal().BlockStgBin(request);
                return (resData.Code == "0" ? "请求编号：" + resData.reqCode + "仓位禁用/启用设置成功" : "请求编号：" + resData.reqCode + "的结果为：" + resData.message);
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                return "请求编号：" + request.reqCode + "仓位禁用/启用设置出现异常：" + e.Message;
            }
        }
        /// <summary>
        /// 容器与仓位绑定与解绑
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<string> BindCtnrAndBin(AGVRequestEntity request)
        {
            try
            {
                AGVResEntity resData = await new RCSDal().BindCtnrAndBin(request);
                return (resData.Code == "0" ? "请求编号：" + resData.reqCode + "容器与仓位绑定/解绑设置成功" : "请求编号：" + resData.reqCode + "的结果为：" + resData.message);
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                return "请求编号：" + request.reqCode + "容器与仓位绑定/解绑设置出现异常：" + e.Message;
            }
        }
        /// <summary>
        /// 查询任务状态
        /// </summary>
        /// <param name="request"></param>
        public async Task<TaskInfo> QueryTaskStatus(AGVRequestEntity request)
        {
            try
            {
                TaskInfo resData = await new RCSDal().QueryTaskStatus(request);
                return resData;
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                throw e;
            }
        }
        /// <summary>
        /// 查询AGV状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<AGVInfo1> QueryAgvStatus(AGVRequestEntity request)
        {
            try
            {
                AGVInfo1 resData = await new RCSDal().QueryAgvStatus(request);
                return resData;
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                throw e;
            }
        }
        public async Task<AGVInfo1> GetAgvStatus(AGVRequestEntity request)
        {
            try
            {
                AGVInfo1 resData = await new RCSDal().GetAgvStatus(request);
                return resData;
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                throw e;
            }
        }
        public async Task<AGVInfo1> FindAllAgvStatus(AGVRequestEntity request)
        {
            try
            {
                AGVInfo1 resData = await new RCSDal().FindAllAgvStatus(request);
                return resData;
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                throw e;
            }
        }
        /// <summary>
        /// 停止 AGV
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<string> StopRobot(AGVRequestEntity request)
        {
            try
            {
                AGVResEntity resData = await new RCSDal().StopRobot(request);
                return (resData.Code == "0" ? "请求编号：" + resData.reqCode + "停止 AGV成功" : "请求编号：" + resData.reqCode + "的结果为：" + resData.message);
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                return "请求编号：" + request.reqCode + "停止 AGV出现异常：" + e.Message;
            }
        }
        /// <summary>
        /// 恢复AGV
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<string> ResumeRobot(AGVRequestEntity request)
        {
            try
            {
                AGVResEntity resData = await new RCSDal().ResumeRobot(request);
                return (resData.Code == "0" ? "请求编号：" + resData.reqCode + "恢复AGV成功" : "请求编号：" + resData.reqCode + "的结果为：" + resData.message);
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                return "请求编号：" + request.reqCode + "恢复AGV出现异常：" + e.Message;
            }
        }

        /// <summary>
        /// 创建任务
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        public async Task<AGVResEntity> CreateTaskNew(AGVRequestEntity request)
        {
            try
            {
                AGVResEntity resData = await new RCSDal().Submit(request);
                return resData;
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                throw;
            }
        }

        /// <summary>
        /// 继续任务
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        public async Task<AGVResEntity> ContinueTaskNew(AGVRequestEntity request)
        {
            try
            {
                AGVResEntity resData = await new RCSDal().Continue(request);
                return resData;
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                throw;
            }
        }

        /// <summary>
        /// 取消任务
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        public async Task<AGVResEntity> CancelTaskNew(AGVRequestEntity request)
        {
            try
            {
                AGVResEntity resData = await new RCSDal().CancelTaskNew(request);
                return resData;
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                throw;
            }
        }

        /// <summary>
        /// 存储对象与搬运对象绑定
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        public async Task<AGVResEntity> BindStorageHandNew(AGVRequestEntity request)
        {
            try
            {
                AGVResEntity resData = await new RCSDal().BindStorageHandNew(request);
                return resData;
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                throw;
            }
        }

        /// <summary>
        /// 查询机器人状态
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        public async Task<AGVResEntity> QueryRobotNew(AGVRequestEntity request)
        {
            try
            {
                AGVResEntity resData = await new RCSDal().QueryRobotNew(request);
                return resData;
            }
            catch (Exception e)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                throw;
            }
        }
    }
}
