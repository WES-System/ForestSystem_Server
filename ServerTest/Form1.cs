using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using CsvHelper;
using log4net;
using Newtonsoft.Json;

namespace ServerTest
{
    public partial class Form1 : Form
    {
        //public static Thread thread1;
        //public static Thread thread2;
        //public static Thread thread3;
        //public static Thread thread4;
        //public static Thread thread5;
        //public static Thread thread6;
        //public static Thread thread7;
        /// <summary>
        /// 目标IP
        /// </summary>
        static string IP = System.Configuration.ConfigurationManager.AppSettings["HttpClientIP"];
        /// <summary>
        /// 目标端口
        /// </summary>
        static string Port = System.Configuration.ConfigurationManager.AppSettings["HttpClientPort"];
        /// <summary>
        /// 次数
        /// </summary>
        static int i1 = 0;
        static int i2 = 0;
        static int i3 = 0;
        static int i4 = 0;
        static int i5 = 0;
        static int i6 = 0;
        static int i7 = 0;
        static int i8 = 0;
        /// <summary>
        /// 添加当前Log接口
        /// </summary>
        public ILog Logger { get; set; } = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType.Name);
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //System.Windows.Forms.Timer timer1 = new System.Windows.Forms.Timer { Interval = 1000 };
            //timer1.Start();
            //timer1.Tick += DAB1_Timer_Tick;

            //System.Windows.Forms.Timer timer2 = new System.Windows.Forms.Timer { Interval = 5000 };
            //timer2.Start();
            //timer2.Tick += DAB2_Timer_Tick;

            //System.Windows.Forms.Timer timer4 = new System.Windows.Forms.Timer { Interval = 5000 };
            //timer4.Start();
            //timer4.Tick += DAB4_Timer_Tick;

            //System.Windows.Forms.Timer timer5 = new System.Windows.Forms.Timer { Interval = 5000 };
            //timer5.Start();
            //timer5.Tick += DAB5_Timer_Tick;

            //System.Windows.Forms.Timer timer6 = new System.Windows.Forms.Timer { Interval = 5000 };
            //timer6.Start();
            //timer6.Tick += DAB6_Timer_Tick;

            //System.Windows.Forms.Timer timer7 = new System.Windows.Forms.Timer { Interval = 5000 };
            //timer7.Start();
            //timer7.Tick += DAB7_Timer_Tick;

            //System.Windows.Forms.Timer timer8 = new System.Windows.Forms.Timer { Interval = 5000 };
            //timer8.Start();
            //timer8.Tick += DAB8_Timer_Tick;
        }

        private async void DAB1_Timer_Tick(object sender, EventArgs e)
        {
            string Func = "/External/SyncPackingUsnInfo";
            //string Func = "/External/InformMoveOutOOBLocation";

            PackingUsnInfo pui = new PackingUsnInfo();
            pui.locationInfoForWMS = new SFCSForWMS();
            pui.locationInfoForWMS.FullPalletQty = 0;
            pui.locationInfoForWMS.TotalSoQtyByKey = 0;
            pui.Plant = "F310";
            pui.USN = "1S20TLS0G105PW00SNV3" + i1;
            pui.So = "0111963855" + new Random().Next(0, 1);
            pui.Motype = "ZCTO";
            pui.StoreLoc = "W101";
            pui.Upn = "20TLS0G105";
            pui.BatchId = "";
            pui.Mcid = "";
            pui.Area = "Exception";
            pui.Key = "MO|SO";
            pui.LastUsnFlag = "";
            pui.OnlyOneUsnFlag = "";
            pui.PackingSlip = "";
            pui.PackingType = "";
            pui.CartonId = "";
            pui.UsnQtyByCarton = 1;
            pui.QtyPer = 16;
            pui.SpecialUpnFlag = "N";
            pui.Line = "DAB1";
            pui.Mo = "000038274062";
            pui.ModelFamily = "4PD0JP010001";

            i1++;
            string data = JsonConvert.SerializeObject(pui);
            string url = IP + ":" + Port + Func;
            string res = await new HTTPClientBll().HttpSend(url, data);
            SetMessage(res);
        }

        private async void DAB2_Timer_Tick(object sender, EventArgs e)
        {
            //string Func = "/External/SyncPackingUsnInfo";
            string Func = "/External/InformMoveOutOOBLocation";

            PackingUsnInfo pui = new PackingUsnInfo();
            pui.locationInfoForWMS = new SFCSForWMS();
            pui.locationInfoForWMS.FullPalletQty = 0;
            pui.locationInfoForWMS.TotalSoQtyByKey = 0;
            pui.Plant = "F310";
            pui.USN = "2S20TLS0G105PW00SNV3" + i2;
            pui.So = "0111963855" + new Random().Next(0, 1);
            pui.Motype = "ZCTO";
            pui.StoreLoc = "W101";
            pui.Upn = "20TLS0G105";
            pui.BatchId = "";
            pui.Mcid = "";
            pui.Area = "Exception";
            pui.Key = "MO|SO";
            pui.LastUsnFlag = "";
            pui.OnlyOneUsnFlag = "";
            pui.PackingSlip = "";
            pui.PackingType = "";
            pui.CartonId = "";
            pui.UsnQtyByCarton = 1;
            pui.QtyPer = 16;
            pui.SpecialUpnFlag = "N";
            pui.Line = "DAB2";
            pui.Mo = "000038274062";
            pui.ModelFamily = "4PD0JP010001";

            i2++;
            string data = JsonConvert.SerializeObject(pui);
            string url = IP + ":" + Port + Func;
            string res = await new HTTPClientBll().HttpSend(url, data);
            SetMessage(res);
        }

        private async void DAB3_Timer_Tick(object sender, EventArgs e)
        {
            //string Func = "/External/SyncPackingUsnInfo";
            string Func = "/External/InformMoveOutOOBLocation";

            PackingUsnInfo pui = new PackingUsnInfo();
            pui.locationInfoForWMS = new SFCSForWMS();
            pui.locationInfoForWMS.FullPalletQty = 0;
            pui.locationInfoForWMS.TotalSoQtyByKey = 0;
            pui.Plant = "F310";
            pui.USN = "3S20TLS0G105PW00SNV3" + i3;
            pui.So = "0111963855" + new Random().Next(0, 1);
            pui.Motype = "ZCTO";
            pui.StoreLoc = "W101";
            pui.Upn = "20TLS0G105";
            pui.BatchId = "";
            pui.Mcid = "";
            pui.Area = "Exception";
            pui.Key = "MO|SO";
            pui.LastUsnFlag = "";
            pui.OnlyOneUsnFlag = "";
            pui.PackingSlip = "";
            pui.PackingType = "";
            pui.CartonId = "";
            pui.UsnQtyByCarton = 1;
            pui.QtyPer = 16;
            pui.SpecialUpnFlag = "N";
            pui.Line = "DAB3";
            pui.Mo = "000038274062";
            pui.ModelFamily = "4PD0JP010001";

            i3++;
            string data = JsonConvert.SerializeObject(pui);
            string url = IP + ":" + Port + Func;
            await new HTTPClientBll().HttpSend(url, data);
        }

        private async void DAB4_Timer_Tick(object sender, EventArgs e)
        {
            //string Func = "/External/SyncPackingUsnInfo";
            string Func = "/External/InformMoveOutOOBLocation";

            PackingUsnInfo pui = new PackingUsnInfo();
            pui.locationInfoForWMS = new SFCSForWMS();
            pui.locationInfoForWMS.FullPalletQty = 0;
            pui.locationInfoForWMS.TotalSoQtyByKey = 0;
            pui.Plant = "F310";
            pui.USN = "4S20TLS0G105PW00SNV3" + i4;
            pui.So = "0111963855" + new Random().Next(0, 1);
            pui.Motype = "ZCTO";
            pui.StoreLoc = "W101";
            pui.Upn = "20TLS0G105";
            pui.BatchId = "";
            pui.Mcid = "";
            pui.Area = "Exception";
            pui.Key = "MO|SO";
            pui.LastUsnFlag = "";
            pui.OnlyOneUsnFlag = "";
            pui.PackingSlip = "";
            pui.PackingType = "";
            pui.CartonId = "";
            pui.UsnQtyByCarton = 1;
            pui.QtyPer = 16;
            pui.SpecialUpnFlag = "N";
            pui.Line = "DAB4";
            pui.Mo = "000038274062";
            pui.ModelFamily = "4PD0JP010001";

            i4++;
            string data = JsonConvert.SerializeObject(pui);
            string url = IP + ":" + Port + Func;
            string res = await new HTTPClientBll().HttpSend(url, data);
            SetMessage(res);
        }

        private async void DAB5_Timer_Tick(object sender, EventArgs e)
        {
            //string Func = "/External/SyncPackingUsnInfo";
            string Func = "/External/InformMoveOutOOBLocation";

            PackingUsnInfo pui = new PackingUsnInfo();
            pui.locationInfoForWMS = new SFCSForWMS();
            pui.locationInfoForWMS.FullPalletQty = 0;
            pui.locationInfoForWMS.TotalSoQtyByKey = 0;
            pui.Plant = "F310";
            pui.USN = "5S20TLS0G105PW00SNV3" + i5;
            pui.So = "0111963855" + new Random().Next(0, 1);
            pui.Motype = "ZCTO";
            pui.StoreLoc = "W101";
            pui.Upn = "20TLS0G105";
            pui.BatchId = "";
            pui.Mcid = "";
            pui.Area = "Exception";
            pui.Key = "MO|SO";
            pui.LastUsnFlag = "";
            pui.OnlyOneUsnFlag = "";
            pui.PackingSlip = "";
            pui.PackingType = "";
            pui.CartonId = "";
            pui.UsnQtyByCarton = 1;
            pui.QtyPer = 16;
            pui.SpecialUpnFlag = "N";
            pui.Line = "DAB5";
            pui.Mo = "000038274062";
            pui.ModelFamily = "4PD0JP010001";

            i5++;
            string data = JsonConvert.SerializeObject(pui);
            string url = IP + ":" + Port + Func;
            string res = await new HTTPClientBll().HttpSend(url, data);
            SetMessage(res);
        }

        private async void DAB6_Timer_Tick(object sender, EventArgs e)
        {
            //string Func = "/External/SyncPackingUsnInfo";
            string Func = "/External/InformMoveOutOOBLocation";

            PackingUsnInfo pui = new PackingUsnInfo();
            pui.locationInfoForWMS = new SFCSForWMS();
            pui.locationInfoForWMS.FullPalletQty = 0;
            pui.locationInfoForWMS.TotalSoQtyByKey = 0;
            pui.Plant = "F310";
            pui.USN = "6S20TLS0G105PW00SNV3" + i6;
            pui.So = "0111963855" + new Random().Next(0, 1);
            pui.Motype = "ZCTO";
            pui.StoreLoc = "W101";
            pui.Upn = "20TLS0G105";
            pui.BatchId = "";
            pui.Mcid = "";
            pui.Area = "Exception";
            pui.Key = "MO|SO";
            pui.LastUsnFlag = "";
            pui.OnlyOneUsnFlag = "";
            pui.PackingSlip = "";
            pui.PackingType = "";
            pui.CartonId = "";
            pui.UsnQtyByCarton = 1;
            pui.QtyPer = 16;
            pui.SpecialUpnFlag = "N";
            pui.Line = "DAB6";
            pui.Mo = "000038274062";
            pui.ModelFamily = "4PD0JP010001";

            i6++;
            string data = JsonConvert.SerializeObject(pui);
            string url = IP + ":" + Port + Func;
            string res = await new HTTPClientBll().HttpSend(url, data);
            SetMessage(res);
        }

        private async void DAB7_Timer_Tick(object sender, EventArgs e)
        {
            //string Func = "/External/SyncPackingUsnInfo";
            string Func = "/External/InformMoveOutOOBLocation";

            PackingUsnInfo pui = new PackingUsnInfo();
            pui.locationInfoForWMS = new SFCSForWMS();
            pui.locationInfoForWMS.FullPalletQty = 0;
            pui.locationInfoForWMS.TotalSoQtyByKey = 0;
            pui.Plant = "F310";
            pui.USN = "7S20TLS0G105PW00SNV3" + i7;
            pui.So = "0111963855" + new Random().Next(0, 1);
            pui.Motype = "ZCTO";
            pui.StoreLoc = "W101";
            pui.Upn = "20TLS0G105";
            pui.BatchId = "";
            pui.Mcid = "";
            pui.Area = "Exception";
            pui.Key = "MO|SO";
            pui.LastUsnFlag = "";
            pui.OnlyOneUsnFlag = "";
            pui.PackingSlip = "";
            pui.PackingType = "";
            pui.CartonId = "";
            pui.UsnQtyByCarton = 1;
            pui.QtyPer = 16;
            pui.SpecialUpnFlag = "N";
            pui.Line = "DAB7";
            pui.Mo = "000038274062";
            pui.ModelFamily = "4PD0JP010001";

            i7++;
            string data = JsonConvert.SerializeObject(pui);
            string url = IP + ":" + Port + Func;
            string res = await new HTTPClientBll().HttpSend(url, data);
            SetMessage(res);
        }

        private async void DAB8_Timer_Tick(object sender, EventArgs e)
        {
            string Func = "/External/MoveOutTask";
            //string Func = "/External/InformMoveOutOOBLocation";


            MoveOutTaskInfo moti1 = new MoveOutTaskInfo();
            moti1.SnInfos = new List<SNInfo>();

            moti1.MessageID = "2024051540282800101" + i8;
            moti1.Plant = "F716";
            for (int j = 0; j < 4; j++)
            {
                var tasks = new SNInfo();
                tasks.SubTaskID = i8 + j.ToString();
                tasks.SubTaskInfo = new List<SubTaskInfo>();
                for (int i = 0; i < 50; i++)
                {
                    var usn = new SubTaskInfo { USN = "SN00" + i, Priority = j, PN = "PN001", BoxCell = "09P5118", RackCell = "09P5118" };
                    tasks.SubTaskInfo.Add(usn);
                }
                moti1.SnInfos.Add(tasks);
            }
            moti1.PalletType = "B";
            moti1.Diagram = "1";
            moti1.FillerPN = "168491000-5166";
            moti1.CTNData = new CTNData()
            {
                FourInOneCartonQty = "1",
                FourInOneCartonPN = "41PN.0001",
                ThreeInOneCartonQty = "3",
                ThreeInOneCartonPN = "31PN.0001",
                TwoInOneCartonQty = "",
                TwoInOneCartonPN = "",
                OneInOneCartonQty = "",
                OneInOneCartonPN = ""
            };


            i8++;
            string data = JsonConvert.SerializeObject(moti1);
            string url = IP + ":" + Port + Func;
            string res = await new HTTPClientBll().HttpSend(url, data);
            SetMessage(res);
        }
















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

        private void button1_Click(object sender, EventArgs e)
        {
            var csvPath1 = @"209.60_usercallcode_box.csv";
            var csvPath2 = @"209.74_usercallcode_box.csv";

            var data1 = ReadCsv<CsvData>(csvPath1);
            var data2 = ReadCsv<CsvData>(csvPath2);

            var diff1 = data1.Except(data2, new CsvDataComparer()).ToList();
            var diff2 = data2.Except(data1, new CsvDataComparer()).ToList();

            Console.WriteLine("60有而74没有:");
            foreach (var item in diff1)
            {
                Console.WriteLine($"ID: {item.usercallcode}, Name: {item.box}");
            }

            Console.WriteLine("\n74有而60没有:");
            foreach (var item in diff2)
            {
                Console.WriteLine($"ID: {item.usercallcode}, Name: {item.box}");
            }
        }

        public static List<T> ReadCsv<T>(string path) where T : class, new()
        {
            using (var reader = new StreamReader(path))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                var records = csv.GetRecords<T>().ToList();
                return records;
            }
        }
    }

    public class CsvData
    {
        public string usercallcode { get; set; }
        public string box { get; set; }
    }



    public class CsvDataComparer : IEqualityComparer<CsvData>
    {
        public bool Equals(CsvData x, CsvData y)
        {
            if (x == null || y == null) return false; // 或者根据实际需要处理null情况
            return x.usercallcode == y.usercallcode && x.box == y.box; // 根据实际需要比较的字段调整此逻辑
        }
        public int GetHashCode(CsvData obj) => obj.usercallcode.GetHashCode() ^ obj.box.GetHashCode(); // 根据实际需要比较的字段调整此逻辑的哈希计算方式。注意，这里使用了XOR操作。对于更复杂的对象，可能需要更复杂的哈希组合策略。
    }





























    /// <summary>
    /// For码垛码垛机自动放料入料框，SFCS抛送机台基本资讯和分区结果给森林系统的信息集合
    /// </summary>
    public class PackingUsnInfo
    {
        /// <summary>
        /// 给到WMS的数据
        /// </summary>
        public SFCSForWMS locationInfoForWMS { get; set; }
        /// <summary>
        /// 厂别
        /// </summary>
        public string Plant { get; set; }
        /// <summary>
        /// 机台序列号(Unit Serial Number)
        /// </summary>
        public string USN { get; set; }
        /// <summary>
        /// 销售订单号(Sales order)
        /// </summary>
        public string So { get; set; }
        /// <summary>
        /// MO的类型(Motype)
        /// 它的值都是4码，代表这个MO是什么类型。例如：ZMPR=>rework mo, ZBTO=>Normal MO-F/A(BTO)
        /// </summary>
        public string Motype { get; set; }
        /// <summary>
        /// 库别(Store Location) 例如：W101 ,W102
        /// </summary>
        public string StoreLoc { get; set; }
        /// <summary>
        /// 外箱料号(Unit Part Number)
        /// </summary>
        public string Upn { get; set; }
        /// <summary>
        /// (Batchid)-----------(BatchNO?)
        /// </summary>
        public string BatchId { get; set; }
        /// <summary>
        /// 集货地
        /// </summary>
        public string Mcid { get; set; }
        /// <summary>
        /// OOB通过Area来区分:比如:"CTN",且会包含error信息
        /// </summary>
        public string Area { get; set; }
        /// <summary>
        /// "Key":"UPN | BATCHID"
        /// </summary>
        public string Key { get; set; }
        /// <summary>
        /// "LastUsnFlag":"Y"
        /// By key 检查是否是最后一台
        /// </summary>
        public string LastUsnFlag { get; set; }
        /// <summary>
        /// By key 判断仅1台还是多台
        /// "OnlyUsnQtyFlag":"0.Y"
        /// </summary>
        public string OnlyOneUsnFlag { get; set; }
        /// <summary>
        /// 是否属于PackingSlip
        /// "PackingSlip":"Y"
        /// </summary>
        public string PackingSlip { get; set; }
        /// <summary>
        /// 一包一还是多合一(Packing Type)
        /// S/M(Single pack / Multiple pack)
        /// </summary>
        public string PackingType { get; set; }
        /// <summary>
        /// Carton ID
        /// “CartonId":"CT20240409XXX"
        /// </summary>
        public string CartonId { get; set; }
        /// <summary>
        /// carton的数量
        /// "UsnQtyByCarton":5
        /// </summary>
        public int UsnQtyByCarton { get; set; }
        /// <summary>
        /// 一个carton里面有多少机台
        /// 这是一个standard数据
        /// </summary>
        public int QtyPer { get; set; }
        /// <summary>
        /// 机台是否是特殊料号的
        /// 是的话key值是不带SO的
        /// </summary>
        public string SpecialUpnFlag { get; set; }
        /// <summary>
        /// "Line":"A01"
        /// </summary>
        public string Line { get; set; }
        /// <summary>
        /// MO工单
        /// </summary>
        public string Mo { get; set; }
        /// <summary>
        /// 机种
        /// </summary>
        public string ModelFamily { get; set; }
    }
    public class SFCSForWMS
    {
        /// <summary>
        /// LMS base data,放满栈板一层的机台数量
        /// </summary>
        public int FullPalletQty { get; set; }
        /// <summary>
        /// By Key 值机台总量
        /// </summary>
        public int TotalSoQtyByKey { get; set; }
    }


    /// <summary>
    /// LMS计算完出库任务后，通知森林系统搬运机台出库的任务集合
    /// </summary>
    public class MoveOutTaskInfo
    {
        /// <summary>
        /// 呼叫的流水号
        /// </summary>
        public string MessageID { get; set; }
        /// <summary>
        /// 厂别
        /// </summary>
        public string Plant { get; set; }
        /// <summary>
        /// 出库类型
        /// 1:有DN满板(byDN)
        /// 2:有DN满层
        /// 3:有DN散箱
        /// 4:有DN CTN打包出库
        /// 5:无DN满板(by料号)
        /// 6.自动码板
        /// 7.手动码板
        /// 8.手工出库
        /// </summary>
        public int MoveOutType { get; set; }
        /// <summary>
        /// DN号码
        /// </summary>
        public string DN { get; set; }
        /// <summary>
        /// 满板/满层的数量(例如20个满板，20个满层)
        /// </summary>
        public int PalletQty { get; set; }
        /// <summary>
        /// 满板时放单个栈板的层数
        /// 满层时放整个栈板的层数
        /// </summary>
        public int Layer { get; set; }
        /// <summary>
        /// 单层的台数
        /// </summary>
        public int QtyPerLayer { get; set; }
        /// <summary>
        /// SN总数量
        /// </summary>
        public int SnQty { get; set; }
        /// <summary>
        /// 任务信息包含所有的USN
        /// </summary>
        public List<SNInfo> SnInfos { get; set; }
        /// <summary>
        /// 栈板类型
        /// </summary>
        public string PalletType { get; set; }
        /// <summary>
        /// 堆叠图
        /// </summary>
        public string Diagram { get; set; }
        /// <summary>
        /// 填充物料号
        /// </summary>
        public string FillerPN { get; set; }
        /// <summary>
        /// MoveType=3/4时有值(有DN)
        /// Overpack Carton的详情:
        /// 如
        /// "4in1CartonQty": "2",
        /// "4in1CartonPN": "41PN.0001",
        /// 意为
        /// 有2个4和1 Carton，
        /// 4和1 Carton的外箱料号是41PN.0001
        /// </summary>
        public CTNData CTNData { get; set; }
    }
    public class SNInfo
    {
        /// <summary>
        /// LMS出库任务ID
        /// </summary>
        public string SubTaskID { get; set; }
        /// <summary>
        /// 出库任务优先级
        /// </summary>
        public int Priority { get; set; }
        /// <summary>
        /// LMS出库任务机台USN
        /// </summary>
        public List<SubTaskInfo> SubTaskInfo { get; set; }
    }
    public class SubTaskInfo
    {
        /// <summary>
        /// 机台USN
        /// </summary>
        public string USN { get; set; }
        /// <summary>
        /// 任务优先级
        /// </summary>
        public int Priority { get; set; }
        /// <summary>
        /// 外箱料号
        /// </summary>
        public string PN { get; set; }
        /// <summary>
        /// 料框储位
        /// </summary>
        public string BoxCell { get; set; }//BOXID { get; set; }
        /// <summary>
        /// 货架储位
        /// </summary>
        public string RackCell { get; set; }//RackID { get; set; }
    }
    /// <summary>
    /// MoveType=3/4时有值(有DN)
    /// Overpack Carton的详情:
    /// 如
    /// "4in1CartonQty": "2",
    /// "4in1CartonPN": "41PN.0001",
    /// 意为
    /// 有2个4和1 Carton，
    /// 4和1 Carton的外箱料号是41PN.0001
    /// </summary>
    public class CTNData
    {
        /// <summary>
        /// 4in1CartonQty (4合1的个数)
        /// </summary>
        public string FourInOneCartonQty { get; set; }
        /// <summary>
        /// 4in1CartonPN (4合1的外箱料号)
        /// </summary>
        public string FourInOneCartonPN { get; set; }
        /// <summary>
        /// 3in1CartonQty (3合1的个数)
        /// </summary>
        public string ThreeInOneCartonQty { get; set; }
        /// <summary>
        /// 3in1CartonPN (3合1的外箱料号)
        /// </summary>
        public string ThreeInOneCartonPN { get; set; }
        /// <summary>
        /// 2in1CartonQty (2合1的个数)
        /// </summary>
        public string TwoInOneCartonQty { get; set; }
        /// <summary>
        /// 2in1CartonPN (2合1的外箱料号)
        /// </summary>
        public string TwoInOneCartonPN { get; set; }
        /// <summary>
        /// 1in1CartonQty (1合1的个数)
        /// </summary>
        public string OneInOneCartonQty { get; set; }
        /// <summary>
        /// 1in1CartonQty (1合1的外箱料号)
        /// </summary>
        public string OneInOneCartonPN { get; set; }
    }


}
