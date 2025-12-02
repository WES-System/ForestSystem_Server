using DAL;
using Model;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class CheckSqlBll
    {
        CheckSqlDal dal = new CheckSqlDal();
        public bool CheckConnect()
        {
            return dal.CheckConnect();
        }

        public bool CreatetDB_Tables(string route = "")
        {
            //string connectionString = "Host=127.0.0.1;Port=5432;Username=postgres;Password=postgres;Database=foresttest1";
            try
            {
                ConnectionConfig connectionConfig = new ConnectionConfig()
                {
                    ConnectionString = DataBase.connectionString,
                    DbType = SqlSugar.DbType.PostgreSQL,
                    IsAutoCloseConnection = true,
                    LanguageType = LanguageType.Chinese,
                    InitKeyType = InitKeyType.Attribute,
                };
                DataBase.db = new SqlSugarClient(connectionConfig);
            }
            catch (Exception ex)
            {
                return false;
            }

            return dal.CheckConnect(route);
        }

    }
}
