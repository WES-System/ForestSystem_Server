using ForestSystem_Server.Dao;
using FreeSql.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForestSystem_Server.Entities
{
    /// <summary>
    /// AGV状态表
    /// </summary>
    [Index("AGVCode", "AGVCode", true)]
    public class AGVStateInfo
    {
        /// <summary>
        /// AGV编码
        /// </summary>
        [Column(IsPrimary = true)]
        public string AGVCode { get; set; }
        /// <summary>
        /// 所属场景
        /// </summary>
        public string ScenarioCode { get; set; }
        /// <summary>
        /// 任务状态
        /// </summary>
        public string ExecuteState { get; set; }
        /// <summary>
        /// 当前所在地图
        /// </summary>
        public string MapCode { get; set; }
        /// <summary>
        /// 当前任务编号
        /// </summary>
        public string TaskID { get; set; }
        /// <summary>
        /// 目标点位
        /// </summary>
        public string ToLocation { get; set; }
        /// <summary>
        /// 电量
        /// </summary>
        public string Battery { get; set; }
        /// <summary>
        /// 机器人方向(范围 -180~360 度)
        /// </summary>
        public string Direction { get; set; }
        /// <summary>
        /// 是否已被排除 被排除后不接受新任务（ 1-排除， 0-正常）
        /// </summary>
        public string Exclude { get; set; }
        /// <summary>
        /// 正常
        /// </summary>
        public string ExcludeStr { get; set; }
        /// <summary>
        /// 背货架的编号
        /// </summary>
        public string PodCode { get; set; }
        /// <summary>
        /// 背货架的方向
        /// </summary>
        public string PodDir { get; set; }
        /// <summary>
        /// 机器人 x 坐标   单位:毫米
        /// </summary>
        public string PosX { get; set; }
        /// <summary> 
        /// 机器人 y 坐标   单位:毫米
        /// </summary>
        public string PosY { get; set; }
        /// <summary>
        /// 机器人IP
        /// </summary>
        public string RobotIp { get; set; }
        /// <summary>
        /// 是否暂停 0-否 1-是
        /// </summary>
        public string Stop { get; set; }
        /// <summary>
        /// AGV所在地图
        /// </summary>
        public string mapCode { get; set; }

    }
}
