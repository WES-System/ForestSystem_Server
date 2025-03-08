using ForestSystem_Server.Dao;
using FreeSql.DataAnnotations;

namespace ForestSystem_Server.Entities
{
    /// <summary>
    /// 台车货架表
    /// </summary>
    [Index("CarrierCode", "CarrierCode", true)]
    public class CarrierInfo
    { 
        /// <summary>
        /// 台车、货架码
        /// </summary>
        [Column(IsPrimary = true)]
        public string CarrierCode { get; set; }
        /// <summary>
        /// 所属场景
        /// </summary>
        public string ScenarioCode { get; set; }
        /// <summary>
        /// 所属区域码
        /// </summary>
        public string StorageCode { get; set; }
        /// <summary>
        /// 厂别
        /// </summary>
        public string Plant { get; set; }
        /// <summary>
        /// 目前面朝向（以货架码朝向固定朝向为0，分别”0”,”90”,“180”,”-90”）
        /// </summary>
        public string CarrierDir { get; set; }
        /// <summary>
        /// 绑定点位码
        /// </summary>
        public string LocationCode { get; set; }
        /// <summary>
        /// 台车(货架)类型
        /// </summary>
        public string CarrierType { get; set; }
        /// <summary>
        /// 状态 1-空闲 2-任务 3-禁用 4-锁定
        /// </summary>
        public int CarrierState { get; set; }
        /// <summary>
        /// 执行AGV任务单号（任务状态有值）
        /// </summary>
        public string TaskCode { get; set; }
        /// <summary>
        /// 是否空货架 空-true，非空-false
        /// </summary>
        public bool Empty { get; set; }
        /// <summary>
        /// 目前所在点位码
        /// </summary>
        public string MapPointCode { get; set; }
    }
}
