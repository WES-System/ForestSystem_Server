using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Web;
using System.Web.Mvc;
using BLL;
using Model;

namespace LCS.Controllers
{
    public class RobotDispatchController : Controller
    {
        /// <summary>
        /// 初始化界面--给指定CTU取4空框
        /// </summary>
        /// <returns></returns>
        public ActionResult CTUandBoxsInit()
        {
            return View();
        }
        /// <summary>
        /// 反初始化界面--将自身背负的4空框
        /// </summary>
        /// <returns></returns>
        public ActionResult CTUandBoxsUnInit()
        {
            return View();
        }

        public async Task<JsonResult> CTUStartTask(string data)
        {
            int code = 111; string msg = "";
            CTUTaskInfo cti = JsonConvert.DeserializeObject<CTUTaskInfo>(data);
            List<string> rackcells = cti.locationcodes.Split(',').ToList();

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
                        are.robotCode = new string[] { cti.cturobotcode };
                        are.robotType = "ROBOTS";
                        are.taskType = cti.tasktype;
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
                                ctu = cti.cturobotcode,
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
                List<ctuinfo> cis = new CtuInfoSqlBll().QueryCtuInfoExp(new ctuinfo { ctu = cti.cturobotcode });
                if (cis.Count() == 0)
                {
                    await new CtuInfoSqlBll().AddCtuInfo(new ctuinfo
                    {
                        ctu = cti.cturobotcode,
                        scene = ""
                    });
                }
                code = 200; msg = $"任务触发完成:{string.Join(",", rrs)}";
            }
            else
            {
                code = 111; msg = $"给定的rackcells中{string.Join(",", rackcells)},并非所有数值都有效，有效值只有{string.Join(",", rcis.Select(o => o.rackcell).ToList())}";
            }
            return Json(new { code = code, msg = msg });
        }

        public async Task<JsonResult> CTUEndTask(string data)
        {
            int code = 111; string msg = "";
            CTUTaskInfo cti = JsonConvert.DeserializeObject<CTUTaskInfo>(data);
            List<string> rackcells = cti.locationcodes.Split(',').ToList();

            List<boxrackcell> brcList = new BoxRackCellSqlBll().QueryBoxRackCell();
            List<rackcellinfo> rciList = new RackCellSqlBll().QueryRackCell();
            List<rackcellinfo> rcis = new List<rackcellinfo>();

            foreach (var rackcell in rackcells)
            {
                if (!string.IsNullOrEmpty(rackcell))
                {
                    rackcellinfo rci = rciList.Where(o => o.rackcell == rackcell && o.status == 2).FirstOrDefault();
                    if (rci != null)
                    {
                        rcis.Add(rci);
                    }
                }
            }
            if (rcis.Count == rackcells.Count)
            {
                List<ctutask> cts = new CtuTaskSqlBll().QueryCtuTaskExp(new ctutask { ctu = cti.cturobotcode });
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

                var ctss = new CtuTaskSqlBll().QueryCtuTaskExp(new ctutask { ctu = cti.cturobotcode });
                if (ctss.Count() == 0)
                {
                    ctuinfo ci = new CtuInfoSqlBll().QueryCtuInfoExp(new ctuinfo { ctu = cti.cturobotcode }).FirstOrDefault();
                    new CtuInfoSqlBll().DeleteCtuInfo(ci);
                }
                code = 200; msg = $"任务继续完成:{string.Join(",", rrs)}";
            }
            else
            {
                code = 111; msg = $"给定的rackcells中{string.Join(",", rackcells)},并非所有数值都有效，有效值只有{string.Join(",", rcis.Select(o => o.rackcell).ToList())}";
            }
            return Json(new { code = code, msg = msg });
        }
    }

    public class CTUTaskInfo
    {
        /// <summary>
        /// 指定CTU编号
        /// </summary>
        public string cturobotcode { get; set; }
        /// <summary>
        /// 任务类型(模板)
        /// </summary>
        public string tasktype { get; set; }
        /// <summary>
        /// 位置集合
        /// 例：M00001P610101,M00001P610102,M00001P610103
        /// </summary>
        public string locationcodes { get; set; }
    }
}