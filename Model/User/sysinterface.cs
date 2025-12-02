using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 接口访问记录表
    /// </summary>
    public class sysinterface
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public int id { get; set; }

        /// <summary>
        /// 操作IP
        /// </summary>
        [SugarColumn(ColumnName = "operationip", IsNullable = true)]
        public string operationip { get; set; }

        /// <summary>
        /// 调用方
        /// </summary>
        [SugarColumn(ColumnName = "caller", IsNullable = true)]
        public string caller { get; set; }

        /// <summary>
        /// 提供方
        /// </summary>
        [SugarColumn(ColumnName = "provider", IsNullable = true)]
        public string provider { get; set; }

        /// <summary>
        /// 接口方法
        /// </summary>
        [SugarColumn(ColumnName = "interfacename", IsNullable = true)]
        public string interfacename { get; set; }

        /// <summary>
        /// 方法参数
        /// </summary>
        [SugarColumn(ColumnName = "methodparameters", Length = 9999999, IsNullable = true)]
        public string methodparameters { get; set; }

        /// <summary>
        /// 响应内容
        /// </summary>
        [SugarColumn(ColumnName = "responsecontent", Length = 9999999, IsNullable = true)]
        public string responsecontent { get; set; }

        /// <summary>
        /// 操作结果
        /// </summary>
        [SugarColumn(ColumnName = "result", IsNullable = true)]
        public string result { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        [SugarColumn(ColumnName = "starttime", IsNullable = true)]
        public DateTime starttime { get; set; }

        /// <summary>
        /// 耗时(ms)
        /// </summary>
        [SugarColumn(ColumnName = "timeconsuming", IsNullable = true)]
        public string timeconsuming { get; set; }

    }
}
