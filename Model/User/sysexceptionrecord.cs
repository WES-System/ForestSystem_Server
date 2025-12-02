using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Model
{
    /// <summary>
    /// exception异常记录表
    /// </summary>
    public class sysexceptionrecord
    {
        [SugarColumn(ColumnName = "excid", IsIdentity = true, IsPrimaryKey = true)]
        public int excid { get; set; }

        ///// <summary>
        ///// 详细信息
        ///// </summary>
        public string excmessage { get; set; }

        ///// <summary>
        ///// 堆栈跟踪
        ///// </summary>
        [SugarColumn(ColumnName = "stacktrace", Length = 555555)]   //[Column(StringLength = 555555)]
        public string stacktrace { get; set; }

        ///// <summary>
        ///// 报错时间
        ///// </summary>
        public string thentime { get; set; }
    }
}