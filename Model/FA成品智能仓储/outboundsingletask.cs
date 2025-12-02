using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 手动出库卡任务判定(outboundsingletask)
    /// 表构建目的: 单任务发给手动出库区上位机，确保上位机一个任务执行完了再执行下一个任务
    /// </summary>
    public class outboundsingletask
    {
        /// <summary>
        /// id
        /// </summary>
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]//IsPrimaryKey主键，IsIdentity 自增
        public long id { get; set; }

        /// <summary>
        /// it任务单号
        /// </summary>
        [SugarColumn(ColumnName = "ittaskcode", IsNullable = true)]
        public string ittaskcode { get; set; }

        /// <summary>
        /// 出库载具编号集合
        /// </summary>
        [SugarColumn(ColumnName = "carriercodes", IsNullable = true)]
        public string carriercodes { get; set; }

        /// <summary>
        /// 要出库的usn集合
        /// </summary>
        [SugarColumn(ColumnName = "tlist", Length = 9999999, IsNullable = true)]
        public string tlist { get; set; }

        /// <summary>
        /// 发给上位机的usn集合
        /// </summary>
        [SugarColumn(ColumnName = "sendarms", Length = 9999999, IsNullable = true)]
        public string sendarms { get; set; }

        /// <summary>
        /// 剩余未出机台数
        /// </summary>
        [SugarColumn(ColumnName = "count", IsNullable = true)]
        public int count { get; set; }

        /// <summary>
        /// usn出库记录
        /// </summary>
        [SugarColumn(ColumnName = "tlistlog", Length = 9999999, IsNullable = true)]
        public string tlistlog { get; set; }

        /// <summary>
        /// 任务执行区域(默认为空)
        /// </summary>
        [SugarColumn(ColumnName = "executionarea", IsNullable = true)]
        public string executionarea { get; set; }
    }
}
