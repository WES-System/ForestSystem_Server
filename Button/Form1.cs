using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Button
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            string Url = "http://10.60.209.99:22222/External/TaskStartTest2?PackMethod=PLT";
            string data = string.Empty;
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

        private async void button2_Click(object sender, EventArgs e)
        {
            string Url = "http://10.60.209.99:22222/External/TaskStartTest2?PackMethod=CTN";
            string data = string.Empty;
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
    }
}
