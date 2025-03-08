using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Hubs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ForestSystem_Server
{
    [HubName("chatHub")]
    public class ChatHub : Hub
    {
        [HubMethodName("sendMessage")]//客户端调用，首字母要小写
        public void SendMessage(string message)
        {
            //Clients.All.SendAsync("ReceiveMessage", message);

            //因为在后台调用，所以要这样写，否则会出错，提示Using a Hub instance not created by the HubPipeline is unsupported
            var hubContext = GlobalHost.ConnectionManager.GetHubContext<ChatHub>();
            hubContext.Clients.All.getMsg(message);
            //hubContext.Clients.All.getMsg("发送消息：" + message + " time:" + DateTime.Now.ToString("yyMMddHHmmssf")); //用户调用客户端的函数 
        }

    }
}