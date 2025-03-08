using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;

namespace Model
{
    public class Test
    {
        private long id;
        private string name;
        private string content;
        private string starttime;
        private string updatetime;

        [SugarColumn(ColumnName = "Id", IsIdentity = true,IsPrimaryKey =true)]//IsPrimaryKey主键，IsIdentity 自增
        public long Id { get => id; set => id = value; }

        [SugarColumn(ColumnName = "Name", IsNullable = true)]
        public string Name { get => name; set => name = value; }

        [SugarColumn(ColumnName = "Content", IsNullable = true)]
        public string Content { get => content; set => content = value; }

        [SugarColumn(ColumnName = "Starttime", IsNullable = true)]
        public string Starttime { get => starttime; set => starttime = value; }

        [SugarColumn(ColumnName = "Updatetime", IsNullable = true)]
        public string Updatetime { get => updatetime; set => updatetime = value; }
    }
}
