using ForestSystem_Server.Dao;
using FreeSql.DataAnnotations;
using System;

namespace ForestSystem_Server.Entities
{
    /// <summary>
    /// AGV任务表
    /// </summary>
    [Index("TaskCode", "TaskCode", true)]
    public class AGVOrderInfo
    {
        /// <summary>
        /// AGV任务单号
        /// </summary>
        [Column(IsPrimary = true)]
        public string TaskCode { get; set; }
        /// <summary>
        /// 执行任务的AGV编号
        /// </summary>
        public string AGVCode { get; set; }
        /// <summary>
        /// 所属场景
        /// </summary>
        public string ScenarioCode { get; set; }
        /// <summary>
        /// *外部的任务单号
        /// </summary>
        public string JobOrderCode { get; set; }
        /// <summary>
        /// 森林系统任务模板编号
        /// </summary>
        public string TemplateCode { get; set; }
        /// <summary>
        /// *RCS配置的任务类型
        /// </summary>
        public string TaskType { get; set; }
        /// <summary>
        /// 执行任务的厂别
        /// </summary>
        public string Plant { get; set; }
        /// <summary>
        /// *搬运容器编号
        /// </summary>
        public string CtnrCode { get; set; }
        /// <summary>
        /// *是否主(母)货架(任务)(理货母货架传true)
        /// </summary>
        public bool IsMain { get; set; }
        /// <summary>
        /// *是否执行旋转任务
        /// </summary>
        public bool IsRevolve { get; set; }
        /// <summary>
        /// *任务是否存在回复异常
        /// </summary>
        public bool IsResError { get; set; }
        /// <summary>
        /// *货架挑拣方向
        /// </summary>
        public string PodDir { get; set; }
        /// <summary>
        /// *路径点位集合(起点、路径点、终点)
        /// </summary>
        public string[] PositionCodePath { get; set; }

        /// <summary>
        /// 机台数量
        /// </summary>
        public int MachineCount { get; set; }
        /// <summary>
        /// 料号
        /// </summary>
        public string PN { get; set; }
        /// <summary>
        /// 任务优先级
        /// </summary>
        public string Priority { get; set; }
        /// <summary>
        /// *任务执行步骤(0-任务创建.1-任务下发成功.2-任务开始执行.3-走出位置.4-到达工作台.5-第二段任务中.6-回库任务下发..10-任务完成)
        /// *任务执行步骤（新）(0-任务创建.1-任务一开始.2-任务一走出位置.3-任务一结束.4-任务二开始.5-任务二走出位置.6-任务二结束.7-任务三开始.8-任务三走出位置.9-任务三结束.10-总任务完成.11-任务取消)
        /// </summary>
        public string ExecuteSteps { get; set; }
        //public string ExecuteSteps { get; set; }
        /// <summary>
        /// 任务指令
        /// </summary>
        public string CommandTyp { get; set; }
        /// <summary>
        /// 任务状态 1-已完成，2-任务执行中，3-任务排队中
        /// </summary>
        public int ExecuteState { get; set; }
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
