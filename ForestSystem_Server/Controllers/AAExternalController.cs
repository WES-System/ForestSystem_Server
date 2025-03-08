using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using ForestSystem_Server.Controllers;
using BLL;
using Model;
using System.Transactions; // 引入事务命名空间  


namespace ForestSystem_Server.Controllers1
{
    public class ExternalController : Controller
    {
        /// <summary>
        /// [手动close料框] LMS通知森林系统Close料框
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> CloseBox()
        {
            string IP = GetCallerIP();


            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();

            string Result = string.Empty;
            string Message = string.Empty;

            CloseBoxInfo cbi = new CloseBoxInfo();
            cbi = JsonConvert.DeserializeObject<CloseBoxInfo>(data);

            List<boxcellusn> bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsn();
            List<usninfo> uiList = new USNSqlBll().QueryUSN();
            if (cbi.Pns != null)
            {
                Result = "Y"; Message = "执行成功";


                var result = bcuList
                    .Join(uiList.Where(u => cbi.Pns.Contains(u.upn)),  // 先筛选有效USN
                          b => b.usn,
                          u => u.usn,
                          (b, u) => new { b.box, u.upn })
                    .GroupBy(x => x.box)
                    .Select(g => new
                    {
                        box = g.Key,
                        upn = g.Select(x => x.upn).Distinct().ToList().First()
                    });
                List<boxrackcell> brcList = new List<boxrackcell>();
                foreach (var item in result)
                {
                    var brc = new BoxRackCellSqlBll().QueryBoxRackCellObj("box", item.box).First();
                    brcList.Add(brc);
                }
                //本地数据库内包含的数据
                List<string> upnList = result.Select(o => o.upn).ToList();
                var missingItems = cbi.Pns.Except(upnList, StringComparer.OrdinalIgnoreCase).ToList();   //看传入的数据有没有本地没有的数据
                if (missingItems != null)
                {
                    Result = "N";
                    Message = "找不到" + String.Join(",", missingItems);
                }
            }
            else
            {
                Result = "N";
                Message = "PN为空";
            }
            return Json(new
            {
                CallerIP = IP,
                Plan = cbi.Plant,
                Pns = cbi.Pns,

                Result = Result,
                Message = Message
            }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// [自动码垛入库] For码垛码垛机自动放料入料框，SFCS抛送机台基本资讯和分区结果给森林系统
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> SyncPackingUsnInfo()
        {
            string IP = GetCallerIP();

            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();

            string Result = string.Empty;
            string Message = string.Empty;

            PackingUsnInfo pui = JsonConvert.DeserializeObject<PackingUsnInfo>(data);
            if (pui != null)
            {
                Result = "Y";
                Message = "执行成功";
            }
            else
            {
                Result = "N";
                Message = "执行失败";
            }
            return Json(new
            {
                CallerIP = IP,
                plant = pui.Plant,
                usn = pui.Usn,
                so = pui.So,
                motype = pui.Motype,
                storeloc = pui.StoreLoc,
                upn = pui.Upn,
                batchid = pui.BatchId,
                mcid = pui.Mcid,
                area = pui.Area,
                key = pui.Key,
                lastusnflag = pui.LastUsnFlag,
                onlyusnqtyflag = pui.OnlyOneUsnFlag,
                packingslip = pui.PackingSlip,
                packingtype = pui.PackingType,
                cartonid = pui.CartonId,
                usnqtybycarton = pui.UsnQtyByCarton,
                line = pui.Line,

                Result = Result,
                Message = Message
            }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// [码垛] 分配料框
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> AllocationBox()
        {
            //将USN信息传入进来，

            //[表usninfo] 查询area和key值条件对应的料框储位，获取到第一个list1
            //1、如果有相同的，就在list1内查询该USN的对应Key值（假如是UPN，就查询UPN的值），获得到第二个list2
            //1.1 在list2中查询到涉及到的料框储位信息，
            //1.1.1 [表boxcellusn] 在料框储位表里，根据以上储位信息，找出储位对应料框储位是否含有“USN为空”的储位，随机分配给USN。

            //2、如果没有相同的，查询空料框，取出第一个料框空储位，分配给USN

            //如果area是OOB，则将所有的OOB分配到一起


            //[表boxrackcell] 判断分配的料框是否有time，如果没有，就添加“超时限制”，如果有，不做操作
            //将最终分配的位置，做成对应关系return出去。
            return Json(new { });
        }

        /// <summary>
        /// [入库理货] 理货调用此方案
        /// </summary>
        /// <param name="bcList"></param>
        /// <returns></returns>
        public async Task<JsonResult> Tally(List<string> bcList)
        {
            // 根据传入的料框编号，查询料框内部的机台USN

            // 判断USN的key值信息，通过key值信息做一个理货判断

            // 对料框尾数框进行一个数量排序，从大到小

            // 将小料框的USN分配到大料框里去

            // 将变动的数据，做成对应关系return出去。
            return Json(new { });
        }

        /// <summary>
        /// [机台出库自动码板] LMS计算完出库任务后，通知森林系统搬运机台出库
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> MoveOutTask()
        {
            string IP = GetCallerIP();

            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();

            string Result = string.Empty;
            string Message = string.Empty;

            MoveOutTaskInfo moti1 = new MoveOutTaskInfo();
            moti1.SnInfos = new List<SNInfo>();
            moti1.CTNData = new CTNData();
            var moti2 = JsonConvert.SerializeObject(moti1);
            if (moti2 == null)
            {

            }
            MoveOutTaskInfo moti;

            try
            {
                moti = JsonConvert.DeserializeObject<MoveOutTaskInfo>(data);

                List<outtaskinfo> otiList = new List<outtaskinfo>();
                foreach (var item in moti.SnInfos)
                {
                    // 将出库任务保存到数据库内部
                    // item.SubTaskID
                    otiList.Add(new outtaskinfo { subtaskid = item.SubTaskID, priority = item.Priority, subtaskinfo = JsonConvert.SerializeObject(item.SubTaskInfo), starttime = DateTime.Now, system = "LMS", isdone = "未完成" });

                }
                int i = new OutTaskSqlBll().AddOutTaskList(otiList);
                TaskStart();
                if (moti != null)
                {
                    Result = "Y";
                    Message = $"已收到LMS出库任务清单，并存入{i}条子任务，流水号为: {moti.MessageID}";
                }
                else
                {
                    Result = "N";
                    Message = $"收到LMS出库任务清单，解析失败，传入数据为：{data}";
                }
            }
            catch (Exception e)
            {
                Result = "N";
                Message = $"收到LMS出库任务清单，解析失败，传入数据为：{data}";
            }
            // 计入接口调用日志
            return Json(new
            {
                CallerIP = IP,

                Result = Result,
                Message = Message
            }, JsonRequestBehavior.AllowGet);
        }

        public async Task<JsonResult> TaskStartTest()
        {
            TaskStart();

            return Json(new { });
        }
        public void TaskStart()
        {
            outtaskinfo oti = new OutTaskSqlBll().QueryOutTaskObjSort("isdone", "未完成").First();
            if (oti == null)
            {
                return;
            }
            // 选择第一个SubTaskID，开始执行。
            // 将usn内容按照rackcell分组
            List<SubTaskInfo> stiList = JsonConvert.DeserializeObject<List<SubTaskInfo>>(oti.subtaskinfo);
            var groupedData = stiList
                .GroupBy(o => o.RackCell)
                .ToList();
            groupedData.GetType();
            List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCell();
            var query = stiList
                .Join(rciList,// 连接两张表
                    task => task.RackCell,
                    box => box.rackcell,
                    (task, box) => new { task.USN, task.RackCell, box.rack })
                .GroupBy(x => x.rack)// 按Box分组
                .Select(g => new
                {
                    Rack = g.Key,
                    // 统计当前Box下使用的唯一Cell数量
                    UsedRackCells = g.Select(x => x.RackCell).Distinct().Count(),
                    // 统计当前Box对应的总记录数
                    TotalRecords = g.Count(),
                    // 列出所有使用的Cell
                    RackCells = g.Select(x => x.RackCell).Distinct(),
                    // 列出所有涉及的usn
                    USNs = g.Select(x => x.USN)
                });
            pointinfo p = new PointSqlBll().QueryPointExp(new pointinfo { area = "码板机", status = 2, occupy = 2 }).Where(o => string.IsNullOrEmpty(o.rack)).ToList().First();
            // 用分组信息判断同一个rack是否有两个框
            // 如果是，呼叫AGV搬运，如果不是，呼叫CTU搬运
            foreach (var item in query)
            {
                string ini = string.Empty;
                string fin = string.Empty;
                string taskTyp = string.Empty;
                if (item.UsedRackCells >= 2)
                {
                    // 派遣AGV将整个货架全部搬出去
                    rackcellinfo rci = rciList.Where(o => o.rack == item.Rack).First();
                    ini = rci.usercallcode;              //寻找货架的点位，作为起点
                    //pointinfo pi = new PointSqlBll().QueryRoleExp(new pointinfo { area = "码板机", device= p.device, rack = "", status = 2, occupy = 2 }).First();
                    if (p != null) fin = p.usercallcode;                            //寻找工作台的点位，作为终点
                    else
                    {
                        //加入等待任务排队
                        new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = "", ittaskcode = oti.subtaskid, tasktype = taskTyp, startpoint = ini, endpoint = fin, isreturn = "任务需要返回", taskstatus = "任务未触发" });
                        continue;
                    }

                    //触发AGV搬运
                }
                else
                {
                    // 派遣CTU将料框搬出去，这里料框起点为RackCell
                    ini = item.RackCells.First();        //寻找料框的货架仓位，作为起点
                    fin = "";                            //寻找工作台的货架仓位，作为终点
                    rackcellinfo rci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { area = "码板机", device = p.device }).First();
                    if (rci != null) fin = rci.rackcell;
                    else
                    {
                        //加入等待任务排队
                        new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = "", ittaskcode = oti.subtaskid, tasktype = taskTyp, startpoint = ini, endpoint = fin, isreturn = "任务需要返回", taskstatus = "任务未触发" });
                        continue;
                    }

                    //触发CTU搬运
                }
                // 记录RCS任务和SubTaskID的对应关系，完成状态
                new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = "robottaskcode", ittaskcode = oti.subtaskid, tasktype = taskTyp, startpoint = ini, endpoint = fin, isreturn = "任务需要返回", taskstatus = "任务已触发", starttime = DateTime.UtcNow, endtime = DateTime.UtcNow });
            }

            // [RCS通知] 任务全部搬运完成后
            // 判断完成任务的RCS单号对应的SubTaskID单号有没有未完成的RCS任务，若完成执行下一步，若存在未完成，不做处理
            taskrelationship trs = new TaskRelationshipSqlBll().QueryTaskRelationshipObj("robottaskcode", "robottaskcode").First();
            List<taskrelationship> trsList = new TaskRelationshipSqlBll().QueryTaskRelationshipExp(new taskrelationship { ittaskcode = trs.ittaskcode, isdone = "未完成" });
            if (trsList.Count > 0)
            {

            }

            // [上位机判定]
            // 将SubTaskID涉及到的USN，通知到上位机，逐条告知手臂挑拣机台。
            // 手臂挑拣完成反馈后，通知码板机，机台USN数据。
            // 等待手臂完全挑选完成，上位机通知森林系统触发返回任务。

            // [码板机通知]出库任务搬运完成后，记录出库返回任务，遵循从哪儿来，回哪儿去原则
            List<taskrelationship> trsList1 = new TaskRelationshipSqlBll().QueryTaskRelationshipExp(new taskrelationship { ittaskcode = "SubTaskID", isreturn = "任务需要返回", taskstatus = "任务待返回" });
            foreach (var item in trsList1)
            {
                string startpoint = item.endpoint;
                string endpoint = item.startpoint;
                string tasktype = item.tasktype;
                //触发RCS搬运任务
            }

            // 根据判断数据库出库任务查询usn的boxcell，通过boxcell查询box信息，
            List<outtaskinfo> otiList = new OutTaskSqlBll().QueryOutTaskObjSort("isdone", "未完成");
            foreach (var item in otiList)
            {
                List<SubTaskInfo> sList = JsonConvert.DeserializeObject<List<SubTaskInfo>>(oti.subtaskinfo);

                //List<string> str = sList.Where(o => o.BoxCell).
            }
            // 看是否包含在返回任务的料框内，如果包含，跳过该返回任务。

            // 同时，触发下一个SubTaskID
            //TaskStart();
        }

        /// <summary>
        /// /AGVExternal/ReceiveCommands
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> ReceiveCommands()
        {
            string IP = GetCallerIP();

            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();

            string Result = string.Empty;
            string Message = string.Empty;
            try
            {
                WmsInfo wi = JsonConvert.DeserializeObject<WmsInfo>(data);
                switch (wi.TaskType)
                {
                    case TaskType.AGVBinInit:                       // 通知森林系统货架初始化
                        break;
                    case TaskType.AGVBinDeInit:                     // 删除没有库存的货架
                        break;
                    case TaskType.AGVEmptyRack:                     // 叫出空货架
                        break;
                    case TaskType.AGVScan:                          // 通知森林系统把摆放好的货架拉到扫描区
                        break;
                    case TaskType.AGVMove:                          // 通知森林系统拉走货架,机台到指定区域
                        break;
                    case TaskType.AGVBinToBinTransfer:              // 通知森林系统产生理货任务
                        break;
                    case TaskType.AGVCycleCount:                    // 通知森林系统产生盘点任务并盘点
                        break;
                    case TaskType.AGVGI:                            // 产生手动出库任务,并通知森林系统出到指定工作台
                        break;
                    default:                                        // 其他
                        break;
                }
                var jsonstr = JsonConvert.SerializeObject(wi);
                if (wi != null)
                {
                    Result = "Y";
                    Message = "执行成功";
                }
                else
                {
                    Result = "N";
                    Message = "执行失败";
                }
            }
            catch (Exception)
            {

                throw;
            }
            return Json(new
            {
                CallerIP = IP,

                Result = Result,
                Message = Message
            }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// OOB机台出OOB LCS,OOB人员指定需要搬运的料框或货架，SFCS通知森林系统进行搬运
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> InformMoveOutOOBLocation()
        {
            string IP = GetCallerIP();

            var stream = new System.IO.StreamReader(Request.InputStream);
            var data = stream.ReadToEnd();

            string Result = string.Empty;
            string Message = string.Empty;


            return Json(new
            {
                CallerIP = IP,

                Result = Result,
                Message = Message
            }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// 获取调用方IP
        /// </summary>
        /// <returns></returns>
        public string GetCallerIP()
        {
            string ipAddress;
            if (System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null)
            {
                ipAddress = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            }
            else if (System.Web.HttpContext.Current.Request.UserHostAddress.Length > 0)
            {
                ipAddress = System.Web.HttpContext.Current.Request.UserHostAddress;
            }
            else
            {
                ipAddress = "无法获取";
            }

            return ipAddress;
        }
    }

    /// <summary>
    /// LMS通知森林系统Close料框发的信息集合
    /// </summary>
    public class CloseBoxInfo
    {
        /// <summary>
        /// 厂别
        /// </summary>
        public string Plant { get; set; }

        /// <summary>
        /// 需要Close料框的PN
        /// </summary>
        public List<string> Pns { get; set; }
    }

    /// <summary>
    /// For码垛码垛机自动放料入料框，SFCS抛送机台基本资讯和分区结果给森林系统的信息集合
    /// </summary>
    public class PackingUsnInfo
    {
        /// <summary>
        /// 厂别
        /// </summary>
        public string Plant { get; set; }
        /// <summary>
        /// 机台序列号(Unit Serial Number)
        /// </summary>
        public string Usn { get; set; }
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
        /// carton里面的机台数量
        /// "UsnQtyByCarton":5
        /// </summary>
        public int UsnQtyByCarton { get; set; }
        /// <summary>
        /// "Line":"A01"
        /// </summary>
        public string Line { get; set; }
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

    #region 对WMS发送的消息进行解析与响应
    /// <summary>
    /// WMS发送的消息
    /// </summary>
    public class WmsInfo
    {
        /// <summary>
        /// 厂别
        /// </summary>
        public string Plant { get; set; }
        /// <summary>
        /// 注意AGVGroup、CommandType和TaskType
        /// </summary>
        public string AGVGroup { get; set; }
        /// <summary>
        /// 任务指令
        /// AGVCarryIn      -- 入库
        /// AGVCarryOut     -- 出库
        /// </summary>
        public CommandType CommandType { get; set; }
        /// <summary>
        /// 任务类型
        /// AGVBinInit              -- 通知森林系统货架初始化
        /// AGVBinDeInit            -- 删除没有库存的货架
        /// AGVEmptyRack            -- 叫出空货架
        /// AGVScan                 -- 通知森林系统把摆放好的货架拉到扫描区
        /// AGVMove                 -- 通知森林系统拉走货架,机台到指定区域
        ///                             -- > 1. 手动入库时,重新绑定 USN 和单据的关系,WMS 主动通知森林系统回库区
        ///                             -- > 2. 手动入库时,判断需要理货,主动通知森林系统拉到理货区去理货
        /// AGVBinToBinTransfer     -- 通知森林系统产生理货任务
        ///                             -- > 1. 码垛区、OOB 机台、手动入库前的理货(释放料框)
        ///                             -- > 2. JOB 触发的理货(释放货架)
        /// AGVCycleCount           -- 通知森林系统产生盘点任务并盘点
        /// 
        /// AGVGI                   -- 产生手动出库任务,并通知森林系统出到指定工作台
        /// 
        /// </summary>
        public TaskType TaskType { get; set; }
        /// <summary>
        /// 任务id
        /// </summary>
        public string TaskId { get; set; }
        public string UserId { get; set; }
        /// <summary>
        /// 工作站
        /// </summary>
        public string WorkStation { get; set; }
        /// <summary>
        /// 额外数据
        /// </summary>
        public object Data { get; set; }
    }
    /// <summary>
    /// 反馈WMS的数据
    /// </summary>
    public class ResponseToWMS
    {
        /// <summary>
        /// 是否成功(包含部分成功部分失败回true)
        /// </summary>
        public bool Flag;
        /// <summary>
        /// 对Flag作进一步文字说明
        /// </summary>
        public string Message;
        /// <summary>
        /// 返回具体数据
        /// </summary>
        public object Result;
    }

    #region 当 TaskType = AGVBinInit 或 AGVBinDeInit 时
    #region [Request] 当 TaskType=AGVBinInit 或 AGVBinDeInit 时，对Data的解析
    /// <summary>
    /// 当 TaskType=AGVBinInit 或 AGVBinDeInit 时，对Data的解析
    /// </summary>
    public class AGVBinInitInfo
    {
        /// <summary>
        /// 区域
        /// </summary>
        public string Area { get; set; }
        /// <summary>
        /// 货架类型？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？
        /// </summary>
        public string RackType { get; set; }
        /// <summary>
        /// 货架编号
        /// </summary>
        public string[] Racks { get; set; }
    }
    #endregion

    #region [Response] 当 TaskType = AGVBinInit 时, Result 解析为 AGVBinInitResult
    /// <summary>
    /// 初始化返回的具体数据
    /// </summary>
    public class AGVBinInitResult
    {
        /// <summary>
        /// 区域
        /// </summary>
        public string Area { get; set; }
        /// <summary>
        /// 货架编号
        /// </summary>
        public string Rack { get; set; }
        /// <summary>
        /// 货架类型
        /// </summary>
        public string RackType { get; set; }
        /// <summary>
        /// 货架详情
        /// </summary>
        public List<RackDetailInfo> RackDetail { get; set; }
    }
    /// <summary>
    /// 货架详情
    /// </summary>
    public class RackDetailInfo
    {
        /// <summary>
        /// 多合一料框时MultiPack值为true, 普通料框为false
        /// </summary>
        public bool MultiPack { get; set; }
        /// <summary>
        /// 货架仓位
        /// </summary>
        public string RackCell { get; set; }
        /// <summary>
        /// 料框编号
        /// </summary>
        public string Box { get; set; }
        /// <summary>
        /// 料框储位。多合一时，应该只有一个
        /// </summary>
        public string[] BoxCells { get; set; }
    }
    #endregion

    #region [Response] 当 TaskType = AGVBinDeInit 时, Result 解析为 AGVBinDeInitResult
    public class AGVBinDeInitResult
    {
        /// <summary>
        /// 删除成功的部分
        /// "OK": ["900001", "..."]
        /// </summary>
        public string[] OK { get; set; }
        /// <summary>
        /// 删除失败的部分
        /// "NG": ["900002", "..."]
        /// </summary>
        public string[] NG { get; set; }
    }
    #endregion
    #endregion

    #region 当 TaskType = AGVEmptyRack 时
    #region [Request] 当 TaskType = AGVEmptyRack 时, Data 解析为 AGVEmptyInfo
    /// <summary>
    /// 当 TaskType=AGVEmptyRack 时，Data 解析为 AGVEmptyInfo
    /// </summary>
    public class AGVEmptyInfo
    {
        /// <summary>
        /// (叫出空货架)多合一料框时MultiPack值为true, 普通料框为false
        /// </summary>
        public bool MultiPack { get; set; }
        /// <summary>
        /// 货架编号
        /// </summary>
        public string[] Racks { get; set; }
    }
    #endregion

    #region [Response] 当 TaskType = AGVEmptyRack 时, Result 解析为 {}
    #endregion
    #endregion

    #region 当 TaskType=AGVScan 或 AGVBinToBinTransfer 或 AGVCycleCount 时
    #region [Request] 当 TaskType=AGVScan 或 AGVBinToBinTransfer 或 AGVCycleCount 时, Data 解析为 string[]
    /// <summary>
    /// 当 TaskType=AGVScan 或 AGVBinToBinTransfer 或 AGVCycleCount 时，Data 解析为 string[]
    /// </summary>
    public class AGVScanInfo { }
    #endregion

    #region [Response] 当 TaskType=AGVScan 或 AGVBinToBinTransfer 或 AGVCycleCount 时, Result 解析为 {}
    #endregion
    #endregion

    #region 当 TaskType=AGVMove 时
    #region [Request] 当 TaskType=AGVMove 时, Data 解析为 List<AGVMoveInfo>
    /// <summary>
    /// 当 TaskType=AGVMove 时，对Data的解析，Data 解析为 List<AGVMoveInfo>
    /// </summary>
    public class AGVMoveInfo
    {
        /// <summary>
        /// 区域
        /// 例如：TRANSFERTEMP  去理货区
        ///       LCS           去LCS库区
        /// </summary>
        public string Area { get; set; }
        /// <summary>
        /// 货架编号
        /// </summary>
        public string Rack { get; set; }
        /// <summary>
        /// 料框编号
        /// </summary>
        public string[] Box { get; set; }
    }
    #endregion

    #region [Response] 当 TaskType=AGVMove 时, Result 解析为 {}
    #endregion
    #endregion

    #region 当 TaskType=AGVGI 时
    #region [Request] 当 TaskType=AGVGI 时, Data 解析为 List<AGVGIInfo>
    /// <summary>
    /// 当 TaskType=AGVGI 时，Data 解析为 List<AGVGIInfo>
    /// </summary>
    public class AGVGIInfo
    {
        /// <summary>
        /// 多合一料框时MultiPack值为true, 普通料框为false
        /// </summary>
        public bool MultiPack { get; set; }
        /// <summary>
        /// 货架编号
        /// </summary>
        public string Rack { get; set; }
        /// <summary>
        /// 货架仓位
        /// </summary>
        public string RackCell { get; set; }
        /// <summary>
        /// 料框
        /// </summary>
        public string BOX { get; set; }
        /// <summary>
        /// 料框储位
        /// </summary>
        public string BoxCell { get; set; }
        /// <summary>
        /// 机台USN
        /// </summary>
        public string USN { get; set; }
        /// <summary>
        /// 卡通ID？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？？
        /// </summary>
        public string CartonId { get; set; }
    }
    #endregion

    #region [Response] 当 TaskType=AGVGI 时, Result 解析为 {}
    #endregion
    #endregion


    /// <summary>
    /// 任务指令 
    /// </summary>
    public enum CommandType
    {
        /// <summary>
        /// 0 搬运动作
        /// </summary>
        [Description("搬运")]
        AGVCarry = 0,
        /// <summary>
        /// 1 入库动作
        /// </summary>
        [Description("入库")]
        AGVCarryIn = 1,
        /// <summary>
        /// 2 出库动作
        /// </summary>
        [Description("出库")]
        AGVCarryOut = 2,
        /// <summary>
        /// 3 旋转动作
        /// </summary>
        [Description("旋转")]
        AGVRevolve = 3,
        /// <summary>
        /// 4 回库动作
        /// </summary>
        [Description("回库")]
        AGVBack = 4,
        /// <summary>
        /// 5 获取信息需求
        /// </summary>
        [Description("信息需求")]
        AGVRequirement = 5,
        /// <summary>
        /// 6 通知
        /// </summary>
        [Description("通知")]
        NONE = 6,
        /// <summary>
        /// 7 取消动作
        /// </summary>
        [Description("取消")]
        CANCEL = 7,
    }
    /// <summary>
    /// 任务类型，按照场景，获得IT指令后，根据描述查找AGV模板
    /// </summary>
    public enum TaskType
    {
        /// <summary>
        /// 0 AGV默认Type
        /// </summary>
        [Description("AGV默认Type")]
        AGV = 0,
        /// <summary>
        /// 1 货架初始化入库
        /// </summary>
        [Description("货架初始化入库")]
        AGVBinInit = 1,
        /// <summary>
        /// 2 删除没有库存的货架
        /// </summary>
        [Description("删除没有库存的货架")]
        AGVBinDeInit = 2,
        /// <summary>
        /// 3 叫出空货架
        /// </summary>
        [Description("叫出空货架")]
        AGVEmptyRack = 3,
        /// <summary>
        /// 4 通知森林系统把摆放好的货架拉到扫描区
        /// </summary>
        [Description("叫出空货架")]
        AGVScan = 4,
        /// <summary>
        /// 5 通知森林系统拉走货架,机台到指定区域
        ///       --> 1. 手动入库时,重新绑定 USN 和单据的关系,WMS 主动通知森林系统回库区
        ///       --> 2. 手动入库时,判断需要理货,主动通知森林系统拉到理货区去理货
        /// </summary>
        [Description("叫出空货架")]
        AGVMove = 5,
        /// <summary>
        /// 6 通知森林系统产生理货任务
        ///       --> 1. 码垛区、OOB 机台、手动入库前的理货(释放料框)
        ///       --> 2. JOB 触发的理货(释放货架)
        /// </summary>
        [Description("叫出空货架")]
        AGVBinToBinTransfer = 6,
        /// <summary>
        /// 7 通知森林系统产生盘点任务并盘点
        /// </summary>
        [Description("叫出空货架")]
        AGVCycleCount = 7,
        /// <summary>
        /// 8 产生手动出库任务,并通知森林系统出到指定工作台
        /// </summary>
        [Description("叫出空货架")]
        AGVGI = 8,
    }
    #endregion


}