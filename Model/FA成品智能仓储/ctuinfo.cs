using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// CTU信息表
    /// </summary>
    public class ctuinfo
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public long id { get; set; }

        /// <summary>
        /// CTU编号
        /// </summary>
        [SugarColumn(ColumnName = "ctu", IsNullable = true)]
        public string ctu { get; set; }

        /// <summary>
        /// CTU使用场景
        /// </summary>
        [SugarColumn(ColumnName = "scene", IsNullable = true)]
        public string scene { get; set; }

        /// <summary>
        /// CTU使用场景
        /// </summary>
        [SugarColumn(ColumnName = "line", IsNullable = true)]
        public string line { get; set; }

        /// <summary>
        /// CTU使用标记
        /// Y:在选择任务中  N:未进行任务选择
        /// </summary>
        [SugarColumn(ColumnName = "flag", IsNullable = true)]
        public string flag { get; set; }

        /// <summary>
        /// CTU是否禁用
        /// true:禁用, false:非禁用
        /// </summary>
        [SugarColumn(ColumnName = "disable", IsNullable = true)]
        public bool disable { get; set; }
    }
}
