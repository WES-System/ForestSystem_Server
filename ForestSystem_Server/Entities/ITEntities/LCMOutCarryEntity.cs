using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Entities
{
    [Serializable]
    public class LCMOutCarryEntity
    {
        /// <summary>
        /// 货架码
        /// </summary>
        public string ShelfCode { get; set; }
        /// <summary>
        /// 货架面
        /// </summary>
        public string[] ShelfDir { get; set; }
    }

}