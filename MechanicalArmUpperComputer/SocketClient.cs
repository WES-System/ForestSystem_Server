using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Web;

namespace MechanicalArmUpperComputer
{
    public class Socket_Client
    {
        private static Encoding encode = Encoding.Default;
        /// <summary>
        /// 监听请求
        /// </summary>
        /// <param name="port"></param>
        public static void Listen(int port)
        {
            try
            {
                Socket listenSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                listenSocket.Bind(new IPEndPoint(IPAddress.Any, port));
                listenSocket.Listen(100);
                Console.WriteLine("Listen " + port + " ...");
                //实例化线程
                Thread thread = new Thread(new ParameterizedThreadStart(Thread1));
                //启动线程
                thread.Start(listenSocket);
            }
            catch (Exception e)
            {

            }
        }

        /// <summary>
        /// 异步线程
        /// </summary>
        /// <param name="obj"></param>
        static void Thread1(object obj)
        {
            Socket listenSocket = (Socket)obj;
            while (true)
            {
                Socket acceptSocket = listenSocket.Accept();
                string receiveData = Receive(acceptSocket, 5000); //5 seconds timeout.                                         
                //Form1.form1.Method(DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss") + " " + receiveData);
                //acceptSocket.Send(encode.GetBytes("ok"));
                DestroySocket(acceptSocket); //import
            }
        }


        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="host"></param>
        /// <param name="port"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string Send(string host, int port, string data)
        {
            string result = string.Empty;
            Socket clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            clientSocket.Connect(host, port);
            //clientSocket.Send(encode.GetBytes(data));
            //var byt = Encoding.Default.GetBytes(data);

            var byt = Encoding.ASCII.GetBytes(data);
            byt = byt.Concat(Encoding.ASCII.GetBytes("\r\n")).ToArray();

            clientSocket.Send(byt);
            Console.WriteLine("Send：" + data);
            result = Receive(clientSocket, 5000 * 2);
            Console.WriteLine("Receive：" + result);
            //关闭连接
            DestroySocket(clientSocket);
            return result;
        }


        /// <summary>
        /// 将十六进制数据转为byte[]，直接发送。
        /// </summary>
        /// <param name="hexString"></param>
        /// <returns></returns>
        public static byte[] HexStringToHexByte(string hexString)
        {
            hexString = hexString.Replace(" ", "");
            if ((hexString.Length % 2) != 0)
                hexString += " ";
            byte[] returnBytes = new byte[hexString.Length / 2];
            for (int i = 0; i < returnBytes.Length; i++)
                returnBytes[i] = Convert.ToByte(hexString.Substring(i * 2, 2), 16);
            return returnBytes;
        }

        /// <summary>
        /// 发送数据16进制
        /// </summary>
        /// <param name="host"></param>
        /// <param name="port"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string Send16(string host, int port, byte[] data)
        {
            string result = string.Empty;
            Socket clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            clientSocket.Connect(host, port);

            clientSocket.Send(data);
            Console.WriteLine("Send：" + data);
            result = Receive16(clientSocket, 5000 * 2);
            Console.WriteLine("Receive：" + result);
            //关闭连接
            DestroySocket(clientSocket);
            return result;
        }
        /// <summary>
        /// 接收数据16进制
        /// </summary>
        /// <param name="socket"></param>
        /// <param name="timeout"></param>
        /// <returns></returns>
        private static string Receive16(Socket socket, int timeout)
        {
            string result = string.Empty;
            socket.ReceiveTimeout = timeout;
            List<byte> data = new List<byte>();
            byte[] buffer = new byte[1024];
            int length = 0;
            try
            {
                while ((length = socket.Receive(buffer)) > 0)
                {
                    for (int j = 0; j < length; j++)
                    {
                        data.Add(buffer[j]);
                    }
                    if (length < buffer.Length)
                    {
                        break;
                    }
                }
            }
            catch { }
            if (data.Count > 0)
            {
                //result = Encoding.ASCII.GetString(data.ToArray());
                //result = encode.GetString(data.ToArray(), 0, data.Count);
                result = BitConverter.ToString(data.ToArray());
            }
            return result;
        }
        /// <summary>
        /// 接收数据
        /// </summary>
        /// <param name="socket"></param>
        /// <param name="timeout"></param>
        /// <returns></returns>
        private static string Receive(Socket socket, int timeout)
        {
            string result = string.Empty;
            socket.ReceiveTimeout = timeout;
            List<byte> data = new List<byte>();
            byte[] buffer = new byte[1024];
            int length = 0;
            try
            {
                while ((length = socket.Receive(buffer)) > 0)
                {
                    for (int j = 0; j < length; j++)
                    {
                        data.Add(buffer[j]);
                    }
                    if (length < buffer.Length)
                    {
                        break;
                    }
                }
            }
            catch { }
            if (data.Count > 0)
            {
                //result = Encoding.ASCII.GetString(data.ToArray());
                result = encode.GetString(data.ToArray(), 0, data.Count);
            }
            return result;
        }
        /// <summary>
        /// 销毁Socket对象
        /// </summary>
        /// <param name="socket"></param>
        private static void DestroySocket(Socket socket)
        {
            if (socket.Connected)
            {
                socket.Shutdown(SocketShutdown.Both);
            }
            socket.Close();
        }
    }
}