using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    class pcbatask
    {
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]
        public int id { get; set; }
        /// <summary>
        /// 任务单号
        /// </summary>
        public string taskcode { get; set; }
        /// <summary>
        /// 起点
        /// </summary>
        public string startpoint { get; set; }
        /// <summary>
        /// 终点
        /// </summary>
        public string endpoint { get; set; }
        /// <summary>
        /// 任务创建时间
        /// </summary>
        public string starttime { get; set; }

        [SugarColumn(ColumnName = "result", Length = 55555)]
        public string result { get; set; }
    }
}
