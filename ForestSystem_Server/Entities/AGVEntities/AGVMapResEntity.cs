using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Entities
{
    public class AGVMapResEntity
    {
        /// <summary>
        /// 返回码
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 地图点位数据集合
        /// </summary>
        public List<AGVMapEntity> data { get; set; }
        /// <summary>
        /// 是否中断
        /// </summary>
        public bool interrupt { get; set; }
        /// <summary>
        /// 返回消息
        /// </summary>
        public string message { get; set; }
        /// <summary>
        /// 请求编号
        /// </summary>
        public string reqCode { get; set; }
    }
    public class AGVMapEntity
    {
        public string areaCode { get; set; }
        /// <summary>
        /// 储位类型，1-外层储位，2-内层储位，3-普通储位; 位置是储位类型时必填.
        /// </summary>
        public string berthType { get; set; }
        /// <summary>
        /// 地码X坐标(mm)
        /// </summary>
        public string cooX { get; set; }
        /// <summary>
        /// 地码Y坐标(mm)
        /// </summary>
        public string cooY { get; set; }
        /// <summary>
        /// 地图元素类型,常用类型: 1-储位 10-工作台 11-充电桩 12-排队区 13-旋转区 16-高速区 19-暂驻区 20-缓冲区, 55-巷道存储
        /// </summary>
        public string dataTyp { get; set; }
        /// <summary>
        /// 工作台方向“180”,”0”,”90”,”-90” 分别代表”左”,”右”,”上”,”下” 工作台方向为工作人员面向货架拣货的方向
        /// </summary>
        public string direction { get; set; }
        public string linkedCode { get; set; }
        /// <summary>
        /// 地图编号
        /// </summary>
        public string mapCode { get; set; }
        /// <summary>
        /// 地码编号。唯一标识
        /// </summary>
        public string mapDataCode { get; set; }
        /// <summary>
        /// 位置编号，地图位置的别名，能任意命名(字母+数字)，但要唯一，由 RCS-2000 界面配置。 
        /// </summary>
        public string positionCode { get; set; }
        public string userCallCode { get; set; }
    }
}