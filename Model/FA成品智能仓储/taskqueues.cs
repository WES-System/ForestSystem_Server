using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 任务队列
    /// </summary>
    public class taskqueues
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public int id { get; set; }
        /// <summary>
        /// 任务单号
        /// </summary>
        [SugarColumn(ColumnName = "taskcode", IsNullable = true)]
        public string taskcode { get; set; }
        /// <summary>
        /// 任务类型
        /// </summary>
        [SugarColumn(ColumnName = "tasktype", IsNullable = true)]
        public string tasktype { get; set; }
        /// <summary>
        /// 任务点位
        /// </summary>
        [SugarColumn(ColumnName = "usercallcodepath", IsNullable = true)]
        public string usercallcodepath { get; set; }
        /// <summary>
        /// 起点
        /// </summary>
        [SugarColumn(ColumnName = "startpoint", IsNullable = true)]
        public string startpoint { get; set; }
        /// <summary>
        /// 终点
        /// </summary>
        [SugarColumn(ColumnName = "endpoint", IsNullable = true)]
        public string endpoint { get; set; }
        /// <summary>
        /// 触发点区域
        /// </summary>
        [SugarColumn(ColumnName = "cfd", IsNullable = true)]
        public string cfd { get; set; }
        /// <summary>
        /// 队列线别
        /// </summary>
        [SugarColumn(ColumnName = "line", IsNullable = true)]
        public string line { get; set; }
        ///// <summary>
        ///// 码垛巷道(小线别)
        ///// </summary>
        //[SugarColumn(ColumnName = "lane", IsNullable = true)]
        //public string lane { get; set; }
        /// <summary>
        /// 载具编号
        /// </summary>
        [SugarColumn(ColumnName = "carriercode", IsNullable = true)]
        public string carriercode { get; set; }
        /// <summary>
        /// IT任务编号
        /// </summary>
        [SugarColumn(ColumnName = "ittaskcode", IsNullable = true)]
        public string ittaskcode { get; set; }
        /// <summary>
        /// IT任务类型
        /// </summary>
        [SugarColumn(ColumnName = "ittasktype", IsNullable = true)]
        public string ittasktype { get; set; }
        /// <summary>
        /// 优先级，默认为0，数值越大，优先级越高，越先执行
        /// </summary>
        [SugarColumn(ColumnName = "priority", IsNullable = true)]
        public int priority { get; set; }
        /// <summary>
        /// 任务创建时间，yyyy/MM/dd HH:mm:ss fff 形式
        /// </summary>
        [SugarColumn(ColumnName = "starttime", IsNullable = true)]
        public string starttime { get; set; }
        /// <summary>
        /// 是否完成
        /// </summary>
        [SugarColumn(ColumnName = "isdone", IsNullable = true)]
        public bool isdone { get; set; }
        /// <summary>
        /// 标记Y/N(被标记的，不参与运算，运算完成结束标记)
        /// </summary>
        [SugarColumn(ColumnName = "flag", IsNullable = true)]
        public string flag { get; set; }

        /// <summary>
        ///2025.7.26增加 是否发码板机 Y:已发送 N:未发送
        /// </summary>
        [SugarColumn(ColumnName = "issendmb", IsNullable = true)]
        public string issendmb { get; set; }
        /// <summary>
        ///2025.7.26增加 当前出库机台信息
        /// </summary>
        [SugarColumn(ColumnName = "usns", Length = 9999999, IsNullable = true)]
        public string usns { get; set; }
        /// <summary>
        ///2025.7.26增加 当前出库机台数量
        /// </summary>
        [SugarColumn(ColumnName = "usnscount", IsNullable = true)]
        public int usnscount { get; set; }
        /// <summary>
        ///2025.8.14增加 是否搬运到位 N:未到位 NY:搬运途中 YN:搬运到位Move失败 Y:已到位
        /// </summary>
        [SugarColumn(ColumnName = "isarrive", IsNullable = true)]
        public string isarrive { get; set; }
        /// <summary>
        /// 出库标记》N:必须在库区,Y:转区域任务(跳过任务判断起点)
        /// </summary>
        [SugarColumn(ColumnName = "outflag", IsNullable = true)]
        public string outflag { get; set; }
    }
}
