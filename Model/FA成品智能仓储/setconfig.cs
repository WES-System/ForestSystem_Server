using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 基本配置表 (setconfig)
    /// </summary>
    public class setconfig
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public long id { get; set; }
        /// <summary>
        /// 出库区域
        /// </summary>
        [SugarColumn(ColumnName = "outarea", IsNullable = true)]
        public string outarea { get; set; }
        /// <summary>
        /// 当前区域出库立即停止 true-停止，false-启用
        /// </summary>
        [SugarColumn(ColumnName = "isallstop", IsNullable = true)]
        public bool isallstop { get; set; }

        /// <summary>
        /// 当前区域出库完成后停止 true-停止，false-启用
        /// </summary>
        [SugarColumn(ColumnName = "isautostop", IsNullable = true)]
        public bool isautostop { get; set; }
        /// <summary>
        /// 夹爪(1-单/2-双)
        /// </summary>
        [SugarColumn(ColumnName = "gripper", IsNullable = true)]
        public string gripper { get; set; }
        /// <summary>
        /// 2025.10.31 updat 下发任务方式 HTTP/SOCKET 
        /// </summary>
        [SugarColumn(ColumnName = "deliverymethod", IsNullable = true)]
        public string deliverymethod { get; set; }

    }
}
