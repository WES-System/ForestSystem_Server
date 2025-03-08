using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Model
{
    /// <summary>
    /// 下一次定时的时间
    /// </summary>
    public class plantime
    {

        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]
        public int id { get; set; }
        ///// <summary>
        ///// 场景名称
        ///// </summary>
        public string name { get; set; }
        ///// <summary>
        ///// 下一次定时的时间
        ///// </summary>
        public DateTime datetime { get; set; }
    }

}