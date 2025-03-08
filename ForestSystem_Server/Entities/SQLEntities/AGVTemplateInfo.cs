using ForestSystem_Server.Dao;
using FreeSql.DataAnnotations;

namespace ForestSystem_Server.Entities
{
    /// <summary>
    /// AGV任务模板表，配置任务模板
    /// </summary>
    [Index("TaskName", "TaskName", true)]
    public class AGVTemplateInfo
    {
        [Column(IsIdentity = true, IsPrimary = true)]
        public int ID { get; set; }
        /// <summary>
        /// 模板名，查询模板用，LCM需要配置WMS呼叫入库，线尾补充空货架，出库，
        /// </summary>
        public string TaskName { get; set; }
        /// <summary>
        /// 交互的TaskType
        /// </summary>
        public string JobTaskType { get; set; }
        /// <summary>
        /// 所属场景
        /// </summary>
        public string ScenarioCode { get; set; }
        /// <summary>
        /// AGV类型
        /// </summary>
        public string AGVType { get; set; }
        /// <summary>
        /// 容器类型
        /// </summary>
        public string CtnrType { get; set; }
        /// <summary>
        /// 起点区域
        /// </summary>
        public string StartArea { get; set; }
        /// <summary>
        /// 途径停留区域
        /// </summary>
        public string MidArea { get; set; }
        /// <summary>
        /// 终点区域
        /// </summary>
        public string EndArea { get; set; }
        /// <summary>
        /// 任务模式
        /// 0-普通 move
        /// 1-出库 move
        /// 2-入库 move
        /// 3-移库 move
        /// </summary>
        public string TaskMode { get; set; }
        /// <summary>
        /// 任务类型（与RCS-2000配置的主任务类型编号一致）
        /// </summary>
        public string TaskType { get; set; }
        /// <summary>
        /// 任务类型（第二段任务 与RCS-2000配置的主任务类型编号）
        /// </summary>
        public string SecendTaskType { get; set; }
        /// <summary>
        /// 任务类型（第三段任务 与RCS-2000配置的主任务类型编号）
        /// </summary>
        public string ThreeTaskType { get; set; }
        /// <summary>
        /// 优先级
        /// </summary>
        public string Priority { get; set; }
    }
}