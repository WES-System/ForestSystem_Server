using Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using log4net;

namespace DAL
{
    public class HttpClientAsync
    {
        public async Task<string> SendAsync(string url, string json)
        {
            try
            {
                //url = "https://localhost:44382/User/SignIn?username='admin'&password='123456'";

                string res = Client(url, json).Result;
                return res;
            }
            catch (Exception ex)
            {
                int maxRetries = 4;
                string rr = "发送API失败：" + ex.Message;
                for (int i = 0; i < maxRetries; i++)
                {
                    try
                    {
                        //new ExceptionDal().Insert(new exceptionrecord { excmessage = "访问的url为", stacktrace = url, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                        //new ExceptionDal().Insert(new exceptionrecord { excmessage = "传输的数据为", stacktrace = json, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });

                        //new ExceptionDal().Insert(new exceptionrecord { excmessage = "发送API失败，即将重发：" + ex.Message, stacktrace = ex.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                        LogManager.GetLogger("Forest").Info($"发送API失败，即将重发：{ex.Message}");
                        rr = Client(url, json).Result;
                        break;
                    }
                    catch (WebException ee)
                    {
                        if (i < maxRetries - 1) // 如果还有剩余尝试次数
                        {
                            // 实现指数退避重试策略或其他重试策略
                            Thread.Sleep(1000 * (int)Math.Pow(2, i));
                        }
                        else
                        {
                            // 最后一次尝试失败，抛出异常或执行错误处理
                            //new ExceptionDal().Insert(new exceptionrecord { excmessage = "HTTP访问失败: " + ee.Message, stacktrace = ee.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                            LogManager.GetLogger("Forest").Info($"HTTP访问失败：{ee.Message}");
                        }
                        continue;
                    }
                }
                return rr;
            }
        }
        private async Task<string> Client(string url, string json)
        {
            var httpClient = new System.Net.Http.HttpClient();

            using (var request = new HttpRequestMessage())
            {
                // 设置请求方法（GET, POST等）
                request.Method = HttpMethod.Post; // 或者替换为你想要的方法
                                                  // 设置URL
                request.RequestUri = new Uri(url);
                // 添加新的头部，指定名称和值
                // request.Headers.Add("Relay-Auth", "UName=" + FinanceEdition + AccountSuffix + ",UPwd=" + Password);
                // 设置Content-Type，虽然这里通常是GET请求不需要Content，但如果你有POST或其他需要携带JSON数据的情况，可以这么写：
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
                // 使用HttpClient发送请求
                httpClient.Timeout = TimeSpan.FromSeconds(10);
                var response = httpClient.SendAsync(request).Result;

                if (!response.IsSuccessStatusCode)
                {
                    // new ExceptionDal().Insert(new exceptionrecord { excmessage = $"发送API异常，状态码：{response.StatusCode}", stacktrace = $"HTTP响应是否成功{response.IsSuccessStatusCode}", thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                    LogManager.GetLogger("Forest").Info($"发送API异常，状态码：{response.StatusCode}");
                    LogManager.GetLogger("Forest").Info($"HTTP响应是否成功{response.IsSuccessStatusCode}");
                }
                else
                {
                    using (var responseStream = response.Content.ReadAsStreamAsync().Result)
                    {
                        using (var sReader = new StreamReader(responseStream))
                        {
                            string res = sReader.ReadToEndAsync().Result;
                            //new ExceptionDal().Insert(new exceptionrecord { excmessage = $"HTTP返回值", stacktrace = res, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                            LogManager.GetLogger("Forest").Info($"HTTP返回值：{res}");
                            return res;
                        }
                    }
                }
                return null;

            }
        }
    }
}
