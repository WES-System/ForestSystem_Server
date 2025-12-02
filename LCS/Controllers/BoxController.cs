using BLL;
using Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace LCS.Controllers
{
    //public class BoxController : Controller
    //{
    //    // GET: Box
    //    public ActionResult Index()
    //    {
    //        return View();
    //    }

    //    public async Task<JsonResult> CloseBox()
    //    {
    //        string IP = GetCallerIP();

    //        var stream = new System.IO.StreamReader(Request.InputStream);
    //        var data = stream.ReadToEnd();

    //        sysinterface sif = new sysinterface(); sif.operationip = IP; sif.caller = "Forest"; sif.provider = "WMS"; sif.interfacename = "/AGVTask/FeedbackToWMS"; sif.starttime = DateTime.UtcNow;
    //        BoxInfo box = JsonConvert.DeserializeObject<BoxInfo>(data);

    //        ToWMSData twd = new ToWMSData();
    //        twd.AGVGroup = "LCS";
    //        twd.TaskId = "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
    //        twd.CommandType = "AGVCarryIn";
    //        twd.TaskType = "AllocateRack";
    //        List<AllocationBox> abList = new List<AllocationBox>();
    //        List<boxcellusn> bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = box.box });
    //        foreach (var bcu in bcuList)
    //        {
    //            List<usninfo> uiList = new USNSqlBll().QueryUSNObj( "usn", bcu.usn);
    //            foreach (var ui in uiList)
    //            {
    //                AllocationBox ab = new AllocationBox();
    //                ab.PackingSlipFlag = ui.packingslip == "Y" ? true : false;
    //                ab.Plant = ui.plant;
    //                ab.Area = ui.area;
    //                ab.Warehouse = ui.storeloc;
    //                ab.Box = box.box;
    //                ab.BoxCell = ui.boxcell;
    //                ab.USN = ui.usn;
    //                ab.USNExtendInfos = JsonConvert.DeserializeObject<object>(ui.forwms);
    //                abList.Add(ab);
    //            }
    //        }
    //        twd.data = abList;

    //        string Url = "https://wms20-wcq.wcq-sat-prd-01.k8s.wistron.com/wms/wmexternal/AGVTask/FeedbackToWMS";
    //        string result = await new HTTPClientBll().HttpSend(Url, JsonConvert.SerializeObject(twd));
    //        ToForestData tfd = JsonConvert.DeserializeObject<ToForestData>(result);

    //        sif.methodparameters = JsonConvert.SerializeObject(twd); sif.responsecontent = result; sif.result = "成功";
    //        await new SysInterfaceBll().AddInterface(sif);

    //        boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = box.box }).FirstOrDefault();
    //        rackcellinfo rci0 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell }).FirstOrDefault();

    //        ResultAllocationBox rab = (ResultAllocationBox)tfd.Result;
    //        rackcellinfo rci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = rab.RackCellScope.FirstOrDefault() }).FirstOrDefault();

    //        AGVRequestEntity are = new AGVRequestEntity();
    //        are.taskType = "CTU1";
    //        are.targetRoute = new List<PositionCodePathNew>();
    //        PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "STORAGE", code = rci0.usercallcode };
    //        PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "STORAGE", code = rci.usercallcode };
    //        are.targetRoute.Add(pcpn0);
    //        are.targetRoute.Add(pcpn1);
    //        are.extra = new Model.Extra();
    //        are.extra.carrierInfo = new List<CarrierInfo>();
    //        CarrierInfo ci = new CarrierInfo { carrierCode = rci.rack };
    //        are.extra.carrierInfo.Add(ci);

    //        new RCSBll().CreateTaskNew(are);
    //        return Json(new {code = 0,msg="",data=DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
    //    }

    //    public async Task<JsonResult> CloseBoxTest()
    //    {
    //        string IP = GetCallerIP();

    //        var stream = new System.IO.StreamReader(Request.InputStream);
    //        var data = stream.ReadToEnd();

    //        sysinterface sif = new sysinterface(); sif.operationip = IP; sif.caller = "Forest"; sif.provider = "WMS"; sif.interfacename = "/AGVTask/FeedbackToWMS"; sif.starttime = DateTime.UtcNow;
    //        CloseBoxTestInfo info = JsonConvert.DeserializeObject<CloseBoxTestInfo>(data);

    //        #region 信息数据抛送WMS
    //        //ToWMSData twd = new ToWMSData();
    //        //twd.AGVGroup = "LCS";
    //        //twd.TaskId = "FALCS" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
    //        //twd.CommandType = "AGVCarryIn";
    //        //twd.TaskType = "AllocateRack";
    //        //List<AllocationBox> abList = new List<AllocationBox>();
    //        //List<boxcellusn> bcuList = new BoxCellUsnSqlBll().QueryBoxCellUsnExp(new boxcellusn { box = info.box });
    //        //foreach (var bcu in bcuList)
    //        //{
    //        //    List<usninfo> uiList = new USNSqlBll().QueryUSNObj( "usn", bcu.usn);
    //        //    foreach (var ui in uiList)
    //        //    {
    //        //        AllocationBox ab = new AllocationBox();
    //        //        ab.PackingSlipFlag = ui.packingslip == "Y" ? true : false;
    //        //        ab.Plant = ui.plant;
    //        //        ab.Area = ui.area;
    //        //        ab.Warehouse = ui.storeloc;
    //        //        ab.Box = info.box;
    //        //        ab.BoxCell = ui.boxcell;
    //        //        ab.USN = ui.usn;
    //        //        ab.USNExtendInfos = JsonConvert.DeserializeObject<object>(ui.forwms);
    //        //        abList.Add(ab);
    //        //    }
    //        //}
    //        //twd.data = abList;

    //        //string Url = "https://wms20-wcq.wcq-sat-prd-01.k8s.wistron.com/wms/wmexternal/AGVTask/FeedbackToWMS";
    //        //string result = await new HTTPClientBll().HttpSend(Url, JsonConvert.SerializeObject(twd));
    //        //ToForestData tfd = JsonConvert.DeserializeObject<ToForestData>(result);

    //        //sif.methodparameters = JsonConvert.SerializeObject(twd); sif.responsecontent = result; sif.result = "成功";
    //        //await new SysInterfaceBll().AddInterface(sif);
    //        #endregion

    //        boxrackcell brc = new BoxRackCellSqlBll().QueryBoxRackCellExp(new boxrackcell { box = info.box }).FirstOrDefault();
    //        rackcellinfo rci0 = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = brc.rackcell }).FirstOrDefault();

    //        //ResultAllocationBox rab = (ResultAllocationBox)tfd.Result;
    //        rackcellinfo rci = new RackCellSqlBll().QueryRackCellExp(new rackcellinfo { rackcell = info.rackcell }).FirstOrDefault();

    //        AGVRequestEntity are = new AGVRequestEntity();
    //        are.taskType = "CTU1";
    //        are.targetRoute = new List<PositionCodePathNew>();
    //        PositionCodePathNew pcpn0 = new PositionCodePathNew { seq = 0, type = "STORAGE", code = rci0.usercallcode };
    //        PositionCodePathNew pcpn1 = new PositionCodePathNew { seq = 1, type = "STORAGE", code = rci.usercallcode };
    //        are.targetRoute.Add(pcpn0);
    //        are.targetRoute.Add(pcpn1);
    //        are.extra = new Model.Extra();
    //        are.extra.carrierInfo = new List<CarrierInfo>();
    //        CarrierInfo ci = new CarrierInfo { carrierCode = rci.rack };
    //        are.extra.carrierInfo.Add(ci);
            
    //        AGVResEntity res = await new RCSBll().CreateTaskNew(are);
    //        if (res.errorCode == "0")
    //        {
    //            //成功
    //            TaskCode tc = JsonConvert.DeserializeObject<TaskCode>((string)res.data);
    //            new TaskRelationshipSqlBll().AddTaskRelationship(new taskrelationship { robottaskcode = tc.robotTaskCode, tasktype = are.taskType, startpoint = rci0.usercallcode, endpoint = rci.usercallcode });
    //        }
    //        else
    //        {
    //        }
    //        return Json(new {code = 0,msg="",data=DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss fff") });
    //    }















    //    /// <summary>
    //    /// 获取调用方IP
    //    /// </summary>
    //    /// <returns></returns>
    //    public string GetCallerIP()
    //    {
    //        string ipAddress;
    //        if (System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null)
    //        {
    //            ipAddress = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
    //        }
    //        else if (System.Web.HttpContext.Current.Request.UserHostAddress.Length > 0)
    //        {
    //            ipAddress = System.Web.HttpContext.Current.Request.UserHostAddress;
    //        }
    //        else
    //        {
    //            ipAddress = "无法获取";
    //        }

    //        return ipAddress;
    //    }
    //}

    public class BoxInfo {
        public string box { get; set; }
    }
    public class UsnInfo {
        public string usn { get; set; }
        public string barcode { get; set; }
        public string PackMachineNo { get; set; }
        public string Point { get; set; }
    }
    //public class TaskCode
    //{
    //    public string robotTaskCode { get; set; }
    //}

    public class CloseBoxTestInfo
    {
        public string box { get; set; }
        public string rackcell { get; set; }
    }
}