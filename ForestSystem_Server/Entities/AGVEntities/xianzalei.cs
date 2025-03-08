using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Entities
{
    /// <summary>
    /// 闲杂类，待仔细分类（未完成）
    /// </summary>
    public class xianzalei
    {
    }


    public class MapInfo
    {
        /// <summary>
        /// 返回码
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 地图点位数据集合
        /// </summary>
        public List<MapPointInfo> data { get; set; }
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


    public class AGVInfo
    {
        /// <summary>
        /// 返回码
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 地图点位数据集合
        /// </summary>
        public List<AgvWz1Info> data { get; set; }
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


    public class AgvInfo1
    {
        /// <summary>
        /// 返回码
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 地图点位数据集合
        /// </summary>
        public List<AgvWzInfo> data { get; set; }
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


    public class MapPointInfo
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
        /// 地图元素类型,常用类型: 1-储位 10-工作台 11-充电桩 20-缓冲区, 55-巷道存储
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

    public class AgvWzInfo
    {
        /// <summary>
        /// 机器人编号
        /// </summary>
        public string robotCode { get; set; }
        /// <summary>
        /// 机器人方向 (范围 -180~360 度)
        /// </summary>
        public string robotDir { get; set; }
        /// <summary>
        /// 机器人 IP
        /// </summary>
        public string robotIp { get; set; }
        /// <summary>
        /// 机器人电量, 范围: 0-100
        /// </summary>
        public string battery { get; set; }
        /// <summary>
        /// 机器人 x 坐标,单位:毫米
        /// </summary>
        public string posX { get; set; }
        /// <summary>
        /// 机器人 y 坐标,单位:毫米
        /// </summary>
        public string posY { get; set; }
        /// <summary>
        /// 机器人所在地图
        /// </summary>
        public string mapCode { get; set; }
        /// <summary>
        /// 机器人当前速度, 单位: mm/s
        /// </summary>
        public string speed { get; set; }
        /// <summary>
        /// 机器人状态
        /// </summary>
        public string status { get; set; }
        /// <summary>
        /// 是否已被排除，被排除后不接受新任务（ 1-排除， 0-正常）
        /// </summary>
        public string exclType { get; set; }
        /// <summary>
        /// 是否暂停 0-否 1-是
        /// </summary>
        public string stop { get; set; }
        /// <summary>
        /// 背货架的编号
        /// </summary>
        public string podCode { get; set; }
        /// <summary>
        /// 背货架的方向
        /// </summary>
        public string podDir { get; set; }
        /// <summary>
        /// 执行路径,单位是毫米, 格式 x 轴,y轴,方向示例:[“[x, y, dir]”,”[x, y, dir]”,”[x, y, dir]”]
        /// </summary>
        public string[] path { get; set; }
    }

    public class AgvWz1Info
    {
        public string code { get; set; }
        public string mapCode { get; set; }
        public string name { get; set; }
        public string status { get; set; }
        public string typeCode { get; set; }
    }
}