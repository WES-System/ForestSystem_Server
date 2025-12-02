using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// close料框的任务存储队列，满5进行close判定 (closeboxqueues)
    /// </summary>
    public class ctutransporttarget
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public long id { get; set; }

        /// <summary>
        /// close的box
        /// </summary>
        [SugarColumn(ColumnName = "box", IsNullable = true)]
        public string box { get; set; }

        /// <summary>
        /// 线别
        /// DA1/DA5
        /// </summary>
        [SugarColumn(ColumnName = "line", IsNullable = true)]
        public string line { get; set; }

        /// <summary>
        /// 任务类型
        /// </summary>
        [SugarColumn(ColumnName = "ittasktype", IsNullable = true)]
        public string ittasktype { get; set; }

        /// <summary>
        /// 起点
        /// </summary>
        [SugarColumn(ColumnName = "startpoint", IsNullable = true)]
        public string startpoint { get; set; }

        /// <summary>
        /// 终点
        /// </summary>
        [SugarColumn(ColumnName = "endpoint", IsNullable = true)]
        public string endpoint { get; set; }

        /// <summary>
        /// 是否可用（经过判定后即为不可用，且永不恢复标记）
        /// Y/N
        /// </summary>
        [SugarColumn(ColumnName = "isok", IsNullable = true)]
        public string isok { get; set; }
    }
}
