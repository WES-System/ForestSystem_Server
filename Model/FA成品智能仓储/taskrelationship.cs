using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 任务与IT任务关系表(taskrelationship)
    /// </summary>
    public class taskrelationship
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public long id { get; set; }

        /// <summary>
        /// RCS任务单号
        /// </summary>
        [SugarColumn(ColumnName = "robottaskcode", IsNullable = true)]
        public string robottaskcode { get; set; }

        /// <summary>
        /// IT任务单号
        /// </summary>
        [SugarColumn(ColumnName = "ittaskcode", IsNullable = true)]
        public string ittaskcode { get; set; }

        /// <summary>
        /// IT任务类型
        /// </summary>
        [SugarColumn(ColumnName = "ittasktype", IsNullable = true)]
        public string ittasktype { get; set; }

        /// <summary>
        /// 任务模板
        /// </summary>
        [SugarColumn(ColumnName = "tasktype", IsNullable = true)]
        public string tasktype { get; set; }

        /// <summary>
        /// 任务起点
        /// </summary>
        [SugarColumn(ColumnName = "startpoint", IsNullable = true)]
        public string startpoint { get; set; }

        /// <summary>
        /// 任务终点
        /// </summary>
        [SugarColumn(ColumnName = "endpoint", IsNullable = true)]
        public string endpoint { get; set; }

        /// <summary>
        /// 是否需要返回
        /// </summary>
        [SugarColumn(ColumnName = "isreturn", IsNullable = true)]
        public string isreturn { get; set; }

        /// <summary>
        /// 任务状态
        /// 正在执行，已取消，等待返回等
        /// </summary>
        [SugarColumn(ColumnName = "taskstatus", IsNullable = true)]
        public string taskstatus { get; set; }

        /// <summary>
        /// 是否完成
        /// 已完成-未完成
        /// </summary>
        [SugarColumn(ColumnName = "isdone", IsNullable = true)]
        public string isdone { get; set; }

        /// <summary>
        /// 载具类型
        /// box-rack（料框或者货架）
        /// </summary>
        [SugarColumn(ColumnName = "carriertype", IsNullable = true)]
        public string carriertype { get; set; }

        /// <summary>
        /// 载具编号
        /// （料框编号或者货架编号）
        /// </summary>
        [SugarColumn(ColumnName = "carriercode", IsNullable = true)]
        public string carriercode { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [SugarColumn(ColumnName = "starttime", IsNullable = true)]
        public DateTime starttime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [SugarColumn(ColumnName = "endtime", IsNullable = true)]
        public DateTime endtime { get; set; }
        
        /// <summary>
        /// 扩展信息
        /// </summary>
        [SugarColumn(ColumnName = "extra", Length = 9999999, IsNullable = true)]
        public string extra { get; set; }

    }
}
