using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Entities
{
    /// <summary>
    /// AGV外部呼叫API数据
    /// </summary>
    public class AGVExternalEntity
    {
        /// <summary>
        /// 任务ID
        /// </summary>
        [JsonProperty("TaskId")]
        public string TaskId { get; set; }
        /// <summary>
        /// 任务指令 搬运入，搬运出，回库，旋转 不为空
        /// </summary>
        [JsonProperty("CommandType")]
        public CommandType CommandType { get; set; }
        /// <summary>
        /// 任务类型 不为空
        /// </summary>
        [JsonProperty("TaskType")]
        public TaskType TaskType { get; set; }
        /// <summary>
        /// 工作台，不为空
        /// </summary>
        [JsonProperty("WorkStation")]
        public string WorkStation { get; set; }
        /// <summary>
        /// 厂别，不为空
        /// </summary>
        [JsonProperty("Plant")]
        public string Plant { get; set; }
        /// <summary>
        /// User，不为空
        /// </summary>
        [JsonProperty("UserId")]
        public string UserId { get; set; }
        /// <summary>
        /// 其他具体数据
        /// </summary>
        [JsonProperty("Data")]
        public object Data { get; set; }
    }

    /// <summary>
    /// 任务指令 
    /// </summary>
    public enum CommandType
    {
        /// <summary>
        /// 0 搬运动作
        /// </summary>
        [Description("搬运")]
        AGVCarry = 0,
        /// <summary>
        /// 1 入库动作
        /// </summary>
        [Description("入库")]
        AGVCarryIn = 1,
        /// <summary>
        /// 2 出库动作
        /// </summary>
        [Description("出库")]
        AGVCarryOut = 2,
        /// <summary>
        /// 3 旋转动作
        /// </summary>
        [Description("旋转")]
        AGVRevolve = 3,
        /// <summary>
        /// 4 回库动作
        /// </summary>
        [Description("回库")]
        AGVBack = 4,
        /// <summary>
        /// 5 获取信息需求
        /// </summary>
        [Description("信息需求")]
        AGVRequirement = 5,
        /// <summary>
        /// 6 通知
        /// </summary>
        [Description("通知")]
        NONE = 6,
        /// <summary>
        /// 7 取消动作
        /// </summary>
        [Description("取消")]
        CANCEL = 7,
    }
    /// <summary>
    /// 任务类型，按照场景，获得IT指令后，根据描述查找AGV模板
    /// </summary>
    public enum TaskType
    {
        /// <summary>
        /// 0 AGV默认Type
        /// </summary>
        [Description("AGV默认Type")]
        AGV = 0,
        /// <summary>
        /// 1 LCM 货架初始化入库
        /// </summary>
        [Description("货架初始化入库")]
        AGVBinInit = 1,
        /// <summary>
        /// 2 LCM 单据入库
        /// </summary>
        [Description("单据入库")]
        AGVTicketGR = 2,
        /// <summary>
        /// 3 LCM 单据出库
        /// </summary>
        [Description("单据出库")]
        AGVTicketGI = 3,
        /// <summary>
        /// 4 LCM 内部转库
        /// </summary>
        [Description("内部转库")]
        AGVTicketTransfer = 4,
        /// <summary>
        /// 5 LCM DN出库
        /// </summary>
        [Description("DN出库")]
        AGV_DN_ShipOut = 5,
        /// <summary>
        /// 6 LCM DN退库
        /// </summary>
        [Description("DN退库")]
        AGV_DN_PGIReverse = 6,
        /// <summary>
        /// 7 LCM 工单入库
        /// </summary>
        [Description("工单入库")]
        AGV_MOStoreIn = 7,
        /// <summary>
        /// 8 LCM 工单出库(Picking List出库)
        /// </summary>
        [Description("工单出库(Picking List出库)")]
        AGV_MOGI = 8,
        /// <summary>
        /// 9 LCM 盘点
        /// </summary>
        [Description("盘点")]
        AGVCycleCount = 9,
        /// <summary>
        /// 10 LCM 理货
        /// </summary>
        [Description("理货")]
        AGVBinToBinTransfer = 10,
        /// <summary>
        /// 11 LCM 删除货架
        /// </summary>
        [Description("删除货架")]
        AGVBinDeInit = 11,

        /// <summary>
        /// 20 LCM SFCS旋转货架
        /// </summary>
        [Description("SFCS旋转货架")]
        AGVSFCSRevolve = 20,
        /// <summary>
        /// 21 LCM货架补充
        /// </summary>
        [Description("LCM货架补充")]
        AGVINSupShelf = 21,
        /// <summary>
        /// 22 工作台备料上线
        /// </summary>
        [Description("工作台备料上线")]
        AGVPreparationOnline = 22,

        /// <summary>
        /// AGV系统货架占用
        /// </summary>
        [Description("AGV系统货架占用")]
        OccupiedRack = 41,
        /// <summary>
        /// AGV系统货架释放
        /// </summary>
        [Description("AGV系统货架释放")]
        ReleaseRack = 42,
    }
    /// <summary>
    /// 获取WMS信息
    /// </summary>
    public enum WMSAndAGVDataType
    {
        // 物料信息
        Material = 1,

        // 库存
        Inventory,

        // 日志
        Log,

        // 料箱
        CartonBin,

        //空货架
        AGVFreeRack
    }
}