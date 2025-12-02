using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 配置表-空框预警 (configemptybox)
    /// </summary>
    public class configemptybox
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public long id { get; set; }

        /// <summary>
        /// 线别
        /// </summary>
        [SugarColumn(ColumnName = "line", IsNullable = true)]
        public string line { get; set; }

        /// <summary>
        /// 空框个数
        /// </summary>
        [SugarColumn(ColumnName = "emptyboxcount", IsNullable = true)]
        public string emptyboxcount { get; set; }

        /// <summary>
        /// 空框预警的详情描述
        /// </summary>
        [SugarColumn(ColumnName = "emptyboxdetails", IsNullable = true)]
        public string emptyboxdetails { get; set; }
    }
}
