using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class rcstoforestdata
    {
        [SugarColumn(ColumnName = "id", IsIdentity = true, IsPrimaryKey = true)]
        public int id { get => id; set => id = value; }
        [SugarColumn(Length =555555)]
        public string data { get; set; }
        public string resultcode { get; set; }
        public string msg { get; set; }

    }
}
