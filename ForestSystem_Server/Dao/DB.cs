using ForestSystem_Server.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForestSystem_Server.Dao
{
    public class DB
    {
        public static DB Instance = new DB();
        public static string connectionString = null;
        //static string conn = QueryDatabase(connectionString, "ForestServerSQL");AGVMonitoring
        public static IFreeSql fsql = null;
        public void InitSQL(string _Host = "127.0.0.1",
            string _Port = "5432",
            string _Username = "postgres",
            string _Password = "postgres",
            string _Database = "ForestSystem",
            bool _Pooling = true,
            uint _Minimum_Pool_Size = 3)
        {
            connectionString = $"Host={_Host};Port={_Port};Username={_Username};Password={_Password};Database={_Database};Pooling={_Pooling};Minimum Pool Size={_Minimum_Pool_Size}";
            fsql = new FreeSql.FreeSqlBuilder()
                .UseConnectionString(FreeSql.DataType.PostgreSQL, connectionString)
                .UseAutoSyncStructure(true) //自动同步实体结构到数据库
                .Build(); //请务必定义成 Singleton 单例模式
        }
        /// <summary>
        /// 查询PG里是否有指定的数据库
        /// </summary>
        /// <param name="connectionString">连接信息</param>
        /// <param name="database">指定数据库</param>
        /// <returns></returns>
        public static string QueryDatabase(string connectionString, string database)
        {
            using (Npgsql.NpgsqlConnection connection = new Npgsql.NpgsqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = $"SELECT datname FROM pg_catalog.pg_database WHERE datname = '{database}'";
                    using (Npgsql.NpgsqlCommand command = new Npgsql.NpgsqlCommand(query, connection))
                    {
                        object result = command.ExecuteScalar();
                        if (result == null)
                        {
                            string sql = $"CREATE DATABASE {database}";
                            using (Npgsql.NpgsqlCommand cmd = new Npgsql.NpgsqlCommand(sql, connection))
                            {
                                cmd.ExecuteNonQuery();
                            }
                        }
                        connectionString = connectionString + $"; Database={database};";
                    }
                    return connectionString;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("连接失败：" + ex.Message);
                }
            }
            return connectionString;
        }

        /// <summary>
        /// 插入数据
        /// </summary>
        /// <param name="t">要插入的对象的类型</param>
        /// <param name="obj">要插入的对象</param>
        /// <returns></returns>
        public string Insert(Type t, Object obj)
        {
            var repo = fsql.GetRepository<object>();
            repo.AsType(t); //动态类型
            repo.Insert(obj);

            return $"{obj}插入成功_" + DateTime.Now.ToString();
        }
        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="t">需要删除的对象的类型</param>
        /// <param name="obj">需要删除的对象</param>
        /// <returns></returns>
        public string Delete(Type t, Object obj)
        {
            var repo = fsql.GetRepository<object>();
            repo.AsType(t); //动态类型
            repo.Delete(obj);
            return "删除成功";
        }
        /// <summary>
        /// 修改数据
        /// </summary>
        /// <param name="obj">修改的对象</param>
        /// <param name="t"></param>
        /// <returns></returns>
        public string Update(Type t, Object obj)
        {
            var repo = fsql.GetRepository<object>();
            repo.AsType(t); //动态类型
            repo.Update(obj);
            return "修改成功";
        }

        #region 查询

        /// <summary>
        /// 用户表查询
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        public List<UserInfo> UserSelect(UserInfo info)
        {
            List<UserInfo> Infos = new List<UserInfo>();

            string sql = @"select * from ""UserInfo""";
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""   = " + "'" + info.ScenarioCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.Department))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Department""   = " + "'" + info.Department + "' ";
            }
            if (!string.IsNullOrEmpty(info.Name))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Name""  = " + "'" + info.Name + "' ";
            }
            if (!string.IsNullOrEmpty(info.Role))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Role""  = " + "'" + info.Role + "' ";
            }
            Infos = fsql.Select<UserInfo>()
                .WithSql(sql)
                .ToList();
            return Infos;
        }
        /// <summary>
        /// 库别厂别
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        public List<WarehouseInfo> WarehouseSelect(WarehouseInfo info, int page = 1, int limit = 10000)
        {
            List<WarehouseInfo> Infos = new List<WarehouseInfo>();

            string sql = @"select * from ""WarehouseInfo""";
            if (info.ID != 0)
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ID""  = " + "'" + info.ID + "' ";
            }
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""   = " + "'" + info.ScenarioCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.WarehouseCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""WarehouseCode""   = " + "'" + info.WarehouseCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.Plant))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Plant""  = " + "'" + info.Plant + "' ";
            }
            Infos = fsql.Select<WarehouseInfo>()
                .WithSql(sql)
                .Page(page, limit)
                .ToList();
            if (Infos.Count <= 0)
            { return null; }
            return Infos;
        }
        public long WarehouseSelectCount(WarehouseInfo info)
        {
            List<WarehouseInfo> Infos = new List<WarehouseInfo>();

            string sql = @"select * from ""WarehouseInfo""";
            if (info.ID != 0)
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ID""  = " + "'" + info.ID + "' ";
            }
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""   = " + "'" + info.ScenarioCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.WarehouseCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""WarehouseCode""   = " + "'" + info.WarehouseCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.Plant))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Plant""  = " + "'" + info.Plant + "' ";
            }
            long count = fsql.Select<WarehouseInfo>()
                .WithSql(sql)
                .Count();
            return count;
        }
        /// <summary>
        /// 区域表查询
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        public List<StorageAreaInfo> StorageAreaSelect(StorageAreaInfo info, int page = 1, int limit = 10000)
        {
            List<StorageAreaInfo> Infos = new List<StorageAreaInfo>();

            string sql = @"select * from ""StorageAreaInfo""";
            if (!string.IsNullOrEmpty(info.StorageCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""StorageCode""   = " + "'" + info.StorageCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""  = " + "'" + info.ScenarioCode + "' ";
            }
            Infos = fsql.Select<StorageAreaInfo>()
                .WithSql(sql)
                .Page(page, limit)
                .ToList();
            if (Infos.Count <= 0)
            { return null; }
            return Infos;
        }
        public long StorageAreaSelectCount(StorageAreaInfo info)
        {
            string sql = @"select * from ""StorageAreaInfo""";
            if (!string.IsNullOrEmpty(info.StorageCode))
            {
                sql += (sql.Contains("where") ? "and" : "where"); sql += @" ""StorageCode""   = " + "'" + info.StorageCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where"); sql += @" ""ScenarioCode""  = " + "'" + info.ScenarioCode + "' ";
            }
            long count = fsql.Select<StorageAreaInfo>()
                .WithSql(sql)
                .Count();
            return count;
        }
        /// <summary>
        /// 点位信息表查询
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        public List<StorageCoordinateInfo> StorageLocationSelect(StorageCoordinateInfo info, int page = 1, int limit = 10000)
        {
            List<StorageCoordinateInfo> Infos = new List<StorageCoordinateInfo>();

            string sql = @"select * from ""StorageCoordinateInfo""";
            if (info.ID != 0)
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ID""  = " + "'" + info.ID + "' ";
            }
            if (!string.IsNullOrEmpty(info.LocationCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""LocationCode""   = " + "'" + info.LocationCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""    = " + "'" + info.ScenarioCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.StorageCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""StorageCode""   = " + "'" + info.StorageCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.Plant))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Plant""   = " + "'" + info.Plant + "' ";
            }
            if (!string.IsNullOrEmpty(info.Line))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Line""    = " + "'" + info.Line + "' ";
            }
            if (!string.IsNullOrEmpty(info.ShelfBind))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ShelfBind""    = " + "'" + info.ShelfBind + "' ";
            }
            if (info.State != 0)
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""State""  = " + "'" + info.State + "' ";
            }
            if (info.IsAutoSup)
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""IsAutoSup""  = " + "'" + info.IsAutoSup + "' ";
            }
            Infos = fsql.Select<StorageCoordinateInfo>()
                .WithSql(sql)
                .Page(page, limit)
                .ToList();
            if (Infos.Count <= 0)
            { return null; }
            return Infos;
        }
        public long StorageLocationSelectCount(StorageCoordinateInfo info)
        {
            List<StorageCoordinateInfo> Infos = new List<StorageCoordinateInfo>();

            string sql = @"select * from ""StorageCoordinateInfo""";
            if (info.ID != 0)
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ID""  = " + "'" + info.ID + "' ";
            }
            if (!string.IsNullOrEmpty(info.LocationCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""LocationCode""   = " + "'" + info.LocationCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""    = " + "'" + info.ScenarioCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.StorageCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""StorageCode""   = " + "'" + info.StorageCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.Plant))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Plant""   = " + "'" + info.Plant + "' ";
            }
            if (!string.IsNullOrEmpty(info.Line))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Line""    = " + "'" + info.Line + "' ";
            }
            if (info.State != 0)
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""State""  = " + "'" + info.State + "' ";
            }
            long count = fsql.Select<StorageAreaInfo>()
                .WithSql(sql)
                .Count();
            return count;
        }
        /// <summary>
        /// 工作台信息表查询
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        public List<WorkStationInfo> WorkStationSelect(WorkStationInfo info,bool isUseAutoSup = false, int page = 1, int limit = 10000)
        {
            List<WorkStationInfo> Infos = new List<WorkStationInfo>();

            string sql = @"select * from ""WorkStationInfo""";
            if (info.ID != 0)
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ID""  = " + "'" + info.ID + "' ";
            }
            if (!string.IsNullOrEmpty(info.WorkStationCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""WorkStationCode""  = " + "'" + info.WorkStationCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.WorkStationName))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""WorkStationName""   = " + "'" + info.WorkStationName + "' ";
            }
            if (!string.IsNullOrEmpty(info.WorkStationType))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""WorkStationType""  = " + "'" + info.WorkStationType + "' ";
            }
            if (!string.IsNullOrEmpty(info.MainPointCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""MainPointCode""  = " + "'" + info.MainPointCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.AwaitPointCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""AwaitPointCode""  = " + "'" + info.AwaitPointCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.WorkStationIP))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""WorkStationIP""  = " + "'" + info.WorkStationIP + "' ";
            }
            if (!string.IsNullOrEmpty(info.Direction))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Direction""  = " + "'" + info.Direction + "' ";
            }
            if (isUseAutoSup)
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""IsAutoSup""  = " + "'" + info.IsAutoSup + "' ";
            }

            if (info.MaxQueue > 0)
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""MaxQueue""  = " + "'" + info.MaxQueue + "' ";
            }
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""  = " + "'" + info.ScenarioCode + "' ";
            }
            Infos = fsql.Select<WorkStationInfo>()
                .WithSql(sql)
                .Page(page, limit)
                .ToList();
            if (Infos.Count <= 0)
            { return null; }
            return Infos;
        }
        public long WorkStationSelectCount(WorkStationInfo info)
        {
            List<WorkStationInfo> Infos = new List<WorkStationInfo>();

            string sql = @"select * from ""WorkStationInfo""";
            if (info.ID != 0)
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ID""  = " + "'" + info.ID + "' ";
            }
            if (!string.IsNullOrEmpty(info.WorkStationCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""WorkStationCode""  = " + "'" + info.WorkStationCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.WorkStationName))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""WorkStationName""   = " + "'" + info.WorkStationName + "' ";
            }
            if (!string.IsNullOrEmpty(info.WorkStationType))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""WorkStationType""  = " + "'" + info.WorkStationType + "' ";
            }
            if (!string.IsNullOrEmpty(info.WorkStationIP))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""WorkStationIP""  = " + "'" + info.WorkStationIP + "' ";
            }
            if (!string.IsNullOrEmpty(info.Direction))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Direction""  = " + "'" + info.Direction + "' ";
            }
            if (!string.IsNullOrEmpty(info.Direction))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Direction""  = " + "'" + info.Direction + "' ";
            }
            if (!string.IsNullOrEmpty(info.MainPointCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""MainPointCode""  = " + "'" + info.MainPointCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.AwaitPointCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""AwaitPointCode""  = " + "'" + info.AwaitPointCode + "' ";
            }
            if (info.MaxQueue > 0)
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""MaxQueue""  = " + "'" + info.MaxQueue + "' ";
            }
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""  = " + "'" + info.ScenarioCode + "' ";
            }
            long count = fsql.Select<WorkStationInfo>()
                .WithSql(sql)
                .Count();
            return count;
        }
        /// <summary>
        /// 台车货架表查询
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        public List<CarrierInfo> CarrierInfoSelect(CarrierInfo info, bool isuseEmpty = false, int page = 1, int limit = 10000)
        {
            List<CarrierInfo> Infos = new List<CarrierInfo>();

            string sql = @"select * from ""CarrierInfo""";
            if (!string.IsNullOrEmpty(info.CarrierCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""CarrierCode""  = " + "'" + info.CarrierCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""  = " + "'" + info.ScenarioCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.StorageCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""StorageCode""  = " + "'" + info.StorageCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.Plant))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Plant""  = " + "'" + info.Plant + "' ";
            }
            if (!string.IsNullOrEmpty(info.MapPointCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""MapPointCode""  = " + "'" + info.MapPointCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.LocationCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""LocationCode""  = " + "'" + info.LocationCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.CarrierType))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""CarrierType""  = " + "'" + info.CarrierType + "' ";
            }
            if (info.CarrierState != 0)
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""CarrierState""  = " + "'" + info.CarrierState + "' ";
            }
            if (isuseEmpty)
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Empty""  = " + "'" + info.Empty + "' ";
            }
            Infos = fsql.Select<CarrierInfo>()
                .WithSql(sql)
                .Page(page, limit)
                .ToList();
            if (Infos.Count <= 0)
            { return null; }
            return Infos;
        }
        public long CarrierInfoSelectCount(CarrierInfo info, bool useEmpty = false)
        {
            List<CarrierInfo> Infos = new List<CarrierInfo>();

            string sql = @"select * from ""CarrierInfo""";
            if (!string.IsNullOrEmpty(info.CarrierCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""CarrierCode""  = " + "'" + info.CarrierCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""  = " + "'" + info.ScenarioCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.StorageCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""StorageCode""  = " + "'" + info.StorageCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.Plant))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Plant""  = " + "'" + info.Plant + "' ";
            }
            if (!string.IsNullOrEmpty(info.MapPointCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""MapPointCode""  = " + "'" + info.MapPointCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.LocationCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""LocationCode""  = " + "'" + info.LocationCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.CarrierType))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""CarrierType""  = " + "'" + info.CarrierType + "' ";
            }
            if (info.CarrierState != 0)
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""CarrierState""  = " + "'" + info.CarrierState + "' ";
            }
            if (useEmpty)
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Empty""  = " + "'" + info.Empty + "' ";
            }
            long count = fsql.Select<CarrierInfo>()
                .WithSql(sql)
                .Count();
            return count;
        }
        /// <summary>
        /// 储位信息表查询
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        public List<StorageBin> StorageBinSelect(StorageBin info, int page = 1, int limit = 10000)
        {
            List<StorageBin> Infos = new List<StorageBin>();

            string sql = @"select * from ""StorageLocation""";
            if (info.ID != 0)
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ID""  = " + "'" + info.ID + "' ";
            }
            if (!string.IsNullOrEmpty(info.Bin))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Bin""  = " + "'" + info.Bin + "' ";
            }
            if (!string.IsNullOrEmpty(info.CarrierCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""CarrierCode""  = " + "'" + info.CarrierCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.StorageCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""StorageCode""  = " + "'" + info.StorageCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.SN))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""SN""  = " + "'" + info.SN + "' ";
            }
            Infos = fsql.Select<StorageBin>()
                .WithSql(sql)
                .Page(page, limit)
                .ToList();
            if (Infos.Count <= 0)
            { return null; }
            return Infos;
        }
        public long StorageLocationSelectCount(StorageBin info)
        {
            List<StorageBin> Infos = new List<StorageBin>();

            string sql = @"select * from ""StorageLocation""";
            if (info.ID != 0)
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ID""  = " + "'" + info.ID + "' ";
            }
            if (!string.IsNullOrEmpty(info.Bin))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Bin""  = " + "'" + info.Bin + "' ";
            }
            if (!string.IsNullOrEmpty(info.CarrierCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""CarrierCode""  = " + "'" + info.CarrierCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.StorageCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""StorageCode""  = " + "'" + info.StorageCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.SN))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""SN""  = " + "'" + info.SN + "' ";
            }
            long count = fsql.Select<StorageBin>()
                .WithSql(sql)
                .Count();
            return count;
        }
        /// <summary>
        /// AGV任务表查询
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        public List<AGVOrderInfo> AGVOrderInfoSelect(AGVOrderInfo info, int page = 1, int limit = 10000)
        {
            List<AGVOrderInfo> Infos = new List<AGVOrderInfo>();
            string sql = @"select * from ""AGVOrderInfo""";
            if (!string.IsNullOrEmpty(info.TaskCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""TaskCode""   = " + "'" + info.TaskCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""  = " + "'" + info.ScenarioCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.JobOrderCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""JobOrderCode""  = " + "'" + info.JobOrderCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.TaskType))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""TaskType""  = " + "'" + info.TaskType + "' ";
            }
            if (!string.IsNullOrEmpty(info.CtnrCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""CtnrCode""  = " + "'" + info.CtnrCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.Plant))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Plant"" = " + "'" + info.Plant + "' ";
            }
            if (!string.IsNullOrEmpty(info.ExecuteSteps))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ExecuteSteps""  = " + "'" + info.ExecuteSteps + "' ";
            }
            if (info.ExecuteState != 0)
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ExecuteState"" = " + "'" + info.ExecuteState + "' ";
            }
            Infos = fsql.Select<AGVOrderInfo>()
                .WithSql(sql)
                .Page(page, limit)
                .ToList();
            if (Infos.Count <= 0)
            { return null; }
            return Infos.OrderByDescending(x => x.StartTime).ToList();
        }
        public long AGVOrderInfoSelectCount(AGVOrderInfo info)
        {
            List<AGVOrderInfo> Infos = new List<AGVOrderInfo>();
            string sql = @"select * from ""AGVOrderInfo""";
            if (!string.IsNullOrEmpty(info.TaskCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""TaskCode""   = " + "'" + info.TaskCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""  = " + "'" + info.ScenarioCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.JobOrderCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""JobOrderCode""  = " + "'" + info.JobOrderCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.TaskType))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""TaskType""  = " + "'" + info.TaskType + "' ";
            }
            if (!string.IsNullOrEmpty(info.CtnrCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""CtnrCode""  = " + "'" + info.CtnrCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.Plant))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Plant"" = " + "'" + info.Plant + "' ";
            }
            if (!string.IsNullOrEmpty(info.ExecuteSteps))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ExecuteSteps""  = " + "'" + info.ExecuteSteps + "' ";
            }
            if (info.ExecuteState != 0)
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ExecuteState"" = " + "'" + info.ExecuteState + "' ";
            }
            long count = fsql.Select<AGVOrderInfo>()
                .WithSql(sql)
                .Count();
            return count;
        }
        /// <summary>
        /// IT任务表查询
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        public List<JobOrderInfo> JobOrderInfoSelect(JobOrderInfo info, int page = 1, int limit = 10000)
        {
            List<JobOrderInfo> Infos = new List<JobOrderInfo>();

            string sql = @"select * from ""JobOrderInfo""";
            if (!string.IsNullOrEmpty(info.ITOrderCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ITOrderCode"" = " + "'" + info.ITOrderCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""  = " + "'" + info.ScenarioCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.JobType))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""JobType""  = " + "'" + info.JobType.ToString() + "' ";
            }
            if (!string.IsNullOrEmpty(info.IsDone))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""IsDone"" = " + "'" + info.IsDone + "' ";
            }
            if (!string.IsNullOrEmpty(info.Plant))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Plant"" = " + "'" + info.Plant + "' ";
            }
            Infos = fsql.Select<JobOrderInfo>()
                .WithSql(sql)
                .Page(page, limit)
                .ToList();
            if (Infos.Count <= 0)
            { return null; }
            return Infos.OrderByDescending(x=>x.StartTime).ToList();
        }
        public long JobOrderInfoSelectCount(JobOrderInfo info)
        {
            List<JobOrderInfo> Infos = new List<JobOrderInfo>();

            string sql = @"select * from ""JobOrderInfo""";
            if (!string.IsNullOrEmpty(info.ITOrderCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ITOrderCode"" = " + "'" + info.ITOrderCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""  = " + "'" + info.ScenarioCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.JobType))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""JobType""  = " + "'" + info.JobType.ToString() + "' ";
            }
            if (!string.IsNullOrEmpty(info.IsDone))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""IsDone"" = " + "'" + info.IsDone + "' ";
            }
            if (!string.IsNullOrEmpty(info.Plant))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Plant"" = " + "'" + info.Plant + "' ";
            }
            long count = fsql.Select<JobOrderInfo>()
                .WithSql(sql)
                .Count();
            return count;
        }
        /// <summary>
        /// 任务关联表查询
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        public List<OrdersTable> OrdersInfoSelect(OrdersTable info)
        {
            List<OrdersTable> Infos = new List<OrdersTable>();

            string sql = @"select * from ""OrdersTable""";
            if (!string.IsNullOrEmpty(info.JobOrderCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""JobOrderCode""  = " + "'" + info.JobOrderCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.AGVOrderCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""AGVOrderCode""  = " + "'" + info.AGVOrderCode + "' ";
            }

            Infos = fsql.Select<OrdersTable>()
                .WithSql(sql)
                .ToList();
            if (Infos.Count <= 0)
            { return null; }
            return Infos;
        }
        /// <summary>
        /// AGV状态表查询
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        public List<AGVStateInfo> AGVStateSelect(AGVStateInfo info, int page = 1, int limit = 10000)
        {
            List<AGVStateInfo> Infos = new List<AGVStateInfo>();

            string sql = @"select * from ""AGVStateInfo""";
            if (!string.IsNullOrEmpty(info.AGVCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""AGVCode""  = " + "'" + info.AGVCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""  = " + "'" + info.ScenarioCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.ExecuteState))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ExecuteState""  = " + "'" + info.ExecuteState + "' ";
            }
            Infos = fsql.Select<AGVStateInfo>()
                .WithSql(sql)
                .Page(page, limit)
                .ToList();
            if (Infos.Count <= 0)
            { return null; }
            return Infos;
        }
        public long AGVStateSelectCount(AGVStateInfo info)
        {
            List<AGVStateInfo> Infos = new List<AGVStateInfo>();

            string sql = @"select * from ""AGVStateInfo""";
            if (!string.IsNullOrEmpty(info.AGVCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""AGVCode""  = " + "'" + info.AGVCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""  = " + "'" + info.ScenarioCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.ExecuteState))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ExecuteState""  = " + "'" + info.ExecuteState + "' ";
            }
            long count = fsql.Select<AGVStateInfo>()
                .WithSql(sql)
                .Count();
            return count;
        }
        /// <summary>
        /// AGV任务模板表查询
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        public List<AGVTemplateInfo> AGVTemplateInfoSelect(AGVTemplateInfo info, int page = 1, int limit = 10000)
        {
            List<AGVTemplateInfo> Infos = new List<AGVTemplateInfo>();

            string sql = @"select * from ""AGVTemplateInfo""";
            if (info.ID != 0)
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ID""  = " + "'" + info.ID + "' ";
            }
            if (!string.IsNullOrEmpty(info.TaskName))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""TaskName""  = " + "'" + info.TaskName + "' ";
            }
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""  = " + "'" + info.ScenarioCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.AGVType))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""AGVType""  = " + "'" + info.AGVType + "' ";
            }
            if (!string.IsNullOrEmpty(info.CtnrType))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""CtnrType""  = " + "'" + info.CtnrType + "' ";
            }
            if (!string.IsNullOrEmpty(info.StartArea))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""StartArea""  = " + "'" + info.StartArea + "' ";
            }
            if (!string.IsNullOrEmpty(info.EndArea))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""EndArea""  = " + "'" + info.EndArea + "' ";
            }
            if (!string.IsNullOrEmpty(info.TaskType))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""TaskType""  = " + "'" + info.TaskType + "' ";
            }
            if (!string.IsNullOrEmpty(info.TaskMode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""TaskMode""  = " + "'" + info.TaskMode + "' ";
            }
            if (!string.IsNullOrEmpty(info.Priority))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Priority""  = " + "'" + info.Priority + "' ";
            }
            Infos = fsql.Select<AGVTemplateInfo>()
                .WithSql(sql)
                .Page(page, limit)
                .ToList();
            return Infos;
        }
        public long AGVTemplateInfoSelectCount(AGVTemplateInfo info)
        {
            List<AGVTemplateInfo> Infos = new List<AGVTemplateInfo>();

            string sql = @"select * from ""AGVTemplateInfo""";
            if (!string.IsNullOrEmpty(info.TaskName))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""TaskName""  = " + "'" + info.TaskName + "' ";
            }
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""  = " + "'" + info.ScenarioCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.AGVType))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""AGVType""  = " + "'" + info.AGVType + "' ";
            }
            if (!string.IsNullOrEmpty(info.CtnrType))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""CtnrType""  = " + "'" + info.CtnrType + "' ";
            }
            if (!string.IsNullOrEmpty(info.StartArea))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""StartArea""  = " + "'" + info.StartArea + "' ";
            }
            if (!string.IsNullOrEmpty(info.EndArea))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""EndArea""  = " + "'" + info.EndArea + "' ";
            }
            if (!string.IsNullOrEmpty(info.TaskType))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""TaskType""  = " + "'" + info.TaskType + "' ";
            }
            if (!string.IsNullOrEmpty(info.TaskMode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""TaskMode""  = " + "'" + info.TaskMode + "' ";
            }
            if (!string.IsNullOrEmpty(info.Priority))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Priority""  = " + "'" + info.Priority + "' ";
            }
            long count = fsql.Select<AGVTemplateInfo>()
                .WithSql(sql)
                .Count();
            return count;
        }
        /// <summary>
        /// 基础配置信息表查询
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        public List<BasicConfigInfo> BasicConfigInfoSelect(BasicConfigInfo info)
        {
            List<BasicConfigInfo> Infos = new List<BasicConfigInfo>();

            string sql = @"select * from ""BasicConfigInfo""";
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""  = " + "'" + info.ScenarioCode + "' ";
            }
            Infos = fsql.Select<BasicConfigInfo>()
                .WithSql(sql)
                .ToList();
            return Infos;
        }
        /// <summary>
        /// AGV记录表查询(查询时间段的数据)
        /// </summary>
        /// <param name="AGVCode">AGV编号</param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <returns></returns>
        public List<AGVRecordInfo> AGVRecordSelect(string AGVCode = "", string StartTime = "", string EndTime = "")
        {
            List<AGVRecordInfo> Infos = new List<AGVRecordInfo>();

            string sql = @"select * from ""AGVRecordInfo202404""";//TODO:表名每3个月变
            if (!string.IsNullOrEmpty(AGVCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""AGVCode""  LIKE " + "'%" + AGVCode + "%' ";
            }
            if (!string.IsNullOrEmpty(StartTime))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""createtime"" >= '" + StartTime + "'::timestamp ";
            }
            if (!string.IsNullOrEmpty(EndTime))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""createtime"" < '" + EndTime + "'::timestamp ";
            }

            Infos = fsql.Select<AGVRecordInfo>()
                .WithSql(sql)
                .ToList();
            if (Infos.Count <= 0)
            { return null; }
            return Infos;
        }

        /// <summary>
        /// API接口调用日志查询
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        public List<APIinvokeLog> APIinvokeLogSelect(APIinvokeLog info, int page = 1, int limit = 10000)
        {
            List<APIinvokeLog> Infos = new List<APIinvokeLog>();
            string sql = @"select * from ""APIinvokeLog""";
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""  = " + "'" + info.ScenarioCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.CallMethod))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""CallMethod""   = " + "'" + info.CallMethod + "' ";
            }
            if (!string.IsNullOrEmpty(info.CallIP))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""CallIP""  = " + "'" + info.CallIP + "' ";
            }
            if (!string.IsNullOrEmpty(info.RecMessage))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""RecMessage""  = " + "'" + info.RecMessage + "' ";
            }
            if (!string.IsNullOrEmpty(info.ResMessage))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ResMessage""  = " + "'" + info.ResMessage + "' ";
            }
            if (!string.IsNullOrEmpty(info.IsSucceed))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""IsSucceed"" = " + "'" + info.IsSucceed + "' ";
            }
            Infos = fsql.Select<APIinvokeLog>()
                .WithSql(sql)
                .Page(page, limit)
                .ToList();
            if (Infos.Count <= 0)
            { return null; }
            return Infos.OrderByDescending(x => x.StartTime).ToList();
        }
        public long APIinvokeLogSelectCount(APIinvokeLog info)
        {
            List<APIinvokeLog> Infos = new List<APIinvokeLog>();
            string sql = @"select * from ""AGVOrderInfo""";
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""  = " + "'" + info.ScenarioCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.CallMethod))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""CallMethod""   = " + "'" + info.CallMethod + "' ";
            }
            if (!string.IsNullOrEmpty(info.CallIP))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""CallIP""  = " + "'" + info.CallIP + "' ";
            }
            if (!string.IsNullOrEmpty(info.RecMessage))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""RecMessage""  = " + "'" + info.RecMessage + "' ";
            }
            if (!string.IsNullOrEmpty(info.ResMessage))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ResMessage""  = " + "'" + info.ResMessage + "' ";
            }
            if (!string.IsNullOrEmpty(info.IsSucceed))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""IsSucceed"" = " + "'" + info.IsSucceed + "' ";
            }

            long count = fsql.Select<APIinvokeLog>()
                .WithSql(sql)
                .Count();
            return count;
        }
        /// <summary>
        /// API接口接收日志
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        public List<APIRecLog> APIRecLogSelect(APIRecLog info, int page = 1, int limit = 10000)
        {
            List<APIRecLog> Infos = new List<APIRecLog>();
            string sql = @"select * from ""APIRecLog""";
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""   = " + "'" + info.ScenarioCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.Code))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Code""  = " + "'" + info.Code + "' ";
            }
            if (!string.IsNullOrEmpty(info.CallMethod))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""CallMethod""  = " + "'" + info.CallMethod + "' ";
            }
            if (!string.IsNullOrEmpty(info.CallIP))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""CallIP""  = " + "'" + info.CallIP + "' ";
            }
            if (!string.IsNullOrEmpty(info.RecMessage))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""RecMessage""  = " + "'" + info.RecMessage + "' ";
            }
            if (!string.IsNullOrEmpty(info.ResMessage))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ResMessage"" = " + "'" + info.ResMessage + "' ";
            }
            if (!string.IsNullOrEmpty(info.Status))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Status""  = " + "'" + info.Status + "' ";
            }
            Infos = fsql.Select<APIRecLog>()
                .WithSql(sql)
                .Page(page, limit)
                .ToList();
            if (Infos.Count <= 0)
            { return null; }
            return Infos.OrderByDescending(x => x.StartTime).ToList();
        }
        public long APIRecLogSelectCount(APIRecLog info)
        {
            string sql = @"select * from ""APIRecLog""";
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""   = " + "'" + info.ScenarioCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.Code))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Code""  = " + "'" + info.Code + "' ";
            }
            if (!string.IsNullOrEmpty(info.CallMethod))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""CallMethod""  = " + "'" + info.CallMethod + "' ";
            }
            if (!string.IsNullOrEmpty(info.CallIP))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""CallIP""  = " + "'" + info.CallIP + "' ";
            }
            if (!string.IsNullOrEmpty(info.RecMessage))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""RecMessage""  = " + "'" + info.RecMessage + "' ";
            }
            if (!string.IsNullOrEmpty(info.ResMessage))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ResMessage"" = " + "'" + info.ResMessage + "' ";
            }
            if (!string.IsNullOrEmpty(info.Status))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Status""  = " + "'" + info.Status + "' ";
            }
            long count = fsql.Select<APIRecLog>()
                .WithSql(sql)
                .Count();
            return count;
        }
        /// <summary>
        /// API接口发送日志
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        public List<APISendLog> APISendLogSelect(APISendLog info, int page = 1, int limit = 10000)
        {
            List<APISendLog> Infos = new List<APISendLog>();
            string sql = @"select * from ""APISendLog""";
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""   = " + "'" + info.ScenarioCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.Code))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Code""   = " + "'" + info.Code + "' ";
            }
            if (!string.IsNullOrEmpty(info.CallMethod))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""CallMethod""   = " + "'" + info.CallMethod + "' ";
            }
            if (!string.IsNullOrEmpty(info.CallURL))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""CallURL""   = " + "'" + info.CallURL + "' ";
            }
            if (!string.IsNullOrEmpty(info.Status))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Status""   = " + "'" + info.Status + "' ";
            }
            if (!string.IsNullOrEmpty(info.SendMessage))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""SendMessage""   = " + "'" + info.SendMessage + "' ";
            }
            if (!string.IsNullOrEmpty(info.ResMessage))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ResMessage""   = " + "'" + info.ResMessage + "' ";
            }
            Infos = fsql.Select<APISendLog>()
                .WithSql(sql)
                .Page(page, limit)
                .ToList();
            if (Infos.Count <= 0)
            { return null; }
            return Infos.OrderByDescending(x => x.StartTime).ToList();
        }
        public long APISendLogSelectCount(APISendLog info)
        {
            string sql = @"select * from ""APISendLog""";
            if (!string.IsNullOrEmpty(info.ScenarioCode))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ScenarioCode""   = " + "'" + info.ScenarioCode + "' ";
            }
            if (!string.IsNullOrEmpty(info.Code))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Code""   = " + "'" + info.Code + "' ";
            }
            if (!string.IsNullOrEmpty(info.CallMethod))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""CallMethod""   = " + "'" + info.CallMethod + "' ";
            }
            if (!string.IsNullOrEmpty(info.CallURL))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""CallURL""   = " + "'" + info.CallURL + "' ";
            }
            if (!string.IsNullOrEmpty(info.Status))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""Status""   = " + "'" + info.Status + "' ";
            }
            if (!string.IsNullOrEmpty(info.SendMessage))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""SendMessage""   = " + "'" + info.SendMessage + "' ";
            }
            if (!string.IsNullOrEmpty(info.ResMessage))
            {
                sql += (sql.Contains("where") ? "and" : "where");
                sql += @" ""ResMessage""   = " + "'" + info.ResMessage + "' ";
            }

            long count = fsql.Select<APISendLog>()
                .WithSql(sql)
                .Count();
            return count;
        }
        #endregion
    }
}
