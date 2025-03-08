using ForestSystem_Server.Dao;
using FreeSql.DataAnnotations;

namespace ForestSystem_Server.Entities
{
    /// <summary>
    /// 点位信息表
    /// </summary>
    [Index("LocationCode", "LocationCode", true)]
    public class StorageCoordinateInfo
    {
        [Column(IsIdentity = true, IsPrimary = true)]
        public int ID { get; set; }
        /// <summary>
        /// 点位码
        /// </summary>
        public string LocationCode { get; set; }
        /// <summary>
        /// 点位名称
        /// </summary>
        public string LocationName { get; set; }
        /// <summary>
        /// 所属场景
        /// </summary>
        public string ScenarioCode { get; set; }
        /// <summary>
        /// 所属区域码
        /// </summary>
        public string StorageCode { get; set; }
        /// <summary>
        /// 线别，上对应线别货架
        /// </summary>
        public string Line { get; set; }
        /// <summary>
        /// 厂别，LCM物理管控货架
        /// </summary>
        public string Plant { get; set; }
        /// <summary>
        /// 是否自动补充
        /// </summary>
        public bool IsAutoSup { get; set; }
        /// <summary>
        /// X坐标
        /// </summary>
        public string X { get; set; }
        /// <summary>
        /// Y坐标
        /// </summary>
        public string Y { get; set; }
        /// <summary>
        /// 点位类型: 1-储位 10-工作台 11-充电桩 12-排队区 13-旋转区 16-高速区 19-暂驻区 20-缓冲区, 55-巷道存储
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// 状态 1-空闲 2-任务(不一定有实体在上面) 3-禁用 4-锁定(已有实体在上面))
        /// </summary>
        public int State { get; set; }
        /// <summary>
        /// 绑定货架码 空表示未绑定(默认)
        /// </summary>
        public string ShelfBind { get; set; }
    }
}
