using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 配置表-超时 (configtimeout)
    /// </summary>
    public class configtimeout
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public long id { get; set; }

        /// <summary>
        /// 超时项名称
        /// </summary>
        [SugarColumn(ColumnName = "timeoutname", IsNullable = true)]
        public string timeoutname { get; set; }

        /// <summary>
        /// 超时分钟数
        /// </summary>
        [SugarColumn(ColumnName = "timeout", IsNullable = true)]
        public string timeoutminute { get; set; }

        /// <summary>
        /// 超时项的详情描述
        /// </summary>
        [SugarColumn(ColumnName = "timeoutdetails", IsNullable = true)]
        public string timeoutdetails { get; set; }
    }
}
