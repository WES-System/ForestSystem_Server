using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// USN储位分配记录表（usnallocationrecord）
    /// </summary>
    public class usnallocationrecord
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public long id { get; set; }

        /// <summary>
        /// 机台序列号(Unit Serial Number)
        /// </summary>
        [SugarColumn(ColumnName = "usn", IsNullable = true)]
        public string usn { get; set; }

        /// <summary>
        /// 分配的坐标-Rack
        /// </summary>
        [SugarColumn(ColumnName = "coordinaterack", IsNullable = true)]
        public string coordinaterack { get; set; }

        /// <summary>
        /// 分配的坐标-RackCell
        /// </summary>
        [SugarColumn(ColumnName = "coordinaterackcell", IsNullable = true)]
        public string coordinaterackcell { get; set; }

        /// <summary>
        /// 分配的坐标-Box
        /// </summary>
        [SugarColumn(ColumnName = "coordinatebox", IsNullable = true)]
        public string coordinatebox { get; set; }

        /// <summary>
        /// 分配的坐标-BoxCell
        /// </summary>
        [SugarColumn(ColumnName = "coordinateboxcell", IsNullable = true)]
        public string coordinateboxcell { get; set; }

        /// <summary>
        /// 外箱结果
        /// </summary>
        [SugarColumn(ColumnName = "wxres", IsNullable = true)]
        public string wxres { get; set; }

        /// <summary>
        /// 流程是否过EC站
        /// </summary>
        [SugarColumn(ColumnName = "isec", IsNullable = true)]
        public string isec { get; set; }

        /// <summary>
        /// 当前USN状态
        /// 1经过PP站(不分配料框)
        /// 2经过EC站
        /// 3取机台完成(分配料框)
        /// 4放机台完成(机台到位信号)
        /// </summary>
        [SugarColumn(ColumnName = "status", IsNullable = true)]
        public string status { get; set; }

        /// <summary>
        /// 异常状态
        /// 重复过站，重复过站……
        /// </summary>
        [SugarColumn(ColumnName = "error", IsNullable = true)]
        public string error { get; set; }
        /// <summary>
        /// 外箱是否启用
        /// Y/N
        /// 数据来源于上位机通过AllocateBox接口反馈
        /// </summary>
        [SugarColumn(ColumnName = "wxisenable", IsNullable = true)]
        public string wxisenable { get; set; }
    }
}
