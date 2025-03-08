using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// WMS任务表(其他任务)(othertaskinfo)
    /// </summary>
    public class othertaskinfo
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public long id { get; set; }

        /// <summary>
        /// IT任务单号
        /// </summary>
        [SugarColumn(ColumnName = "ittaskcode", IsNullable = true)]
        public string ittaskcode { get; set; }

        /// <summary>
        /// 所属场景
        /// </summary>
        [SugarColumn(ColumnName = "scene", IsNullable = true)]
        public string scene { get; set; }

        /// <summary>
        /// "任务下发系统
        /// （SFCS/WMS/LMS）"
        /// </summary>
        [SugarColumn(ColumnName = "system", IsNullable = true)]
        public string system { get; set; }

        /// <summary>
        /// 任务类型
        /// </summary>
        [SugarColumn(ColumnName = "tasktype", IsNullable = true)]
        public string tasktype { get; set; }

        /// <summary>
        /// 执行工作台
        /// （SFCS线别 = 工作台）
        /// </summary>
        [SugarColumn(ColumnName = "workstation", IsNullable = true)]
        public string workstation { get; set; }

        /// <summary>
        /// 料号
        /// </summary>
        [SugarColumn(ColumnName = "upn", IsNullable = true)]
        public string upn { get; set; }

        /// <summary>
        /// 厂别
        /// </summary>
        [SugarColumn(ColumnName = "plant", IsNullable = true)]
        public string plant { get; set; }

        /// <summary>
        /// 货架编号
        /// </summary>
        [SugarColumn(ColumnName = "rack", IsNullable = true)]
        public string rack { get; set; }

        /// <summary>
        /// 是否完成
        /// </summary>
        [SugarColumn(ColumnName = "isdone", IsNullable = true)]
        public string isdone { get; set; }

        /// <summary>
        /// 备注信息
        /// 任务执行异常等
        /// </summary>
        [SugarColumn(ColumnName = "remark", IsNullable = true)]
        public string remark { get; set; }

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
    }
}
