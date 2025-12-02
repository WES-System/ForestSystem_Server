using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using Model;
using Newtonsoft.Json;
using NModbus;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Protocol;

namespace MechanicalArmUpperComputer
{
    /// <summary>
    /// 与手臂交互的上位机
    /// </summary>
    public partial class MAUC : Form
    {
        private string URL = System.Configuration.ConfigurationManager.AppSettings["RCSUrl"];
        //private string URL = "http://10.62.240.53:8181";
        private string REST = System.Configuration.ConfigurationManager.AppSettings["RESTUrl"];

        private string toarmip = System.Configuration.ConfigurationManager.AppSettings["toarmip"];
        private string toarmport = System.Configuration.ConfigurationManager.AppSettings["toarmport"];
        private string forarmip = System.Configuration.ConfigurationManager.AppSettings["forarmip"];
        private string forarmport = System.Configuration.ConfigurationManager.AppSettings["forarmport"];
        private string forforestip = System.Configuration.ConfigurationManager.AppSettings["forforestip"];
        private string forforestport = System.Configuration.ConfigurationManager.AppSettings["forforestport"];
        public MAUC()
        {
            InitializeComponent();
        }

        private void MAUC_Load(object sender, EventArgs e)
        {
            //设置滚动条滚动显示最后一条新数据
            richTextBox1.SelectionStart = int.MaxValue;
            richTextBox1.SelectionLength = 1;
            this.richTextBox1.HideSelection = false;
            richTextBox1.ScrollToCaret();

            //btn_StartListen_Click(forforestip, int.Parse(forforestport));
            //ModbusClient();
            //btn_StartListen_Click1(forarmip, int.Parse(forarmport));

            //bool bb = new CheckSqlBll().CreatetDB_Tables(Path.Combine(AppContext.BaseDirectory, "Model.dll"));
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            AGVRequestEntity request = new AGVRequestEntity() { taskType = "E03CS" };
            request.targetRoute = new List<PositionCodePathNew>();
            request.targetRoute.Add(new PositionCodePathNew { seq = 0, type = "SITE", code = "A" });
            request.targetRoute.Add(new PositionCodePathNew { seq = 1, type = "SITE", code = "B" });
            string Url = URL + REST + "/task/submit";
            //创建应答接收管理
            Dictionary<string, object> body = new Dictionary<string, object>();
            body["reqCode"] = request.reqCode;              //必填
            body["reqTime"] = request.reqTime;
            body["clientCode"] = request.clientCode;
            body["tokenCode"] = request.tokenCode;
            body["taskTyp"] = request.taskTyp;              //必填
            body["taskType"] = request.taskType;
            body["ctnrTyp"] = request.ctnrTyp;
            body["ctnrCode"] = request.ctnrCode;
            body["ctnrNum"] = request.ctnrNum;
            body["taskMode"] = request.taskMode;
            body["wbCode"] = request.wbCode;
            body["positionCodePath"] = request.positionCodePath;
            body["userCallCodePath"] = request.userCallCodePath;
            body["targetRoute"] = request.targetRoute;
            body["podCode"] = request.podCode;
            body["podDir"] = request.podDir;
            body["podTyp"] = request.podTyp;
            body["materialLot"] = request.materialLot;
            body["priority"] = request.priority;
            body["taskCode"] = request.taskCode;
            body["agvCode"] = request.agvCode;
            body["groupId"] = request.groupId;
            body["agvTyp"] = request.agvTyp;
            body["positionSelStrategy"] = request.positionSelStrategy;

            usninfo usn = new USNSqlBll().QueryUSN().First();
            aa a = new aa(); a.AGVGroup = "LCS"; a.TaskId = "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + GetNonRepeatingRandom(); a.CommandType = "AGVCarryIn"; a.TaskType = "AllocateRack";
            bb b = new bb(); b.USNExtendInfos = JsonConvert.DeserializeObject<object>(usn.forwms); b.PackingSlipFlag = true; b.Plant = "F716"; b.Area = "LCS"; b.Warehouse = usn.storeloc; b.USN = usn.usn; b.Box = "S000001"; b.BoxCell = "S00000103";
            List<bb> bList = new List<bb>();
            bList.Add(b);
            a.Data = bList;
            //string data = JsonConvert.SerializeObject(body);
            string data = JsonConvert.SerializeObject(a);
            Url = "https://wms20-wcq.wcq-sat-prd-01.k8s.wistron.com/wms/wmexternal/AGVTask/FeedbackToWMS";
            try
            {
                string result = await new HTTPClientBll().HttpSend(Url, data);
                MessageBox.Show(result);
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        private IModbusMaster _master;


        /// <summary>
        /// modbus主站，轮询从站信息
        /// </summary>
        private void ModbusClient()
        {
            Task.Run(() =>
            {
                while (true)
                {
                    if (_master == null)
                    {
                        try
                        {
                            _master = new ModbusFactory().CreateMaster(new TcpClient(System.Configuration.ConfigurationManager.AppSettings["PLC_IP"], Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["PLC_Port"])));
                            //GlobalValues._master = _master;
                            SetMessage("PLC连接成功!");
                            button2.BackColor = Color.Green;
                            button2.Text = "已连接";
                            Task.Run(() =>
                            {
                                try
                                {
                                    while (true)
                                    {
                                        if (_master != null)
                                        {
                                            //_master.ReadCoils(1, 100, 1);//100开始读几个


                                            _master.WriteSingleRegister(1, 110, 1);//写具体的值      1代表定时，2代表点动开关
                                            //_master.WriteSingleRegister(1, 100, 21);//写具体的值      十位：1代表开，2代表关   个位：1~6代表层数
                                            Thread.Sleep(1000);
                                        }
                                        else
                                        {
                                            break;
                                        }
                                    }
                                }
                                catch
                                {
                                    _master = null;
                                    //GlobalValues._master = null;
                                    button2.Invoke(new Action(() =>
                                    {
                                        button2.BackColor = Color.Red;
                                        button2.Text = "未连接";
                                    }));

                                    SetMessage("PLC断开连接,开始重连!");
                                    SetMessage("PLC断开连接");
                                    //SendMessage("Warn", "PLC断开连接");
                                    ModbusClient();
                                }
                            });
                        }
                        catch (Exception e)
                        {
                            SetMessage("PLC连接失败:" + e.Message);
                            _master = null;
                            button2.Invoke(new Action(() =>
                            {
                                button2.BackColor = Color.Red;
                                button2.Text = "未连接";
                            }));
                            Thread.Sleep(1000);
                        }
                    }
                    else
                        break;
                }
            });
        }


        #region TCPServer
        AppServer appServer;
        byte[] buffer = new byte[2048];
        string ipAddress_Connect;
        string ipAddress_Close;
        string ipAddress_Receive;
        Dictionary<string, BinarySession> sessionList = new Dictionary<string, BinarySession>();
        enum OperateType
        {
            Add = 1,
            Remove = 2
        }
        /// <summary>
        /// 开启服务
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_StartListen_Click(string ip, int port)
        {
            //SuperSocket自定义了三个事件 ,连接事件,接收事件,关闭事件
            BinaryReceiveFilterFactory filterFactory = new BinaryReceiveFilterFactory();
            BinaryServer appServer = new BinaryServer(filterFactory);
            if (!appServer.Setup(ip, port))
            {
                SetMessage("服务未正常安装");
                return;
            }
            if (!appServer.Start())
            {
                SetMessage("无法启动服务");
                return;
            }
            else
            {
                SetMessage("开启监听");
            }
            appServer.NewSessionConnected += appServer_NewSessionConnected;
            appServer.NewRequestReceived += Server_NewRequestReceived;
            appServer.SessionClosed += appServer_SessionClosed;
        }
        public class BinarySession : AppSession<BinarySession, BinaryRequestInfo> { }
        public class BinaryServer : AppServer<BinarySession, BinaryRequestInfo>
        {
            public BinaryServer(IReceiveFilterFactory<BinaryRequestInfo> protocol) : base(protocol) { }
        }
        public class BinaryReceiveFilter : IReceiveFilter<BinaryRequestInfo>
        {
            public int LeftBufferSize { get; set; }
            public IReceiveFilter<BinaryRequestInfo> NextReceiveFilter { get; set; }
            public FilterState State { get; set; }
            public BinaryRequestInfo Filter(byte[] readBuffer, int offset, int length, bool toBeCopied, out int rest)
            {
                byte[] value = new byte[length];
                Array.Copy(readBuffer, offset, value, 0, length);
                // 转换为16进制字符串  
                string hexString = BitConverter.ToString(value);
                BinaryRequestInfo binaryRequestInfo = new BinaryRequestInfo(hexString, value);
                rest = length - value.Length;
                return binaryRequestInfo;
            }
            public void Reset() { }
        }
        public class BinaryReceiveFilterFactory : IReceiveFilterFactory<BinaryRequestInfo>
        {
            public IReceiveFilter<BinaryRequestInfo> CreateFilter(IAppServer appServer, IAppSession appSession, IPEndPoint remoteEndPoint)
            {
                BinaryReceiveFilter binaryReceiveFilter = new BinaryReceiveFilter();
                return binaryReceiveFilter;
            }
        }
        /// <summary>
        /// 添加信息
        /// </summary>
        /// <param name="str"></param>
        private void SetMessage(string str)
        {
            richTextBox1.Invoke(new Action(() =>
            {
                if (richTextBox1.TextLength >= 99999) richTextBox1.Text = "";
                richTextBox1.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + str + "\r\n");
                richTextBox1.ScrollToCaret();
                //Logger.Info(str);
            }));
        }
        /// <summary>
        /// 接收连接
        /// </summary>
        /// <param name="session"></param>
        void appServer_NewSessionConnected(BinarySession session)
        {
            //获取远程客户端的ip端口号
            ipAddress_Connect = session.RemoteEndPoint.ToString();
            sessionList.Add(ipAddress_Connect, session);
            SetMessage(ipAddress_Connect + "已连接!");
        }
        /// <summary>
        /// 接收数据
        /// </summary>
        /// <param name="session"></param>
        /// <param name="requestInfo"></param>
        private void Server_NewRequestReceived(BinarySession session, SuperSocket.SocketBase.Protocol.BinaryRequestInfo requestInfo)
        {
            StringBuilder sb = new StringBuilder();
            Array.ForEach(requestInfo.Body, b => sb.Append($"{b} "));
            string data = Encoding.Default.GetString(requestInfo.Body);
            SetMessage($"接收到 {session.RemoteEndPoint.ToString()} 的数据：{data}");

            switch (data)
            {
                case "123":
                    string sendbyte = "zyc git it";
                    sessionList[session.RemoteEndPoint.ToString()].Send(sendbyte, 0, sendbyte.Length);
                    break;
                default:
                    string str = string.Empty;
                    if (data.Contains("arm"))
                    {
                        List<string> strList = SplitKey(data);
                        string rackcell = RackCell(strList[2]);
                        string boxcell = BoxCell(strList[3]);
                        str += strList[1] + ",0,0,0," + rackcell + "," + boxcell;
                    }

                    string sendstr = "ok";
                    sessionList[session.RemoteEndPoint.ToString()].Send(sendstr, 0, sendstr.Length);

                    SetMessage($"向{toarmip}：{toarmport}发送数据：{str}");
                    string result = Socket_Client.Send(toarmip, int.Parse(toarmport), str);
                    SetMessage($"收到{toarmip}：{toarmport}返回数据：{result}");
                    break;
            }
        }

        /// <summary>
        /// 关闭连接
        /// </summary>
        /// <param name="session"></param>
        /// <param name="value"></param>
        void appServer_SessionClosed(BinarySession session, SuperSocket.SocketBase.CloseReason value)
        {
            ipAddress_Close = session.RemoteEndPoint.ToString();
            //ComboboxHandle(ipAddress_Close, OperateType.Remove);
            sessionList.Remove(ipAddress_Close);
            SetMessage(ipAddress_Close + "已关闭连接!");
        }
        #endregion



        #region TCPServer1
        AppServer appServer1;
        byte[] buffer1 = new byte[2048];
        string ipAddress_Connect1;
        string ipAddress_Close1;
        string ipAddress_Receive1;
        Dictionary<string, BinarySession> sessionList1 = new Dictionary<string, BinarySession>();
        enum OperateType1
        {
            Add = 1,
            Remove = 2
        }
        /// <summary>
        /// 开启服务
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_StartListen_Click1(string ip, int port)
        {
            //SuperSocket自定义了三个事件 ,连接事件,接收事件,关闭事件
            BinaryReceiveFilterFactory filterFactory1 = new BinaryReceiveFilterFactory();
            BinaryServer appServer1 = new BinaryServer(filterFactory1);
            if (!appServer1.Setup(ip, port))
            {
                SetMessage("服务未正常安装");
                return;
            }
            if (!appServer1.Start())
            {
                SetMessage("无法启动服务");
                return;
            }
            else
            {
                SetMessage("开启监听");
            }
            appServer1.NewSessionConnected += appServer1_NewSessionConnected1;
            appServer1.NewRequestReceived += Server_NewRequestReceived1;
            appServer1.SessionClosed += appServer1_SessionClosed1;
        }
        /// <summary>
        /// 接收连接
        /// </summary>
        /// <param name="session"></param>
        void appServer1_NewSessionConnected1(BinarySession session)
        {
            //获取远程客户端的ip端口号
            ipAddress_Connect1 = session.RemoteEndPoint.ToString();
            sessionList1.Add(ipAddress_Connect1, session);
            SetMessage(ipAddress_Connect1 + "已连接!");
        }
        /// <summary>
        /// 接收数据
        /// </summary>
        /// <param name="session"></param>
        /// <param name="requestInfo"></param>
        private void Server_NewRequestReceived1(BinarySession session, SuperSocket.SocketBase.Protocol.BinaryRequestInfo requestInfo)
        {
            StringBuilder sb = new StringBuilder();
            Array.ForEach(requestInfo.Body, b => sb.Append($"{b} "));
            string data = Encoding.Default.GetString(requestInfo.Body);
            SetMessage($"接收到 {session.RemoteEndPoint.ToString()} 的数据：{data}");
            switch (data)
            {
                case "123":
                    string sendbyte = "zyc git it";
                    sessionList1[session.RemoteEndPoint.ToString()].Send(sendbyte, 0, sendbyte.Length);
                    break;
                default:
                    string str = string.Empty;
                    if (data.Contains("arm"))
                    {
                        List<string> strList = SplitKey(data);
                        string rackcell = RackCell(strList[2]);
                        string boxcell = BoxCell(strList[3]);
                        str += strList[1] + ",0,0,0," + rackcell + "," + boxcell;
                    }

                    string sendstr = "ok";
                    sessionList1[session.RemoteEndPoint.ToString()].Send(sendstr, 0, sendstr.Length);
                    break;
            }
        }
        /// <summary>
        /// 关闭连接
        /// </summary>
        /// <param name="session"></param>
        /// <param name="value"></param>
        void appServer1_SessionClosed1(BinarySession session, SuperSocket.SocketBase.CloseReason value)
        {
            ipAddress_Close1 = session.RemoteEndPoint.ToString();
            //ComboboxHandle(ipAddress_Close, OperateType1.Remove);
            sessionList1.Remove(ipAddress_Close1);
            SetMessage(ipAddress_Close1 + "已关闭连接!");
        }
        #endregion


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

        public List<string> SplitKey(string key)
        {
            List<string> result = key.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => s.Trim())
                        .Where(s => !string.IsNullOrEmpty(s))
                        .ToList();
            return result;
        }
        public static string ceng = "00";
        public string RackCell(string rackcell)
        {
            switch (rackcell)
            {
                case "M00001P610111":
                    ceng = "01";
                    return "01";
                case "M00001P610211":
                    ceng = "02";
                    return "01";
                case "M00001P610311":
                    ceng = "03";
                    return "01";
                case "M00001P610411":
                    ceng = "04";
                    return "01";
                case "M00001P610110":
                    ceng = "01";
                    return "02";
                case "M00001P610210":
                    ceng = "02";
                    return "02";
                case "M00001P610310":
                    ceng = "03";
                    return "02";
                case "M00001P610410":
                    ceng = "04";
                    return "02";
                default:
                    return "";
            }
        }
        public string BoxCell(string boxcell)
        {
            switch (boxcell)
            {
                case "04":
                    return ceng == "01" ? "01" :
                        ceng == "02" ? "05" :
                        ceng == "03" ? "09" :
                        ceng == "04" ? "13" :
                        ceng == "05" ? "17" :
                        ceng == "06" ? "21" :
                        "25";
                case "03":
                    return ceng == "01" ? "02" :
                        ceng == "02" ? "06" :
                        ceng == "03" ? "10" :
                        ceng == "04" ? "14" :
                        ceng == "05" ? "18" :
                        ceng == "06" ? "22" :
                        "26";
                case "02":
                    return ceng == "01" ? "03" :
                        ceng == "02" ? "07" :
                        ceng == "03" ? "11" :
                        ceng == "04" ? "15" :
                        ceng == "05" ? "19" :
                        ceng == "06" ? "23" :
                        "27";
                case "01":
                    return ceng == "01" ? "04" :
                        ceng == "02" ? "08" :
                        ceng == "03" ? "12" :
                        ceng == "04" ? "16" :
                        ceng == "05" ? "20" :
                        ceng == "06" ? "24" :
                        "28";
                default:
                    return "00";
            }
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            #region 料框初始数据导入
            //List<boxcellusn> bcuList = new List<boxcellusn>();
            //string bin = string.Empty;          //料框，成品料框为K
            //string num = string.Empty;          //编号
            //string cell = string.Empty;         //第几格
            //bin = "K";
            //for (int a = 1; a < 10001; a++)
            //{
            //    num =
            //        a < 10 ? "0000" + a :
            //        a < 100 ? "000" + a :
            //        a < 1000 ? "00" + a :
            //        a < 10000 ? "0" + a :
            //        a < 100000 ? a.ToString() :
            //        a.ToString();
            //    for (int b = 1; b < 5; b++)
            //    {
            //        cell = "0" + b;
            //        var boxcell = bin + num + cell;
            //        var box = bin + num;
            //        bcuList.Add(new boxcellusn { boxcell = boxcell, box = box });
            //    }
            //}
            #endregion
            //new BoxCellUsnSqlBll().AddBoxCellUsnList(bcuList);

            #region 货架初始数据导入
            List<rackcellinfo> rciList = new List<rackcellinfo>();
            string shelf = string.Empty;        //货架，存储台车为H，码垛料架为M
            string code = string.Empty;         //编号
            string type = string.Empty;         //货架类型，P5代表5层的，P6代表6层的货架
            string side = string.Empty;         //几面，FA成品智能仓储默认都是1面的
            string row = string.Empty;          //第几行
            string column = string.Empty;       //第几列

            //shelf = "H"; type = "P5"; side = "1";
            //for (int c = 1; c < 1000; c++)
            //{
            //    code =
            //        c < 10 ? "0000" + c :
            //        c < 100 ? "000" + c :
            //        c < 1000 ? "00" + c :
            //        c < 10000 ? "0" + c :
            //        c < 100000 ? c.ToString() :
            //        c.ToString();
            //    for (int b = 1; b < 6; b++)
            //    {
            //        row = "0" + b;
            //        for (int a = 1; a < 4; a++)
            //        {
            //            column = a < 10 ? "0" + a : a.ToString();
            //            var rackcell = shelf + code + type + side + row + column;
            //            var rack = shelf + code;
            //            rciList.Add(new rackcellinfo { rackcell = rackcell, rack = rack });
            //        }
            //    }
            //}

            shelf = "M"; type = "P6"; side = "1";
            for (int c = 9; c < 10; c++)
            {
                code = (c < 10 ? "0000" + c : "000" + c);
                for (int b = 1; b < 7; b++)
                {
                    row = "0" + b;
                    for (int a = 1; a < 9; a++)
                    {
                        column = a < 10 ? "0" + a : a.ToString();
                        var rackcell = shelf + code + type + side + row + column;
                        var rack = shelf + code;
                        rciList.Add(new rackcellinfo { rackcell = rackcell, rack = rack });
                    }
                }
            }
            #endregion
            new RackCellSqlBll().AddRackCellList(rciList);

            //ushort adress = 0;
            //ushort.TryParse(textBox1.Text,out adress);

            //ushort value = 0;
            //ushort.TryParse(textBox2.Text, out value);
            ////_master.ReadHoldingRegisters(1, 100, 21);//写具体的值      十位：1代表开，2代表关   个位：1~6代表层数
            ////_master.WriteSingleRegister(1, 100, 21);//写具体的值      十位：1代表开，2代表关   个位：1~6代表层数
            //_master.WriteSingleRegister(1, adress, value);//写具体的值      十位：1代表开，2代表关   个位：1~6代表层数

            #region 模拟数据发送WMS，接收返回值
            //string url = "https://wms20-wcq.wcq-sat-qas-01.k8s.wistron.com/wms/wmexternal/AGVTask/FeedbackToWMS";
            //var data = new
            //{
            //    AGVGroup = "LCS",
            //    TaskId = "2025062318281962034",
            //    CommandType = "NONE",
            //    TaskType = "AGVLockLocation",
            //    Data = new { Plant = "F716", PackMethod = "PLT", USN = new string[] { "1S20VKS0P600PW000P7R" } }
            //};

            //string json = JsonConvert.SerializeObject(data);
            //string res = await new HTTPClientBll().HttpSend(url, json);
            #endregion

            #region 试验线程稍后执行数据，先行返回结束
            //Task.Run(() =>
            //{
            //    new cc().AccessWMStoObtainLocation();
            //});
            //Console.WriteLine("aaaaaaaaaaaaa");
            #endregion

            #region 修改usn分配数据表里数据
            //List<usnallocationrecord> uars = new List<usnallocationrecord>();
            //List<usnallocationrecord> uarList = new UsnAllocationRecordSqlBll().QueryUsnAllocationRecord();


            ////List<usnallocationrecord> uarList = new UsnAllocationRecordSqlBll().QueryUsnAllocationRecordFuzzy(new usnallocationrecord { }, 1, 1000000);

            //foreach (var uar in uarList)
            //{
            //    if (!string.IsNullOrEmpty(uar.coordinaterackcell))
            //    {
            //        uar.coordinaterack = uar.coordinaterackcell.Substring(0, 6);
            //    }
            //    uars.Add(uar);
            //}
            //int i = new UsnAllocationRecordSqlBll().UpdateUsnAllocationRecordList(uars);
            #endregion

            #region 自动清除无故被占用的点位rackcell
            ////查询点位被任务占用的点位
            //var xx = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { occupy = 1 }).ToList();
            //List<string> usercallcodes = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { occupy = 1 }).Select(o => o.usercallcode).ToList();
            //List<taskrelationship> trss = new TaskRelationshipSqlBll().QueryTaskRelationshipExp(new taskrelationship { isdone = "未完成" });

            //// 找出strs中完全不包含X和Y的剩余元素
            //var excludableValues = trss.SelectMany(t => new string[] { t.startpoint, t.endpoint }).ToHashSet(); // 将X和Y值存入一个HashSet
            //var usercallcodeList = usercallcodes.Where(u => !excludableValues.Contains(u)).ToList(); // 找出strs中不在HashSet中的值

            //List<rackcellinfo> rs = new List<rackcellinfo>();
            //List<rackcellinfo> rcis = new RackCellSqlBll().QueryUserCallCodeExpList(usercallcodeList);
            //foreach (var rci in rcis)
            //{
            //    rci.occupy = 2;
            //    rs.Add(rci);
            //}
            //int i = new RackCellSqlBll().UpdateRackCellList(rs);
            #endregion

            #region 理货测试
            //taskrelationship trs = new taskrelationship { carriercode = textBox13.Text };

            //if (true)
            //{
            //    #region 判定理货任务-手臂挑选部分是否触发（查询表里的料框是否全部到位）
            //    var rrrrr = new OutWarehouseSqlBll().QueryOutWarehouseFuzzy(new outwarehouse { tlist = trs.carriercode });
            //    if (rrrrr.Count() > 0)         //此料框理货任务存在
            //    {
            //        string[] sArray = rrrrr.FirstOrDefault().tlist.Split(',');
            //        List<string> boxList = sArray.ToList();

            //        //相同的box传入不处理
            //        if (rrrrr.FirstOrDefault().isdone.Contains(trs.carriercode))
            //        {

            //        }
            //        else
            //        {
            //            rrrrr.FirstOrDefault().isdone += $",{trs.carriercode}";
            //            rrrrr.FirstOrDefault().count = rrrrr.FirstOrDefault().count - 1;
            //            new OutWarehouseSqlBll().UpdateOutWarehouse(rrrrr.FirstOrDefault());
            //            if (rrrrr.FirstOrDefault().count == 0)
            //            {

            //                #region 判断理货的料框里是否满4pcs的，有就直接close掉
            //                //副本遍历, 好删除数据
            //                // 根据传入的料框编号，查询料框内部的机台USN
            //                foreach (var item in boxList.ToList())
            //                {
            //                    List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = item });
            //                    //找出其中usn不为空的数据
            //                    var count = bcus.Where(o => !string.IsNullOrEmpty(o.usn)).Count();
            //                    //如果满4pcs
            //                    if (count == 4)
            //                    {
            //                        //查询对应box里的所有boxcell数据
            //                        List<boxcellusn> bcs = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = item });
            //                        //查询对应box里的rackcell数据
            //                        boxrackcell br = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = item }).FirstOrDefault();

            //                        #region [旧逻辑] CTU两两交换逻辑
            //                        //await CallOther.Instance.AccessWMStoObtainLocation(bcs, br, cfd: "NewCtuTask_Tally");
            //                        #endregion

            //                        //清掉该box
            //                        boxList.Remove(item);
            //                    }
            //                }

            //                #endregion


            //                //List<TallyResult> trList = await CallOther.Instance.Tally(boxList);
            //                List<TallyResult> trList = new InventoryOptimizer().OptimizeBoxes(boxList);
            //                foreach (var item in trList)
            //                {
            //                    string oldcell = item.oldboxcell.Substring(item.oldboxcell.Length - 2);
            //                    string newcell = item.newboxcell.Substring(item.newboxcell.Length - 2);

            //                    MessageBox.Show($"通知理货: tally|{item.usn}|{item.oldrackcell}|{oldcell}|{item.newrackcell}|{newcell}");
            //                    //await CallOther.Instance.SendArmWindows(
            //                    //    "通知理货",
            //                    //    tallyip.ip,
            //                    //    $"tally|{item.usn}|{item.oldrackcell}|{oldcell}|{item.newrackcell}|{newcell}"
            //                    //    );
            //                }
            //                string strdata = string.Join(",", trList.Select(o => o.usn).ToList());
            //                //将理货usn转移的数据暂存起来
            //                await new OutWarehouseSqlBll().AddOutWarehouse(new outwarehouse { robottaskcode = "理货usn转移", tlist = strdata, count = trList.Count(), isdone = "N" });
            //                int q = new OutWarehouseSqlBll().DeleteOutWarehouse(rrrrr.FirstOrDefault());
            //            }
            //            else
            //            {

            //            }
            //        }
            //    }
            //    #endregion
            //}
            #endregion

        }

        private async void button3_Click(object sender, EventArgs e)
        {
            List<string> rackcells = textBox5.Text.Split(',').ToList();

            List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();
            List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCell();
            List<rackcellinfo> rcis = new List<rackcellinfo>();

            foreach (var rackcell in rackcells)
            {
                if (!string.IsNullOrEmpty(rackcell))
                {
                    rackcellinfo rci = rciList.Where(o => o.rackcell == rackcell && o.occupy == 2).FirstOrDefault();
                    if (rci != null)
                    {
                        rcis.Add(rci);
                    }
                }
            }
            if (rcis.Count == rackcells.Count)
            {
                List<string> rrs = new List<string>();
                foreach (var rci in rcis)
                {
                    boxrackcell brc = brcList.Where(o => o.rackcell == rci.rackcell).FirstOrDefault();
                    if (brc != null)
                    {
                        AGVRequestEntity are = new AGVRequestEntity();
                        are.robotCode = new string[] { textBox3.Text };
                        are.robotType = "ROBOTS";
                        are.taskType = textBox4.Text;
                        are.targetRoute = new List<PositionCodePathNew>();
                        PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "STORAGE", code = rci.usercallcode };
                        PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "STORAGE", code = rci.usercallcode };
                        are.targetRoute.Add(pcpn0);
                        are.targetRoute.Add(pcpn1);
                        are.extra = new Model.Extra();
                        are.extra.carrierInfo = new List<CarrierInfo>();
                        CarrierInfo ci = new CarrierInfo { carrierCode = brc.box };
                        are.extra.carrierInfo.Add(ci);
                        TaskCode tc = new TaskCode { };
                        AGVResEntity res = await new RCSBll().CreateTaskNew(are);
                        if (res.errorCode == "0")
                        {
                            //成功
                            tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                            rrs.Add(rci.rackcell);
                            await new CtuTaskSqlBll().AddCtuTask(new ctutask
                            {
                                ctu = textBox3.Text,
                                taskcode = tc.robotTaskCode,
                                property = "K",
                                carriercode = brc.box,
                                isok = "未完成"
                            });
                            await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = "CTU背空框", ittasktype = "CTU背空框", tasktype = are.taskType, startpoint = rci.usercallcode, endpoint = rci.usercallcode, isreturn = "N", taskstatus = "任务已创建", isdone = "未完成", carriertype = "box", carriercode = brc.box, starttime = DateTime.UtcNow });
                        }
                        else
                        {

                            Dictionary<string, object> dict = new Dictionary<string, object>();
                            dict.Add("occupy", 2);
                            new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci.rackcell);

                        }

                    }
                }

                await new CtuInfoSqlBll().AddCtuInfo(new ctuinfo
                {
                    ctu = textBox3.Text,
                    scene = ""
                });
                MessageBox.Show($"任务触发完成:{string.Join(",", rrs)}");
            }
            else
            {

                MessageBox.Show($"给定的rackcells中{string.Join(",", rackcells)},并非所有数值都有效，有效值只有{string.Join(",", rcis.Select(o => o.rackcell).ToList())}");
            }
        }

        private async void button4_Click(object sender, EventArgs e)
        {

            List<string> rackcells = textBox6.Text.Split(',').ToList();

            List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();
            List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCell();
            List<rackcellinfo> rcis = new List<rackcellinfo>();

            foreach (var rackcell in rackcells)
            {
                if (!string.IsNullOrEmpty(rackcell))
                {
                    rackcellinfo rci = rciList.Where(o => o.rackcell == rackcell && o.occupy == 2).FirstOrDefault();
                    if (rci != null)
                    {
                        rcis.Add(rci);
                    }
                }
            }
            if (rcis.Count == rackcells.Count)
            {
                List<ctutask> cts = new CtuTaskSqlBll().QueryCtuTaskExp(new ctutask { ctu = textBox8.Text });
                List<string> ctutasks = cts.Select(o => o.taskcode).ToList();
                int taskindex = 0;
                List<string> rrs = new List<string>();
                foreach (var rci in rcis)
                {
                    boxrackcell brc = brcList.Where(o => o.rackcell == rci.rackcell).FirstOrDefault();
                    if (brc != null)
                    {
                        AGVRequestEntity are = new AGVRequestEntity();
                        are.triggerType = "TASK";
                        are.triggerCode = ctutasks[taskindex];
                        are.extra = new Model.Extra();
                        are.extra.values = new ContinueData();
                        are.extra.values.materialCode = rci.usercallcode;
                        TaskCode tc = new TaskCode { };
                        AGVResEntity res = await new RCSBll().ContinueTaskNew(are);
                        if (res.errorCode == "0")
                        {
                            rrs.Add(rci.rackcell);
                        }
                        else
                        {
                        }
                        taskindex++;
                    }
                }

                var ctss = new CtuTaskSqlBll().QueryCtuTaskExp(new ctutask { ctu = textBox8.Text });
                if (ctss.Count() == 0)
                {

                    ctuinfo ci = new CtuInfoSqlBll().QueryCtuInfoExp(new ctuinfo { ctu = textBox8.Text }).FirstOrDefault();
                    new CtuInfoSqlBll().DeleteCtuInfo(ci);
                }
                MessageBox.Show($"任务继续完成:{string.Join(",", rrs)}");
            }
            else
            {
                MessageBox.Show($"给定的rackcells中{string.Join(",", rackcells)},并非所有数值都有效，有效值只有{string.Join(",", rcis.Select(o => o.rackcell).ToList())}");
            }
        }

        private async void button6_Click(object sender, EventArgs e)
        {
            //查询空框任务数量
            List<ctutask> ctList = new CtuTaskSqlBll().QueryCtuTask();
            var ctGroup = ctList.GroupBy(o => o.ctu).Select(o => new
            {
                Key = o.Key,
                KCount = o.Where(c => c.property == "K").Count(),
                Count = o.Count()
            });

            //选出空框数量==4的CTU编号，且ctu整体任务数，指定该CTU编号触发任务
            string ctu = string.Empty;
            List<string> ctucodes = ctGroup.Where(o => o.KCount == 4).Where(o => o.Count <= 8).Select(o => o.Key).ToList();
            foreach (var ctucode in ctucodes)
            {
                int ctutaskcount = ctList.Where(o => o.ctu == ctucode).Count();
                if (ctutaskcount < 8)
                {
                    ctu = ctucode;
                    break;
                }
            }
            if (!string.IsNullOrEmpty(ctu))
            {
                List<boxcellusn> bcuss = new BoxCellUsnSqlBll().QueryBoxCellUsn();
                List<boxrackcell> brcss = new BoxRackCellSqlBll().QueryBoxRackCell();

                int i = 0;
                //查询对应box里的所有boxcell数据
                List<boxcellusn> boxcellusns = bcuss.Where(o => o.box == textBox11.Text).ToList();
                boxrackcell boxrackcell = brcss.Where(o => o.box == textBox11.Text).FirstOrDefault();
                if (boxrackcell != null)
                {
                    rackcellinfo rci0 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = boxrackcell.rackcell, occupy = 2 }).FirstOrDefault();
                    rackcellinfo rci1 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = textBox10.Text, occupy = 2 }).FirstOrDefault();
                    rci0.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci0);
                    rci1.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci1);
                    bool boo = await CreateTasksNew(rci0, rci1, "Test_" + DateTime.Now.ToString("yyyyMMddHHmmssffff"), "M", boxrackcell, ctu, "FACTUPufAde");
                    if (boo)
                    {
                        MessageBox.Show($"任务触发成功:{rci0.rackcell}=>{rci1.rackcell}, CTU码为:{rci0.usercallcode}=>{rci1.usercallcode}");
                    }
                    else
                    {
                        MessageBox.Show($"任务触发失败");
                    }
                }
            }
        }

        private async void button5_Click(object sender, EventArgs e)
        {

            #region [新逻辑] 卡4任务触发(满5任务判断)
            if (true)
            {

                #region [新逻辑] [CTU新调度] 
                boxrackcell bbb = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = textBox11.Text }).FirstOrDefault();
                if (bbb != null && bbb.isok)
                {
                    List<closeboxqueues> cbqss = new CloseBoxQueuesSqlBll().QueryCloseBoxQueuesExp(new closeboxqueues { box = textBox11.Text });
                    if (cbqss.Count == 0)
                    {
                        //bbb.isok = false;
                        //new BoxRackCellSqlBll().UpdateBoxRackCell(bbb);
                        //存入数据库里
                        await new CloseBoxQueuesSqlBll().AddCloseBoxQueues(new closeboxqueues
                        {
                            box = textBox11.Text,
                            line = textBox10.Text,
                            flag = "N"
                        });
                    }
                }
                #endregion

                #region [新逻辑] [CTU新调度] 满5触发
                //判断是否满5
                List<closeboxqueues> cbqs = new CloseBoxQueuesSqlBll().QueryCloseBoxQueues();
                if (cbqs.Count > 4)
                {
                    //查询空框任务数量
                    List<ctutask> ctList = new CtuTaskSqlBll().QueryCtuTask();
                    var ctGroup = ctList.GroupBy(o => o.ctu).Select(o => new
                    {
                        Key = o.Key,
                        KCount = o.Where(c => c.property == "K").Count(),
                        Count = o.Count()
                    });

                    //选出空框数量==4的CTU编号，且ctu整体任务数，指定该CTU编号触发任务
                    string ctu = string.Empty;
                    List<string> ctucodes = ctGroup.Where(o => o.KCount == 4).Where(o => o.Count <= 8).Select(o => o.Key).ToList();
                    foreach (var ctucode in ctucodes)
                    {
                        int ctutaskcount = ctList.Where(o => o.ctu == ctucode).Count();
                        if (ctutaskcount < 5)
                        {
                            ctu = ctucode;
                            break;
                        }
                    }
                    if (!string.IsNullOrEmpty(ctu))
                    {
                        List<boxcellusn> bcuss = new BoxCellUsnSqlBll().QueryBoxCellUsn();
                        List<boxrackcell> brcss = new BoxRackCellSqlBll().QueryBoxRackCell();

                        int i = 0;
                        //若存在4空框任务的CTU编号，则指定该CTU去触发满4个任务
                        foreach (var cbq in cbqs)
                        {
                            //查询对应box里的所有boxcell数据
                            List<boxcellusn> boxcellusns = bcuss.Where(o => o.box == cbq.box).ToList();
                            boxrackcell boxrackcell = brcss.Where(o => o.box == cbq.box).FirstOrDefault();
                            if (boxrackcell != null)
                            {
                                rackcellinfo rci0 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = boxrackcell.rackcell, occupy = 2 }).FirstOrDefault();
                                rackcellinfo rci1 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = cbq.line, occupy = 2 }).FirstOrDefault();

                                bool boo = await CreateTasksNew(rci0, rci1, "Test_" + DateTime.Now.ToString("yyyyMMddHHmmssffff"), "M", boxrackcell, ctu, "FACTUPufAde");
                                if (boo)
                                {
                                    i++;
                                    new CloseBoxQueuesSqlBll().DeleteCloseBoxQueues(cbq);
                                }
                                if (i == 4) break;
                            }
                        }
                    }
                }
                #endregion

            }
            #endregion

        }



        /// <summary>
        /// 构建成对任务，并计入日志
        /// </summary>
        /// <param name="rci0">起点信息</param>
        /// <param name="rci">终点信息</param>
        /// <param name="ittaskcode">IT的任务id</param>
        /// <param name="ittasktype">IT的任务类型</param>
        /// <param name="brc0">close的料框对象（起点料框）</param>
        /// <param name="tasktype">任务类型</param>
        /// <returns></returns>
        public async Task<bool> CreateTasksNew(rackcellinfo rci0, rackcellinfo rci, string ittaskcode, string ittasktype, boxrackcell brc0, string ctucode, string tasktype = "FACTUPufAde", string isreturn = "N", string robottaskcode = "")
        {
            string carriercode0 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci0.rackcell }).FirstOrDefault().box;
            //string carriercode1 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci.rackcell }).FirstOrDefault().box;
            AGVRequestEntity are = new AGVRequestEntity();
            if (!string.IsNullOrEmpty(robottaskcode)) { are.robotTaskCode = robottaskcode; }
            if (!string.IsNullOrEmpty(ctucode))
            {
                are.robotCode = new string[] {
                    ctucode
                };
                are.robotType = "ROBOTS";
            }
            are.taskType = tasktype;
            are.targetRoute = new List<PositionCodePathNew>();
            PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "STORAGE", code = rci0.usercallcode };
            PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "STORAGE", code = rci.usercallcode };
            are.targetRoute.Add(pcpn0);
            are.targetRoute.Add(pcpn1);
            are.extra = new Model.Extra();
            are.extra.carrierInfo = new List<CarrierInfo>();
            CarrierInfo ci = new CarrierInfo { carrierCode = carriercode0 };
            are.extra.carrierInfo.Add(ci);
            TaskCode tc = new TaskCode { };
            AGVResEntity res = await new RCSBll().CreateTaskNew(are);
            if (res.errorCode == "0")
            {
                //成功
                tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());

                await new CtuTaskSqlBll().AddCtuTask(new ctutask
                {
                    ctu = ctucode,
                    taskcode = tc.robotTaskCode,
                    property = "M",
                    carriercode = carriercode0,
                    isok = "未完成"
                });
                await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = ittaskcode, ittasktype = ittasktype, tasktype = are.taskType, startpoint = rci0.usercallcode, endpoint = rci.usercallcode, isreturn = isreturn, taskstatus = "任务已创建", isdone = "未完成", carriertype = "box", carriercode = carriercode0, starttime = DateTime.UtcNow });
                await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.51", operationmodel = "触发RCS任务", operating = "满框搬运任务", operationlog = $"料框{carriercode0}: 从{rci0.rackcell}搬运到{rci.rackcell},CTU码为{rci0.usercallcode}=>{rci.usercallcode},任务单号为:{tc.robotTaskCode},CTU编号指定为:{ctucode}", result = "成功", operatingtime = DateTime.UtcNow });
                return true;
            }
            else
            {
                //失败
                await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.51", operationmodel = "触发RCS任务", operating = "满框搬运任务", operationlog = $"料框{carriercode0}: 从{rci0.rackcell}搬运到{rci.rackcell},CTU码为{rci0.usercallcode}=>{rci.usercallcode},任务单号为:{tc.robotTaskCode},CTU编号指定为:{ctucode},错误信息:{res.message}", result = "失败", operatingtime = DateTime.UtcNow });

                brc0.isok = true; new BoxRackCellSqlBll().UpdateBoxRackCell(brc0);

                Dictionary<string, object> dict = new Dictionary<string, object>();
                dict.Add("occupy", 2);
                new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci.rackcell);
                new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci0.rackcell);

                return false;
            }
        }



        /// <summary>
        /// 取消WMS分配的位置
        /// </summary>
        /// <param name="box"></param>
        /// <returns></returns>
        public async Task<string> CancelAllocationOfLocation(string box)
        {
            LCS.Controllers.ToWMSData twd = new LCS.Controllers.ToWMSData();
            twd.AGVGroup = "LCS";
            twd.TaskId = "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
            twd.CommandType = "AGVCarryIn";
            twd.TaskType = "AGVUnBindBookBatch";
            List<LCS.Controllers.USN_BOX> ubList = new List<LCS.Controllers.USN_BOX>();

            List<boxcellusn> bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = box });
            foreach (var bcu in bcuList)
            {
                if (string.IsNullOrEmpty(bcu.usn))
                {
                    continue;
                }
                LCS.Controllers.USN_BOX ub = new LCS.Controllers.USN_BOX();
                ub.usn = bcu.usn;
                ub.box = bcu.box;
                ubList.Add(ub);
            }
            twd.data = ubList;
            if (ubList.Count == 0)
            {
                return "false";
            }
            sysinterface sif1 = new sysinterface(); sif1.operationip = "10.60.209.51"; sif1.caller = "Forest"; sif1.provider = "WMS"; sif1.interfacename = "/AGVTask/FeedbackToWMS/AGVUnBindBookBatch"; sif1.methodparameters = JsonConvert.SerializeObject(twd); sif1.starttime = DateTime.UtcNow;
            try
            {
                string Url = "https://wms20-wcq.wcq-sat-prd-01.k8s.wistron.com/wms/wmexternal/AGVTask/FeedbackToWMS";
                string result = await HttpSendWMS(Url, JsonConvert.SerializeObject(twd));
                //string result = await new HTTPClientBll().HttpSend(Url, JsonConvert.SerializeObject(twd));

                var tfd = JsonConvert.DeserializeObject<LCS.Controllers.ToForestData>(result);
                if (tfd.flag == true) sif1.result = "成功";
                else sif1.result = "失败";
                sif1.responsecontent = result;

                return tfd.message;
            }
            catch (Exception e)
            {
                sif1.responsecontent = $"{e.Message}"; sif1.result = "失败";
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = e.Message, stacktrace = e.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });

                return "false";
            }
            finally
            {
                await new SysInterfaceBll().AddInterface(sif1);
            }
        }
        public async Task<string> HttpSendWMS(string Url, string json)
        {

            try
            {
                string result = await new HTTPClientBll().HttpSend(Url, json);
                ToForestData tfd = JsonConvert.DeserializeObject<ToForestData>(result);
                if (tfd == null)
                {
                    Thread.Sleep(500);
                    return await HttpSendWMS(Url, json);
                }
                else if (tfd.message.Contains("unique constraint (WMS.PK_WMSINVENTORY)"))//2个料框在同一秒内请求store in ，不符合WMS label ID 规则，森林系统重抛
                {
                    Thread.Sleep(500);
                    return await HttpSendWMS(Url, json);
                }
                return result;
            }
            catch (Exception e)
            {
                Thread.Sleep(500);
                return await HttpSendWMS(Url, json);
            }
        }

        private async void button7_Click(object sender, EventArgs e)
        {
            #region 一键取消料框分配
            string box = textBox12.Text;

            //正式任务触发失败，通知WMS取消分配信息
            string str = await CancelAllocationOfLocation(box);
            #endregion
            MessageBox.Show("结果为:" + str);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            //查询点位被任务占用的点位
            List<string> usercallcodes = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { occupy = 1 }).Select(o => o.usercallcode).ToList();
            List<taskrelationship> trss = new TaskRelationshipSqlBll().QueryTaskRelationshipExp(new taskrelationship { isdone = "未完成" });

            // 找出strs中完全不包含X和Y的剩余元素
            var excludableValues = trss.SelectMany(t => new string[] { t.startpoint, t.endpoint }).ToHashSet(); // 将X和Y值存入一个HashSet
            var usercallcodeList = usercallcodes.Where(u => !excludableValues.Contains(u)).ToList(); // 找出strs中不在HashSet中的值

            List<rackcellinfo> rs = new List<rackcellinfo>();
            List<rackcellinfo> rcis = new RackCellSqlBll().QueryUserCallCodeExpList(usercallcodeList);
            foreach (var rci in rcis)
            {
                rci.occupy = 2;
                rs.Add(rci);
            }
            int i = new RackCellSqlBll().UpdateRackCellList(rs);
            MessageBox.Show($"已经修正{i}条数据");
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox9.Text))
            {
                MessageBox.Show("请在本按钮左边的文本框内输入想查询的货架编号");
            }
            else
            {
                List<rackcellinfo> rs = new List<rackcellinfo>();

                List<boxcellusn> bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsn();
                List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();
                //查询点位有机台的的点位
                List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExpFuzzy(new rackcellinfo { rackcell = textBox9.Text, status = 1 });
                foreach (var rci in rcis)
                {
                    List<boxrackcell> brcs = brcList.Where(o => o.rackcell == rci.rackcell).ToList();
                    foreach (var brc in brcs)
                    {
                        List<boxcellusn> bcus = bcuList.Where(o => o.box == brc.box).Where(o => !string.IsNullOrEmpty(o.usn)).ToList();
                        if (bcus.Count() == 0)
                        {
                            rci.status = 2;
                            rs.Add(rci);
                        }
                    }
                }

                int i = new RackCellSqlBll().UpdateRackCellList(rs);
                MessageBox.Show($"已经修正{i}条数据");
            }
        }
    }

    public class aa
    {
        public string AGVGroup;
        public string TaskId;
        public string CommandType;
        public string TaskType;
        public object Data;

    }
    public class bb
    {
        public object USNExtendInfos { get; set; }
        public bool PackingSlipFlag { get; set; }
        public string Plant { get; set; }
        public string Area { get; set; }
        public string Warehouse { get; set; }
        public string Box { get; set; }
        public string BoxCell { get; set; }
        public string USN { get; set; }
    }

    public class cc
    {
        /// <summary>
        /// 访问WMS获取LCS区域
        /// </summary>
        /// <param name="bcuList"></param>
        /// <param name="box"></param>
        /// <returns></returns>
        public async Task<bool> AccessWMStoObtainLocation()
        {
            Thread.Sleep(1000);
            await Task.Run(async () =>
           {
               int i = 1;
               int j = 2;
               var c = i + j;
               List<boxcellusn> bcuList = new List<boxcellusn>();
               boxrackcell brc = new boxrackcell();
               await CallOther.Instance.AccessWMStoObtainLocation(bcuList, brc);
               Console.WriteLine("c:" + c);
           });
            return true;
        }

    }
}
