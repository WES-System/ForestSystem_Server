using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Model
{
    /// <summary>
    /// RCS2000请求参数对象综合类
    /// </summary>
    [Serializable]
    public class AGVRequestEntity
    {
        /// <summary>
        /// 请求编号(必填)，每个请求都要一个唯一编号， 同一个请求重复提交， 使用同一编号。
        /// </summary>
        public string reqCode { get; set; }
        /// <summary>
        /// 请求时间截 格式: “yyyy-MM-dd HH:mm:ss”
        /// </summary>
        public string reqTime { get; set; }
        /// <summary>
        /// 客户端编号，如 PDA，HCWMS 等。
        /// </summary>
        public string clientCode { get; set; }
        /// <summary>
        /// 令牌号, 由调度系统颁发
        /// </summary>
        public string tokenCode { get; set; }
        /// <summary>
        /// 任务类型(必填)，与在 RCS-2000 端配置的主任务类型编号一致。
        /// 内置任务类型:
        /// 厂内货架搬运: F01厂内货架空满交换: F02
        /// 辊筒搬运接驳:F03
        /// 厂内货架出库 AGV 待命:F04
        /// 旋转货架: F05
        /// 厂内电梯任务: F06
        /// 以下为叉车专用任务类型
        /// 高位货架到工作台: F11
        /// 工作台到高位货架: F12
        /// 巷道到工作台: F13
        /// 工作台到巷道: F14
        /// 高位货架到工作台(接驳) : F15
        /// 工作台到高位货架(接驳) : F16
        /// 巷道到工作台(接驳) : F17
        /// 工作台到巷道(接驳) : F18
        /// 叉车电梯主任务: F20
        /// </summary>
        public string taskTyp { get; set; }
        public string taskType { get; set; }
        /// <summary>
        /// 任务号，全局唯一
        /// </summary>
        public string robotTaskCode { get; set; }
        /// <summary>
        /// 取消类型
        /// 0 表示：取消后货架直接放地上
        /// 1 表示：AGV 仍然背着货架， 根据回库区域执行回库指令， 只有潜伏车和 CTU 车支持。
        /// 若不传值，默认的取消模式为 0
        /// </summary>
        public string forceCancel { get; set; }
        /// <summary>
        /// 4.2 取消类型
        /// CANCEL 软取消
        /// DROP 硬取消
        /// </summary>
        public string cancelType { get; set; }
        /// <summary>
        /// 回库区域编号，forcecancel=1 时有意义，
        /// 如果为空，采用货架配置的库区。
        /// </summary>
        public string matterArea { get; set; }
        /// <summary>
        /// 容器类型 叉车专用 叉车必填
        /// </summary>
        public string ctnrTyp { get; set; }
        /// <summary>
        /// 容器编号 叉车专用
        /// </summary>
        public string ctnrCode { get; set; }
        /// <summary>
        /// 容器数量（叉车堆叠专用），默认值1，仅记录堆叠的数量不记录堆叠的每个容器号
        /// </summary>
        public string ctnrNum { get; set; }
        /// <summary>
        /// 仓位编号，与仓位绑定解绑必填
        /// </summary>
        public string stgBinCode { get; set; }
        /// <summary>
        /// 客仓编号，对应多个仓位编号时报错
        /// </summary>
        public string binName { get; set; }
        /// <summary>
        /// 特征值，叉车巷道绑定容器可用，搬运巷道绑定货架可用，特征值可以是物料种类、批次等信息
        /// </summary>
        public string characterValue { get; set; }
        /// <summary>
        /// 任务模式
        /// 0-普通 move
        /// 1-出库 move
        /// 2-入库 move
        /// 3-移库 move
        /// 说明：
        /// 1>任务模板中也可以配置模式，如果接口传了则优先使用接口传入的值
        /// 2>出库 move 模式不能被打断，普通move和入库move可以被打断。出库move执行后必须执行入库move或者移库move，若后续未带move标识，则系统不会执行，会将任务挂起。
        /// 3>支持潜伏、叉车、CTU 场景
        /// </summary>
        public string taskMode { get; set; }
        /// <summary>
        /// 工作位，一般为机台或工作台位置，与 RCS-2000 端配置的位置名称一致, 工作位名称为字母\数字\或组合, 不超过 32 位
        /// </summary>
        public string wbCode { get; set; }
        /// <summary>
        /// 位置编号，地图位置的别名，能任意命名(字母+数字)，但要唯一，由RCS-2000 界面配置。
        /// </summary>
        public string positionCode { get; set; }
        /// <summary>
        /// 位置路径：AGV 关键路径位置集合，与任务类型中模板配置的位置路径一一对应。待现场地图部署、配置完成后可获取。
        /// positionCode:位置编号, 单个编号不超过 64 位。
        /// </summary>
        public List<PositionCodePath> positionCodePath { get; set; }
        public string[] userCallCodePath { get; set; }
        public List<PositionCodePathNew> targetRoute { get; set; }
        /// <summary>
        /// [正在执行的任务单编号,优先级]列表
        /// </summary>
        public List<Priorities> priorities { get; set; }
        ///// <summary>
        ///// [正在执行的任务单编号,优先级]列表
        ///// </summary>
        //public string[] priorities { get; set; }
        /// <summary>
        /// 区域编号
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 货架编号，不指定货架可以为空
        /// </summary>
        public string podCode { get; set; }
        /// <summary>
        /// 货架方向,
        /// (生成任务单)
        /// "180","0","90","-90" 分别 对 应 地 图 的 "左","右","上","下" ，
        /// 不指定方向可以为空；如果终点不是工作台或工作台未配置操作方向则货架拣货方向podDir 作为终点方向；
        /// 如果工作台配有操作方向，则系统会根据货架拣货方向 podDir 和工作台操作方向计算货架终点方向。
        /// (货架与位置绑定、解绑)
        /// “0”：横向，“1”：纵向
        /// 横向：货架长与 X 轴一致；
        /// 纵向：货架宽与 X 轴一致。
        /// 优先使用地图点位中配置的值，点位若配置了横向或竖向，该参数不生效，点位若配置了全向，按该参数操作。不传默认为横向。
        /// </summary>
        public string podDir { get; set; }
        /// <summary>
        /// 货架类型, 传空时表示随机找个货架，
        /// 找空货架传参方式如下：
        /// -1: 代表不关心货架类型, 找到空货架即可.
        /// -2: 代表从工作位获取关联货架类型, 如果未配置, 只找空货架.
        /// 货架类型编号: 只找该货架类型的空货架
        /// </summary>
        public string podTyp { get; set; }
        /// <summary>
        /// 地码编号，唯一标识, 代表只获取这个位置
        /// </summary>
        public string mapDataCode { get; set; }
        /// <summary>
        /// 地图简称, 同步该地图的位置信息
        /// </summary>
        public string mapShortName { get; set; }
        /// <summary>
        /// 地图编号
        /// </summary>
        public string mapCode { get; set; }
        /// <summary>
        /// 地图元素类型, 为空时, 代表同步该地图全部地码
        /// </summary>
        public string dataTyp { get; set; }
        /// <summary>
        /// "1"：绑定， "0"：解绑
        /// "1"：启用， "0"：禁用
        /// </summary>
        public string indBind { get; set; }
        /// <summary>
        /// 物料批次或货架上的物料唯一编码, 生成任务单时,货架与物料直接绑定时使用.
        /// （通过同时传podCode和materialLot来绑定或通过wbCode找到位置上的货架和materialLot 来绑定）
        /// 如果是区域/策略内查找货架，可以匹配对应物料批次的货架，支持以RCS-2000 接口协议 对外发布下值：
        /// 0：区域/策略内查找空货架
        /// 1：区域/策略内查找满货架其他值：查找指定物料批次对应的货架巷道任务通过该字段传入特征值
        /// </summary>
        public string materialLot { get; set; }
        /// <summary>
        /// 优先级  1-127级   最大优先级最高。为空时，采用任务模板的优先级
        /// </summary>
        public string priority { get; set; }
        /// <summary>
        /// AGV 编号，填写表示指定某一编号的 AGV 执行/取消该任务
        /// </summary>
        public string agvCode { get; set; }
        /// <summary>
        /// 停止的机器人数，-1 表示所有机器人
        /// </summary>
        public string robotCount { get; set; }
        /// <summary>
        /// 具体机器人编号列表
        /// </summary>
        public string[] robots { get; set; }
        public string[] robotCode { get; set; }
        public string singleRobotCode { get; set; }
        /// <summary>
        /// 传入机器人相关参数的类型
        /// robots机器人编号
        /// </summary>
        public string robotType { get; set; }
        /// <summary>
        /// 任务单号，选填，不填系统自动生成，UUID 小于等于 64 位
        /// </summary>
        public string taskCode { get; set; }
        /// <summary>
        /// 任务单编号数组  任务单编号数组与AGV编号只能传其中之一，批量查询只能使用任务单编号数组
        /// </summary>
        public string[] taskCodes { get; set; }
        /// <summary>
        /// 下一个子任务的序列，指定第几个子任务开始执行，校验子任务执行是否正确。不填默认执行下一个子任务。
        /// </summary>
        public string taskSeq { get; set; }
        /// <summary>
        /// 组编号
        /// CTU场景用于按组出库，同组任务优先拼车；
        /// 潜伏式场景通过组号来管理出库顺序，组号小的先出
        /// </summary>
        public string groupId { get; set; }
        /// <summary>
        /// 设备类型
        /// </summary>
        public string agvTyp { get; set; }
        /// <summary>
        /// 区域/策略中挑选货架以及根据物料批次挑选货架时的先进先出规则，
        /// 1：按照货架到达储位的时间顺序，先进先出
        /// 2：按照货架到达储位的时间顺序，先进后出
        /// 9：按照货架绑定物料批次的时间顺序，先进先出
        /// 10：按照货架绑定物料批次的时间顺序，先进后出
        /// </summary>
        public string positionSelStrategy { get; set; }
        /// <summary>
        /// 下一个位置信息，在任务类型中配置外部设置时需要传入，否则不需要设置。待现场地图部署、配置完成后可获取
        /// positionCode:位置编号
        /// type:对象类型定义:
        /// 00:代表 nextPositionCode 是一个位置
        /// 02:代表 nextPositionCode 是一个策略
        /// </summary>
        public object nextPositionCode { get; set; }
        /// <summary>
        /// 自定义字段.JSON 格式
        /// </summary>
        public object data { get; set; }
        public List<Data1> data1 { get; set; }
        /// <summary>
        /// 扩展类
        /// </summary>
        public Extra extra { get; set; }

        /// <summary>
        /// 存储对象种类类型(RCS4.0参数)：SITE（站点）、BIN（仓位）
        /// </summary>
        public string slotCategory { get; set; }
        /// <summary>
        /// 与slotCategory对应的编号/名称(RCS4.0参数)
        /// </summary>
        public string slotCode { get; set; }
        /// <summary>
        /// 搬运对象种类类型(RCS4.0参数)：POD（货架）、PALLET（托盘）、BOX（料箱）、MAT（物料标签）
        /// </summary>
        public string carrierCategoty { get; set; }
        /// <summary>
        /// 载具类型(RCS4.0参数)（指的是外层的货架类型比如1~7，具体指什么看RCS里配置）
        /// </summary>
        public string carrierType { get; set; }
        /// <summary>
        /// 载具编号(RCS4.0参数)
        /// </summary>
        public string carrierCode { get; set; }
        /// <summary>
        /// 解绑绑定的变更(RCS4.0参数)：BIND（绑定）、UNBIND（解绑）
        /// </summary>
        public string invoke { get; set; }
        /// <summary>
        /// 是否临时载具: 0:否 1:是
        /// </summary>
        public int temporary { get; set; }

        /// <summary>
        /// 继续任务类型
        /// 默认TASK
        /// </summary>
        public string triggerType { get; set; }
        /// <summary>
        /// 继续任务单号
        /// </summary>
        public string triggerCode { get; set; }
    }
    /// <summary>
    /// 路径点位辅助类
    /// </summary>
    public class PositionCodePath 
    {
        /// <summary>
        /// 位置编号 单个编号不超过64位 必填 实际传仓位码 仅适用于打包站
        /// </summary>
        public string positionCode { get; set; }
        /// <summary>
        /// 位置类型 00：位置编号 01：物料批次号 02：策略编号 此处默认05
        /// </summary>
        public string type { get; set; }
    }
    public class PositionCodePathNew
    {
        /// <summary>
        /// 位置顺序，0-1-2-3-4-5-6-7-8-9    
        /// </summary>
        [JsonPropertyName("seq")]
        public int seq { get; set; }
        /// <summary>
        /// 位置编号 单个编号不超过64位 必填 实际传仓位码 仅适用于打包站
        /// </summary>
        [JsonPropertyName("code")]
        public string code { get; set; }
        /// <summary>
        /// 位置数据类型 SITE:站点别名  ZONE:目标所处区域编号
        /// </summary>
        [JsonPropertyName("type")]
        public string type { get; set; }
        /// <summary>
        /// 扩展类
        /// </summary>
        public Extra extra { get; set; }
    }
    /// <summary>
    /// 设置任务优先级辅助类
    /// </summary>
    public class Priorities
    {
        /// <summary>
        /// 任务单号
        /// </summary>
        public string taskCode { get; set; }
        /// <summary>
        /// 优先级
        /// </summary>
        public string priority { get; set; }
    }
    /// <summary>
    /// 仓位禁用与启用辅助类
    /// </summary>
    public class Data1
    {
        /// <summary>
        /// 仓位编号
        /// </summary>
        public string stgBinCode;
        /// <summary>
        /// 操作类型：0.启用仓位；1.启用仓位
        /// </summary>
        public string action;
    }
    public class Extra
    {
        public AngleInfo angleInfo { get; set; }
        public List<CarrierInfo> carrierInfo { get; set; }
        public ContinueData values { get; set; }
    }
    /// <summary>
    /// 角度扩展类
    /// </summary>
    public class AngleInfo
    {
        /// <summary>
        /// 角度类型
        /// </summary>
        public string type { get; set; }
        /// <summary>
        /// 角度值
        /// </summary>
        public string code { get; set; }
    }
    /// <summary>
    /// 载具扩展类
    /// </summary>
    public class CarrierInfo
    {
        /// <summary>
        /// 载具类型
        /// </summary>
        public string carrierType { get; set; }
        /// <summary>
        /// 载具编号
        /// </summary>
        public string carrierCode { get; set; }
        /// <summary>
        /// 层号
        /// </summary>
        public string layer { get; set; }
    }

    public class ContinueData
    {
        /// <summary>
        /// 继续任务的终点
        /// </summary>
        public string materialCode { get; set; }
    }
}
