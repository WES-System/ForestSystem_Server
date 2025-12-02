using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;
using System.Reflection;
using Package;
using System.Xml.Linq;
using System.IO;

namespace DAL
{
    public sealed class DataBase
    {
        private static readonly DataBase _instance = new DataBase();
        private DataBase() { }
        public static DataBase Instance => _instance;


        public static SqlSugarClient db;
        //public static string connectionString { get; set; } = "Host=10.60.209.51;Port=5432;Username=postgres;Password=postgres;Database=falcstest";


        //public static string connectionString { get; set; } = "Host=127.0.0.1;Port=5432;Username=postgres;Password=postgres;Database=falcstest";
        //public static string connectionString { get; set; } = "Host=127.0.0.1;Port=5432;Username=postgres;Password=PGSQL@+666;Database=" + System.Configuration.ConfigurationManager.AppSettings["database"];
        //public static string connectionString { get; set; } = "Host=10.60.209.60;Port=5432;Username=postgres;Password=PGSQL@+666;Database=" + System.Configuration.ConfigurationManager.AppSettings["database"];
        public static string connectionString { get; set; } =
            "Host="
            + System.Configuration.ConfigurationManager.AppSettings["DBIP"]
            + ";Port="
            + System.Configuration.ConfigurationManager.AppSettings["DBPORT"]
            + ";Username="
            + System.Configuration.ConfigurationManager.AppSettings["DBUSER"]
            + ";Password="
            + System.Configuration.ConfigurationManager.AppSettings["DBPWD"]
            + ";Database="
            + System.Configuration.ConfigurationManager.AppSettings["DBNAME"];

        /// <summary>
        /// 调用此方法，每次会生成一个新的数据库连接
        /// </summary>
        /// <returns></returns>
        public SqlSugarClient NewSqlSugarClient()
        {
            try
            {
                //string str = EncryptionHelper.Encrypt($"Host=127.0.0.1;Port=5432;Username=postgres;Password=postgres;Database=sqlsugarTest20240823");
                ConnectionConfig connectionConfig = new ConnectionConfig()
                {
                    ConnectionString = DataBase.connectionString,
                    DbType = SqlSugar.DbType.PostgreSQL,
                    IsAutoCloseConnection = true,
                    LanguageType = LanguageType.Chinese,
                };

                return new SqlSugarClient(connectionConfig);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// 初始化建库建表
        /// </summary>
        /// <returns></returns>
        public static bool CreatetDB_Tables(string route = "")
        {
            try
            {
                string fullPath = "";
                if (string.IsNullOrEmpty(route)) fullPath = Path.Combine(AppContext.BaseDirectory + "bin", "Model.dll");
                else fullPath = route;
                db.DbMaintenance.CreateDatabase();              //创建数据库
                // db.CodeFirst.SplitTables().InitTables(Type); //创建单张表
                Assembly assembly = Assembly.LoadFrom(fullPath);

                List<Type> typelist = assembly.GetTypes().Where(o => o.Namespace == "Model").ToList();
                typelist.Remove(typeof(Model.AGVInfo1));
                typelist.Remove(typeof(Model.AGVRequestEntity));
                typelist.Remove(typeof(Model.AGVResEntity));
                typelist.Remove(typeof(Model.MapInfo));
                typelist.Remove(typeof(Model.PodBerthAndMatInfo));
                typelist.Remove(typeof(Model.TaskInfo));
                typelist.Remove(typeof(Model.Test));
                typelist.Remove(typeof(Model.AgvWz1Info));
                typelist.Remove(typeof(Model.PositionCodePath));
                typelist.Remove(typeof(Model.PositionCodePathNew));
                typelist.Remove(typeof(Model.Priorities));
                typelist.Remove(typeof(Model.Data1));
                typelist.Remove(typeof(Model.MapPointInfo));
                typelist.Remove(typeof(Model.PBAMInfo));
                typelist.Remove(typeof(Model.taskWzInfo));
                db.CodeFirst.InitTables(typelist.ToArray());    //创建所有表
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public async static Task<int> InsertDB(object data)
        {
            //var dbNew = db.CopyNew();
            using (var dbNew = DataBase.Instance.NewSqlSugarClient())
            {
                try
                {
                    dbNew.BeginTran();
                    int i = await dbNew.InsertableByObject(data).ExecuteCommandAsync();
                    //var i = await dbNew.InsertableByObject(data).ExecuteReturnIdentityAsync();
                    dbNew.CommitTran();
                    return i;
                }
                catch (Exception e)
                {
                    dbNew.RollbackTran();
                    throw;
                }
            }

        }

        /// <summary>
        /// 指定表插入
        /// </summary>
        /// <param name="data">将要插入的数据</param>
        /// <param name="tableName">指定插入的表</param>
        public async static Task<int> InsertDB(Dictionary<string, object> data, string tableName)
        {
            //string tableName1 = data.GetType().Name;
            using (var dbNew = DataBase.Instance.NewSqlSugarClient())
            {
                try
                {
                    dbNew.BeginTran();
                    int i = await dbNew.Insertable(data).AS($"{tableName}").ExecuteCommandAsync();
                    dbNew.CommitTran();
                    return i;
                }
                catch (Exception e)
                {
                    db.RollbackTran();
                    throw;
                }
            }
        }

        /// <summary>
        /// 根据主键删除 data里面需要包含主键
        /// </summary>
        /// <param name="data">将要删除的数据</param>
        public static int DeleteDB(object data)
        {
            using (var dbNew = DataBase.Instance.NewSqlSugarClient())
            {
                try
                {
                    dbNew.BeginTran();
                    int i = dbNew.DeleteableByObject(data).ExecuteCommand();
                    dbNew.CommitTran();
                    return i;
                }
                catch (Exception e)
                {
                    db.RollbackTran();
                    throw;
                }
            }
        }

        /// <summary>
        /// 根据指定字段和值删除（含表名称）
        /// </summary>
        /// <param name="tableName">指定表名称</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定值</param>
        public static int DeleteDB(string tableName, string key, object val)
        {
            using (var dbNew = DataBase.Instance.NewSqlSugarClient())
            {
                try
                {
                    dbNew.BeginTran();
                    int i = dbNew.Deleteable<object>().AS($"{tableName}").Where($"\"{key}\"='{val}'").ExecuteCommand();
                    dbNew.CommitTran();
                    return i;
                }
                catch (Exception e)
                {
                    db.RollbackTran();
                    throw;
                }
            }
        }

        /// <summary>
        /// 根据主键修改 data里面需要包含主键
        /// </summary>
        /// <param name="data">将要修改的数据</param>
        public static int UpdataDB(object data)
        {
            using (var dbNew = DataBase.Instance.NewSqlSugarClient())
            {
                try
                {
                    dbNew.BeginTran();
                    int i = dbNew.UpdateableByObject(data).ExecuteCommand();
                    dbNew.CommitTran();
                    return i;
                }
                catch (Exception e)
                {
                    db.RollbackTran();
                    throw;
                }
            }
        }

        /// <summary>
        /// 根据指定字段和值修改（含表名称）
        /// </summary>
        /// <param name="data">将要修改的数据</param>
        /// <param name="tableName">指定表名称</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定值</param>
        public static int UpdataDB(Dictionary<string, object> data, string tableName, string key, object val)
        {
            using (var dbNew = DataBase.Instance.NewSqlSugarClient())
            {
                try
                {
                    dbNew.BeginTran();
                    int i = dbNew.Updateable(data).AS($"{tableName}").Where($"\"{key}\"='{val}'").ExecuteCommand();
                    dbNew.CommitTran();
                    return i;
                }
                catch (Exception e)
                {
                    db.RollbackTran();
                    throw;
                }
            }
        }


        /// <summary>
        /// 无实体查询
        /// </summary>
        /// <param name="tableName">指定表名称</param>
        /// <returns></returns>
        public static DataTable Query(string tableName)
        {
            using (var dbNew = DataBase.Instance.NewSqlSugarClient())
            {
                try
                {
                    var data = db.Queryable<object>() // Object 表名实体类未知，无实体类
                                .AS(tableName) // 指定要查询的表名
                                .ToDataTable(); // DataTable类型接收
                    return data;
                }
                catch (Exception e)
                {
                    throw;
                }
            }
        }

        //有实体查询，直接在外部DAL里调用
        //new DataBase().db.Queryable<Equipment>().ToList();//有实体查询
    }
}
