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
using System.Net.Http.Headers;

namespace DAL
{
    public sealed class HttpClientAsync
    {
        // 类加载时立即初始化
        private static readonly HttpClientAsync _instance = new HttpClientAsync();
        private HttpClientAsync() { }
        public static HttpClientAsync Instance => _instance;

        public async Task<string> SendAsync(string url, string json, string token = "", string wimes = "")
        {
            try
            {
                //url = "https://localhost:44382/User/SignIn?username='admin'&password='123456'";
                string res = await Client(url, json, token, wimes);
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
                        LogManager.GetLogger("Forest").Info($"发送API失败，即将重发：{ex.Message}");
                        rr = await Client(url, json, token, wimes);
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
        private async Task<string> Client(string url, string json, string token, string wimes)
        {
            #region 原请求
            //var httpClient = new System.Net.Http.HttpClient();

            //ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            //ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;

            //using (var request = new HttpRequestMessage())
            //{
            //    request.Method = HttpMethod.Post; // 设置请求方法（GET, POST等）或者替换为你想要的方法
            //    request.RequestUri = new Uri(url);// 设置URL
            //    // 添加新的头部，指定名称和值
            //    request.Headers.Remove("Accept");
            //    request.Headers.Add("Accept", "*/*");
            //    request.Headers.Remove("Accept-Encoding");
            //    request.Headers.Add("Accept-Encoding", "gzip, deflate, br");
            //    //request.Headers.Remove("Content-Type");
            //    //request.Headers.Add("Content-Type", "application/json");
            //    //request.Headers.Remove("Content-Length");
            //    //request.Headers.Add("Content-Length", "<calculated when request is sent>");
            //    //request.Headers.Remove("Host");
            //    //request.Headers.Add("Host", "<calculated when request is sent>");
            //    request.Headers.Remove("X-lr-request-id");
            //    request.Headers.Add("X-lr-request-id", "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + GetNonRepeatingRandom());
            //    // 设置Content-Type，虽然这里通常是GET请求不需要Content，但如果你有POST或其他需要携带JSON数据的情况，可以这么写：
            //    request.Content = new StringContent(json, Encoding.UTF8, "application/json");
            //    // 使用HttpClient发送请求
            //    httpClient.Timeout = TimeSpan.FromSeconds(10);
            //    var response = httpClient.SendAsync(request).Result;

            //    if (!response.IsSuccessStatusCode)
            //    {
            //        // new ExceptionDal().Insert(new exceptionrecord { excmessage = $"发送API异常，状态码：{response.StatusCode}", stacktrace = $"HTTP响应是否成功{response.IsSuccessStatusCode}", thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            //        LogManager.GetLogger("Forest").Info($"发送API异常，状态码：{response.StatusCode}");
            //        LogManager.GetLogger("Forest").Info($"HTTP响应是否成功{response.IsSuccessStatusCode}");
            //    }
            //    else
            //    {
            //        using (var responseStream = response.Content.ReadAsStreamAsync().Result)
            //        {
            //            using (var sReader = new StreamReader(responseStream))
            //            {
            //                string res = sReader.ReadToEndAsync().Result;
            //                //new ExceptionDal().Insert(new exceptionrecord { excmessage = $"HTTP返回值", stacktrace = res, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            //                LogManager.GetLogger("Forest").Info($"HTTP返回值：{res}");
            //                return res;
            //            }
            //        }
            //    }
            //    return null;
            //}
            #endregion

            using (var httpClient = new System.Net.Http.HttpClient())
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;

                // 设置固定请求头
                httpClient.DefaultRequestHeaders.Add("X-lr-request-id", "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + GetNonRepeatingRandom());
                httpClient.DefaultRequestHeaders.Add("API-version", "4.0");

                if (!string.IsNullOrEmpty(wimes)) httpClient.DefaultRequestHeaders.Add("wimes", wimes);
                if (!string.IsNullOrEmpty(token)) httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                httpClient.Timeout = TimeSpan.FromSeconds(120);

                // 创建 JSON 内容（自动设置 Content-Type 和计算 Content-Length）
                var jsonContent = new StringContent(json, Encoding.UTF8, "application/json");

                try
                {
                    // 发送 POST 请求
                    var response = await httpClient.PostAsync(url, jsonContent);
                    // 处理响应
                    response.EnsureSuccessStatusCode();
                    var responseBody = await response.Content.ReadAsStringAsync();
                    LogManager.GetLogger("Forest").Info($"HTTP响应内容：{responseBody}");
                    return responseBody;
                }
                catch (HttpRequestException ex)
                {
                    Console.WriteLine($"请求失败：{ex.Source} - {ex.Message}");
                    //throw;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"发生异常：{ex.Message}");
                    //throw;
                }
                return null;
            }
        }

        #region 随机数调用
        private static Random _random = new Random();
        private static int _previous = -1;
        private static readonly object _lock = new object();
        /// <summary>
        /// 生成随机尾数，确保本次和上一次都不相同
        /// </summary>
        /// <returns></returns>
        public static int GetNonRepeatingRandom()
        {
            lock (_lock)
            {
                int current = -1;
                do
                {
                    current = _random.Next(10, 100); // 生成10~99
                } while (current == _previous);      // 若重复则循环

                _previous = current;                 // 更新记录
                return current;
            }
        }
        #endregion
    }
}
