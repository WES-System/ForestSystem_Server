using ForestSystem_Server.Dao;
using ForestSystem_Server.Entities;
using ForestSystem_Server.Helper;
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
        public static MessageService Instance = new MessageService();
        private ConcurrentDictionary<int, ClientAdapter> ClientList = new ConcurrentDictionary<int, ClientAdapter>();

        public void Init(int port)
        {
            //Shelevs shelevs1 = new Shelevs { ShelfCode="111", ShelfDir = "111" };
            //Shelevs shelevs2 = new Shelevs { ShelfCode = "111", ShelfDir = "111" };
            //List<Shelevs> shelevs = new List<Shelevs>();
            //shelevs.Add(shelevs1);
            //shelevs.Add(shelevs2);
            //string data = JsonConvert.SerializeObject(new LCMMoveEntity { TaskID="111", Shelevs= shelevs });
            StartServer(port);
        }
        /// <summary>
        /// 向客户端发送初始化数据
        /// </summary>
        /// <param name="storageCodes"></param>
        public void InitClientRes(int programId, InitInfoEntity initInfo )
        {
            Dictionary<string, object> body = new Dictionary<string, object>();
            //信息
            string data = JsonConvert.SerializeObject(initInfo);
            //发送
            SendMessageToClient(programId, WsCmdName.WsCmdInitConnect, data);
        }

    }
}
