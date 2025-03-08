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
    /// AGV记录表
    /// </summary>
    public class AGVRecordInfo
    {
        [Column(IsIdentity = true, IsPrimary = true)]
        public int ID { get; set; }
        /// <summary>
        /// AGV编码
        /// </summary>
        public string AGVCode { get; set; }
        /// <summary>
        /// 查询时的任务状态
        /// </summary>
        public string ExecuteState { get; set; }

    }
}
