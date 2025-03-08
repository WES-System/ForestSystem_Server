using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Sockets;
using ForestSystem_Server.Helper;

namespace ForestSystem_Server.Dao
{
    /// <summary>
    /// 从进程对象
    /// </summary>
    public class ClientAdapter
    {
        public delegate void ClientHbTimeoutDelegate(int id);
        public event ClientHbTimeoutDelegate ClientHbTimeoutHandler;

        public int ProgramId { get; set; }
        /// <summary>
        /// 超时时间
        /// </summary>
        public int Timeout { get; set; }
        private DateTime lastTick;
        /// <summary>
        /// 是否超时标志
        /// </summary>
        private bool bTriggered = false;
        private System.Threading.Timer timer;

        public void Start(int id)
        {
            ProgramId = id;
            UpdateTick();
            timer = new System.Threading.Timer(OnHeartbeatMonitor, "", 1000, 2000);
        }

        public void Stop()
        {
            try
            {
                timer.Dispose();
            }
            catch (Exception) { }
        }

        public void UpdateTick()
        {
            lastTick = DateTime.Now;
            bTriggered = false;
        }
        //判断是否超时
        private void OnHeartbeatMonitor(object state)
        {
            try
            {
                if (IsTimeout(lastTick, DateTime.Now, Timeout))
                {
                    if (!bTriggered)
                    {
                        bTriggered = true;
                        ClientHbTimeoutHandler?.Invoke(ProgramId);
                    }
                }
            }
            catch (Exception) { }
        }
        public bool IsTimeout(DateTime last, DateTime now,int Timeout) 
        {
            if (DateTime.Compare(last.AddMilliseconds(Timeout), now) < 0)
            {
                LoggerHelper.Warn($"子进程心跳超时,最后心跳包时间{last.AddMilliseconds(Timeout)}。");
                return true;//超时
            }
            else 
            {
                return false;//未超时
            }

        }
    }
}
