using ForestSystem_Server.Dao;
using FreeSql.DataAnnotations;
using System;

namespace ForestSystem_Server.Entities
{
    public class FristViewInfo
    {
        /// <summary>
        /// IT任务总数
        /// </summary>
        public int ITOrderTotal { get; set; }
        /// <summary>
        /// AGV任务总数
        /// </summary>
        public int AGVOrderTotal { get; set; }
        /// <summary>
        /// AGV总数
        /// </summary>
        public int AGVCount{ get; set; }
        /// <summary>
        /// 点位总数
        /// </summary>
        public int PointCount { get; set; }
        /// <summary>
        /// 货架数
        /// </summary>
        public int CarrierCount { get; set; }
        /// <summary>
        /// 空闲空货架数
        /// </summary>
        public int CarrierEmptyCount { get; set; }
        /// <summary>
        ///  F715空闲空货架数
        /// </summary>
        public int F715CarrierEmptyCount { get; set; }
        /// <summary>
        ///  F716空闲空货架数
        /// </summary>
        public int F716CarrierEmptyCount { get; set; }
        /// <summary>
        /// AGV任务数组
        /// </summary>
        public string[] AGVOrders { get; set; }
        /// <summary>
        /// 外部任务数组
        /// </summary>
        public string[] JobOrders { get; set; }



    }
}
