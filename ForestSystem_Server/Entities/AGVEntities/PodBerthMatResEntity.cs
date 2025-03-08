using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForestSystem_Server.Entities
{
    /// <summary>
    /// 查询货架储位与物料批次关系,接收对象
    /// </summary>
    public class PodBerthMatResEntity
    {
        /// <summary>
        /// 返回码
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 返回消息
        /// </summary>
        public string message { get; set; }
        /// <summary>
        /// 请求编号
        /// </summary>
        public string reqCode { get; set; }
        /// <summary>
        /// 详细信息
        /// </summary>
        public List<PBAMEntity> data { get; set; }
    }

    public class PBAMEntity
    {
        /// <summary>
        /// 区域编号
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 物料批次
        /// </summary>
        public string materialLot { get; set; }
        /// <summary>
        /// 货架编号
        /// </summary>
        public string podCode { get; set; }
        /// <summary>
        /// 地码编号，唯一标识
        /// </summary>
        public string mapDataCode { get; set; }
        /// <summary>
        /// 位置编号，地图位置的别名，能任意命名(字母+数字)，但要唯一，由RCS-2000 界面配置。
        /// </summary>
        public string positionCode { get; set; }
    }
}
