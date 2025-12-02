using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 操作日志(sysoperationlog)
    /// </summary>
    public class sysoperationlog
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public int id { get; set; }

        /// <summary>
        /// 操作用户
        /// </summary>
        [SugarColumn(ColumnName = "operationusers", IsNullable = true)]
        public string operationusers { get; set; }

        /// <summary>
        /// 操作IP
        /// </summary>
        [SugarColumn(ColumnName = "operationip", IsNullable = true)]
        public string operationip { get; set; }

        /// <summary>
        /// 操作模块
        /// </summary>
        [SugarColumn(ColumnName = "operationmodel", IsNullable = true)]
        public string operationmodel { get; set; }

        /// <summary>
        /// 操作动作
        /// </summary>
        [SugarColumn(ColumnName = "operating", IsNullable = true)]
        public string operating { get; set; }

        /// <summary>
        /// 日志内容
        /// </summary>
        [SugarColumn(ColumnName = "operationlog", Length = 9999999, IsNullable = true)]
        public string operationlog { get; set; }

        /// <summary>
        /// 操作结果
        /// </summary>
        [SugarColumn(ColumnName = "result", IsNullable = true)]
        public string result { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [SugarColumn(ColumnName = "operatingtime", IsNullable = true)]
        public DateTime operatingtime { get; set; }
    }
}
