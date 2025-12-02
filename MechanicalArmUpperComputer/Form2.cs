using BLL;
using Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MechanicalArmUpperComputer
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            #region 批量清除usn数据
            //string usnss = richTextBox1.Text;

            //List<string> usns = usnss.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries)
            //            .Select(s => s.Trim())
            //            .Where(s => !string.IsNullOrEmpty(s))
            //            .ToList();


            //sysoperationlog log = new sysoperationlog { operationusers = "服务端小工具", operationmodel = "手动批量作业", operating = "手动取消分配料框", operatingtime = DateTime.UtcNow };

            //int i = 0; int j = 0;
            //try
            //{
            //    string usnlog = string.Empty;
            //    List<boxcellusn> bcuss = new List<boxcellusn>();
            //    List<usnallocationrecord> uarss = new List<usnallocationrecord>();
            //    foreach (var usn in usns)
            //    {
            //        #region 清空原分配数据
            //        Dictionary<string, object> dd = new Dictionary<string, object>(); dd.Add("boxcell", "");
            //        i = new USNSqlBll().UpdateUSNObj(dd, "usn", usn);
            //        List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { usn = usn });
            //        string boxcell = string.Empty;
            //        foreach (var i1 in bcus)
            //        {
            //            boxcell = i1.boxcell;
            //            i1.usn = "";
            //            i1.isok = false;

            //            bcuss.Add(i1);
            //            //j = new BoxCellUsnSqlBll().UpdateBoxCellUsn(i1);
            //        }

            //        #endregion

            //        #region 顺便清空usn分配记录表, 以便于下一次回流后，可以重新分配料框储位
            //        usnallocationrecord uar = new UsnAllocationRecordSqlBll().QueryUsnAllocationRecordExp(new usnallocationrecord { usn = usn }).FirstOrDefault();
            //        if (uar != null)
            //        {
            //            uar.coordinaterack = "";
            //            uar.coordinaterackcell = "";
            //            uar.coordinatebox = "";
            //            uar.coordinateboxcell = "";
            //            uar.status = "取机台完成";
            //            uarss.Add(uar);
            //            //new UsnAllocationRecordSqlBll().UpdateUsnAllocationRecord(uar);
            //        }
            //        #endregion
            //        //if (!string.IsNullOrEmpty(usnlog)) usnlog += ",";
            //        //usnlog += usn;
            //    }

            //    j = new BoxCellUsnSqlBll().UpdateBoxCellUsnList(bcuss);

            //   int x = new UsnAllocationRecordSqlBll().UpdateUsnAllocationRecordList(uarss);

            //    log.operationlog = $"手动取消分配料框成功";
            //    log.result = "成功";
            //}
            //catch (Exception ee)
            //{
            //    await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = ee.Message, stacktrace = ee.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            //    log.operationlog = $"手动取消分配料框失败: {ee.Message}";
            //    log.result = "失败";
            //}
            //finally
            //{
            //    await new SysOperationLogBll().AddOperationLog(log);
            //}
            #endregion


            if (textBox1.Text.Contains("H"))
            {
                string rackcode = textBox1.Text;
                List<string> rackcelllist = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rack = rackcode }).Select(o => o.rackcell).ToList();
                List<boxrackcell> brcs = new BoxRackCellSqlBll().QueryBoxRackCellExpListr(rackcelllist).OrderBy(o => o.rackcell).ToList();

                RackDataModel rdm = new RackDataModel();
                pointinfo pi = new PointSqlBll().QueryPointExp(new pointinfo { rack = rackcode }).FirstOrDefault();
                rdm.rack = VirtualRack(pi, rackcode);
                //rdm.rack = rack;
                List<RackCell> rcs = new List<RackCell>();
                foreach (var brc in brcs)
                {
                    RackCell rc = new RackCell();
                    rc.rackcell = VirtualRackcell(pi, brc.rackcell);
                    Box box = new Box();
                    box.box = brc.box;
                    List<BoxCell> bcs = new List<BoxCell>();
                    List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = brc.box }).OrderBy(o => o.boxcell).ToList();
                    foreach (var bcu in bcus)
                    {
                        BoxCell bc = new BoxCell();
                        bc.boxcell = bcu.boxcell;
                        bc.usn = bcu.usn;
                        bcs.Add(bc);
                    }
                    box.boxcells = bcs;
                    rc.box = box;
                    rcs.Add(rc);
                }
                rdm.rackcells = rcs;
                rdm.sendtime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff");

                string data = JsonConvert.SerializeObject(rdm);
                richTextBox1.Text += data + "\r\n";
            }
            else if (textBox1.Text.Contains("K"))
            {
                string boxcode = textBox1.Text;

                List<boxrackcell> brcs = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = boxcode });
                if (brcs.Count() > 0)
                {
                    if (!string.IsNullOrEmpty(brcs.First().rackcell))
                    {
                        string rack = brcs.First().rackcell.Substring(0, 6);

                        RackDataModel rdm = new RackDataModel();
                        pointinfo pi = new PointSqlBll().QueryPointExp(new pointinfo { rack = rack }).FirstOrDefault();
                        rdm.rack = VirtualRack(pi, rack);

                        List<RackCell> rcs = new List<RackCell>();
                        foreach (var brc in brcs)
                        {
                            RackCell rc = new RackCell();
                            rc.rackcell = VirtualRackcell(pi, brc.rackcell);
                            Box box = new Box();
                            box.box = brc.box;
                            List<BoxCell> bcs = new List<BoxCell>();
                            List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = brc.box }).OrderBy(o => o.boxcell).ToList();
                            foreach (var bcu in bcus)
                            {
                                BoxCell bc = new BoxCell();
                                bc.boxcell = bcu.boxcell;
                                bc.usn = bcu.usn;
                                bcs.Add(bc);
                            }
                            box.boxcells = bcs;
                            rc.box = box;
                            rcs.Add(rc);
                        }
                        rdm.rackcells = rcs;
                        rdm.sendtime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff");

                        string data = JsonConvert.SerializeObject(rdm);
                        richTextBox1.Text += data + "\r\n";
                    }
                }
            }

        }


        public string VirtualRack(pointinfo pi, string oldrack)
        {
            string rack = string.Empty;
            if (pi != null)
            {
                if (pi.usercallcode == "LCS0148" || pi.usercallcode == "LCS0138")
                {
                    // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                    rack = "P00011";
                }
                else if (pi.usercallcode == "LCS0146" || pi.usercallcode == "LCS0139")//右侧位置
                {
                    // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                    rack = "P00012";
                }
                else
                {
                    //LCS0145是固定货架位置
                    rack = oldrack;
                }
            }
            return rack;
        }
        public string VirtualRackcell(pointinfo pi, string oldrackcell)
        {
            string rackcell = string.Empty;
            if (pi != null)
            {
                if (pi.usercallcode == "LCS0148")
                {
                    // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                    rackcell = string.Concat("P00011P6", oldrackcell.Substring(8));
                }
                else if (pi.usercallcode == "LCS0146")//右侧位置
                {
                    // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                    rackcell = string.Concat("P00012P6", oldrackcell.Substring(8));
                }
                else
                {
                    //LCS0145是固定货架位置
                    rackcell = oldrackcell;
                }
            }
            return rackcell;
        }
    }
}
