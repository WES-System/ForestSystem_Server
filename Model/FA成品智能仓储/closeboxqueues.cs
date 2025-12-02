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
    public class closeboxqueues
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public long id { get; set; }

        /// <summary>
        /// 需要close的box
        /// </summary>
        [SugarColumn(ColumnName = "box", IsNullable = true)]
        public string box { get; set; }

        /// <summary>
        /// 2025.11.3 updat 场景区分
        /// AutoPacking1./AutoPacking2./ManualPackingAndTicket./NewCtuTask_Tally./NewCtuTask_In.
        /// </summary>
        [SugarColumn(ColumnName = "cfd", IsNullable = true)]
        public string cfd { get; set; }
        /// <summary>
        /// 线别
        /// DA11./DA51...
        /// </summary>
        [SugarColumn(ColumnName = "line", IsNullable = true)]
        public string line { get; set; }

        /// <summary>
        /// 标记(被标记的，不参与运算，运算完成结束标记)
        /// Y/N
        /// </summary>
        [SugarColumn(ColumnName = "flag", IsNullable = true)]

        public string flag { get; set; }
        /// <summary>
        /// 2025.11.3 updat 优先级 越大越优先
        /// </summary>
        [SugarColumn(ColumnName = "priority", IsNullable = true)]
        public int priority { get; set; }
    }
}
