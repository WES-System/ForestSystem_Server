using ForestSystem_Server.Dao;
using FreeSql.DataAnnotations;

namespace ForestSystem_Server.Entities
{
    /// <summary>
    /// 储位信息表
    /// </summary>
    [Index("Bin", "Bin", true)]
    public class StorageBin
    {
        [Column(IsIdentity = true, IsPrimary = true)]
        public int ID { get; set; }
        /// <summary>
        /// 储位码
        /// </summary>
        public string Bin { get; set; }
        /// <summary>
        /// 所属场景
        /// </summary>
        public string ScenarioCode { get; set; }
        /// <summary>
        /// 所属台车、货架码
        /// </summary>
        public string CarrierCode { get; set; }
        /// <summary>
        /// 所属区域
        /// </summary>
        public string StorageCode { get; set; }
        /// <summary>
        /// 机台SN
        /// </summary>
        public string SN { get; set; }
        /// <summary>
        /// 料号
        /// </summary>
        public string PN { get; set; }
        /// <summary>
        /// 存储数量
        /// </summary>
        public int Quantity { get; set; }


    }
}
