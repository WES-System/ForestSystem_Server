using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MechanicalArmUpperComputer
{
    public partial class HttpClientTest : Form
    {
        public int Armtesti = 0;
        public int WXTesti = 0;
        public int AllocateBoxi = 0;

        private System.Threading.Timer timer; // 定时器对象
        private const int Interval = 100;

        public HttpClientTest()
        {
            InitializeComponent();
            // 初始化定时器（首次触发延迟=Interval，后续间隔=Interval）
            timer = new System.Threading.Timer(TimerCallback, null, Timeout.Infinite, Interval);
        }
        // 定时器回调方法（在后台线程执行）
        private void TimerCallback(object state)
        {
            try
            {
                // 通过Invoke安全访问UI线程
                if (button3.InvokeRequired)
                {
                    button3.Invoke(new Action(() =>
                    {
                        button3.PerformClick(); // 触发点击事件
                    }));
                }
                else
                {
                    button3.PerformClick();
                }
            }
            catch (Exception ee)
            {

            }
        }


        private async void button1_Click(object sender, EventArgs e)
        {

            try
            {
                timer.Change(0, Interval); // 立即开始，间隔100mm
            }
            catch (Exception ee)
            {
                MessageBox.Show($"定时任务开启失败:{ee.Message}");
            }
            finally
            {
                MessageBox.Show("开启成功");
            }
        }




        public async Task<string> HttpSendWMS(string Url, string json)
        {

            try
            {
                string result = await new HTTPClientBll().HttpSend(Url, json);

                return result;
            }
            catch (Exception e)
            {
                Thread.Sleep(500);
                return await HttpSendWMS(Url, json);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                timer.Change(Timeout.Infinite, Interval); // 停止计时
            }
            catch (Exception ee)
            {
                MessageBox.Show($"定时任务停止失败:{ee.Message}");
            }
            finally
            {
                MessageBox.Show("停止成功");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                string usn = "Arm" + Armtesti;
                string url = "http://10.60.209.51:11111/Wincc/ArmTest";

                string json = "{\"usn\":\"" + usn + "\",\"barcode\":null,\"PackMachineNo\":\"\",\"Point\":\"\"}";
                string result = await HttpSendWMS(url, json);
                Armtesti++;

                richTextBox1.Invoke(new Action(() =>
                {
                    richTextBox1.Text += usn + ":" + result + "\r\n";
                }));
            });
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                string usn = "Arm" + WXTesti;
                string url = "http://10.60.209.51:11111/Wincc/AnnounceWX";

                string json = "{\"usn\":\""+usn+"\",\"wxres\":\"wxok-"+usn+"\"}";
                string result = await HttpSendWMS(url, json);
                WXTesti++;

                richTextBox1.Invoke(new Action(() =>
                {
                    richTextBox1.Text += json + "\r\n";
                }));
            });
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            List<Model.configip> ciList = new ConfigIPSqlBll().QueryConfigIP();
            Model.configip AutoPacking1ip = ciList.Where(o => o.ipname == "ZDDDJ1").FirstOrDefault();
            if (AutoPacking1ip == null) { AutoPacking1ip = new Model.configip(); AutoPacking1ip.ip = "127.0.0.1"; AutoPacking1ip.port = 1111; }
            string url = "http://" + AutoPacking1ip.ip + ":" + AutoPacking1ip.port + "/API/StackingTask/";
        }
    }
}
