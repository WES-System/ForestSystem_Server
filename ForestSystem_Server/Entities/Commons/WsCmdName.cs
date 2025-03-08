namespace ForestSystem_Server.Entities
{
    public class WsCmdName
    {
        public const string WsCmdHeartbeat = "heartbeat";
        /// <summary>
        /// 功能端初始化
        /// </summary>
        public const string WsCmdInitConnect = "initConnect";
        /// <summary>
        /// 功能端初始化
        /// </summary>
        public const string WsCmdDisConnect = "disConnect";
        /// <summary>
        /// 刷新界面信息
        /// </summary>
        public const string WsCmdFlushForm = "flushForm";
        /// <summary>
        /// 刷新界面信息应答
        /// </summary>
        public const string WsCmdFlushFormRes = "flushForm_res";
        /// <summary>
        /// 服务器返回所有用户信息
        /// </summary>
        public const string WsCmdUsersInfoRes = "usersInfo_res";
        /// <summary>
        /// 注册 增加用户
        /// </summary>
        public const string WsCmdAddUser = "addUser";
        /// <summary>
        /// 删除用户信息
        /// </summary>
        public const string WsCmdDelUser = "delUser";
        /// <summary>
        /// 修改用户信息
        /// </summary>
        public const string WsCmdChangeUser = "changeUser";

        /// <summary>
        /// 查询区域信息
        /// </summary>
        public const string WsCmdSelectArea = "selectArea";
        /// <summary>
        /// 增加区域信息
        /// </summary>
        public const string WsCmdAddArea = "addArea";
        /// <summary>
        /// 删除区域信息
        /// </summary>
        public const string WsCmdDelArea = "delArea";
        /// <summary>
        /// 修改区域信息
        /// </summary>
        public const string WsCmdChangeArea = "changeArea";

        /// <summary>
        /// 查询坐标点位信息
        /// </summary>
        public const string WsCmdSelectCoordinate = "selectCoordinate";
        /// <summary>
        /// 增加坐标点位信息
        /// </summary>
        public const string WsCmdAddCoordinate = "addCoordinate";
        /// <summary>
        /// 删除坐标点位信息
        /// </summary>
        public const string WsCmdDelCoordinate = "delCoordinate";
        /// <summary>
        /// 修改坐标点位信息
        /// </summary>
        public const string WsCmdChangeCoordinate = "changeCoordinate";

        /// <summary>
        /// 查询台车货架信息
        /// </summary>
        public const string WsCmdSelectCarrier = "selectCarrier";
        /// <summary>
        /// 增加台车货架信息
        /// </summary>
        public const string WsCmdAddCarrier = "addCarrier";
        /// <summary>
        /// 删除台车货架信息
        /// </summary>
        public const string WsCmdDelCarrier = "delCarrier";
        /// <summary>
        /// 修改台车货架信息
        /// </summary>
        public const string WsCmdChangeCarrier = "changeCarrier";

        /// <summary>
        /// 查询AGV模板信息
        /// </summary>
        public const string WsCmdSelectAGVTemplate = "selectAGVTemplate";
        /// <summary>
        /// 增加AGV模板信息
        /// </summary>
        public const string WsCmdAddAGVTemplate = "addAGVTemplate";
        /// <summary>
        /// 删除AGV模板信息
        /// </summary>
        public const string WsCmdDelAGVTemplate = "delAGVTemplate";
        /// <summary>
        /// 修改AGV模板信息
        /// </summary>
        public const string WsCmdChangeAGVTemplate = "changeAGVTemplate";



        /// <summary>
        /// 手动叫车呼叫
        /// </summary>
        public const string WsCmdCarCalling = "car_calling";
        /// <summary>
        /// 手动叫车呼叫应答
        /// </summary>
        public const string WsCmdCarCallingRes = "car_calling_res";
        /// <summary>
        /// 手动停止
        /// </summary>
        public const string WsCmdCarStop = "car_stop";
        /// <summary>
        /// 手动停止
        /// </summary>
        public const string WsCmdCarStopRes = "car_stop_res";
    }
}
