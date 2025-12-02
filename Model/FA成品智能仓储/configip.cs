using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 配置表-IP (configip)
    /// </summary>
    public class configip
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public long id { get; set; }

        /// <summary>
        /// 该IP的名称
        /// </summary>
        [SugarColumn(ColumnName = "ipname", IsNullable = true)]
        public string ipname { get; set; }

        /// <summary>
        /// IP或域名
        /// </summary>
        [SugarColumn(ColumnName = "ip", IsNullable = true)]
        public string ip { get; set; }

        /// <summary>
        /// PORT
        /// </summary>
        [SugarColumn(ColumnName = "port", IsNullable = true)]
        public int port { get; set; }

        /// <summary>
        /// 接口方法
        /// </summary>
        [SugarColumn(ColumnName = "interfacename", IsNullable = true)]
        public string interfacename { get; set; }

        /// <summary>
        /// IP详情描述
        /// </summary>
        [SugarColumn(ColumnName = "ipdetails", IsNullable = true)]
        public string ipdetails { get; set; }
    }
}
