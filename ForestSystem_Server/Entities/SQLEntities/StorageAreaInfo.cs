using ForestSystem_Server.Dao;
using FreeSql.DataAnnotations;

namespace ForestSystem_Server.Entities
{
    /// <summary>
    /// 存储区域表
    /// </summary>
    [Index("StorageCode", "StorageCode", true)]
    public class StorageAreaInfo
    {
        /// <summary>
        /// 区域编码
        /// </summary>
        [Column(IsPrimary = true)]
        public string StorageCode { get; set; }
        /// <summary>
        /// 区域名称
        /// </summary>
        public string StorageName { get; set; }
        /// <summary>
        /// 所属场景
        /// </summary>
        public string ScenarioCode { get; set; }
        /// <summary>
        /// 是否额外判断
        /// </summary>
        public bool SiteArea { get; set; }
        /// <summary>
        /// 是否使用
        /// </summary>
        public bool Enable { get; set; }
    }
}
