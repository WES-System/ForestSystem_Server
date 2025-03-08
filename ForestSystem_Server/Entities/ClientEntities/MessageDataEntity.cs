using Newtonsoft.Json;

namespace ForestSystem_Server.Entities
{
    public class MessageDataEntity
    {
        /// <summary>
        /// ID
        /// </summary>
        [JsonProperty("ID")]
        public int ID { get; set; }
        /// <summary>
        /// 当前登录用户
        /// </summary>
        [JsonProperty("LoginUser")]
        public string LoginUser { get; set; }
        /// <summary>
        /// 账号
        /// </summary>
        [JsonProperty("Name")]
        public string Name { get; set; }
        /// <summary>
        /// 密码
        /// </summary>
        [JsonProperty("Password")]
        public string Password { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        [JsonProperty("UserName")]
        public string UserName { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        [JsonProperty("Remark")]
        public string Remark { get; set; }
        /// <summary>
        /// 角色 管理员/工程师/操作员
        /// </summary>
        [JsonProperty("Role")]
        public string Role { get; set; }
        /// <summary>
        /// 部门
        /// </summary>
        [JsonProperty("Department")]
        public string Department { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        [JsonProperty("Phone")]
        public string Phone { get; set; }
        /// <summary>
        /// 是否使用
        /// </summary>
        [JsonProperty("Enable")]
        public bool Enable { get; set; }
        /// <summary>
        /// 是否使用
        /// </summary>
        [JsonProperty("useEnable")]
        public string useEnable { get; set; }
        /// <summary>
        /// 区域编码
        /// </summary>
        [JsonProperty("StorageCode")]
        public string StorageCode { get; set; }
        /// <summary>
        /// 区域名称
        /// </summary>
        [JsonProperty("StorageName")]
        public string StorageName { get; set; }
        /// <summary>
        /// 场景码
        /// </summary>
        [JsonProperty("ScenarioCode")]
        public string ScenarioCode { get; set; }

        /// <summary>
        /// 点位码，台车绑定点位
        /// </summary>
        [JsonProperty("LocationCode")]
        public string LocationCode { get; set; }
        /// <summary>
        /// 点位名称
        /// </summary>
        [JsonProperty("LocationName")]
        public string LocationName { get; set; }

        /// <summary>
        /// AGV地码,台车所在地码
        /// </summary>
        [JsonProperty("MapPointCode")]
        public string MapPointCode { get; set; }
        /// <summary>
        /// 厂别，LCM物理管控货架
        /// </summary>
        [JsonProperty("Plant")]
        public string Plant { get; set; }
        /// <summary>
        /// 线别
        /// </summary>
        [JsonProperty("Line")]
        public string Line { get; set; }
        /// <summary>
        /// X坐标
        /// </summary>
        [JsonProperty("X")]
        public string X { get; set; }
        /// <summary>
        /// Y坐标
        /// </summary>
        [JsonProperty("Y")]
        public string Y { get; set; }
        /// <summary>
        /// 是否自动补充
        /// </summary>
        [JsonProperty("IsAutoSup")]
        public bool IsAutoSup { get; set; }
        /// <summary>
        /// 状态 （点位、货架）
        /// </summary>
        [JsonProperty("State")]
        public int State { get; set; }
        /// <summary>
        /// 点位类型
        /// </summary>
        [JsonProperty("PointType")]
        public string PointType { get; set; }

        /// <summary>
        /// 台车、货架码
        /// </summary>
        [JsonProperty("CarrierCode")]
        public string CarrierCode { get; set; }
        /// <summary>
        /// 台车(货架)类型
        /// </summary>
        [JsonProperty("CarrierType")]
        public string CarrierType { get; set; }
        /// <summary>
        /// 状态 1-空闲 2-任务 3-禁用 4-锁定
        /// </summary>
        [JsonProperty("CarrierState")]
        public string CarrierState { get; set; }
        /// <summary>
        /// 任务码/AGV任务
        /// </summary>
        [JsonProperty("TaskCode")]
        public string TaskCode { get; set; }
        /// <summary>
        /// 外部任务编号
        /// </summary>
        [JsonProperty("JobOrderCode")]
        public string JobOrderCode { get; set; }
        /// <summary>
        /// IT任务编号
        /// </summary>
        [JsonProperty("ITOrderCode")]
        public string ITOrderCode { get; set; }
        /// <summary>
        /// 是否空货架
        /// </summary>
        [JsonProperty("Empty")]
        public bool Empty { get; set; }
        /// <summary>
        /// 工作台编码
        /// </summary>
        [JsonProperty("WorkStationCode")]
        public string WorkStationCode { get; set; }
        /// <summary>
        /// 工作台名称
        /// </summary>
        [JsonProperty("WorkStationName")]
        public string WorkStationName { get; set; }
        /// <summary>
        /// 工作台类型，线尾/出库工作台
        /// </summary>
        [JsonProperty("WorkStationType")]
        public string WorkStationType { get; set; }
        /// <summary>
        /// 工作台IP
        /// </summary>
        [JsonProperty("WorkStationIP")]
        public string WorkStationIP { get; set; }
        /// <summary>
        /// 方向 机器人/货架方向(范围 -180~360 度)
        /// </summary>
        [JsonProperty("Direction")]
        public string Direction { get; set; }
        /// <summary>
        /// 最大排队数，默认为0
        /// </summary>
        [JsonProperty("MaxQueue")]
        public int MaxQueue { get; set; }
        /// <summary>
        /// 当前排队数
        /// </summary>
        [JsonProperty("NowQueue")]
        public string NowQueue { get; set; }
        /// <summary>
        /// 点位集合,工作台点位,批量修改时使用
        /// </summary>
        [JsonProperty("LocationCodes")]
        public string LocationCodes { get; set; }
        /// <summary>
        /// 工作台主点
        /// </summary>
        [JsonProperty("MainPointCode")]
        public string MainPointCode { get; set; }
        /// <summary>
        /// 工作台排队点
        /// </summary>
        [JsonProperty("AwaitPointCode")]
        public string AwaitPointCode { get; set; }
        /// <summary>
        /// 工作台旋转点位点位
        /// </summary>
        [JsonProperty("RevolvePointCode")]
        public string RevolvePointCode { get; set; }
        /// <summary>
        /// 手动任务起点点位
        /// </summary>
        [JsonProperty("StartPoint")]
        public string StartPoint { get; set; }
        /// <summary>
        /// 手动任务终点点位
        /// </summary>
        [JsonProperty("EndPoint")]
        public string EndPoint { get; set; }
        /// <summary>
        /// 基础配置信息-车间
        /// </summary>
        [JsonProperty("WorkShop")]
        public string WorkShop { get; set; }
        /// <summary>
        /// 调度阈值，基础配置
        /// </summary>
        [JsonProperty("Threshold")]
        public string Threshold { get; set; }
        /// <summary>
        /// 当前场景使用AGV服务器
        /// </summary>
        [JsonProperty("RCSServer")]
        public string RCSServer { get; set; }
        /// <summary>
        /// 出库合并任务，基础配置
        /// </summary>
        [JsonProperty("MergeTasks")]
        public bool MergeTasks { get; set; }
        /// <summary>
        /// 调度算法，基础配置
        /// </summary>
        [JsonProperty("TaskAlgo")]
        public string TaskAlgo { get; set; }
        /// <summary>
        /// 库区统一朝向
        /// </summary>
        [JsonProperty("StoreDir")]
        public string StoreDir { get; set; }

        /// <summary>
        /// IT交互的TaskType
        /// </summary>
        [JsonProperty("JobTaskType")]
        public string JobTaskType { get; set; }
        /// <summary>
        /// AGV模板名
        /// </summary>
        [JsonProperty("TaskName")]
        public string TaskName { get; set; }
        /// <summary>
        /// AGV类型
        /// </summary>
        [JsonProperty("AGVType")]
        public string AGVType { get; set; }
        /// <summary>
        /// 容器类型
        /// </summary>
        [JsonProperty("CtnrType")]
        public string CtnrType { get; set; }
        /// <summary>
        /// 起点区域
        /// </summary>
        [JsonProperty("StartArea")]
        public string StartArea { get; set; }
        /// <summary>
        /// 途径停留区域
        /// </summary>
        [JsonProperty("MidArea")]
        public string MidArea { get; set; }
        /// <summary>
        /// 终点区域
        /// </summary>
        [JsonProperty("EndArea")]
        public string EndArea { get; set; }
        /// <summary>
        /// 任务模式
        /// 0-普通 move
        /// 1-出库 move
        /// 2-入库 move
        /// 3-移库 move
        /// </summary>
        [JsonProperty("TaskMode")]
        public string TaskMode { get; set; }
        /// <summary>
        /// 任务类型（与RCS-2000配置的主任务类型编号一致）
        /// </summary>
        [JsonProperty("TaskType")]
        public string TaskType { get; set; }
        /// <summary>
        /// 任务类型（第三段任务 与RCS-2000配置的主任务类型编号）
        /// </summary>
        [JsonProperty("SecendTaskType")]
        public string SecendTaskType { get; set; }
        /// <summary>
        /// 任务类型（第三段任务 与RCS-2000配置的主任务类型编号）
        /// </summary>
        [JsonProperty("ThreeTaskType")]
        public string ThreeTaskType { get; set; }
        /// <summary>
        /// 任务模板优先级
        /// </summary>
        [JsonProperty("Priority")]
        public string Priority { get; set; }

        /// <summary>
        /// AGV编码
        /// </summary>
        [JsonProperty("AGVCode")]
        public string AGVCode { get; set; }
        /// <summary>
        /// 任务状态
        /// </summary>
        [JsonProperty("ExecuteState")]
        public string ExecuteState { get; set; }
        /// <summary>
        /// 电量
        /// </summary>
        [JsonProperty("Battery")]
        public string Battery { get; set; }
        /// <summary>
        /// 背货架的编号
        /// </summary>
        [JsonProperty("PodCode")]
        public string PodCode { get; set; }

        /// <summary>
        /// 库别
        /// </summary>
        [JsonProperty("WarehouseCode")]
        public string WarehouseCode { get; set; }
        /// <summary>
        /// 库别名称
        /// </summary>
        [JsonProperty("WarehouseName")]
        public string WarehouseName { get; set; }


    }
}
