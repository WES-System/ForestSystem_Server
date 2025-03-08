using ForestSystem_Server.Dao;
using FreeSql.DataAnnotations;
using System.Collections.Generic;

namespace ForestSystem_Server.Entities
{
    /// <summary>
    /// 工作台表
    /// </summary>
    [Index("WorkStationCode", "WorkStationCode", true)]
    public class WorkStationInfo
    {
        [Column(IsIdentity = true, IsPrimary = true)]
        public int ID { get; set; }
        /// <summary>
        /// 工作台编码
        /// </summary>
        public string WorkStationCode { get; set; }
        /// <summary>
        /// 工作台名称 PC Name&线别名称
        /// </summary>
        public string WorkStationName { get; set; }
        /// <summary>
        /// 工作台类型，线尾/出库工作台
        /// </summary>
        public string WorkStationType { get; set; }
        /// <summary>
        /// 工作台IP
        /// </summary>
        public string WorkStationIP { get; set; }
        /// <summary>
        /// 方向
        /// </summary>
        public string Direction { get; set; }
        /// <summary>
        /// 最大排队数，默认为1
        /// </summary>
        public int MaxQueue { get; set; }
        /// <summary>
        /// 当前排队数
        /// </summary>
        public int NowQueue { get; set; }
        /// <summary>
        /// 主点位(自动补充第一点)
        /// </summary>
        public string MainPointCode { get; set; }
        /// <summary>
        /// 排队点位(自动补充第二点)
        /// </summary>
        public string AwaitPointCode { get; set; }
        /// <summary>
        /// 旋转点位(自动补充第三点)
        /// </summary>
        public string RevolvePointCode { get; set; }
        /// <summary>
        /// 所属场景
        /// </summary>
        public string ScenarioCode { get; set; }
        /// <summary>
        /// 厂别
        /// </summary>
        public string Plant { get; set; }

        /// <summary>
        /// 是否自动补充
        /// </summary>
        public bool IsAutoSup { get; set; }
    }
}
