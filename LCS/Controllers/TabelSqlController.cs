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
    public class TabelSqlController : Controller
    {
        public ActionResult UsnRevise()
        {
            return View();
        }

        public string UsnSqlSelect(int page, int limit, string usn, string so, string motype, string storeloc, string upn, string batchid, string mcid, string area, string key, string lastusnflag, string onlyoneusnflag, string packingslip, string packingtype, string cartonid, string specialupnflag, string line, string mo, string modelfamily, string plant, string boxcell)
        {
            int totalNumber = 0; int totalPage = 0;
            List<usninfo> uiList = new USNSqlBll().QueryUSNExpFuzzy(
                new usninfo { usn = usn, so = so, motype = motype, storeloc = storeloc, upn = upn, batchid = batchid, mcid = mcid, area = area, key = key, lastusnflag = lastusnflag, onlyoneusnflag = onlyoneusnflag, packingslip = packingslip, packingtype = packingtype, cartonid = cartonid, specialupnflag = specialupnflag, line = line, mo = mo, modelfamily = modelfamily, plant = plant, boxcell = boxcell },
                ref totalNumber, ref totalPage,
                page, limit
                );
            //long count = new USNSqlBll().QueryUSNExpFuzzyCount(new usninfo { usn = usn, so = so, motype = motype, storeloc = storeloc, upn = upn, batchid = batchid, mcid = mcid, area = area, key = key, lastusnflag = lastusnflag, onlyoneusnflag = onlyoneusnflag, packingslip = packingslip, packingtype = packingtype, cartonid = cartonid, specialupnflag = specialupnflag, line = line, mo = mo, modelfamily = modelfamily, plant = plant, boxcell = boxcell });
            return JsonConvert.SerializeObject(new { code = 0, msg = "", count = totalNumber, data = uiList });
        }


        public ActionResult BoxCellUsnRevise()
        {
            return View();
        }

        public string BoxCellUsnSqlSelect(int page, int limit, string boxcell = "", string usn = "", string box = "")
        {
            int totalNumber = 0; int totalPage = 0;
            List<boxcellusn> soList = new BoxCellUsnSqlBll().QueryBoxCellUsnExpFuzzy(
                new boxcellusn { boxcell = boxcell, usn = usn, box = box },
                ref totalNumber, ref totalPage,
                page, limit
                );
            //long count = new BoxCellUsnSqlBll().QueryBoxCellUsnExpFuzzyCount(new boxcellusn { boxcell = boxcell, usn = usn, box = box });
            return JsonConvert.SerializeObject(new { code = 0, msg = "", count = totalNumber, data = soList });
        }



        public ActionResult BoxRackCellRevise()
        {
            return View();
        }

        public string BoxRackCellSqlSelect(int page, int limit, string box = "", string rackcell = "")
        {
            int totalNumber = 0; int totalPage = 0;
            List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCellExpFuzzy(
                new boxrackcell { box = box, rackcell = rackcell },
                ref totalNumber, ref totalPage,
                page, limit
                );
            //long count = new BoxRackCellSqlBll().QueryBoxRackCellExpFuzzyCount(new boxrackcell { box = box, rackcell = rackcell });
            return JsonConvert.SerializeObject(new { code = 0, msg = "", count = totalNumber, data = brcList });
        }



        public ActionResult RackCellRevise()
        {
            return View();
        }

        public string RackCellSqlSelect(int page, int limit, string rackcell = "", string rack = "", string area = "", string device = "", string usercallcode = "")
        {
            int totalNumber = 0; int totalPage = 0;
            List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCellExpFuzzy(
                new rackcellinfo { rackcell = rackcell, rack = rack, area = area, device = device, usercallcode = usercallcode },
                ref totalNumber, ref totalPage,
                page, limit
                );
            //long count = new RackCellSqlBll().QueryRackCellExpFuzzyCount(new rackcellinfo { rackcell = rackcell, rack = rack, area = area, device = device, usercallcode = usercallcode });
            return JsonConvert.SerializeObject(new { code = 0, msg = "", count = totalNumber, data = rciList });
        }



        public ActionResult PointRevise()
        {
            return View();
        }

        public string PointSqlSelect(int page, int limit, string usercallcode = "", string area = "", string device = "", string rack = "", int status = 0, int occupy = 0)
        {
            int totalNumber = 0; int totalPage = 0;
            List<pointinfo> piList = new PointSqlBll().QueryPointExpFuzzy(
                new pointinfo { usercallcode = usercallcode, area = area, device = device, rack = rack, status = status, occupy = occupy },
                ref totalNumber, ref totalPage,
                page, limit
                );
            //long count = new PointSqlBll().QueryPointExpFuzzyCount(new pointinfo { usercallcode = usercallcode, area = area, device = device, rack = rack, status = status, occupy = occupy });
            return JsonConvert.SerializeObject(new { code = 0, msg = "", count = totalNumber, data = piList });
        }



        public ActionResult OtherTaskRevise()
        {
            return View();
        }

        public string OtherTaskSqlSelect(int page, int limit, string ittaskcode = "", string scene = "", string system = "", string tasktype = "", string workstation = "", string upn = "", string plant = "", string rack = "", string isdone = "", string remark = "")
        {
            int totalNumber = 0; int totalPage = 0;
            List<othertaskinfo> otiList = new OtherTaskSqlBll().QueryOtherTaskExpFuzzy(
                new othertaskinfo { ittaskcode = ittaskcode, scene = scene, system = system, tasktype = tasktype, workstation = workstation, upn = upn, plant = plant, rack = rack, isdone = isdone, remark = remark },
                ref totalNumber, ref totalPage,
                page, limit
                );
            //long count = new OtherTaskSqlBll().QueryOtherTaskExpFuzzyCount(new othertaskinfo { ittaskcode = ittaskcode, scene = scene, system = system, tasktype = tasktype, workstation = workstation, upn = upn, plant = plant, rack = rack, isdone = isdone, remark = remark });
            return JsonConvert.SerializeObject(new { code = 0, msg = "", count = totalNumber, data = otiList });
        }



        public ActionResult OutTaskRevise()
        {
            return View();
        }

        public string OutTaskSqlSelect(int page, int limit, string subtaskid = "", string subtaskinfo = "", string system = "", string isdone = "")
        {
            int totalNumber = 0; int totalPage = 0;
            List<outtaskinfo> otiList = new OutTaskSqlBll().QueryOutTaskFuzzy(
                new outtaskinfo { subtaskid = subtaskid, subtaskinfo = subtaskinfo, system = system, isdone = isdone },
                ref totalNumber, ref totalPage,
                page, limit
                );
            //long count = new OutTaskSqlBll().QueryOutTaskFuzzyCount(new outtaskinfo { subtaskid = subtaskid, subtaskinfo = subtaskinfo, system = system, isdone = isdone });
            return JsonConvert.SerializeObject(new { code = 0, msg = "", count = totalNumber, data = otiList });
        }


        public ActionResult TaskRelationShipRevise()
        {
            return View();
        }

        public string TaskRelationShipSqlSelect(int page, int limit, string robottaskcode = "", string ittaskcode = "", string ittasktype = "", string tasktype = "", string startpoint = "", string endpoint = "", string isreturn = "", string taskstatus = "", string isdone = "", string carriertype = "", string carriercode = "")
        {
            int totalNumber = 0; int totalPage = 0;
            List<taskrelationship> trsList = new TaskRelationshipSqlBll().QueryTaskRelationshipFuzzy(
                new taskrelationship { robottaskcode = robottaskcode, ittaskcode = ittaskcode, ittasktype = ittasktype, tasktype = tasktype, startpoint = startpoint, endpoint = endpoint, isreturn = isreturn, taskstatus = taskstatus, isdone = isdone, carriertype = carriertype, carriercode = carriercode },
                ref totalNumber, ref totalPage,
                page, limit
                );
            var data = trsList.Select(item => new
            {
                id = item.id,
                robottaskcode = item.robottaskcode,
                ittaskcode = item.ittaskcode,
                ittasktype = item.ittasktype,
                tasktype = item.tasktype,
                startpoint = item.startpoint,
                endpoint = item.endpoint,
                isreturn = item.isreturn,
                taskstatus = item.taskstatus,
                isdone = item.isdone,
                carriertype = item.carriertype,
                carriercode = item.carriercode,
                starttime = item.starttime.AddHours(8).ToString("yyyy-MM-dd HH:mm:ss"),
                endtime = item.endtime.AddHours(8).ToString("yyyy-MM-dd HH:mm:ss"),
            });
            //long count = new TaskRelationshipSqlBll().QueryTaskRelationshipExpFuzzyCount(new taskrelationship { robottaskcode = robottaskcode, ittaskcode = ittaskcode, ittasktype = ittasktype, tasktype = tasktype, startpoint = startpoint, endpoint = endpoint, isreturn = isreturn, taskstatus = taskstatus, isdone = isdone, carriertype = carriertype, carriercode = carriercode });
            return JsonConvert.SerializeObject(new { code = 0, msg = "", count = totalNumber, data = data });
        }


        public ActionResult ConfigIPRevise()
        {
            return View();
        }

        public string ConfigIPSqlSelect(int page, int limit, string ipname = "", string ip = "", int port = 0, string interfacename = "", string ipdetails = "")
        {
            int totalNumber = 0; int totalPage = 0;
            List<configip> ciList = new ConfigIPSqlBll().QueryConfigIPFuzzy(
                new configip { ipname = ipname, ip = ip, port = port, interfacename = interfacename, ipdetails = ipdetails },
                ref totalNumber, ref totalPage,
                page, limit
                );
            var data = ciList;
            //long count = new ConfigIPSqlBll().QueryConfigIPFuzzyCount(new configip { ipname = ipname, ip = ip, port = port, interfacename = interfacename, ipdetails = ipdetails });
            return JsonConvert.SerializeObject(new { code = 0, msg = "", count = totalNumber, data = data });
        }

        public ActionResult ConfigIPAdd()
        {
            return View();
        }

        public async Task<ActionResult> ConfigIPSqlInsert(string ipname = "", string ip = "", int port = 0, string interfacename = "", string ipdetails = "")
        {
            int i = await new ConfigIPSqlBll().AddConfigIP(new configip { ipname = ipname, ip = ip, port = port, interfacename = interfacename, ipdetails = ipdetails });

            int icode = i == 1 ? 200 : 111;
            string str = i == 1 ? "成功" : "失败";
            return Json(new
            {
                Result = true,
                code = icode,
                msg = str
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ConfigIPModify(int id = -1)
        {
            List<configip> ciList = new ConfigIPSqlBll().QueryConfigIPObj("id", id);
            ViewData["ciList"] = ciList;
            return View(ciList);
        }

        public async Task<ActionResult> ConfigIPSqlUpdate(int id = -1, string ipname = "", string ip = "", int port = 0, string interfacename = "", string ipdetails = "")
        {
            //int i = await new ConfigIPSqlBll().AddConfigIP(new configip { ipname = ipname, ip = ip, port = port, ipdetails = ipdetails });
            int i = new ConfigIPSqlBll().UpdateConfigIP(new configip { id = id, ipname = ipname, ip = ip, port = port, interfacename = interfacename, ipdetails = ipdetails });

            int icode = i == 1 ? 200 : 111;
            string str = i == 1 ? "成功" : "失败";
            return Json(new
            {
                Result = true,
                code = icode,
                msg = str
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ConfigTimeoutRevise()
        {
            return View();
        }

        public string ConfigTimeoutSqlSelect(int page, int limit, string ipname = "", string ip = "", int port = 0, string interfacename = "", string ipdetails = "")
        {
            int totalNumber = 0; int totalPage = 0;
            List<configip> ciList = new ConfigIPSqlBll().QueryConfigIPFuzzy(
                new configip { ipname = ipname, ip = ip, port = port, interfacename = interfacename, ipdetails = ipdetails },
                ref totalNumber, ref totalPage,
                page, limit
                );
            var data = ciList;
            //long count = new ConfigIPSqlBll().QueryConfigIPFuzzyCount(new configip { ipname = ipname, ip = ip, port = port, ipdetails = ipdetails });
            return JsonConvert.SerializeObject(new { code = 0, msg = "", count = totalNumber, data = data });
        }

        public ActionResult ConfigTimeoutAdd()
        {
            return View();
        }

        public async Task<ActionResult> ConfigTimeoutSqlInsert(string ipname = "", string ip = "", int port = 0, string interfacename = "", string ipdetails = "")
        {
            int i = await new ConfigIPSqlBll().AddConfigIP(new configip { ipname = ipname, ip = ip, port = port, interfacename = interfacename, ipdetails = ipdetails });

            int icode = i == 1 ? 200 : 111;
            string str = i == 1 ? "成功" : "失败";
            return Json(new
            {
                Result = true,
                code = icode,
                msg = str
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ConfigTimeoutModify(int id = -1)
        {
            List<configip> ciList = new ConfigIPSqlBll().QueryConfigIPObj("id", id);
            ViewData["ciList"] = ciList;
            return View(ciList);
        }

        public async Task<ActionResult> ConfigTimeoutSqlUpdate(int id = -1, string ipname = "", string ip = "", int port = 0, string interfacename = "", string ipdetails = "")
        {
            //int i = await new ConfigIPSqlBll().AddConfigIP(new configip { ipname = ipname, ip = ip, port = port, ipdetails = ipdetails });
            int i = new ConfigIPSqlBll().UpdateConfigIP(new configip { id = id, ipname = ipname, ip = ip, port = port, interfacename = interfacename, ipdetails = ipdetails });

            int icode = i == 1 ? 200 : 111;
            string str = i == 1 ? "成功" : "失败";
            return Json(new
            {
                Result = true,
                code = icode,
                msg = str
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult UsnAllocationRecordRevise()
        {
            return View();
        }
        public string UsnAllocationRecordSqlSelect(int page, int limit, string usn = "")
        {
            int totalNumber = 0; int totalPage = 0;
            List<usnallocationrecord> uarList = new UsnAllocationRecordSqlBll().QueryUsnAllocationRecordFuzzy(
                new usnallocationrecord { usn = usn },
                ref totalNumber, ref totalPage,
                page, limit);
            var data = uarList;
            //long count = new UsnAllocationRecordSqlBll().QueryUsnAllocationRecordFuzzyCount(new usnallocationrecord { usn = usn });
            return JsonConvert.SerializeObject(new { code = 0, msg = "", count = totalNumber, data = data });
        }

        public ActionResult TaskQueuesRevise()
        {
            return View();
        }
        public string TaskQueuesSqlSelect(int page, int limit, string taskcode = "", string startpoint = "", string endpoint = "", string cfd = "", string line = "", string carriercode = "", string ittaskcode = "", string ittasktype = "")
        {
            int totalNumber = 0; int totalPage = 0;
            List<taskqueues> tqList = new TaskQueuesSqlBll().QueryTaskQueuesFuzzy(
                new taskqueues { taskcode = taskcode, startpoint = startpoint, endpoint = endpoint, cfd = cfd, line = line, carriercode = carriercode, ittaskcode = ittaskcode, ittasktype = ittasktype },
                ref totalNumber, ref totalPage,
                page, limit
                );
            var data = tqList;
            //long count = new TaskQueuesSqlBll().QueryTaskQueuesFuzzyCount(new taskqueues { cfd = cfd });
            return JsonConvert.SerializeObject(new { code = 0, msg = "", count = totalNumber, data = data });
        }

        public async Task<ActionResult> TaskQueuesSqlUpdate(int id = -1)
        {
            int i = 0;
            taskqueues tq = new TaskQueuesSqlBll().QueryTaskQueuesExp(new taskqueues { id = id }).FirstOrDefault();
            if (tq != null)
            {
                tq.priority += 1;
                i = new TaskQueuesSqlBll().UpdateTaskQueues(tq);
            }
            int icode = i == 1 ? 200 : 111;
            string str = $"修改了{i}条数据";
            return Json(new
            {
                Result = true,
                code = icode,
                msg = str
            }, JsonRequestBehavior.AllowGet);
        }


        public ActionResult CloseBoxQueuesRevise()
        {
            return View();
        }
        public string CloseBoxQueuesSqlSelect(int page, int limit, string box = "", string line = "", string flag = "")
        {
            int totalNumber = 0; int totalPage = 0;
            List<closeboxqueues> cbqList = new CloseBoxQueuesSqlBll().QueryCloseBoxQueuesFuzzy(
                new closeboxqueues { box = box, line = line, flag = flag },
                ref totalNumber, ref totalPage,
                page, limit
                );
            var data = cbqList;
            //long count = new TaskQueuesSqlBll().QueryTaskQueuesFuzzyCount(new taskqueues { cfd = cfd });
            return JsonConvert.SerializeObject(new { code = 0, msg = "", count = totalNumber, data = data });
        }



        public ActionResult CtuTaskRevise()
        {
            return View();
        }
        public string CtuTaskSqlSelect(int page, int limit, string ctu = "", string taskcode = "", string property = "", string carriercode = "", string line = "", string isok = "")
        {
            int totalNumber = 0; int totalPage = 0;
            List<ctutask> ctList = new CtuTaskSqlBll().QueryCtuTaskFuzzy(
                new ctutask
                {
                    ctu = ctu,
                    taskcode = taskcode,
                    property = property,
                    carriercode = carriercode,
                    line = line,
                    isok = isok
                },
                ref totalNumber, ref totalPage,
                page, limit
                );
            var data = ctList;
            //long count = new TaskQueuesSqlBll().QueryTaskQueuesFuzzyCount(new taskqueues { cfd = cfd });
            return JsonConvert.SerializeObject(new { code = 0, msg = "", count = totalNumber, data = data });
        }

        public ActionResult OutboundreturnModify(int id = -1)
        {
            List<outboundreturn> obrs = new OutboundReturnSqlBll().QueryOutboundReturnExp(new outboundreturn { id = id });

            ViewData["OutboundreturnModify"] = obrs;
            return View();
        }
        public ActionResult OutboundreturnRevise()
        {
            return View();
        }
        public ActionResult OutboundreturnSqlUpdate(int id, string carriertype, string carriercode, string isok, string tlist, int count, string tlistlog, string isdone, string ittaskcode, string cfd, string taskcode)
        {
            int i = new OutboundReturnSqlBll().UpdateOutboundReturn(
                new outboundreturn
                {
                    id = id,
                    carriertype = carriertype,
                    carriercode = carriercode,
                    isok = isok,
                    tlist = tlist,
                    count = count,
                    tlistlog = tlistlog,
                    isdone = isdone,
                    ittaskcode = ittaskcode,
                    taskcode = taskcode,
                    cfd = cfd
                });
            return Json(new
            {
                Result = true,
                code = i == 1 ? "0" : "1",
                msg = $"已成功修改了{i}条数据"
            }, JsonRequestBehavior.AllowGet);
        }
        public string OutboundreturnSqlSelect(int page, int limit, string carriercode, string tlist, string tlistlog, string ittaskcode, string taskcode, string cfd)
        {
            int totalNumber = 0; int totalPage = 0;
            List<outboundreturn> obrList = new OutboundReturnSqlBll().QueryOutboundReturnFuzzy(
                new outboundreturn
                {
                    carriercode = carriercode,
                    tlist = tlist,
                    tlistlog = tlistlog,
                    ittaskcode = ittaskcode,
                    taskcode = taskcode,
                    cfd = cfd
                },
                ref totalNumber, ref totalPage,
                page, limit
                );
            var data = obrList;
            return JsonConvert.SerializeObject(new { code = 0, msg = "", count = totalNumber, data = data });
        }
    }
}