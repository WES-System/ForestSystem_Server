using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForestSystem_Server.Entities
{
    /// <summary>
    /// 查询任务状态 接收对象
    /// </summary>
    public class AGVTaskResEntity
    {
        /// <summary>
        /// 返回码
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 地图点位数据集合
        /// </summary>
        public List<AGVTaskEntity> data { get; set; }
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

    public class AGVTaskEntity
    {
        /// <summary>
        /// 任务单编号
        /// </summary>
        public string taskCode { get; set; }
        /// <summary>
        /// 任务类型
        /// </summary>
        public string taskTyp { get; set; }
        /// <summary>
        /// 任务状态： 1-已创建，2-正在执行，5-取消完成，9-已结束, 10-被打断
        /// </summary>
        public string taskStatus { get; set; }
        /// <summary>
        /// AGV 编号, 任务分配车后有
        /// </summary>
        public string agvCode { get; set; }
    }
}
