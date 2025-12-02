using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 任务记录表(outtaskinfo)
    /// </summary>
    public class outtaskinfo
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public long id { get; set; }

        /// <summary>
        /// 子任务单号
        /// </summary>
        [SugarColumn(ColumnName = "subtaskid", IsNullable = true)]
        public string subtaskid { get; set; }
        /// <summary>
        /// 任务类型 IN/OUT/TALLY
        /// </summary>
        public string tasktype { get; set; }
        /// <summary>
        /// 线别
        /// </summary>
        [SugarColumn(ColumnName = "line", IsNullable = true)]
        public string line { get; set; }
        /// <summary>
        /// IT任务编号
        /// </summary>
        public string ittaskcode { get; set; }
        /// <summary>
        /// 任务类型
        /// 1:有DN满板(byDN)----自动码板区
        /// 2:有DN满层----自动码板区
        /// 3:有DN散箱(CTN打包出库)----CTN打包区
        /// 5:无DN满板(by料号)----自动码板区
        /// 8.手工出库----by workstation自选
        /// </summary>
        public string ittasktype { get; set; }
        /// <summary>
        /// 载具编号 
        /// 2025.10.16增加 
        /// </summary>
        public string carriercode { get; set; }
        /// <summary>
        /// 载具类型 rack/box   
        /// 2025.10.16增加 
        /// </summary>
        public string carriertype { get; set; }

        /// <summary>
        /// 2025.8.21增加 任务机台信息
        /// </summary>
        [SugarColumn(ColumnName = "taskusninfo", Length = 9999999, IsNullable = true)]
        public string taskusninfo { get; set; }
        /// <summary>
        ///2025.8.21增加 当前出库机台数量
        /// </summary>
        [SugarColumn(ColumnName = "usnscount", IsNullable = true)]
        public int usnscount { get; set; }
        /// <summary>
        /// 子任务优先级
        /// </summary>
        [SugarColumn(ColumnName = "priority", IsNullable = true)]
        public int priority { get; set; }
        /// <summary>
        /// "任务下发系统
        /// （SFCS/WMS/LMS）"
        /// </summary>
        [SugarColumn(ColumnName = "system", IsNullable = true)]
        public string system { get; set; }
        /// <summary>
        /// 是否完成
        /// </summary>
        [SugarColumn(ColumnName = "isdone", IsNullable = true)]
        public string isdone { get; set; }
        /// <summary>
        /// Close时间   2025.10.29增加 
        /// </summary>
        [SugarColumn(ColumnName = "closetime", ColumnDataType = "timestamp without time zone")]
        public DateTime closetime { get; set; }
        /// <summary>
        /// 任务产生时间（进入队列时间）   2025.10.27增加 
        /// </summary>
        [SugarColumn(ColumnName = "starttime", ColumnDataType = "timestamp without time zone")]
        public DateTime starttime { get; set; }
        /// <summary>
        /// 任务下发时间（下发搬运时间）   2025.10.29增加 
        /// </summary>
        [SugarColumn(ColumnName = "orderstarttime", ColumnDataType = "timestamp without time zone")]
        public DateTime orderstarttime { get; set; }
        /// <summary>
        /// 开始搬运时间（搬运start）  2025.10.29增加 
        /// </summary>
        [SugarColumn(ColumnName = "runstarttime", ColumnDataType = "timestamp without time zone")]
        public DateTime runstarttime { get; set; }
        /// <summary>
        /// 结束时间（搬运end）
        /// </summary>
        [SugarColumn(ColumnName = "endtime", ColumnDataType = "timestamp without time zone")]
        public DateTime endtime { get; set; }
        /// <summary>
        /// IT任务具体信息
        /// </summary>
        [SugarColumn(ColumnName = "subtaskinfo", Length = 9999999, IsNullable = true)]
        public string subtaskinfo { get; set; }
        /// <summary>
        /// usn数量（查询是否未满框）   2025.11.12增加 
        /// </summary>
        [SugarColumn(ColumnName = "usncount", IsNullable = true)]
        public string usncount { get; set; }
    }
}
