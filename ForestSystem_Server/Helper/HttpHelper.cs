using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ForestSystem_Server.Helper
{
    /// <summary>
    /// HTTP交互基类
    /// </summary>
    public class HttpHelper
    {
        #region Client
        /// <summary>
        /// 通过web api获取数据的方法
        /// </summary>
        /// <param name="url">api的url</param>
        /// <param name="method">请求类型,默认是get</param>
        /// <param name="postData">post请求所携带的数据</param>
        /// <returns></returns>
        public string GetMessageToServer(string url, string method = "Get", string postData = null)
        {
            try
            {
                method = method.ToUpper();
                //设置安全通信协议   服务器有些强制使用tls1.2的安全通信协议,所以至少包含SecurityProtocolType.Tls12   如果沒有SecurityProtocolType.Tls12设置会报错:HttpWebRequest底层连接已关闭:传送时发生意外错误  
                ServicePointManager.SecurityProtocol =
                    SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls |
                    SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                //创建请求实例
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);

                //设置请求类型
                request.Method = method;
                //设置请求消息主体的编码方法
                request.ContentType = "application/json";

                //POST方式處理
                if (method == "POST")
                {
                    //用UTF8字符集对post请求携带的数据进行编码,可防止中文乱码
                    byte[] byteArray = Encoding.UTF8.GetBytes(postData);
                    //指定客户端post请求携带的数据的长度
                    request.ContentLength = byteArray.Length;

                    //创建一个tream,用于写入post请求所携带的数据(该数据写入了请求体)
                    Stream stream = request.GetRequestStream();
                    stream.Write(byteArray, 0, byteArray.Length);
                    stream.Close();
                }

                //获取请求的响应实例
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                //获取读取流实体,用来以UTF8字符集读取响应流中的数据
                StreamReader myStreamReader = new StreamReader(response.GetResponseStream(), Encoding.UTF8);
                //进行数据读取
                string retString = myStreamReader.ReadToEnd();
                myStreamReader.Close();
                return retString;
            }
            catch (Exception ex)
            {
                return "{\"code\":\"0\",\"message\":\"" + ex.Message + "\"}";
            }
        }
        /// <summary>
        /// 向服务器发送 POST
        /// </summary>
        /// <param name="url">地址</param>
        /// <param name="time">返回超时 时间</param>
        /// <param name="body">发送数据</param>
        /// <returns></returns>
        public string SendMessageToWMS(string url, int time, string api_version, string body)
        {
            try
            {
                byte[] data = System.Text.Encoding.UTF8.GetBytes(body);
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, errors) => true;

                HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(url);
                webRequest.Proxy = null;
                webRequest.Method = "POST";
                webRequest.Accept = "text/html,application/xhtml+xml,*/*";
                webRequest.ContentType = "application/json";
                webRequest.ContentLength = data.Length;
                webRequest.Timeout = time;
                webRequest.Headers.Add("api-version", api_version);

                //将创建Stream流对象的过程写在Using当中，会自动的帮助我们释放占用的资源
                using (Stream wStream = webRequest.GetRequestStream())
                {
                    wStream.Write(data, 0, data.Length);
                }
                //获取响应
                HttpWebResponse webResponse = (HttpWebResponse)webRequest.GetResponse();
                using (Stream responseStream = webResponse.GetResponseStream())
                {
                    using (StreamReader sReader = new StreamReader(responseStream))
                    {
                        return sReader.ReadToEnd();
                    }
                }
            }
            catch (Exception ex)
            {
                LoggerHelper.Error("SendMessageToWMS 异常" + ex.Message);
                return "";
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string SendMessageToWMS()
        {
            ServicePointManager.Expect100Continue = true;
            // 强制使用 TLS 1.2
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            // 创建 HttpClient 实例
            using (HttpClient client = new HttpClient())
            {
                // 忽略证书错误（仅用于测试）
                ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;

                try
                {
                    // 发送请求
                    var response = client.GetAsync("https://example.com").Result;
                    Console.WriteLine($"状态码: {response.StatusCode}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"请求失败: {ex.Message}");
                }
            }
            return "";
        }

        public void eq()
        {


        }
        /// <summary>
        /// 向RCS发送 POST
        /// </summary>
        /// <param name="url">地址</param>
        /// <param name="time">返回超时 时间</param>
        /// <param name="body">发送数据</param>
        /// <returns></returns>
        public string SendMessageToRCS2000(string url, int time, string body)
        {
            try
            {
                byte[] data = System.Text.Encoding.UTF8.GetBytes(body);
                HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(url);
                webRequest.Proxy = null;
                webRequest.Method = "POST";
                webRequest.Accept = "text/html,application/xhtml+xml,*/*";
                webRequest.ContentType = "application/json";
                webRequest.ContentLength = data.Length;
                webRequest.Timeout = time;

                //将创建Stream流对象的过程写在Using当中，会自动的帮助我们释放占用的资源
                using (Stream wStream = webRequest.GetRequestStream())
                {
                    wStream.Write(data, 0, data.Length);
                }
                //获取响应
                HttpWebResponse webResponse = (HttpWebResponse)webRequest.GetResponse();
                using (Stream responseStream = webResponse.GetResponseStream())
                {
                    using (StreamReader sReader = new StreamReader(responseStream))
                    {
                        return sReader.ReadToEnd();
                    }
                }
            }
            catch (Exception ex)
            {
                LoggerHelper.Error("SendMessageToRCS2000 异常" + ex.Message);
                return "";
            }
        }
        #endregion 

        #region Server
        private System.Net.HttpListener _listener = null;
        public bool startSta = false;
        public delegate void AGVCallBalkDelegate(object data);
        public event AGVCallBalkDelegate AGVCallBalkHandler;
        public void RCS2000ServerStart(string url)
        {
            Stop();
            List<string> httpPrefixes = new List<string>();
            httpPrefixes.Add(url + "/xxx/agv/agvCallbackService/agvCallbalk");
            new Thread(new ThreadStart(delegate
            {
                _listener = new HttpListener();
                while (true)
                {
                    try
                    {
                        _listener.AuthenticationSchemes = AuthenticationSchemes.Anonymous;
                        //_listener.Prefixes.Add(httpPrefixes0);
                        if (httpPrefixes != null)
                        {
                            foreach (string url1 in httpPrefixes)
                            {
                                _listener.Prefixes.Add(url1);
                            }
                        }
                        _listener.Start();
                    }
                    catch
                    {
                        startSta = false;
                        break;
                    }
                    int minThreadNum;
                    int portThreadNum;
                    int maxThreadNum;
                    ThreadPool.GetMaxThreads(out maxThreadNum, out portThreadNum);
                    ThreadPool.GetMinThreads(out minThreadNum, out portThreadNum);
                    try
                    {
                        while (true)
                        {
                            startSta = true;
                            //等待请求连接
                            //没有请求则GetContext 处于阻塞状态
                            HttpListenerContext ctx = _listener.GetContext();
                            ThreadPool.QueueUserWorkItem(new WaitCallback(TaskProc), ctx);
                        }
                    }
                    catch
                    {
                        startSta = false;
                    }
                }

            }));

        }
        /// <summary>
        /// 停止
        /// </summary>
        public void Stop()
        {
            if (_listener != null)
            {
                _listener.Stop();
                _listener.Close();
                _listener = null;
            }
        }
        /// <summary>
        /// 接收客户端信息
        /// </summary>
        /// <param name="obj"></param>
        private void TaskProc(object obj)
        {
            HttpListenerContext ctx = (HttpListenerContext)obj;
            try
            {
                var url = ctx.Request.Url.AbsoluteUri;
                Stream stream = ctx.Request.InputStream;
                System.IO.StreamReader reader = new System.IO.StreamReader(stream, Encoding.UTF8);
                if (url.Contains("agvCallbalk"))
                {
                    //客户端发送过来的数据
                    string body = reader.ReadToEnd();
                    //数据处理
                    var upRecord = Newtonsoft.Json.JsonConvert.DeserializeObject<string>(body);
                    if (upRecord != null)
                    {
                        AGVCallBalkHandler?.Invoke(upRecord);
                    }
                }
                stream.Close();
                ctx.Response.Close();
                ctx = null;

            }
            catch (Exception ex)
            {
                LoggerHelper.Error("接收数据任务 异常：" + ex.Message);
            }
        }

        private static HttpListener httpobj;
        public static void startServer(string url)
        {
            //提供一个简单的、可通过编程方式控制的 HTTP 协议侦听器。此类不能被继承。
            httpobj = new HttpListener();
            //定义url及端口号，通常设置为配置文件
            httpobj.Prefixes.Add(url);
            //启动监听器
            httpobj.Start();
            //异步监听客户端请求，当客户端的网络请求到来时会自动执行Result委托
            //该委托没有返回值，有一个IAsyncResult接口的参数，可通过该参数获取context对象
            httpobj.BeginGetContext(Result, null);
            Console.WriteLine($"服务端初始化完毕，正在等待客户端请求,时间：{DateTime.Now.ToString()}\r\n");
            Console.ReadKey();
        }
        private static void Result(IAsyncResult ar)
        {
            //当接收到请求后程序流会走到这里

            //继续异步监听
            httpobj.BeginGetContext(Result, null);
            var guid = Guid.NewGuid().ToString();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"接到新的请求:{guid},时间：{DateTime.Now.ToString()}");
            //获得context对象
            var context = httpobj.EndGetContext(ar);
            var request = context.Request;
            var response = context.Response;
            ////如果是js的ajax请求，还可以设置跨域的ip地址与参数
            //context.Response.AppendHeader("Access-Control-Allow-Origin", "*");//后台跨域请求，通常设置为配置文件
            //context.Response.AppendHeader("Access-Control-Allow-Headers", "ID,PW");//后台跨域参数设置，通常设置为配置文件
            //context.Response.AppendHeader("Access-Control-Allow-Method", "post");//后台跨域请求设置，通常设置为配置文件

            context.Response.ContentType = "text/plain;charset=UTF-8";//告诉客户端返回的ContentType类型为纯文本格式，编码为UTF-8
            context.Response.AddHeader("Content-type", "text/plain");//添加响应头信息
            context.Response.AddHeader("Lunar-Zuo", "");
            context.Response.ContentEncoding = Encoding.UTF8;
            string returnObj = null;//定义返回客户端的信息
            if (request.HttpMethod == "POST" && request.InputStream != null)
            {
                //处理客户端发送的请求并返回处理信息
                returnObj = HandleRequest(request, response);
            }
            else if (request.HttpMethod == "GET" && request.InputStream != null)
            {
                returnObj = $"GET请求";
            }
            else
            {
                returnObj = $"不是post请求或者传过来的数据为空";
            }
            var returnByteArr = Encoding.UTF8.GetBytes(returnObj);//设置客户端返回信息的编码
            try
            {
                using (var stream = response.OutputStream)
                {
                    //把处理信息返回到客户端
                    stream.Write(returnByteArr, 0, returnByteArr.Length);
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"网络蹦了：{ex.ToString()}");
            }
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"请求处理完成：{guid},时间：{ DateTime.Now.ToString()}\r\n");
        }
        private static string HandleRequest(HttpListenerRequest request, HttpListenerResponse response)
        {
            string data = null;
            try
            {
                var byteList = new List<byte>();
                var byteArr = new byte[2048];
                int readLen = 0;
                int len = 0;
                //接收客户端传过来的数据并转成字符串类型
                do
                {
                    readLen = request.InputStream.Read(byteArr, 0, byteArr.Length);
                    len += readLen;
                    byteList.AddRange(byteArr);
                } while (readLen != 0);
                data = Encoding.UTF8.GetString(byteList.ToArray(), 0, len);

                //获取得到数据data可以进行其他操作
            }
            catch (Exception ex)
            {
                response.StatusDescription = "404";
                response.StatusCode = 404;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"在接收数据时发生错误:{ex.ToString()}");
                return $"在接收数据时发生错误:{ex.ToString()}";//把服务端错误信息直接返回可能会导致信息不安全，此处仅供参考
            }
            response.StatusDescription = "200";//获取或设置返回给客户端的 HTTP 状态代码的文本说明。
            response.StatusCode = 200;// 获取或设置返回给客户端的 HTTP 状态代码。
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"接收数据完成:{data.Trim()},时间：{DateTime.Now.ToString()}");
            return $"接收数据完成";
        }

        #endregion
    }
}
