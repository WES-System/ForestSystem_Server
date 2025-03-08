using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForestSystem_Server.Entities
{
    [Serializable]
    public class InitInfoEntity
    {
        /// <summary>
        /// 所有用户信息
        /// </summary>
        public List<UserInfo> UsersInfo { get; set; }
        /// <summary>
        /// 所有区域信息
        /// </summary>
        public List<StorageAreaInfo> AreasInfo { get; set; }
        /// <summary>
        /// 所有点位信息
        /// </summary>
        public List<StorageCoordinateInfo> CoordinatesInfo { get; set; }
        /// <summary>
        /// 所有货架信息
        /// </summary>
        public List<CarrierInfo> CarriersInfo { get; set; }
        /// <summary>
        /// 所有AGV模板信息
        /// </summary>
        public List<AGVTemplateInfo> AGVTemplatInfo { get; set; }
    }
}
