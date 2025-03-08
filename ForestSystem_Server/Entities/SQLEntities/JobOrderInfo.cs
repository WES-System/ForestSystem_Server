using ForestSystem_Server.Dao;
using FreeSql.DataAnnotations;
using System;

namespace ForestSystem_Server.Entities
{
    /// <summary>
    /// IT下发任务表
    /// </summary>
    [Index("ITOrderCode", "ITOrderCode", true)]
    public class JobOrderInfo
    {
        /// <summary>
        /// 任务单号
        /// </summary>
        [Column(IsPrimary = true)]
        public string ITOrderCode { get; set; }
        /// <summary>
        /// 所属场景
        /// </summary>
        public string ScenarioCode { get; set; }
        /// <summary>
        /// 任务下发系统（SFCS/WMS/LMS）
        /// </summary>
        public string SystemCall { get; set; }
        /// <summary>
        /// 任务类型
        /// </summary>
        public string JobType { get; set; }
        /// <summary>
        /// 执行工作台  （SFCS线别 = 工作台）
        /// </summary>
        public string WorkStation { get; set; }
        /// <summary>
        /// 料号
        /// </summary>
        public string PN { get; set; }
        /// <summary>
        /// 厂别 必要
        /// </summary>
        public string Plant { get; set; }
        /// <summary>
        /// 涉及的容器编号
        /// </summary>
        public string[] CarriersCode { get; set; }
        /// <summary>
        /// 机台数量
        /// </summary>
        public int MachineCount { get; set; }
        /// <summary>
        /// 是否完成Y/N
        /// </summary>
        public string IsDone { get; set; }
        /// <summary>
        /// 备注信息，任务执行异常等
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

    }
}