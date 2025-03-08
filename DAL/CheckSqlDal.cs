using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace DAL
{
    /// <summary>
    /// 检查sql连接
    /// </summary>
    public class CheckSqlDal
    {
        /// <summary>
        /// 检查sql是否连接，初始化建库建表
        /// </summary>
        /// <returns></returns>
        public bool CheckConnect(string route = "")
        {
            try
            {
                DataBase.CreatetDB_Tables(route);
                return true;
            }
            catch (Exception e)
            {

                return false;
            }

        }
    }
}
