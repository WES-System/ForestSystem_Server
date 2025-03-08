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
    /// 基础配置信息表
    /// </summary>
    [Index("ScenarioCode", "ScenarioCode", true)]
    public class BasicConfigInfo
    {
        /// <summary>
        /// 场景
        /// </summary>
        [Column(IsPrimary = true)]
        public string ScenarioCode { get; set; }
        /// <summary>
        /// 车间
        /// </summary>
        public string WorkShop { get; set; }
        /// <summary>
        /// 调度阈值
        /// </summary>
        public int Threshold { get; set; }
        /// <summary>
        /// 库区存放统一方向
        /// </summary>
        public string StoreDir { get; set; }
        /// <summary>
        /// 当前场景使用AGV服务器
        /// </summary>
        public string RCSServer { get; set; }
        /// <summary>
        /// 出库合并任务
        /// </summary>
        public bool MergeTasks { get; set; }
        /// <summary>
        /// 调度算法
        /// </summary>
        public string TaskAlgo { get; set; }
    }
}
