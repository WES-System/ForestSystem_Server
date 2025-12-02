using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using System.Threading;
using System.Threading.Tasks;
using Model;

namespace BLL
{
    public class CustomBackgroundService : IHostedService
    {
        private Timer _timer;
        //private static PeriodicTimer _timer1;
        public Task StartAsync(CancellationToken cancellationToken)
        {
            //_timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromSeconds(3));

            // 初始化异步Timer
            _timer = new Timer(async state =>
            {
                try
                {
                    await DoWork(); // 必须异步方法
                }
                catch (Exception ex)
                {
                    //Logger.Error(ex);
                }
            }, null, TimeSpan.Zero, TimeSpan.FromSeconds(3));

            return Task.CompletedTask;
        }

        private async Task DoWork()
        {
            // 后台任务逻辑（例如数据库清理、消息处理）
            string functions = string.Empty;

            try
            {
                //await RegularTimeBll.Instance.IsAutoPackingTask_New();
                if (!string.IsNullOrEmpty(functions)) functions += ",";
                functions += "IsAutoPackingTask_New";
            }
            catch (Exception e) { }
            try
            {
                //await RegularTimeBll.Instance.TimeoutCloseBox();
                if (!string.IsNullOrEmpty(functions)) functions += ",";
                functions += "TimeoutCloseBox";
            }
            catch (Exception e) { }

            await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "定时器执行日志", operating = "定时器执行日志", operationlog = $"定时执行Func:{functions}", result = "成功", operatingtime = DateTime.UtcNow });
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _timer?.Dispose();
            return Task.CompletedTask;
        }
    }

}
