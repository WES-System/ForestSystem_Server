using ForestSystem_Server.Dao;
using FreeSql.DataAnnotations;

namespace ForestSystem_Server.Entities
{
    /// <summary>
    /// IT任务-AGV任务关联表
    /// </summary>
    [Index("AGVOrderCode", "AGVOrderCode", true)]
    public class OrdersTable
    {
        [Column(IsIdentity = true, IsPrimary = true)]
        public int ID { get; set; }
        /// <summary>
        /// AGV任务单号
        /// </summary>
        public string AGVOrderCode { get; set; }
        /// <summary>
        /// IT下发任务单号
        /// </summary>
        public string JobOrderCode { get; set; }
    }
}