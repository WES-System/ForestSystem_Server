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
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static BLL.CallOther;

namespace MechanicalArmUpperComputer
{
    public partial class Form1 : Form
    {
        private readonly object _lockObj = new object();  // 必须使用引用类型

        private System.Threading.Timer timer2; // josjdao定时器对象
        private const int Interval2 = 8000; // 5秒间隔（毫秒）

        private System.Threading.Timer timer1; // josjdao定时器对象
        private const int Interval1 = 30000; // 10秒间隔（毫秒）

        private System.Threading.Timer timer; // 定时器对象
        private const int Interval = 120000; // 120秒间隔（毫秒）

        private System.Threading.Timer timer_car; // 定时器对象
        private const int Interval_car = 30000; // 10秒间隔（毫秒）

        private System.Threading.Timer timer_clear; // 定时器对象
        private const int Interval_clear = 3600000; // 3600秒间隔（毫秒）

        private static readonly SemaphoreSlim _car_semaphore = new SemaphoreSlim(1, 1); // 1 表示最大允许同时执行的线程数
        public Form1()
        {
            InitializeComponent();
            // 初始化定时器（首次触发延迟=Interval，后续间隔=Interval）
            timer = new System.Threading.Timer(TimerCallback, null, Timeout.Infinite, Interval);
            timer_car = new System.Threading.Timer(TimerCallback_car, null, Timeout.Infinite, Interval_car);
            timer1 = new System.Threading.Timer(TimerCallback_QueryCTU, null, Timeout.Infinite, Interval1);
            timer2 = new System.Threading.Timer(TimerCallback_QueryTally, null, Timeout.Infinite, Interval2);
            timer_clear = new System.Threading.Timer(TimerCallback_ClearBox, null, Timeout.Infinite, Interval_clear);
        }


        // 定时器回调方法（在后台线程执行）
        private void TimerCallback(object state)
        {
            try
            {
                // 通过Invoke安全访问UI线程
                if (button2.InvokeRequired)
                {
                    button2.Invoke(new Action(() =>
                    {
                        button2.PerformClick(); // 触发点击事件
                    }));
                }
                else
                {
                    button2.PerformClick();
                }
            }
            catch (Exception ee)
            {

            }
        }

        // 定时器回调方法（在后台线程执行）
        private void TimerCallback_car(object state)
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

        // 定时器回调方法（在后台线程执行）
        private void TimerCallback_QueryCTU(object state)
        {
            try
            {
                // 通过Invoke安全访问UI线程
                if (button12.InvokeRequired)
                {
                    button12.Invoke(new Action(() =>
                    {
                        button12.PerformClick(); // 触发点击事件
                    }));
                }
                else
                {
                    button12.PerformClick();
                }
            }
            catch (Exception ee)
            {

            }
        }

        // 定时器回调方法（在后台线程执行）
        private async void TimerCallback_QueryTally(object state)
        {
            #region 原逻辑
            try
            {
                int count1 = 0;
                int count2 = 0;
                int i = 0;
                List<rackcellinfo> rs = new List<rackcellinfo>();

                List<boxcellusn> bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsn();
                List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();
                //查询点位有机台的的点位
                List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExpFuzzy(new rackcellinfo { area = "Tally" });
                foreach (var rci in rcis)
                {
                    List<boxrackcell> brcs = brcList.Where(o => o.rackcell == rci.rackcell).ToList();
                    foreach (var brc in brcs)
                    {
                        List<boxcellusn> bcus = bcuList.Where(o => o.box == brc.box).Where(o => !string.IsNullOrEmpty(o.usn)).ToList();
                        if (bcus.Count() == 0)
                        {
                            if (rci.status == 1)
                            {
                                count1++;
                                rci.status = 2;
                                rs.Add(rci);
                            }
                        }
                        else
                        {
                            if (rci.status == 2)
                            {
                                count2++;
                                rci.status = 1;
                                rs.Add(rci);
                            }
                        }
                    }
                }
                if (rs.Count() > 0)
                {
                    i = new RackCellSqlBll().UpdateRackCellList(rs);
                }

                if (count1 > 0 || count2 > 0)
                {
                    await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "小工具", operationip = "xx", operationmodel = "修正Tally区域状态", operating = $"每{Interval2 / 1000}s定时判断", operationlog = $"已经修正{i}条数据，其中错误但无机台的数量为{count1}，其中错误但有机台的数量为{count2}", result = "成功", operatingtime = DateTime.UtcNow });
                }
            }
            catch (Exception ee)
            {

            }
            #endregion

            #region 测试用
            //ctuinfo ctu = CallOther.Instance.QueryIdleCTU("NewCtuTask_Out", "", 4);
            //if (ctu != null && !string.IsNullOrEmpty(ctu.ctu))
            //{
            //    try
            //    {
            //        for (int i = 0; i < 4; i++)
            //        {
            //            List<boxcellusn> bcuss = new BoxCellUsnSqlBll().QueryBoxCellUsn();

            //            rackcellinfo rci1 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rack = "M00009", occupy = 2 }).FirstOrDefault();
            //            rackcellinfo rci0 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rack = "H00421", occupy = 2 }).FirstOrDefault();

            //            boxrackcell boxrackcell = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci0.rackcell }).FirstOrDefault();
            //            if (boxrackcell != null)
            //            {
            //                rci0.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci0);
            //                rci1.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci1);

            //                bool boo = await CreateTasksNew(rci0, rci1, "Test_" + DateTime.Now.ToString("yyyyMMddHHmmssffff"), "M", boxrackcell, ctu.ctu, "FACTUPufAde");
            //            }
            //            else
            //            {
            //                rci0.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci0);
            //                await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.51", operationmodel = "触发RCS任务", operating = "满框搬运任务无满框", operationlog = $"rackcell为{rci0.rackcell}的仓位无绑定料框，已对其进行占用，禁止再次选中发车", result = "失败", operatingtime = DateTime.UtcNow });
            //            }
            //        }

            //    }
            //    catch (Exception)
            //    {

            //    }
            //    finally
            //    {
            //        ctu.flag = "N";
            //        new CtuInfoSqlBll().UpdateCtuInfo(ctu);
            //    }
            //}
            #endregion
        }


        // 定时器回调方法（在后台线程执行）
        private void TimerCallback_ClearBox(object state)
        {
            try
            {
                // 通过Invoke安全访问UI线程
                if (button11.InvokeRequired)
                {
                    button11.Invoke(new Action(() =>
                    {
                        button11.PerformClick(); // 触发点击事件
                    }));
                }
                else
                {
                    button11.PerformClick();
                }
            }
            catch (Exception ee)
            {

            }
        }

        // 开始定时触发
        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                timer.Change(0, Interval); // 立即开始，间隔120秒
                timer_car.Change(0, Interval_car); // 立即开始，间隔13秒
                timer1.Change(0, Interval1); // 立即开始，间隔10秒
                timer2.Change(0, Interval2); // 立即开始，间隔5秒
                timer_clear.Change(0, Interval_clear); // 立即开始，间隔10秒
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

        // 停止定时触发
        private void btnStop_Click(object sender, EventArgs e)
        {
            try
            {
                timer.Change(Timeout.Infinite, Interval); // 停止计时
                timer_car.Change(Timeout.Infinite, Interval_car); // 停止计时
                timer1.Change(Timeout.Infinite, Interval1); // 停止计时
                timer2.Change(Timeout.Infinite, Interval2); // 停止计时
                timer_clear.Change(Timeout.Infinite, Interval_clear); // 停止计时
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

        // 目标按钮的点击事件
        private void buttonToClick_Click(object sender, EventArgs e)
        {
            MessageBox.Show("按钮被触发！");
        }

        private void OnFormClosing(object sender, FormClosingEventArgs e)
        {
            timer?.Dispose();
            timer_car?.Dispose();
            timer1?.Dispose();
            timer2?.Dispose();
            timer_clear?.Dispose();
            base.OnFormClosing(e);
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (true)
            {
                #region 判定理货任务-手臂挑选部分是否触发（查询表里的料框是否全部到位）
                //if (rrrrr.Count() > 0)         //此料框理货任务存在
                //{
                //    string[] sArray = rrrrr.FirstOrDefault().tlist.Split(',');
                //    List<string> boxList = sArray.ToList();

                //    //相同的box传入不处理
                //    if (rrrrr.FirstOrDefault().isdone.Contains(trs.carriercode))
                //    {

                //    }
                //    else
                //    {
                //        rrrrr.FirstOrDefault().isdone += $",{trs.carriercode}";
                //        rrrrr.FirstOrDefault().count = rrrrr.FirstOrDefault().count - 1;
                //        new OutWarehouseSqlBll().UpdateOutWarehouse(rrrrr.FirstOrDefault());
                //        if (rrrrr.FirstOrDefault().count == 0)
                //        {

                //            #region 判断理货的料框里是否满4pcs的，有就直接close掉
                //            //副本遍历, 好删除数据
                //            // 根据传入的料框编号，查询料框内部的机台USN
                //            foreach (var item in boxList.ToList())
                //            {
                //                List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = item });
                //                //找出其中usn不为空的数据
                //                var count = bcus.Where(o => !string.IsNullOrEmpty(o.usn)).Count();
                //                //如果满4pcs
                //                if (count == 4)
                //                {
                //                    //查询对应box里的所有boxcell数据
                //                    List<boxcellusn> bcs = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = item });
                //                    //查询对应box里的rackcell数据
                //                    boxrackcell br = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = item }).FirstOrDefault();

                //                    #region [旧逻辑] CTU两两交换逻辑
                //                    //await CallOther.Instance.AccessWMStoObtainLocation(bcs, br, cfd: "NewCtuTask_Tally");
                //                    #endregion

                //                    //清掉该box
                //                    boxList.Remove(item);
                //                }
                //            }

                //            #endregion


                //            List<CallOther.TallyResult> trList = await CallOther.Instance.Tally(boxList);
                //            foreach (var item in trList)
                //            {
                //                string oldcell = item.oldboxcell.Substring(item.oldboxcell.Length - 2);
                //                string newcell = item.newboxcell.Substring(item.newboxcell.Length - 2);

                //                MessageBox.Show($"通知理货: tally|{item.usn}|{item.oldrackcell}|{oldcell}|{item.newrackcell}|{newcell}");
                //                //await CallOther.Instance.SendArmWindows(
                //                //    "通知理货",
                //                //    tallyip.ip,
                //                //    $"tally|{item.usn}|{item.oldrackcell}|{oldcell}|{item.newrackcell}|{newcell}"
                //                //    );
                //            }
                //            string strdata = string.Join(",", trList.Select(o => o.usn).ToList());
                //            //将理货usn转移的数据暂存起来
                //            await new OutWarehouseSqlBll().AddOutWarehouse(new outwarehouse { robottaskcode = "理货usn转移", tlist = strdata, count = trList.Count(), isdone = "N" });
                //            int q = new OutWarehouseSqlBll().DeleteOutWarehouse(rrrrr.FirstOrDefault());
                //        }
                //        else
                //        {

                //        }
                //    }
                //}
                #endregion
            }

            if (true)
            {
                List<string> boxs = textBox1.Text.Split(',').ToList();
                new InventoryOptimizer().OptimizeBoxes(boxs);
            }
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            //lock (_lockObj)  // 获取锁
            //{
            //rackcellinfo rrci = new rackcellinfo();
            //List<closeboxqueues> cbqList = new CloseBoxQueuesSqlBll().QueryCloseBoxQueues();
            List<closeboxqueues> cbqList = new CloseBoxQueuesSqlBll().QueryCloseBoxQueuesExp(new closeboxqueues { flag = "N" });
            foreach (var cbq in cbqList)
            {
                boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = cbq.box }).FirstOrDefault();
                if (brc != null)
                {
                    //rrci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell }).FirstOrDefault();
                    //查询对应box里的所有boxcell数据
                    List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = brc.box });
                    if (bcus.Count() > 0)
                    {
                        #region  [不清空，只跳过] 查找usn不为空，且未到位的usn数据，并将其清空
                        List<string> usns = bcus.Where(o => !string.IsNullOrEmpty(o.usn) && o.isok == false).Select(o => o.usn).ToList();
                        if (usns.Count > 0)
                        {
                            continue;
                        }
                        #endregion

                        //bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = item.box });
                        //usninfo ui = new USNSqlBll().QueryUSNExp(new usninfo { usn = bcuList.FirstOrDefault().usn }).FirstOrDefault();
                        boxcellusn bcu = bcus.Where(o => !string.IsNullOrEmpty(o.usn)).FirstOrDefault();
                        if (bcu != null)
                        {
                            usninfo ui = new USNSqlBll().QueryUSNExp(new usninfo { usn = bcu.usn }).FirstOrDefault();
                            if (ui != null)
                            {
                                if (ui.area.Contains("OOB"))
                                {
                                    sysoperationlog log = new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "构建OOB成对任务", operatingtime = DateTime.UtcNow };
                                    //初始点位
                                    rackcellinfo rci0 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell, occupy = 2 }).FirstOrDefault();
                                    //目标点位
                                    rackcellinfo rci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { area = ui.area, status = 2, occupy = 2 }).FirstOrDefault();
                                    //起点料框
                                    string box0 = brc.box;
                                    //目标料框
                                    string box1 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci.rackcell }).Select(o => o.box).FirstOrDefault();
                                    if (string.IsNullOrEmpty(box0))
                                    {
                                        log.operationlog = $"OOB任务当前box: {brc.box} 无对应的rackcell, 请检查"; log.result = "失败";
                                    }
                                    else if (rci0 == null)
                                    {
                                        log.operationlog = $"OOB任务当前box: {brc.box} 对应的rackcell: {brc.rackcell}被任务占用, 请检查"; log.result = "失败";
                                    }
                                    else if (rci == null)
                                    {
                                        log.operationlog = $"OOB任务目标点位为空，可能rackcell: {ui.area} 无空闲且安全的点位"; log.result = "失败";
                                    }
                                    else if (string.IsNullOrEmpty(box1))
                                    {
                                        log.operationlog = $"OOB任务请检查初始化数据: {rci.rackcell}货架仓位对应的box料框编号为空"; log.result = "失败";
                                    }
                                    else
                                    {
                                        Dictionary<string, object> dict = new Dictionary<string, object>();
                                        dict.Add("occupy", 1);
                                        //new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci.rackcell);
                                        //new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci0.rackcell);
                                        UpdateRackCellObj(dict, "rackcell", rci0.rackcell);
                                        UpdateRackCellObj(dict, "rackcell", rci.rackcell);
                                        string taskcodea = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                                        string ittaskcodea = "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                                        taskqueues tq = new taskqueues
                                        {
                                            taskcode = taskcodea,
                                            tasktype = "FACTUPufAde",
                                            usercallcodepath = JsonConvert.SerializeObject(new List<PositionCodePathNew>()),
                                            startpoint = rci0.usercallcode,
                                            endpoint = rci.usercallcode,
                                            cfd = "NewCtuTask_OOB",
                                            line = "",
                                            carriercode = brc.box,
                                            ittaskcode = ittaskcodea,
                                            ittasktype = "OOBCTU",
                                            flag = "N",
                                            priority = 1,
                                            starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                                        };
                                        await AddTaskQueues(tq);
                                        //task任务统计处理
                                        outtaskinfo taskinfo = new OutTaskSqlBll().QueryOutTaskExp(new outtaskinfo { ittaskcode = "00", carriercode = brc.box }).FirstOrDefault();
                                        if (taskinfo != null && !string.IsNullOrEmpty(taskinfo.carriercode))
                                        {
                                            taskinfo.subtaskid = taskcodea;
                                            taskinfo.ittaskcode = ittaskcodea;
                                            taskinfo.ittasktype = "OOBCTU";
                                            taskinfo.starttime = DateTime.UtcNow.AddHours(8);
                                            new OutTaskSqlBll().UpdateOutTask(taskinfo);
                                        }
                                        else
                                        {
                                            await AddOutTask(new outtaskinfo
                                            {
                                                subtaskid = taskcodea,
                                                ittaskcode = ittaskcodea,
                                                tasktype = "IN",
                                                ittasktype = "OOBCTU",
                                                carriertype = "box",
                                                carriercode = brc.box,
                                                taskusninfo = "",
                                                usnscount = 0,
                                                priority = 1,
                                                subtaskinfo = "",
                                                starttime = DateTime.UtcNow.AddHours(8),
                                                system = "WMS"
                                            });
                                        }
                                        //await CreatePairedTasks(rci0, rci, "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), "OOBCTU", box0, box1, brc);
                                        log.operationlog = $"OOB任务构建执行完成"; log.result = "成功";
                                    }
                                    await AddOperationLog(log);
                                    //await new SysOperationLogBll().AddOperationLog(log);
                                }
                                else
                                {
                                    #region [旧逻辑] 20251105.
                                    //string line = rrci != null ? rrci.device : "";
                                    if (!string.IsNullOrEmpty(cbq.line))
                                    {
                                        cbq.flag = "Y";
                                        new CloseBoxQueuesSqlBll().UpdateCloseBoxQueues(cbq);

                                        //回库任务不限4
                                        if (cbq.cfd.Contains("Back") || cbq.line.Contains("Packing"))
                                        {
                                            //超时close
                                            bool boo = await CallOther.Instance.AccessWMStoObtainLocation(bcus, brc, cfd: cbq.cfd, line: cbq.line);
                                            if (boo)
                                            {
                                                int i = new CloseBoxQueuesSqlBll().DeleteCloseBoxQueues(cbq);
                                            }
                                            else
                                            {
                                                cbq.flag = "N";
                                                new CloseBoxQueuesSqlBll().UpdateCloseBoxQueues(cbq);
                                            }
                                        }
                                        else
                                        {
                                            List<taskqueues> tqs = new TaskQueuesSqlBll().QueryTaskQueuesExp(new taskqueues { line = cbq.line });
                                            if (tqs.Count() < 4)
                                            {
                                                //超时close
                                                bool boo = await CallOther.Instance.AccessWMStoObtainLocation(bcus, brc, cfd: cbq.cfd, line: cbq.line);
                                                if (boo)
                                                {
                                                    int i = new CloseBoxQueuesSqlBll().DeleteCloseBoxQueues(cbq);
                                                }
                                                else
                                                {
                                                    cbq.flag = "N";
                                                    new CloseBoxQueuesSqlBll().UpdateCloseBoxQueues(cbq);
                                                }
                                            }
                                            else
                                            {
                                                cbq.flag = "N";
                                                new CloseBoxQueuesSqlBll().UpdateCloseBoxQueues(cbq);
                                            }
                                        }
                                    }
                                    #endregion
                                }
                            }
                        }
                        else
                        {
                            int i = new CloseBoxQueuesSqlBll().DeleteCloseBoxQueues(cbq);
                        }
                    }


                }
                else
                {
                    int i = new CloseBoxQueuesSqlBll().DeleteCloseBoxQueues(cbq);
                }
            }
            //}  // 自动释放锁
        }

        /// <summary>
        /// [BoxRackCellSqlBll] 持续修改，直至成功为止
        /// </summary>
        /// <param name="dict"></param>
        /// <param name="key"></param>
        /// <param name="obj"></param>
        public void UpdateBoxRackCell(boxrackcell brc)
        {
            int i = new BoxRackCellSqlBll().UpdateBoxRackCell(brc);
            if (i == 0)
            {
                UpdateBoxRackCell(brc);
            }
        }

        /// <summary>
        /// [RackCellSqlBll] 持续修改，直至成功为止
        /// </summary>
        /// <param name="dict"></param>
        /// <param name="key"></param>
        /// <param name="obj"></param>
        public void UpdateRackCellObj(Dictionary<string, object> dict, string key, object obj)
        {
            int i = new RackCellSqlBll().UpdateRackCellObj(dict, key, obj);
            if (i == 0)
            {
                UpdateRackCellObj(dict, key, obj);
            }
        }

        /// <summary>
        /// [TaskQueuesSqlBll] 持续添加，直至成功为止
        /// </summary>
        /// <param name="tq"></param>
        /// <returns></returns>
        public async Task AddTaskQueues(taskqueues tq)
        {
            int i = await new TaskQueuesSqlBll().AddTaskQueues(tq);
            if (i == 0)
            {
                await AddTaskQueues(tq);
            }
        }

        /// <summary>
        /// [OutTaskSqlBll().AddOutTaskList(otiList)] 持续添加，直至成功为止
        /// </summary>
        /// <param name="otiList"></param>
        /// <returns></returns>
        public async Task AddOutTask(outtaskinfo otask)
        {
            try
            {
                int i = await new OutTaskSqlBll().AddOutTask(otask);
                if (i == 0)
                {
                    await AddOutTask(otask);
                }
            }
            catch { }
        }

        /// <summary>
        /// [SysOperationLogBll] 持续添加，直至成功为止
        /// </summary>
        /// <param name="tq"></param>
        /// <returns></returns>
        public async Task AddOperationLog(sysoperationlog log)
        {
            int i = await new SysOperationLogBll().AddOperationLog(log);
            if (i == 0)
            {
                await AddOperationLog(log);
            }
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            try
            {
                List<ctuinfo> ctus = new List<ctuinfo>();

                List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCell();
                List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();
                List<ctutask> ctList = new CtuTaskSqlBll().QueryCtuTask();
                List<taskqueues> tqs = new TaskQueuesSqlBll().QueryTaskQueuesFuzzy(new taskqueues { cfd = "NewCtuTask", flag = "N" });
                var tqgroups = tqs.GroupBy(o => new { o.cfd, o.line });
                //按不同触发点分组
                foreach (var tqgroup in tqgroups)
                {
                    if (tqgroup.Key.cfd == "NewCtuTask_Back")
                    {
                        List<taskqueues> tasks = tqs.Where(o => o.cfd.Contains("Back")).ToList();
                        int Count = tasks.Count > 3 ? 4 : tasks.Count;
                        List<taskqueues> taskfa = new List<taskqueues>();
                        for (int i = 0; i < Count; i++)
                        {
                            taskfa.Add(tasks[i]);
                        }
                        ctuinfo ctu = CallOther.Instance.QueryIdleCTU("NewCtuTask_Out", "", taskfa.Count);
                        try
                        {
                            if (ctu == null || string.IsNullOrEmpty(ctu.ctu))
                                continue;
                            foreach (taskqueues task in taskfa)
                            {
                                //队列里有明确终点
                                if (!string.IsNullOrEmpty(task.endpoint))
                                {
                                    var rci0 = rciList.Where(o => o.usercallcode == task.startpoint).FirstOrDefault();
                                    var rci1 = rciList.Where(o => o.usercallcode == task.endpoint).FirstOrDefault();
                                    var brc = brcList.Where(o => o.box == task.carriercode).FirstOrDefault();
                                    bool boo = await CallOther.Instance.CreateTasksNew(rci0, rci1, task.ittaskcode, task.ittasktype, brc, ctucode: ctu.ctu, line: task.line);
                                    if (boo)
                                    {
                                        new TaskQueuesSqlBll().DeleteTaskQueues(task);
                                        outtaskinfo taskinfo = new OutTaskSqlBll().QueryOutTaskExp(new outtaskinfo { ittaskcode = task.ittaskcode, carriercode = task.carriercode }).FirstOrDefault();
                                        if (taskinfo != null && !string.IsNullOrEmpty(taskinfo.ittaskcode))
                                        {
                                            taskinfo.orderstarttime = DateTime.UtcNow.AddHours(8);
                                            new OutTaskSqlBll().UpdateOutTask(taskinfo);
                                        }
                                    }
                                }
                            }
                        }
                        catch (Exception ee)
                        {
                        }
                        finally
                        {
                            ctu.flag = "N";
                            new CtuInfoSqlBll().UpdateCtuInfo(ctu);
                        }
                    }
                    else
                    {
                        if (tqgroup.Key.cfd == "NewCtuTask_In")
                        {
                            List<ctutask> cts = ctList.Where(o => o.line == tqgroup.Key.line && o.isok == "未完成").ToList();
                            if (cts.Count() > 0) continue;
                        }
                        else if (tqgroup.Key.cfd == "NewCtuTask_YZAGV")
                        {
                            sysoperationlog log = new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "构建AGV任务", operatingtime = DateTime.UtcNow };
                            //将同一触发点的任务循环执行
                            foreach (var tq in tqgroup)
                            {
                                pointinfo pi0 = new PointSqlBll().QueryPointExp(new pointinfo { usercallcode = tq.startpoint }).FirstOrDefault();
                                pointinfo pi1 = new PointSqlBll().QueryPointExp(new pointinfo { usercallcode = tq.endpoint }).FirstOrDefault();
                                if (pi1 != null)
                                {
                                    pi1.occupy = 1; new PointSqlBll().UpdatePoint(pi1);
                                    AGVRequestEntity are = new AGVRequestEntity();
                                    are.robotCode = new string[] { "8202" };
                                    are.robotType = "ROBOTS";
                                    are.taskType = "GTAGV";
                                    are.targetRoute = new List<PositionCodePathNew>();
                                    PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "SITE", code = pi0.usercallcode };
                                    PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "SITE", code = pi1.usercallcode };
                                    PositionCodePathNew pcpn2 = new PositionCodePathNew { seq = 2, type = "SITE", code = "stacktaskcodetest" };
                                    are.targetRoute.Add(pcpn0);
                                    are.targetRoute.Add(pcpn1);
                                    are.targetRoute.Add(pcpn2);
                                    are.extra = new Model.Extra();
                                    are.extra.carrierInfo = new List<CarrierInfo>();
                                    //CarrierInfo ci = new CarrierInfo { carrierCode = i1.rack };
                                    //are.extra.carrierInfo.Add(ci);
                                    AGVResEntity res = await new RCSBll().CreateTaskNew(are);

                                    TaskCode tc = new TaskCode { };
                                    tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                                    if (res.errorCode == "0")
                                    {
                                        log.operationlog = $"任务{tq.ittaskcode}: 从{pcpn0.code}搬运到{pcpn1.code},任务单号为:{tc.robotTaskCode}";
                                        log.result = "成功";
                                        await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship
                                        {
                                            robottaskcode = tc.robotTaskCode,
                                            ittaskcode = tq.ittaskcode,
                                            ittasktype = "codeboard_stackedboard",
                                            tasktype = are.taskType,
                                            startpoint = pi0.usercallcode,
                                            endpoint = pi1.usercallcode,
                                            isreturn = "Y",
                                            taskstatus = "任务已创建",
                                            isdone = "未完成",
                                            carriertype = "",
                                            carriercode = "",
                                            starttime = DateTime.UtcNow,
                                            extra = tq.usns
                                        });
                                        //racks.Add(i1.rack);
                                        //rtwextra.Rack.Add(i1.rack);
                                        new TaskQueuesSqlBll().DeleteTaskQueues(tq);
                                    }
                                    else
                                    {
                                        log.operationlog = $"任务{tq.ittaskcode}: 从{pcpn0.code}搬运到{pcpn1.code},失败: {res.message}";
                                        log.result = "失败";
                                        Dictionary<string, object> d = new Dictionary<string, object>(); d.Add("occupy", 2); new PointSqlBll().UpdatePointObj(d, "usercallcode", pi1.usercallcode);
                                    }
                                }
                            }
                            continue;
                        }
                        List<taskqueues> thtq = new List<taskqueues>();
                        #region [2025.10.20 夜班更新] 仅仅新增了一个条件  【|| tqgroup.Key.cfd.Contains("RackToRackTransfer")】
                        if (tqgroup.Count() >= 4 || tqgroup.Key.cfd.Contains("Out") || tqgroup.Key.cfd.Contains("Tally") || tqgroup.Key.cfd.Contains("RackToRackTransfer"))
                        {
                            List<taskqueues> tqtarget = tqgroup.Take(4).Select(o => new taskqueues
                            {
                                id = o.id,
                                taskcode = o.taskcode,
                                tasktype = o.tasktype,
                                usercallcodepath = o.usercallcodepath,
                                startpoint = o.startpoint,
                                endpoint = o.endpoint,
                                cfd = o.cfd,
                                line = o.line,
                                carriercode = o.carriercode,
                                ittaskcode = o.ittaskcode,
                                ittasktype = o.ittasktype,
                                priority = o.priority,
                                starttime = o.starttime,
                                isdone = o.isdone,
                                flag = "Y"
                            }).ToList();
                            new TaskQueuesSqlBll().UpdateTaskQueuesList(tqtarget);

                            await _car_semaphore.WaitAsync(); // 异步等待获取信号量
                                                              //寻找空闲CTU
                            ctuinfo ctu = QueryIdleCTU(tqgroup.Key.cfd, tqgroup.Key.line);
                            try
                            {
                                if (ctu != null && !string.IsNullOrEmpty(ctu.ctu))
                                {
                                    //将同一触发点的任务循环执行
                                    foreach (var tq in tqtarget)
                                    {
                                        //队列里有明确终点
                                        if (!string.IsNullOrEmpty(tq.endpoint))
                                        {
                                            var rci0 = rciList.Where(o => o.usercallcode == tq.startpoint).FirstOrDefault();
                                            var rci1 = rciList.Where(o => o.usercallcode == tq.endpoint).FirstOrDefault();
                                            var brc = brcList.Where(o => o.box == tq.carriercode).FirstOrDefault();
                                            bool boo = await CallOther.Instance.CreateTasksNew(rci0, rci1, tq.ittaskcode, tq.ittasktype, brc, ctucode: ctu.ctu, line: tq.line);
                                            if (boo)
                                            {
                                                new TaskQueuesSqlBll().DeleteTaskQueues(tq);
                                                outtaskinfo taskinfo = new OutTaskSqlBll().QueryOutTaskExp(new outtaskinfo { ittaskcode = tq.ittaskcode, carriercode = tq.carriercode }).FirstOrDefault();
                                                if (taskinfo != null && !string.IsNullOrEmpty(taskinfo.ittaskcode))
                                                {
                                                    taskinfo.orderstarttime = DateTime.UtcNow.AddHours(8);
                                                    new OutTaskSqlBll().UpdateOutTask(taskinfo);
                                                }
                                            }
                                            else
                                            {
                                                tq.flag = "N";
                                                thtq.Add(tq);
                                            }
                                        }
                                        //队列里无明确终点，需要重新计算终点坐标
                                        else
                                        {
                                            if (tq.ittasktype.Contains("Tally"))
                                            {
                                                var rci0 = rciList.Where(o => o.usercallcode == tq.startpoint).FirstOrDefault();
                                                var rci1 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { area = "Tally", status = 2, occupy = 2 }).FirstOrDefault();
                                                var brc = brcList.Where(o => o.box == tq.carriercode).FirstOrDefault();
                                                if (rci1 != null)
                                                {
                                                    rci1.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci1);

                                                    bool boo = await CallOther.Instance.CreateTasksNew(rci0, rci1, tq.ittaskcode, tq.ittasktype, brc, ctucode: ctu.ctu, line: tq.line);
                                                    if (boo)
                                                    {
                                                        new TaskQueuesSqlBll().DeleteTaskQueues(tq);
                                                    }
                                                    else
                                                    {
                                                        tq.flag = "N";
                                                        thtq.Add(tq);
                                                    }
                                                }
                                                else
                                                {
                                                    tq.flag = "N";
                                                    thtq.Add(tq);
                                                }
                                            }
                                            else if (tq.line.Contains("Pack"))
                                            {
                                                var rci0 = rciList.Where(o => o.usercallcode == tq.startpoint).FirstOrDefault();
                                                var rci1 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { area = tq.line, status = 2, occupy = 2 }).FirstOrDefault();
                                                var brc = brcList.Where(o => o.box == tq.carriercode).FirstOrDefault();
                                                if (rci1 != null)
                                                {
                                                    rci1.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci1);

                                                    bool boo = await CallOther.Instance.CreateTasksNew(rci0, rci1, tq.ittaskcode, tq.ittasktype, brc, ctucode: ctu.ctu, line: tq.line);
                                                    if (boo)
                                                    {
                                                        new TaskQueuesSqlBll().DeleteTaskQueues(tq);
                                                    }
                                                    else
                                                    {
                                                        tq.flag = "N";
                                                        thtq.Add(tq);
                                                    }
                                                }
                                                else
                                                {

                                                    tq.flag = "N";
                                                    thtq.Add(tq);
                                                }
                                            }
                                        }
                                    }

                                    //new TaskQueuesSqlBll().UpdateTaskQueuesList(thtq);
                                }
                                else
                                {
                                    thtq = tqtarget.Select(o => new taskqueues
                                    {
                                        id = o.id,
                                        taskcode = o.taskcode,
                                        tasktype = o.tasktype,
                                        usercallcodepath = o.usercallcodepath,
                                        startpoint = o.startpoint,
                                        endpoint = o.endpoint,
                                        cfd = o.cfd,
                                        line = o.line,
                                        carriercode = o.carriercode,
                                        ittaskcode = o.ittaskcode,
                                        ittasktype = o.ittasktype,
                                        priority = o.priority,
                                        starttime = o.starttime,
                                        isdone = o.isdone,
                                        flag = "N"
                                    }).ToList();
                                    //new TaskQueuesSqlBll().UpdateTaskQueuesList(thtq);
                                }

                            }
                            catch (Exception ee)
                            {
                                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = ee.Message, stacktrace = ee.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                            }
                            finally
                            {
                                new TaskQueuesSqlBll().UpdateTaskQueuesList(thtq);
                                ctu.flag = "N";
                                new CtuInfoSqlBll().UpdateCtuInfo(ctu);
                                _car_semaphore.Release(); // 释放信号量
                            }
                        }
                        else
                        {

                        }
                    }
                    #endregion
                }
            }
            catch (Exception ee)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = ee.Message, stacktrace = ee.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            }
        }

        /// <summary>
        /// 寻找空闲CTU
        /// </summary>
        /// <param name="scene">对应的使用场景</param>
        /// <param name="MultipleOrSingle">多次还是单次，默认多次</param>
        /// <returns></returns>
        public ctuinfo QueryIdleCTU(string scene, string line, bool MultipleOrSingle = true)
        {
            ctuinfo ctu = new ctuinfo();
            #region 查询符合要求的空闲CTU
            //List<ctuinfo> ctus = new CtuInfoSqlBll().QueryCtuInfoExp(new ctuinfo { scene = scene, line = line, flag = "N" });
            List<ctuinfo> ctus = new CtuInfoSqlBll().QueryCtuInfoExp(new ctuinfo { flag = "N" });
            //List<ctuinfo> ctus = new CtuInfoSqlBll().QueryCtuInfo();
            List<string> ctucodes = ctus.Select(o => o.ctu).ToList();
            //查询空框任务数量
            List<ctutask> ctList = new CtuTaskSqlBll().QueryCtuTaskExpListCtu(ctucodes);
            var ctGroup = ctList.GroupBy(o => o.ctu).Select(o => new
            {
                Key = o.Key,
                KCount = o.Where(c => c.property == "K").Count(),
                Count = o.Count()
            });

            //多次执行任务，需要查找任务数量<5的CTU，单次执行任务则可以查找任务数量<8的CTU
            int taskcount = MultipleOrSingle ? 5 : 8;

            //选出空框数量==4的CTU编号，且ctu整体任务数，指定该CTU编号触发任务
            List<string> ctucodess = ctGroup.Where(o => o.KCount == 4).Where(o => o.Count < 8).Select(o => o.Key).ToList();
            foreach (var ctucode in ctucodess)
            {
                int ctutaskcount = ctList.Where(o => o.ctu == ctucode).Count();
                if (ctutaskcount < taskcount)
                {
                    ctuinfo ci = new CtuInfoSqlBll().QueryCtuInfoExp(new ctuinfo { ctu = ctucode }).FirstOrDefault();
                    if (ci != null || !string.IsNullOrEmpty(ci.ctu))
                    {
                        if (ci.flag == "N")
                        {
                            ctu = ctus.Where(o => o.ctu == ctucode).FirstOrDefault();
                            ctu.flag = "Y";
                            new CtuInfoSqlBll().UpdateCtuInfo(ctu);
                            return ctu;
                        }
                    }
                }
            }

            return ctu;
            #endregion
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("请在本按钮左边的文本框内输入想查询的货架编号");
            }
            else
            {
                int count1 = 0;
                int count2 = 0;
                List<rackcellinfo> rs = new List<rackcellinfo>();

                List<boxcellusn> bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsn();
                List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();
                //查询点位有机台的的点位
                List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExpFuzzy(new rackcellinfo { rackcell = textBox2.Text });
                foreach (var rci in rcis)
                {
                    List<boxrackcell> brcs = brcList.Where(o => o.rackcell == rci.rackcell).ToList();
                    foreach (var brc in brcs)
                    {
                        List<boxcellusn> bcus = bcuList.Where(o => o.box == brc.box).Where(o => !string.IsNullOrEmpty(o.usn)).ToList();
                        if (bcus.Count() == 0)
                        {
                            if (rci.status == 1)
                            {
                                count1++;
                                rci.status = 2;
                                rs.Add(rci);
                            }
                        }
                        else
                        {
                            if (rci.status == 2)
                            {
                                count2++;
                                rci.status = 1;
                                rs.Add(rci);
                            }
                        }
                    }
                }

                int i = new RackCellSqlBll().UpdateRackCellList(rs);
                MessageBox.Show($"已经修正{i}条数据，其中错误但无机台的数量为{count1}，其中错误但有机台的数量为{count2}");
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("请在本按钮左边的文本框内输入想查询的货架编号");
            }
            else
            {
                List<rackcellinfo> rs = new List<rackcellinfo>();

                List<taskrelationship> trsList = new TaskRelationshipSqlBll().QueryTaskRelationshipExp(new taskrelationship { isdone = "未完成" });
                List<taskqueues> tqList = new TaskQueuesSqlBll().QueryTaskQueues();
                //查询点位有机台的的点位
                List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExpFuzzy(new rackcellinfo { rackcell = textBox2.Text, occupy = 1 });
                foreach (var rci in rcis)
                {
                    int count = trsList.Where(o => o.isdone == "未完成" && o.startpoint == rci.usercallcode || o.isdone == "未完成" && o.endpoint == rci.usercallcode).Count();
                    if (count > 0)
                    {
                        //RCS任务里存在未完成任务
                    }
                    else
                    {
                        int cc = tqList.Where(o => o.startpoint == rci.usercallcode || o.endpoint == rci.usercallcode).Count();
                        if (cc > 0)
                        {
                            //任务队列里存在未完成任务
                        }
                        else
                        {
                            rci.occupy = 2;
                            rs.Add(rci);
                        }
                    }
                }

                int i = new RackCellSqlBll().UpdateRackCellList(rs);
                MessageBox.Show($"已经修正{i}条数据");
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            //timer.Change(0, Interval); // 立即开始，间隔13秒
        }

        private void button5_Click(object sender, EventArgs e)
        {
            List<rackcellinfo> rs = new List<rackcellinfo>();

            List<boxcellusn> bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsn();
            List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();
            //查询点位有机台的的点位
            List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExpFuzzy(new rackcellinfo { rackcell = "H00", status = 1 });
            foreach (var rci in rcis)
            {
                List<boxrackcell> brcs = brcList.Where(o => o.rackcell == rci.rackcell).ToList();
                foreach (var brc in brcs)
                {
                    List<boxcellusn> bcus = bcuList.Where(o => o.box == brc.box).Where(o => !string.IsNullOrEmpty(o.usn)).ToList();

                    if (bcus.Count() == 0)
                    {
                        if (rci.status == 1)
                        {
                            rci.status = 2;
                            rs.Add(rci);
                        }
                    }
                    else
                    {
                        if (rci.status == 2)
                        {
                            rci.status = 1;
                            rs.Add(rci);
                        }
                    }
                }
            }

            int i = new RackCellSqlBll().UpdateRackCellList(rs);
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            timer?.Dispose();
            timer_car?.Dispose();
            timer1?.Dispose();
            timer2?.Dispose();
            timer_clear?.Dispose();
        }

        private async void btnArmTaskRework_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox4.Text))
            {
                MessageBox.Show("请在本按钮左边的文本框内输入需要重发任务的料框/货架编号");
            }
            else
            {
                //配置文件里的IP
                List<configip> ciList = new ConfigIPSqlBll().QueryConfigIP();

                outboundreturn obr = new OutboundReturnSqlBll().QueryOutboundReturnFuzzy(new outboundreturn { carriercode = textBox4.Text }).FirstOrDefault();
                outboundsingletask obsr = new OutboundSingleTaskSqlBll().QueryOutboundSingleTaskFuzzy(new outboundsingletask { carriercodes = textBox4.Text }).FirstOrDefault();

                taskrelationship trs = new TaskRelationshipSqlBll().QueryTaskRelationshipFuzzy(new taskrelationship { ittaskcode = obr.ittaskcode, carriercode = obr.carriercode }).FirstOrDefault();

                if (trs.carriertype.Contains("box"))
                {

                    //var rackcells = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo() { rack = textBox4.Text }).ToList();
                    rackcellinfo rackcell = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { usercallcode = trs.endpoint }).FirstOrDefault();
                    //if (trs.ittasktype == "PalletPacking" || rackcell.area.Contains("AutoPacking"))
                    if (trs.ittasktype == "PalletPacking" && rackcell.area.Contains("AutoPacking"))
                    {
                        string[] sArray = obr.tlist.Split(',');
                        List<string> usns = sArray.ToList();
                        List<TallyResult> trList = await CallOther.Instance.Outbound(usns);

                        int operating = 0;
                        try
                        {
                            //将出库usn数据发送手臂上位机
                            foreach (var item in trList)
                            {
                                operating += 1;
                                string oldcell = item.oldboxcell.Substring(item.oldboxcell.Length - 2);
                                pointinfo pi = new PointSqlBll().QueryPointExp(new pointinfo { rack = item.oldrack }).FirstOrDefault();
                                string oldrackcell = string.Empty;
                                if (pi != null)
                                {
                                    if (pi.usercallcode == "LCS0137")
                                    {
                                        // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                                        oldrackcell = string.Concat("H00061P6", item.oldrackcell.Substring(8));
                                    }
                                    else if (pi.usercallcode == "LCS0139")
                                    {
                                        // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                                        oldrackcell = string.Concat("P00011P6", item.oldrackcell.Substring(8));
                                    }
                                    else if (pi.usercallcode == "LCS0138")
                                    {
                                        // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                                        oldrackcell = string.Concat("P00012P6", item.oldrackcell.Substring(8));
                                    }
                                    else
                                    {
                                        oldrackcell = item.oldrackcell;
                                    }
                                }
                                configip outip = ciList.Where(o => o.ipname == "out1").FirstOrDefault();
                                if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                await CallOther.Instance.SendArmWindows1(
                                    "通知出库",
                                    outip,
                                    $"#out1|{item.usn}|{oldrackcell}|{oldcell}|0|0#"
                                    );
                            }
                        }
                        catch (Exception ee)
                        {
                            await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = ee.Message, stacktrace = ee.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                        }
                        finally
                        {
                            //await new SysOperationLogBll().AddOperationLogList(solList);
                        }
                    }
                    else if ((trs.ittasktype == "AGVTicketGI" || trs.ittasktype == "PalletPacking") && rackcell.area.Contains("ManualPackingAndTicket"))
                    {
                        if (obsr != null)
                        {
                            //目标出库usn集合
                            List<string> tlists = obsr.tlist.Split(',').ToList();

                            //当前载具的存在的usn集合
                            List<string> targetusns = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = trs.carriercode }).Where(o => !string.IsNullOrEmpty(o.usn)).Select(o => o.usn).ToList();

                            //当前载具的出库usn集合 = 当前载具的存在集合 和 目标出库集合 相交集合
                            List<string> tlist = tlists.Intersect(targetusns).ToList();

                            //发给上位机的usn集合
                            List<string> usns = new List<string>();
                            //如果有一部分usn发给了上位机
                            if (!string.IsNullOrEmpty(obsr.sendarms))
                            {
                                List<string> sendarms = obsr.sendarms.Split(',').ToList();
                                //发给上位机的usn集合 = 当前载具的出库集合 和 已经发给了上位机 互不相交集合
                                usns = tlist.Except(sendarms).ToList();
                            }
                            else
                            {
                                //如果没有发给过上位机，则：发给上位机的usn集合 = 当前载具的出库usn集合
                                usns = tlist;
                            }

                            //将发给上位机的usn集合，获取完整状态（坐标，位置）
                            List<TallyResult> trList = await CallOther.Instance.Outbound(usns);

                            int operating = 0;
                            try
                            {
                                //将出库usn数据发送手臂上位机
                                foreach (var item in trList)
                                {
                                    operating += 1;

                                    string oldcell = item.oldboxcell.Substring(item.oldboxcell.Length - 2);
                                    pointinfo pi = new PointSqlBll().QueryPointExp(new pointinfo { rack = item.oldrack }).FirstOrDefault();
                                    string oldrackcell = string.Empty;
                                    if (pi != null)
                                    {
                                        if (pi.usercallcode == "LCS0142")
                                        {
                                            // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                                            oldrackcell = string.Concat("H00037", item.oldrackcell.Substring(6));
                                        }
                                        else if (pi.usercallcode == "LCS0143")
                                        {
                                            // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                                            oldrackcell = string.Concat("P00001", item.oldrackcell.Substring(6));
                                        }
                                        else if (pi.usercallcode == "LCS0144")
                                        {
                                            // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                                            oldrackcell = string.Concat("P00002", item.oldrackcell.Substring(6));
                                        }
                                        else
                                        {
                                            oldrackcell = item.oldrackcell;
                                        }
                                    }

                                    configip outip = ciList.Where(o => o.ipname == "out2").FirstOrDefault();
                                    if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }

                                    string newflag = string.IsNullOrEmpty(obsr.sendarms) ? "1" : "0";
                                    await CallOther.Instance.SendArmWindows1(
                                        "通知出库",
                                        outip,
                                        $"#out2|{item.usn}|{oldrackcell}|{oldcell}|0|0" + "|" + newflag + "#"
                                        );
                                    if (!string.IsNullOrEmpty(obsr.sendarms)) obsr.sendarms += ",";
                                    obsr.sendarms += item.usn;
                                }
                            }
                            catch (Exception ee)
                            {
                                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = ee.Message, stacktrace = ee.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                            }
                            finally
                            {
                                //await new SysOperationLogBll().AddOperationLogList(solList);
                            }
                            new OutboundSingleTaskSqlBll().UpdateOutboundSingleTask(obsr);
                        }
                    }

                }
                else
                {
                    pointinfo point = new PointSqlBll().QueryPointExp(new pointinfo { usercallcode = trs.endpoint }).FirstOrDefault();
                    //if (trs.ittasktype == "PalletPacking" || rackcell.area.Contains("AutoPacking"))
                    if (trs.ittasktype == "PalletPacking" && point.area.Contains("AutoPacking"))
                    {
                        string[] sArray = obr.tlist.Split(',');
                        List<string> usns = sArray.ToList();
                        List<TallyResult> trList = await CallOther.Instance.Outbound(usns);

                        int operating = 0;
                        try
                        {
                            //将出库usn数据发送手臂上位机
                            foreach (var item in trList)
                            {
                                operating += 1;
                                string oldcell = item.oldboxcell.Substring(item.oldboxcell.Length - 2);
                                pointinfo pi = new PointSqlBll().QueryPointExp(new pointinfo { rack = item.oldrack }).FirstOrDefault();
                                string oldrackcell = string.Empty;
                                if (pi != null)
                                {
                                    if (pi.usercallcode == "LCS0137")
                                    {
                                        // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                                        oldrackcell = string.Concat("H00061P6", item.oldrackcell.Substring(8));
                                    }
                                    else if (pi.usercallcode == "LCS0139")
                                    {
                                        // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                                        oldrackcell = string.Concat("P00011P6", item.oldrackcell.Substring(8));
                                    }
                                    else if (pi.usercallcode == "LCS0138")
                                    {
                                        // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                                        oldrackcell = string.Concat("P00012P6", item.oldrackcell.Substring(8));
                                    }
                                    else
                                    {
                                        oldrackcell = item.oldrackcell;
                                    }
                                }
                                configip outip = ciList.Where(o => o.ipname == "out1").FirstOrDefault();
                                if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }
                                await CallOther.Instance.SendArmWindows1(
                                    "通知出库",
                                    outip,
                                    $"#out1|{item.usn}|{oldrackcell}|{oldcell}|0|0#"
                                    );
                            }
                        }
                        catch (Exception ee)
                        {
                            await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = ee.Message, stacktrace = ee.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                        }
                        finally
                        {
                            //await new SysOperationLogBll().AddOperationLogList(solList);
                        }
                    }
                    else if ((trs.ittasktype == "AGVTicketGI" || trs.ittasktype == "PalletPacking") && point.area.Contains("ManualPackingAndTicket"))
                    {
                        if (obsr != null)
                        {
                            //目标出库usn集合
                            List<string> tlists = obsr.tlist.Split(',').ToList();

                            //当前载具的存在的usn集合
                            List<string> targetusns = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = trs.carriercode }).Where(o => !string.IsNullOrEmpty(o.usn)).Select(o => o.usn).ToList();

                            //当前载具的出库usn集合 = 当前载具的存在集合 和 目标出库集合 相交集合
                            List<string> tlist = tlists.Intersect(targetusns).ToList();

                            //发给上位机的usn集合
                            List<string> usns = new List<string>();
                            //如果有一部分usn发给了上位机
                            if (!string.IsNullOrEmpty(obsr.sendarms))
                            {
                                List<string> sendarms = obsr.sendarms.Split(',').ToList();
                                //发给上位机的usn集合 = 当前载具的出库集合 和 已经发给了上位机 互不相交集合
                                usns = tlist.Except(sendarms).ToList();
                            }
                            else
                            {
                                //如果没有发给过上位机，则：发给上位机的usn集合 = 当前载具的出库usn集合
                                usns = tlist;
                            }

                            //将发给上位机的usn集合，获取完整状态（坐标，位置）
                            List<TallyResult> trList = await CallOther.Instance.Outbound(usns);

                            int operating = 0;
                            try
                            {
                                //将出库usn数据发送手臂上位机
                                foreach (var item in trList)
                                {
                                    operating += 1;

                                    string oldcell = item.oldboxcell.Substring(item.oldboxcell.Length - 2);
                                    pointinfo pi = new PointSqlBll().QueryPointExp(new pointinfo { rack = item.oldrack }).FirstOrDefault();
                                    string oldrackcell = string.Empty;
                                    if (pi != null)
                                    {
                                        if (pi.usercallcode == "LCS0142")
                                        {
                                            // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                                            oldrackcell = string.Concat("H00037", item.oldrackcell.Substring(6));
                                        }
                                        else if (pi.usercallcode == "LCS0143")
                                        {
                                            // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                                            oldrackcell = string.Concat("P00001", item.oldrackcell.Substring(6));
                                        }
                                        else if (pi.usercallcode == "LCS0144")
                                        {
                                            // 使用string.Concat连接自定义字符串和原字符串的剩余部分
                                            oldrackcell = string.Concat("P00002", item.oldrackcell.Substring(6));
                                        }
                                        else
                                        {
                                            oldrackcell = item.oldrackcell;
                                        }
                                    }

                                    configip outip = ciList.Where(o => o.ipname == "out2").FirstOrDefault();
                                    if (outip == null) { outip = new configip(); outip.ip = "127.0.0.1"; outip.port = 1111; }

                                    string newflag = string.IsNullOrEmpty(obsr.sendarms) ? "1" : "0";
                                    await CallOther.Instance.SendArmWindows1(
                                        "通知出库",
                                        outip,
                                        $"#out2|{item.usn}|{oldrackcell}|{oldcell}|0|0" + "|" + newflag + "#"
                                        );
                                    if (!string.IsNullOrEmpty(obsr.sendarms)) obsr.sendarms += ",";
                                    obsr.sendarms += item.usn;
                                }
                            }
                            catch (Exception ee)
                            {
                                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = ee.Message, stacktrace = ee.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                            }
                            finally
                            {
                                //await new SysOperationLogBll().AddOperationLogList(solList);
                            }
                            new OutboundSingleTaskSqlBll().UpdateOutboundSingleTask(obsr);
                        }
                    }

                }
            }
        }

        private async void btnRackReturn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox3.Text))
            {
                MessageBox.Show("请在本按钮左边的文本框内输入想回库的料框/货架编号");
            }
            else
            {
                List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();
                outboundreturn obr = new OutboundReturnSqlBll().QueryOutboundReturnExp(new outboundreturn { carriercode = textBox3.Text }).FirstOrDefault();
                if (obr != null)
                {
                    obr.tlist += ",test";
                    obr.count = 1;
                    new OutboundReturnSqlBll().UpdateOutboundReturn(obr);
                }
                else
                {
                    obr = new outboundreturn
                    {
                        carriertype = textBox3.Text.Contains("H") ? "rack" : "box",
                        carriercode = textBox3.Text,
                        isok = "Y",
                        tlist = "test",
                        count = 1,
                        tlistlog = "",
                        isdone = "N",
                        ittaskcode = "test"
                    };
                    await new OutboundReturnSqlBll().AddOutboundReturn(obr);
                }

                if (true)
                {
                    if (obr != null)
                    {
                        obr.count = obr.count - 1; obr.tlistlog += $",test"; new OutboundReturnSqlBll().UpdateOutboundReturn(obr);

                        if (obr.count == 0)//出库完成
                        {
                            if (obr.carriertype == "rack")
                            {
                                pointinfo startpoint = new PointSqlBll().QueryPointExp(new pointinfo { rack = obr.carriercode }).FirstOrDefault();
                                taskrelationship trs = new TaskRelationshipSqlBll().QueryTaskRelationshipFuzzy(new taskrelationship { ittaskcode = obr.ittaskcode, carriercode = obr.carriercode }).LastOrDefault();

                                AGVRequestEntity are = new AGVRequestEntity();
                                are.taskType = "MOVEAGV";
                                are.targetRoute = new List<PositionCodePathNew>();
                                PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "SITE", code = startpoint.usercallcode };
                                PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "SITE", code = trs.startpoint };
                                are.targetRoute.Add(pcpn0);
                                are.targetRoute.Add(pcpn1);
                                are.extra = new Model.Extra();
                                are.extra.carrierInfo = new List<CarrierInfo>();
                                CarrierInfo ci = new CarrierInfo { carrierCode = obr.carriercode };
                                are.extra.carrierInfo.Add(ci);
                                TaskCode tc = new TaskCode { };
                                AGVResEntity res = await new RCSBll().CreateTaskNew(are);
                                tc = JsonConvert.DeserializeObject<TaskCode>(res.data.ToString());
                                if (res.errorCode == "0")
                                {
                                    ///待修改--ittasktype
                                    await new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, ittaskcode = "MoveOutTask回库", ittasktype = trs.ittasktype == "MOVE" ? "PalletPacking" : trs.ittasktype, tasktype = are.taskType, startpoint = pcpn0.code, endpoint = pcpn1.code, isreturn = "N", taskstatus = "任务已创建", isdone = "未完成", carriertype = "rack", carriercode = obr.carriercode, starttime = DateTime.UtcNow });
                                    await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "回库任务", operating = "出库后剩余触发回库", operationlog = $"货架{obr.carriercode}回库任务: 从{startpoint.usercallcode}到{trs.startpoint}, 任务单号为: {tc.robotTaskCode}", result = "成功", operatingtime = DateTime.UtcNow });
                                }
                                else
                                {
                                    await new SysOperationLogBll().AddOperationLog(new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "回库任务", operating = "出库后剩余触发回库", operationlog = $"货架{obr.carriercode}回库任务执行失败:{res.message}", result = "失败", operatingtime = DateTime.UtcNow });
                                }

                                //判断出库货架box没有usn的rackcell，让其状态变为无机台可用状态
                                List<pointinfo> pis = new PointSqlBll().QueryPoint().Where(o => o.area == "ManualPackingAndTicket" || o.area == "AutoPacking1" || o.area == "CTNPacking" || o.area == "ManualTicket").ToList();
                                foreach (var pi in pis)
                                {
                                    if (!string.IsNullOrEmpty(pi.rack))
                                    {
                                        List<string> rackcells = brcList.Where(o => o.rackcell.Contains(pi.rack)).Select(o => o.rackcell).ToList();
                                        List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCell();
                                        List<rackcellinfo> rcis = rciList.Where(o => rackcells.Contains(o.rackcell)).ToList();
                                        foreach (var item in rcis)
                                        {
                                            string box = brcList.Where(o => o.rackcell == item.rackcell).Select(o => o.box).FirstOrDefault();
                                            List<boxcellusn> bcusss = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = box });
                                            int count = bcusss.Where(o => !string.IsNullOrEmpty(o.usn)).Count();
                                            if (count == 0)
                                            {
                                                item.status = 2;
                                                new RackCellSqlBll().UpdateRackCell(item);
                                            }
                                        }
                                    }
                                }
                            }
                            else if (obr.carriertype == "box")
                            {
                                boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = obr.carriercode }).FirstOrDefault();
                                List<boxcellusn> bbs = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = brc.box });

                                #region [旧逻辑] CTU两两交换逻辑
                                await CallOther.Instance.AccessWMStoObtainLocation(bbs, brc, cfd: "NewCtuTask_Out");
                                #endregion

                                //判断出库货架box没有usn的rackcell，让其状态变为无机台可用状态
                                List<string> rackcells = brcList.Where(o => o.rackcell.Contains("H00037") || o.rackcell.Contains("H00061")).Select(o => o.rackcell).ToList();
                                List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCell();
                                List<rackcellinfo> rcis = rciList.Where(o => rackcells.Contains(o.rackcell)).ToList();
                                //List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExpList(rackcells);
                                foreach (var item in rcis)
                                {
                                    string box = brcList.Where(o => o.rackcell == item.rackcell).Select(o => o.box).FirstOrDefault();
                                    List<boxcellusn> bcusss = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = box });
                                    int count = bcusss.Where(o => !string.IsNullOrEmpty(o.usn)).Count();
                                    if (count == 0)
                                    {
                                        item.status = 2;
                                        new RackCellSqlBll().UpdateRackCell(item);
                                    }
                                }
                            }

                            new OutboundReturnSqlBll().DeleteOutboundReturn(obr);
                        }
                    }
                }
            }
        }

        private async void btnCancel_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox5.Text))
            {
                MessageBox.Show("请在本按钮左边的文本框内输入想取消分配的料框编号");
            }
            else
            {
                #region 一键取消料框分配
                string box = textBox5.Text;

                //正式任务触发失败，通知WMS取消分配信息
                string str = await CancelAllocationOfLocation(box);
                #endregion
                MessageBox.Show("结果为:" + str);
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

        private async void button6_Click(object sender, EventArgs e)
        {
            ctuinfo ctu = QueryIdleCTU("", "");
            try
            {
                if (ctu != null && !string.IsNullOrEmpty(ctu.ctu))
                {
                    List<closeboxqueues> cbqList = new CloseBoxQueuesSqlBll().QueryCloseBoxQueuesExp(new closeboxqueues { flag = "N" });
                    var cbqgroups = cbqList.GroupBy(o => new { o.cfd, o.line });
                    foreach (var cbqgroup in cbqgroups)
                    {
                        if (cbqgroup.Count() >= 4)
                        {
                            List<closeboxqueues> cbqtarget = cbqgroup.Take(4).Select(o => new closeboxqueues
                            {
                                id = o.id,
                                box = o.box,
                                cfd = o.cfd,
                                line = o.line,
                                flag = "Y",
                                priority = o.priority,
                            }).ToList();
                            new CloseBoxQueuesSqlBll().UpdateCloseBoxQueuesList(cbqtarget);

                            await _car_semaphore.WaitAsync(); // 异步等待获取信号量
                                                              //寻找空闲CTU
                            try
                            {
                                //将同一触发点的任务循环执行
                                foreach (var cbq in cbqtarget)
                                {
                                    boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = cbq.box }).FirstOrDefault();
                                    if (brc != null)
                                    {
                                        //rrci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell }).FirstOrDefault();
                                        //查询对应box里的所有boxcell数据
                                        List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = brc.box });
                                        if (bcus.Count() > 0)
                                        {
                                            #region  [不清空，只跳过] 查找usn不为空，且未到位的usn数据，并将其清空
                                            List<string> usns = bcus.Where(o => !string.IsNullOrEmpty(o.usn) && o.isok == false).Select(o => o.usn).ToList();
                                            if (usns.Count > 0)
                                            {
                                                continue;
                                            }
                                            #endregion

                                            boxcellusn bcu = bcus.Where(o => !string.IsNullOrEmpty(o.usn)).FirstOrDefault();
                                            if (bcu != null)
                                            {
                                                usninfo ui = new USNSqlBll().QueryUSNExp(new usninfo { usn = bcu.usn }).FirstOrDefault();
                                                if (ui != null)
                                                {
                                                    if (ui.area.Contains("OOB"))
                                                    {
                                                        sysoperationlog log = new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "构建OOB成对任务", operatingtime = DateTime.UtcNow };
                                                        //初始点位
                                                        rackcellinfo rci0 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell, occupy = 2 }).FirstOrDefault();
                                                        //目标点位
                                                        rackcellinfo rci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { area = ui.area, status = 2, occupy = 2 }).FirstOrDefault();
                                                        //起点料框
                                                        string box0 = brc.box;
                                                        //目标料框
                                                        string box1 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci.rackcell }).Select(o => o.box).FirstOrDefault();
                                                        if (string.IsNullOrEmpty(box0))
                                                        {
                                                            log.operationlog = $"OOB任务当前box: {brc.box} 无对应的rackcell, 请检查"; log.result = "失败";
                                                        }
                                                        else if (rci0 == null)
                                                        {
                                                            log.operationlog = $"OOB任务当前box: {brc.box} 对应的rackcell: {brc.rackcell}被任务占用, 请检查"; log.result = "失败";
                                                        }
                                                        else if (rci == null)
                                                        {
                                                            log.operationlog = $"OOB任务目标点位为空，可能rackcell: {ui.area} 无空闲且安全的点位"; log.result = "失败";
                                                        }
                                                        else if (string.IsNullOrEmpty(box1))
                                                        {
                                                            log.operationlog = $"OOB任务请检查初始化数据: {rci.rackcell}货架仓位对应的box料框编号为空"; log.result = "失败";
                                                        }
                                                        else
                                                        {
                                                            Dictionary<string, object> dict = new Dictionary<string, object>();
                                                            dict.Add("occupy", 1);
                                                            //new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci.rackcell);
                                                            //new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci0.rackcell);
                                                            UpdateRackCellObj(dict, "rackcell", rci0.rackcell);
                                                            UpdateRackCellObj(dict, "rackcell", rci.rackcell);
                                                            string taskcodea = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                                                            string ittaskcodea = "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                                                            taskqueues tq = new taskqueues
                                                            {
                                                                taskcode = taskcodea,
                                                                tasktype = "FACTUPufAde",
                                                                usercallcodepath = JsonConvert.SerializeObject(new List<PositionCodePathNew>()),
                                                                startpoint = rci0.usercallcode,
                                                                endpoint = rci.usercallcode,
                                                                cfd = "NewCtuTask_OOB",
                                                                line = "",
                                                                carriercode = brc.box,
                                                                ittaskcode = ittaskcodea,
                                                                ittasktype = "OOBCTU",
                                                                flag = "N",
                                                                priority = 1,
                                                                starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                                                            };
                                                            await AddTaskQueues(tq);
                                                            //task任务统计处理
                                                            outtaskinfo taskinfo = new OutTaskSqlBll().QueryOutTaskExp(new outtaskinfo { ittaskcode = "00", carriercode = brc.box }).FirstOrDefault();
                                                            if (taskinfo != null && !string.IsNullOrEmpty(taskinfo.carriercode))
                                                            {
                                                                taskinfo.subtaskid = taskcodea;
                                                                taskinfo.ittaskcode = ittaskcodea;
                                                                taskinfo.ittasktype = "OOBCTU";
                                                                taskinfo.starttime = DateTime.UtcNow.AddHours(8);
                                                                new OutTaskSqlBll().UpdateOutTask(taskinfo);
                                                            }
                                                            else
                                                            {
                                                                await AddOutTask(new outtaskinfo
                                                                {
                                                                    subtaskid = taskcodea,
                                                                    ittaskcode = ittaskcodea,
                                                                    tasktype = "IN",
                                                                    ittasktype = "OOBCTU",
                                                                    carriertype = "box",
                                                                    carriercode = brc.box,
                                                                    taskusninfo = "",
                                                                    usnscount = 0,
                                                                    priority = 1,
                                                                    subtaskinfo = "",
                                                                    starttime = DateTime.UtcNow.AddHours(8),
                                                                    system = "WMS"
                                                                });
                                                            }
                                                            //await CreatePairedTasks(rci0, rci, "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), "OOBCTU", box0, box1, brc);
                                                            log.operationlog = $"OOB任务构建执行完成"; log.result = "成功";
                                                        }
                                                        await AddOperationLog(log);
                                                        //await new SysOperationLogBll().AddOperationLog(log);
                                                    }
                                                    else
                                                    {
                                                        #region [旧逻辑] 20251105.
                                                        if (!string.IsNullOrEmpty(cbq.line))
                                                        {
                                                            //回库任务不限4
                                                            if (cbq.cfd.Contains("Back") || cbq.line.Contains("Packing"))
                                                            {
                                                                //超时close
                                                                bool boo = await CallOther.Instance.AccessWMStoObtainLocationNew(bcus, brc, cfd: cbq.cfd, line: cbq.line);
                                                                if (boo)
                                                                {
                                                                    int i = new CloseBoxQueuesSqlBll().DeleteCloseBoxQueues(cbq);
                                                                }
                                                                else
                                                                {
                                                                    cbq.flag = "N";
                                                                    new CloseBoxQueuesSqlBll().UpdateCloseBoxQueues(cbq);
                                                                }
                                                            }
                                                            else
                                                            {
                                                                List<taskqueues> tqs = new TaskQueuesSqlBll().QueryTaskQueuesExp(new taskqueues { line = cbq.line });
                                                                if (tqs.Count() < 4)
                                                                {
                                                                    //超时close
                                                                    bool boo = await CallOther.Instance.AccessWMStoObtainLocationNew(bcus, brc, cfd: cbq.cfd, line: cbq.line);
                                                                    if (boo)
                                                                    {
                                                                        int i = new CloseBoxQueuesSqlBll().DeleteCloseBoxQueues(cbq);
                                                                    }
                                                                    else
                                                                    {
                                                                        cbq.flag = "N";
                                                                        new CloseBoxQueuesSqlBll().UpdateCloseBoxQueues(cbq);
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    cbq.flag = "N";
                                                                    new CloseBoxQueuesSqlBll().UpdateCloseBoxQueues(cbq);
                                                                }
                                                            }
                                                        }
                                                        #endregion
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                int i = new CloseBoxQueuesSqlBll().DeleteCloseBoxQueues(cbq);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        int i = new CloseBoxQueuesSqlBll().DeleteCloseBoxQueues(cbq);
                                    }
                                }
                            }
                            catch (Exception ee)
                            {
                                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = ee.Message, stacktrace = ee.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                            }
                            finally
                            {
                                //new TaskQueuesSqlBll().UpdateTaskQueuesList(thtq);
                                ctu.flag = "N";
                                new CtuInfoSqlBll().UpdateCtuInfo(ctu);
                                _car_semaphore.Release(); // 释放信号量
                            }
                        }

                    }
                }
            }
            catch (Exception ee)
            {

            }
            finally
            {
                ctu.flag = "N";
                new CtuInfoSqlBll().UpdateCtuInfo(ctu);
            }
        }

        private async void button7_Click(object sender, EventArgs e)
        {
            //查询空框任务数量
            List<ctutask> ctList = new CtuTaskSqlBll().QueryCtuTask();
            var ctGroup = ctList.GroupBy(o => o.ctu).Select(o => new
            {
                Key = o.Key,
                KCount = o.Where(c => c.property == "K").Count(),
                MCount = o.Where(c => c.property == "M").Count(),
                Count = o.Count()
            });

            //选出空框数量==4的CTU编号，且ctu整体任务数，指定该CTU编号触发任务
            string ctu = string.Empty;
            List<string> ctucodes = ctGroup.Where(o => o.MCount < 4).Where(o => o.Count < 8).Select(o => o.Key).ToList();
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

        private async void button9_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(textBox6.Text))
            {
                MessageBox.Show("请在本按钮左边的文本框内输入想分配的料框编号");
            }
            else
            {
                rackcellinfo rrci = new rackcellinfo();
                boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = textBox6.Text }).FirstOrDefault();
                if (brc != null)
                {
                    rrci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell }).FirstOrDefault();
                    //查询对应box里的所有boxcell数据
                    List<boxcellusn> bcus = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = brc.box });
                    if (bcus.Count() > 0)
                    {
                        #region  [不清空，只跳过] 查找usn不为空，且未到位的usn数据，并将其清空
                        List<string> usns = bcus.Where(o => !string.IsNullOrEmpty(o.usn) && o.isok == false).Select(o => o.usn).ToList();
                        if (usns.Count > 0)
                        {
                            return;
                        }
                        #endregion

                        //bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = item.box });
                        //usninfo ui = new USNSqlBll().QueryUSNExp(new usninfo { usn = bcuList.FirstOrDefault().usn }).FirstOrDefault();
                        boxcellusn bcu = bcus.Where(o => !string.IsNullOrEmpty(o.usn)).FirstOrDefault();
                        if (bcu != null)
                        {
                            usninfo ui = new USNSqlBll().QueryUSNExp(new usninfo { usn = bcu.usn }).FirstOrDefault();
                            if (ui != null)
                            {
                                if (ui.area.Contains("OOB"))
                                {
                                    sysoperationlog log = new sysoperationlog { operationusers = "Forest", operationip = "10.60.209.99", operationmodel = "触发RCS任务", operating = "构建OOB成对任务", operatingtime = DateTime.UtcNow };
                                    //初始点位
                                    rackcellinfo rci0 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell, occupy = 2 }).FirstOrDefault();
                                    //目标点位
                                    rackcellinfo rci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { area = ui.area, status = 2, occupy = 2 }).FirstOrDefault();
                                    //起点料框
                                    string box0 = brc.box;
                                    //目标料框
                                    string box1 = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = rci.rackcell }).Select(o => o.box).FirstOrDefault();
                                    if (string.IsNullOrEmpty(box0))
                                    {
                                        log.operationlog = $"OOB任务当前box: {brc.box} 无对应的rackcell, 请检查"; log.result = "失败";
                                    }
                                    else if (rci0 == null)
                                    {
                                        log.operationlog = $"OOB任务当前box: {brc.box} 对应的rackcell: {brc.rackcell}被任务占用, 请检查"; log.result = "失败";
                                    }
                                    else if (rci == null)
                                    {
                                        log.operationlog = $"OOB任务目标点位为空，可能rackcell: {ui.area} 无空闲且安全的点位"; log.result = "失败";
                                    }
                                    else if (string.IsNullOrEmpty(box1))
                                    {
                                        log.operationlog = $"OOB任务请检查初始化数据: {rci.rackcell}货架仓位对应的box料框编号为空"; log.result = "失败";
                                    }
                                    else
                                    {
                                        Dictionary<string, object> dict = new Dictionary<string, object>();
                                        dict.Add("occupy", 1);
                                        //new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci.rackcell);
                                        //new RackCellSqlBll().UpdateRackCellObj(dict, "rackcell", rci0.rackcell);
                                        UpdateRackCellObj(dict, "rackcell", rci0.rackcell);
                                        UpdateRackCellObj(dict, "rackcell", rci.rackcell);

                                        string taskcodea = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                                        string ittaskcodea = "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                                        taskqueues tq = new taskqueues
                                        {
                                            taskcode = taskcodea,
                                            tasktype = "FACTUPufAde",
                                            usercallcodepath = JsonConvert.SerializeObject(new List<PositionCodePathNew>()),
                                            startpoint = rci0.usercallcode,
                                            endpoint = rci.usercallcode,
                                            cfd = "NewCtuTask_OOB",
                                            line = "",
                                            carriercode = brc.box,
                                            ittaskcode = ittaskcodea,
                                            ittasktype = "OOBCTU",
                                            flag = "N",
                                            priority = 1,
                                            starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                                        };
                                        await AddTaskQueues(tq);
                                        //task任务统计处理
                                        try
                                        {
                                            outtaskinfo taskinfo = new OutTaskSqlBll().QueryOutTaskExp(new outtaskinfo { ittaskcode = "00", carriercode = brc.box }).FirstOrDefault();
                                            if (taskinfo != null && !string.IsNullOrEmpty(taskinfo.carriercode))
                                            {
                                                taskinfo.subtaskid = taskcodea;
                                                taskinfo.ittaskcode = ittaskcodea;
                                                taskinfo.tasktype = "IN";
                                                taskinfo.ittasktype = "OOBCTU";
                                                taskinfo.starttime = DateTime.UtcNow.AddHours(8);
                                                new OutTaskSqlBll().UpdateOutTask(taskinfo);
                                            }
                                            else
                                            {
                                                await AddOutTask(new outtaskinfo
                                                {
                                                    subtaskid = taskcodea,
                                                    ittaskcode = ittaskcodea,
                                                    tasktype = "IN",
                                                    ittasktype = "OOBCTU",
                                                    carriertype = "box",
                                                    carriercode = brc.box,
                                                    closetime = DateTime.UtcNow.AddHours(8),
                                                    starttime = DateTime.UtcNow.AddHours(8),
                                                    system = "WMS",
                                                    taskusninfo = "",
                                                    usnscount = 0,
                                                    priority = 1,
                                                    subtaskinfo = ""
                                                });
                                            }
                                        }
                                        catch { }

                                        //await new TaskQueuesSqlBll().AddTaskQueues(new taskqueues
                                        //{
                                        //    taskcode = "TaskQueues" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                                        //    tasktype = "FACTUPufAde",
                                        //    usercallcodepath = JsonConvert.SerializeObject(new List<PositionCodePathNew>()),
                                        //    startpoint = rci0.usercallcode,
                                        //    endpoint = rci.usercallcode,
                                        //    cfd = "NewCtuTask_OOB",
                                        //    line = "",
                                        //    carriercode = brc.box,
                                        //    ittaskcode = "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                                        //    ittasktype = "OOBCTU",
                                        //    flag = "N",
                                        //    priority = 1,
                                        //    starttime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff")
                                        //});
                                        //await CreatePairedTasks(rci0, rci, "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), "OOBCTU", box0, box1, brc);
                                        log.operationlog = $"OOB任务构建执行完成"; log.result = "成功";
                                    }
                                    await AddOperationLog(log);
                                    //await new SysOperationLogBll().AddOperationLog(log);
                                }
                                else
                                {
                                    #region [旧逻辑] [CTU旧调度]
                                    string line = rrci != null ? rrci.device : "";
                                    //超时close
                                    bool boo = await CallOther.Instance.AccessWMStoObtainLocation(bcus, brc, cfd: "NewCtuTask_In", line: line);
                                    if (boo)
                                    {
                                        MessageBox.Show("已成功进入队列");
                                    }
                                    else
                                    {

                                    }
                                    #endregion
                                }
                            }
                        }
                        else
                        {
                            //int i = new CloseBoxQueuesSqlBll().DeleteCloseBoxQueues(cbq);
                        }
                    }
                }
                else
                {

                    //int i = new CloseBoxQueuesSqlBll().DeleteCloseBoxQueues(cbq);
                }
            }
        }

        private async void button11_Click(object sender, EventArgs e)
        {

            try
            {
                List<ctuinfo> ctus = new List<ctuinfo>();

                List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCell();
                List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();
                List<ctutask> ctList = new CtuTaskSqlBll().QueryCtuTask();
                List<taskqueues> tqs = new TaskQueuesSqlBll().QueryTaskQueuesFuzzy(new taskqueues { cfd = "NewCtuTask", flag = "N" });
                var tqgroups = tqs.GroupBy(o => new { o.cfd, o.line });
                //按不同触发点分组
                foreach (var tqgroup in tqgroups)
                {
                    if (tqgroup.Key.cfd == "NewCtuTask_In")
                    {
                        List<ctutask> cts = ctList.Where(o => o.line == tqgroup.Key.line && o.isok == "未完成").ToList();
                        if (cts.Count() > 0) continue;
                    }
                    List<taskqueues> thtq = new List<taskqueues>();
                    if (true)
                    {
                        List<taskqueues> tqtarget = tqgroup.Take(4).Select(o => new taskqueues
                        {
                            id = o.id,
                            taskcode = o.taskcode,
                            tasktype = o.tasktype,
                            usercallcodepath = o.usercallcodepath,
                            startpoint = o.startpoint,
                            endpoint = o.endpoint,
                            cfd = o.cfd,
                            line = o.line,
                            carriercode = o.carriercode,
                            ittaskcode = o.ittaskcode,
                            ittasktype = o.ittasktype,
                            priority = o.priority,
                            starttime = o.starttime,
                            isdone = o.isdone,
                            flag = "Y"
                        }).ToList();
                        new TaskQueuesSqlBll().UpdateTaskQueuesList(tqtarget);

                        await _car_semaphore.WaitAsync(); // 异步等待获取信号量
                                                          //寻找空闲CTU
                                                          //ctuinfo ctu = QueryIdleCTU(tqgroup.Key.cfd, tqgroup.Key.line, false);
                        ctuinfo ctu = QueryIdleCTU(tqgroup.Key.cfd, tqgroup.Key.line);
                        try
                        {
                            if (ctu != null && !string.IsNullOrEmpty(ctu.ctu))
                            {
                                //将同一触发点的任务循环执行
                                foreach (var tq in tqtarget)
                                {
                                    //队列里有明确终点
                                    if (!string.IsNullOrEmpty(tq.endpoint))
                                    {
                                        var rci0 = rciList.Where(o => o.usercallcode == tq.startpoint).FirstOrDefault();
                                        var rci1 = rciList.Where(o => o.usercallcode == tq.endpoint).FirstOrDefault();
                                        var brc = brcList.Where(o => o.box == tq.carriercode).FirstOrDefault();
                                        bool boo = await CallOther.Instance.CreateTasksNew(rci0, rci1, tq.ittaskcode, tq.ittasktype, brc, ctucode: ctu.ctu, line: tq.line);
                                        if (boo)
                                        {
                                            new TaskQueuesSqlBll().DeleteTaskQueues(tq);
                                        }
                                        else
                                        {
                                            tq.flag = "N";
                                            thtq.Add(tq);
                                        }
                                    }
                                    //队列里无明确终点，需要重新计算终点坐标
                                    else
                                    {
                                        if (tq.ittasktype.Contains("Tally"))
                                        {
                                            var rci0 = rciList.Where(o => o.usercallcode == tq.startpoint).FirstOrDefault();
                                            var rci1 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { area = "Tally", status = 2, occupy = 2 }).FirstOrDefault();
                                            var brc = brcList.Where(o => o.box == tq.carriercode).FirstOrDefault();
                                            if (rci1 != null)
                                            {
                                                rci1.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci1);

                                                bool boo = await CallOther.Instance.CreateTasksNew(rci0, rci1, tq.ittaskcode, tq.ittasktype, brc, ctucode: ctu.ctu, line: tq.line);
                                                if (boo)
                                                {
                                                    new TaskQueuesSqlBll().DeleteTaskQueues(tq);
                                                }
                                                else
                                                {
                                                    tq.flag = "N";
                                                    thtq.Add(tq);
                                                }
                                            }
                                            else
                                            {
                                                tq.flag = "N";
                                                thtq.Add(tq);
                                            }
                                        }
                                        else if (tq.line.Contains("Pack"))
                                        {
                                            var rci0 = rciList.Where(o => o.usercallcode == tq.startpoint).FirstOrDefault();
                                            var rci1 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { area = tq.line, status = 2, occupy = 2 }).FirstOrDefault();
                                            var brc = brcList.Where(o => o.box == tq.carriercode).FirstOrDefault();
                                            if (rci1 != null)
                                            {
                                                rci1.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci1);

                                                bool boo = await CallOther.Instance.CreateTasksNew(rci0, rci1, tq.ittaskcode, tq.ittasktype, brc, ctucode: ctu.ctu, line: tq.line);
                                                if (boo)
                                                {
                                                    new TaskQueuesSqlBll().DeleteTaskQueues(tq);
                                                }
                                                else
                                                {
                                                    tq.flag = "N";
                                                    thtq.Add(tq);
                                                }
                                            }
                                            else
                                            {

                                                tq.flag = "N";
                                                thtq.Add(tq);
                                            }
                                        }
                                    }
                                }

                                //new TaskQueuesSqlBll().UpdateTaskQueuesList(thtq);
                            }
                            else
                            {
                                thtq = tqtarget.Select(o => new taskqueues
                                {
                                    id = o.id,
                                    taskcode = o.taskcode,
                                    tasktype = o.tasktype,
                                    usercallcodepath = o.usercallcodepath,
                                    startpoint = o.startpoint,
                                    endpoint = o.endpoint,
                                    cfd = o.cfd,
                                    line = o.line,
                                    carriercode = o.carriercode,
                                    ittaskcode = o.ittaskcode,
                                    ittasktype = o.ittasktype,
                                    priority = o.priority,
                                    starttime = o.starttime,
                                    isdone = o.isdone,
                                    flag = "N"
                                }).ToList();
                                //new TaskQueuesSqlBll().UpdateTaskQueuesList(thtq);
                            }

                        }
                        catch (Exception ee)
                        {
                            await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = ee.Message, stacktrace = ee.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
                        }
                        finally
                        {
                            new TaskQueuesSqlBll().UpdateTaskQueuesList(thtq);
                            ctu.flag = "N";
                            new CtuInfoSqlBll().UpdateCtuInfo(ctu);
                            _car_semaphore.Release(); // 释放信号量
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                await new SysExceptionBll().AddException(new sysexceptionrecord { excmessage = ee.Message, stacktrace = ee.StackTrace, thentime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
            }
        }

        private async void button12_Click(object sender, EventArgs e)
        {
            try
            {
                List<ctuinfo> ciList = new CtuInfoSqlBll().QueryCtuInfo();
                foreach (var ci in ciList)
                {
                    AGVResEntity are = await new RCSBll().QueryRobotNew(new AGVRequestEntity { singleRobotCode = ci.ctu });
                    if (!string.IsNullOrEmpty(are.code))
                    {
                        if (are.code == "Err_DataValidationFailed")
                        {

                        }
                        else
                        {
                            var robotinfo = JsonConvert.DeserializeObject<SingleRobotCodeInfo>(are.data.ToString());
                            if (robotinfo != null && robotinfo.robotStatus.charging == "YES")
                            {
                                List<ctutask> cs = new List<ctutask>();
                                List<ctutask> cts = new CtuTaskSqlBll().QueryCtuTaskExp(new ctutask { ctu = ci.ctu });
                                foreach (var ct in cts)
                                {
                                    if (ct.isok == "未完成")
                                    {
                                        ct.isok = "已处理";
                                        cs.Add(ct);
                                    }
                                }
                                new CtuTaskSqlBll().UpdateCtuTaskList(cs);
                            }
                        }
                    }
                }
            }
            catch (Exception ee)
            {

            }

            try
            {
                List<boxrackcell> bbs = new List<boxrackcell>();

                List<boxrackcell> brcs = new BoxRackCellSqlBll().QueryBoxRackCellExpFuzzy(new boxrackcell { rackcell = "M0000" });
                List<rackcellinfo> rcis = new RackCellSqlBll().QueryRackCellExpFuzzy(new rackcellinfo { area = "DA" });
                var rciss = rcis.GroupBy(o => o.device).ToList();
                foreach (var rcisss in rciss)
                {
                    int i = 0;
                    foreach (var rci in rcisss)
                    {
                        boxrackcell brc = brcs.Where(o => o.rackcell == rci.rackcell).FirstOrDefault();
                        if (brc != null)
                        {
                            if (string.IsNullOrEmpty(brc.box))
                            {
                                i++;
                                bbs.Add(brc);
                            }
                        }
                        else
                        {

                        }
                    }
                    //如果i>1，单面的无框数大于1
                    if (i > 1)
                    {
                        int totalNumber = 0; int totalPage = 0;
                        List<sysoperationlog> sols = new SysOperationLogBll().QueryOperationLogExpFuzzy(new sysoperationlog { operationlog = "M0000" }, ref totalNumber, ref totalPage, 1, 10000);
                        foreach (var brc in bbs)
                        {
                            string result = "";
                            //寻找rackcell对应的box的绑定信息
                            sysoperationlog sol = sols.Where(o => o.operationlog.Contains(brc.rackcell)).FirstOrDefault();
                            if (sol != null)
                            {
                                if (sol.operating == "空框任务结束，删除表里空框任务" || sol.operating == "空框任务结束，绑定空框和货架仓位的位置")
                                {
                                    // 第一步：按 "=>" 分割字符串
                                    string[] parts = sol.operationlog.Split(new[] { "=>" }, StringSplitOptions.None);

                                    // 第二步：验证分割结果并提取值
                                    if (parts.Length > 1)
                                    {
                                        // 第三步：按逗号分割第二部分
                                        string[] subParts = parts[1].Split(',');
                                        if (subParts.Length > 0)
                                        {
                                            result = subParts[0]; // 提取第一个逗号前的内容
                                        }
                                    }
                                    brc.box = result;
                                }
                            }
                            else
                            {

                            }
                        }
                        int j = new BoxRackCellSqlBll().UpdateBoxRackCellList(bbs);

                        bbs = new List<boxrackcell>();
                    }
                    else
                    {
                        bbs = new List<boxrackcell>();
                    }
                }
            }
            catch (Exception ee)
            {

            }
        }

        private async void button8_Click(object sender, EventArgs e)
        {
            #region [新逻辑] 卡4任务触发(满5任务判断)
            if (true)
            {

                #region [新逻辑] [CTU新调度] 
                //boxrackcell bbb = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = textBox11.Text }).FirstOrDefault();
                //if (bbb != null && bbb.isok)
                //{
                //    List<closeboxqueues> cbqss = new CloseBoxQueuesSqlBll().QueryCloseBoxQueuesExp(new closeboxqueues { box = textBox11.Text });
                //    if (cbqss.Count == 0)
                //    {
                //        //bbb.isok = false;
                //        //new BoxRackCellSqlBll().UpdateBoxRackCell(bbb);
                //        //存入数据库里
                //        await new CloseBoxQueuesSqlBll().AddCloseBoxQueues(new closeboxqueues
                //        {
                //            box = textBox11.Text,
                //            line = textBox10.Text,
                //            flag = "N",
                //            cfd = ""
                //        });
                //    }
                //}


                boxrackcell bbb = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { rackcell = textBox7.Text }).FirstOrDefault();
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
                            flag = "N",
                            cfd = textBox7.Text
                        });
                    }
                }
                #endregion

                #region [新逻辑] [CTU新调度] 满5触发
                //判断是否满5
                List<closeboxqueues> cbqs = new CloseBoxQueuesSqlBll().QueryCloseBoxQueues();
                if (cbqs.Count >= 4)
                {
                    //查询空框任务数量
                    List<ctutask> ctList = new CtuTaskSqlBll().QueryCtuTask();
                    var ctGroup = ctList.GroupBy(o => o.ctu).Select(o => new
                    {
                        Key = o.Key,
                        KCount = o.Where(c => c.property == "K").Count(),
                        MCount = o.Where(c => c.property == "M").Count(),
                        Count = o.Count()
                    });

                    //选出空框数量==4的CTU编号，且ctu整体任务数，指定该CTU编号触发任务
                    string ctu = string.Empty;
                    List<string> ctucodes = ctGroup.Where(o => o.MCount == 0).Where(o => o.Count <= 8).Select(o => o.Key).ToList();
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
                            //List<boxcellusn> boxcellusns = bcuss.Where(o => o.box == cbq.box).ToList();
                            //boxrackcell boxrackcell = brcss.Where(o => o.box == cbq.box).FirstOrDefault();
                            boxrackcell boxrackcell = brcss.Where(o => o.rackcell == cbq.cfd).FirstOrDefault();
                            if (boxrackcell != null)
                            {
                                rackcellinfo rci0 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = boxrackcell.rackcell, occupy = 2 }).FirstOrDefault();
                                rackcellinfo rci1 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = cbq.line, occupy = 2 }).FirstOrDefault();

                                rci0.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci0);
                                rci1.occupy = 1; new RackCellSqlBll().UpdateRackCell(rci1);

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
    }



    public class InventoryOptimizer
    {
        private readonly WarehouseRepository _repository;

        public InventoryOptimizer()
        {
            _repository = new WarehouseRepository();
        }

        public List<MoveRecord> OptimizeBoxes1(List<string> boxList)
        {
            // 1. 获取仓位和储位信息
            var rackCells = _repository.GetBoxRackCells(boxList);
            var allBoxCells = _repository.GetBoxCells(boxList);

            // 2. 按料箱分组并计算填充率
            var boxGroups = allBoxCells
                .GroupBy(c => c.box)
                .Select(g => new
                {
                    Box = g.Key,
                    NonEmptyCount = g.Count(c => !string.IsNullOrEmpty(c.usn)),
                    EmptyCells = g.Where(c => string.IsNullOrEmpty(c.usn)).ToList(),
                    NonEmptyCells = g.Where(c => !string.IsNullOrEmpty(c.usn)).ToList()
                })
                .OrderBy(g => g.NonEmptyCount)  // 按填充率升序排序
                .ToList();

            // 3. 验证是否可腾空
            int totalCapacity = boxGroups.Count() * 4;
            int totalItems = boxGroups.Sum(g => g.NonEmptyCount);
            if (totalItems > totalCapacity - 4)
            {
                MessageBox.Show("无法腾空料箱：总物品数超过可用容量");
                return new List<MoveRecord>();
            }

            // 4. 确定源料箱和目标料箱
            var sourceBox = boxGroups.First();  // 填充最少的料箱
            var targetBox = boxGroups.Last();    // 填充最多的料箱

            // 5. 准备移动记录
            var moveRecords = new List<MoveRecord>();
            var sourceRackCell = rackCells.Where(o => o.box == sourceBox.Box).FirstOrDefault();
            var targetRackCell = rackCells.Where(o => o.box == targetBox.Box).FirstOrDefault();

            // 6. 执行移动操作
            foreach (var cell in sourceBox.NonEmptyCells)
            {
                // 查找目标料箱中的空储位
                var targetEmptyCell = targetBox.EmptyCells.FirstOrDefault();
                if (targetEmptyCell == null) break;

                MoveRecord mr = new MoveRecord();
                mr.USN = cell.usn;
                mr.FromBoxCell = cell.boxcell;
                mr.FromRackCell = sourceRackCell.rackcell;
                mr.ToBoxCell = targetEmptyCell.boxcell;
                mr.ToRackCell = targetRackCell.rackcell;
                // 记录移动信息
                moveRecords.Add(mr);

                // 更新数据库
                _repository.UpdateBoxCell(cell.boxcell, "", sourceBox.Box); // 清空源储位
                _repository.UpdateBoxCell(targetEmptyCell.boxcell, cell.usn, targetBox.Box); // 填充目标储位

                //Dictionary<string, object> dict = new Dictionary<string, object>();
                //dict.Add("boxcell", boxcell);
                //int l = new USNSqlBll().UpdateUSNObj(dict, "usn", usn);

                // 更新本地缓存
                targetBox.EmptyCells.Remove(targetEmptyCell);
            }

            return moveRecords;
        }

        public List<TallyResult> OptimizeBoxes(List<string> boxList)
        {
            // 1. 获取仓位和储位信息
            var rackCells = _repository.GetBoxRackCells(boxList);
            var allBoxCells = _repository.GetBoxCells(boxList);

            // 2. 创建料箱分组（使用自定义类）
            var boxGroups = allBoxCells
                .GroupBy(c => c.box)
                .Select(g => new
                {
                    Box = g.Key,
                    EmptyCells = g.Where(c => string.IsNullOrEmpty(c.usn)).ToList(),
                    NonEmptyCells = g.Where(c => !string.IsNullOrEmpty(c.usn)).ToList()
                })
                .ToList();

            // 3. 验证是否可腾空
            int totalItems = boxGroups.Sum(g => g.NonEmptyCells.Count);
            int totalCapacity = boxGroups.Count * 4; // 假设每个料箱4个储位
            if (totalItems > totalCapacity - 4)
            {
                MessageBox.Show("无法腾空料箱：总物品数超过可用容量");
                return new List<TallyResult>();
            }

            // 4. 创建料箱到仓位的映射字典
            var rackCellDict = rackCells.ToDictionary(rc => rc.box, rc => rc.rackcell);

            // 5. 准备移动记录
            var moveRecords = new List<TallyResult>();

            // 6. 循环移动直到有料箱腾空
            // 6.1 按填充率排序（升序：填充率低的在前）
            var sortedBoxes = boxGroups
                .OrderBy(bg => bg.NonEmptyCells.Count)
                .ToList();
            //while (boxGroups.Any(bg => bg.NonEmptyCells.Count == 0) == false) // 当没有空料箱时继续
            while (sortedBoxes.Count() > 1) // 当没有空料箱时继续
            {
                var sourceBox = sortedBoxes.First();  // 填充率最低
                var targetBox = sortedBoxes.Last();   // 填充率最高

                // 6.2 检查移动条件
                if (sourceBox.NonEmptyCells.Count == 0)
                {
                    if (sortedBoxes.Count() >= 2)
                    {
                        sortedBoxes.Remove(sourceBox);

                        sourceBox = sortedBoxes.First();  // 填充率最低
                    }
                    else
                    {
                        break; // 源料箱已空
                    }
                }
                if (targetBox.EmptyCells.Count == 0)           // 目标料箱已满
                {
                    MessageBox.Show($"料箱 {targetBox.Box} 已无空储位");

                    if (sortedBoxes.Count() >= 2)
                    {
                        sortedBoxes.Remove(targetBox);

                        sourceBox = sortedBoxes.Last();  // 填充率最低
                    }
                    continue;
                }

                // 6.3 执行移动
                var sourceCell = sourceBox.NonEmptyCells[0];  // 取第一个有物品的储位
                var targetCell = targetBox.EmptyCells[0];     // 取第一个空储位

                // 创建移动记录
                moveRecords.Add(new TallyResult
                {
                    usn = sourceCell.usn,
                    oldboxcell = sourceCell.boxcell,
                    oldrackcell = rackCellDict[sourceBox.Box],
                    newboxcell = targetCell.boxcell,
                    newrackcell = rackCellDict[targetBox.Box]
                });

                // 6.4 更新数据库
                _repository.UpdateBoxCell(sourceCell.boxcell, "", sourceBox.Box);    // 清空源储位
                _repository.UpdateBoxCell(targetCell.boxcell, sourceCell.usn, targetBox.Box); // 填充目标储位

                // 6.5 更新本地缓存
                // 源料箱：移除物品
                sourceBox.NonEmptyCells.Remove(sourceCell);
                sourceBox.EmptyCells.Add(sourceCell);  // 标记为空储位

                // 目标料箱：添加物品
                targetBox.EmptyCells.Remove(targetCell);
                targetBox.NonEmptyCells.Add(targetCell);
                targetCell.usn = sourceCell.usn;       // 更新USN
                sourceCell.usn = "";                   // 清空源USN

                if (sourceBox.NonEmptyCells.Count == 0)
                {
                    if (sortedBoxes.Count() >= 2)
                    {
                        sortedBoxes.Remove(sourceBox);

                        sourceBox = sortedBoxes.First();  // 填充率最低
                    }
                }
            }
            return moveRecords;
        }

    }

    public class WarehouseRepository
    {
        // 获取料箱仓位信息
        public List<boxrackcell> GetBoxRackCells(List<string> boxs)
        {
            var result = new BoxRackCellSqlBll().QueryBoxRackCellExpList(boxs);
            return result;
        }

        // 获取料箱储位信息
        public List<boxcellusn> GetBoxCells(List<string> boxs)
        {
            var result = new BoxCellUsnSqlBll().QueryBoxCellUsnExpBoxList(boxs);
            return result;
        }

        // 更新储位信息
        public void UpdateBoxCell(string boxcell, string usn, string box)
        {
            Dictionary<string, object> dict = new Dictionary<string, object>();
            dict.Add("usn", usn);
            int i = new BoxCellUsnSqlBll().UpdateBoxCellUsnObj(dict, "boxcell", boxcell);
        }
    }


    public class MoveRecord
    {
        public string USN;
        public string FromBoxCell;
        public string FromRackCell;
        public string ToBoxCell;
        public string ToRackCell;
    }



    public class SingleRobotCodeInfo
    {
        public string singleRobotCode { get; set; }
        public int robotDir { get; set; }
        public string robotIp { get; set; }
        public string mapCode { get; set; }
        public int battery { get; set; }
        public string x { get; set; }
        public string y { get; set; }
        public int speed { get; set; }
        public RobotStatus robotStatus { get; set; }
        public object extra { get; set; }
    }
    public class RobotStatus
    {
        public string abnormal { get; set; }
        public string charging { get; set; }
        public string network { get; set; }
        public string taskable { get; set; }
        public string manual { get; set; }
        public string emergency { get; set; }
    }
}
