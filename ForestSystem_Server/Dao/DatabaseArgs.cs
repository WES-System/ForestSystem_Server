using FreeSql.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForestSystem_Server.Dao
{
    public class DatabaseArgs
    {
        [Column(IsIdentity = true, IsPrimary = true)]
        public int ID { get; set; }
        //乐观锁，修改失败时主动抛出异常
        [Column(IsVersion = true)]
        public int Version { get; set; }
        [Column(CanUpdate = false)]
        public DateTime createtime { get; set; } = DateTime.Now;
        public DateTime Updatetime { get; set; } = DateTime.Now;
    }
}
