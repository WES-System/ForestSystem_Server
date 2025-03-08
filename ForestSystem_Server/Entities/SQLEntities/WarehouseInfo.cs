using ForestSystem_Server.Dao;
using FreeSql.DataAnnotations;

namespace ForestSystem_Server.Entities
{
    /// <summary>
    /// 库别信息
    /// </summary>
    public class WarehouseInfo
    {
        [Column(IsIdentity = true, IsPrimary = true)]
        public int ID { get; set; }
        /// <summary>
        /// 库别
        /// </summary>
        public string WarehouseCode { get; set; }
        /// <summary>
        /// 场景码
        /// </summary>
        public string ScenarioCode { get; set; }
        /// <summary>
        /// 厂别
        /// </summary>
        public string Plant { get; set; }
        /// <summary>
        /// 库别名称
        /// </summary>
        public string WarehouseName { get; set; }
    }
}