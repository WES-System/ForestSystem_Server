using Fleck;
using ForestSystem_Server.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace ForestSystem_Server.Helper
{
    public class WsServerHelper
    {
        IDictionary<int,IWebSocketConnection> dic_Sockets = new Dictionary<int,IWebSocketConnection>();
        IDictionary<int, string> dicSockets = new Dictionary<int, string>();
        public void SendMessageToClient(int id, string cmd, object data) 
        {
            IWebSocketConnection webSocketConnection = GetUserSocketInstance(id);
            if (webSocketConnection != null)
            {
                if (webSocketConnection.IsAvailable)
                {
                    Dictionary<string, object> body = new Dictionary<string, object>();
                    body.Add("progId", id);
                    body.Add("command", cmd);
                    body.Add("data", data);
                    string massage = JsonConvert.SerializeObject(body);
                    webSocketConnection.Send(massage);
                }
            }
        }
        /// <summary>
        /// 获取用户实例
        /// </summary>
        /// <param name="id">内部定义程序ID</param>
        public IWebSocketConnection GetUserSocketInstance(int id)
        {
            if (dic_Sockets.ContainsKey(id))
                return dic_Sockets[id];
            else
                return null;
        }
        public void StartServer(int port) 
        {
            var server = new WebSocketServer("ws://0.0.0.0:" + port);
            //出错后进行重启
            server.RestartAfterListenError = true;

            //开始监听
            server.Start(socket =>
            {
                //连接建立事件
                socket.OnOpen = () =>
                {
                    LoggerHelper.Info($"接收到消息: {socket.ConnectionInfo.ClientIpAddress}:{socket.ConnectionInfo.ClientPort} 连接!");
               
                };

                //连接关闭事件
                socket.OnClose = () =>
                {
                    LoggerHelper.Info($"接收到消息: {socket.ConnectionInfo.ClientIpAddress}:{socket.ConnectionInfo.ClientPort} 关闭!");
               
                };

                //接受客户端消息事件
                socket.OnMessage = message =>
                {
                    //LoggerHelper.Info($"接收到客户端消息:{message}");
                    MessageEntity messages = JsonConvert.DeserializeObject<MessageEntity>(message);
                    if (messages.command == WsCmdName.WsCmdInitConnect)//客户端主动连接 初始化操作
                    {
                        if (dic_Sockets.ContainsKey(messages.progId)) 
                        {
                            dic_Sockets.Remove(messages.progId);
                            System.Threading.Thread.Sleep(10);
                        }
                        dic_Sockets.Add(messages.progId, socket);
                        OnClientConnected(messages.progId, messages.data);
                    }
                    else if (messages.command == WsCmdName.WsCmdDisConnect)//客户端主动关闭连接
                    {
                        dic_Sockets.Remove(messages.progId);
                        OnClientDisconnected(messages.progId);
                    }
                    else
                    {
                        OnMessageRecv(messages.progId, messages.command, messages.data);
                    }
                };
            });
        }
        protected virtual void OnClientConnected(int id, object data) { }
        protected virtual void OnClientDisconnected(int id) { }
        protected virtual void OnMessageRecv(int id, string cmd, object data) { }
    }
}
