//using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LCS.Controllers
{
    public class DownloadController : Controller
    {
        // GET: Download
        public ActionResult Index()
        {
            return View();
        }

        //public ActionResult Excel()
        //{
        //    // 1.获取数据
        //    var dataList = GetDataFromDatabase();

        //    // 2.生成工作簿
        //    using (var workbook = new XLWorkbook())
        //    {
        //        var worksheet = workbook.Worksheets.Add("Sheet1");

        //        // 添加表头
        //        worksheet.Cell(1, 1).Value = "ID";
        //        worksheet.Cell(1, 2).Value = "名称";
        //        worksheet.Cell(1, 3).Value = "创建时间";

        //        // 填充数据
        //        int row = 2;
        //        foreach (var item in dataList)
        //        {
        //            worksheet.Cell(row, 1).Value = item.Id;
        //            worksheet.Cell(row, 2).Value = item.Name;
        //            worksheet.Cell(row, 3).Value = item.CreateTime.ToString("yyyy-MM-dd");
        //            row++;
        //        }

        //        // 3.输出文件流
        //        var stream = new MemoryStream();
        //        workbook.SaveAs(stream);
        //        stream.Position = 0;

        //        return File(stream,
        //                  "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        //                  $"Export_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
        //    }
        //}

        private List<DataModel> GetDataFromDatabase()
        {
            // 实际业务中替换为数据库查询
            return new List<DataModel>{
            new DataModel{ Id=1, Name="测试1", CreateTime=DateTime.Now },
            new DataModel{ Id=2, Name="测试2", CreateTime=DateTime.Now.AddDays(-1)}
        };
        }
    }
    public class DataModel {
        public int Id;
        public string Name;
        public DateTime CreateTime;
    }
}