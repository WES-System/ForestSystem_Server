using ForestSystem_Server.Entities;
using ForestSystem_Server.Helper;
using ForestSystem_Server.Dao;
using Newtonsoft.Json;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForestSystem_Server.Service
{
    /// <summary>
    /// 主从通信
    /// </summary>
    public partial class MessageService : WsServerHelper
    {
        /// <summary>
        /// Client连接成功
        /// </summary>
        /// <param name="id"></param>
        /// <param name="data">场景</param>
        protected override void OnClientConnected(int id, object data)
        {
            try
            {
                string Scenario = data.ToString();
                LoggerHelper.Info($"客户端{id}连接成功-{Scenario} 场景，准备客户端初始化数据！");
                InitInfoEntity infos = new InitInfoEntity();
                infos.UsersInfo = ManageUsers.Instance.SelectUsersInfo();
                infos.AreasInfo = ManageStorage.Instance.SelectAreaInfo(null, null, Scenario);
                infos.CoordinatesInfo = ManageStorage.Instance.SelectCoordinatesInfo(null,Scenario, null);
                infos.CarriersInfo = ManageStorage.Instance.SelectCarrierInfo(null, Scenario, null, null, null, null, null, 0);
                infos.AGVTemplatInfo = ManageAGV.Instance.SelectAGVTemplatInfo(null, Scenario, null, null, null,null, null, null, null, null);
                InitClientRes(id, infos);
            }
            catch (Exception ex)
            {
                LoggerHelper.Warn(string.Format("从进程连接处理 异常，{0}", ex.Message));
            }
        }
        /// <summary>
        /// Client连接断开
        /// </summary>
        /// <param name="id"></param>
        protected override void OnClientDisconnected(int id)
        {
            try
            {
                //ProgramAliveStatusHandler?.Invoke(id, 0);
                LoggerHelper.Info($"客户端{id}主动退出！");
            }
            catch (Exception ex)
            {
                LoggerHelper.Warn(string.Format("从进程断开连接处理异常，{0}", ex.Message));
            }
        }
        /// <summary>
        /// 主从交互信息处理
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cmd"></param>
        /// <param name="data"></param>
        protected override void OnMessageRecv(int id, string cmd, object data)
        {
            switch (cmd)
            {
                case WsCmdName.WsCmdCarCalling:
                    OnCarCalling(id, data);
                    break;
                default:
                    break;
            }
        }
        private async void OnCarCalling(int procId, object data)
        {
            await Task.Run(() =>
            {
                try
                {
                    //CarCallingEntity entity = JsonConvert.DeserializeObject<CarCallingEntity>(data.ToString());
                    //CarCallingHandler?.Invoke(entity);
                }
                catch (Exception ex)
                {
                    LoggerHelper.Error(string.Format("叫车请求 处理异常，procId={0}, {1}", procId, ex.Message));
                }
            });
        }

    }
}
