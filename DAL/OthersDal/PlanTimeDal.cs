using Model;
using Package;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class PlanTimeDal
    {
        /// <summary>
        /// 单条数据插入
        /// </summary>
        /// <param name="data">插入的数据</param>
        public void Insert(plantime data)
        {
            DataBase.InsertDB(data);
        }

        /// <summary>
        /// 多条数据存list插入
        /// </summary>
        /// <param name="data">插入的list</param>
        public void InsertList(List<plantime> data)
        {
            DataBase.InsertDB(data);
        }

        /// <summary>
        /// 单条数据删除
        /// </summary>
        /// <param name="data">删除的数据</param>
        public void Delete(plantime data)
        {
            DataBase.DeleteDB(data);
        }

        /// <summary>
        /// 多条数据存list删除
        /// </summary>
        /// <param name="data">删除的list</param>
        public void DeleteList(List<plantime> data)
        {
            DataBase.DeleteDB(data);
        }

        /// <summary>
        /// 按指定条件删除
        /// </summary>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public void DeleteDBobj(string tableName, string key, object val)
        {
            DataBase.DeleteDB(tableName, key, val);
        }

        /// <summary>
        /// 单条数据修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        public void Update(plantime data)
        {
            DataBase.UpdataDB(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public void UpdateDBobj(Dictionary<string, object> data, string tableName, string key, object val)
        {
            DataBase.UpdataDB(data, tableName, key, val);
        }

        /// <summary>
        /// 查询整张表
        /// </summary>
        /// <returns>返回List<Test></returns>
        public List<plantime> Query()
        {
            List<plantime> data = DataBase.db.Queryable<plantime>().ToList();//有实体查询
            return data;
        }
        public long QueryCount()
        {
            long data = DataBase.db.Queryable<plantime>().Count();//有实体查询
            return data;
        }

        /// <summary>
        /// 按指定条件查询
        /// </summary>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        /// <returns>返回List</returns>
        public List<plantime> QueryDBobj(string tableName, string key, object val)
        {
            //DataTable data = new DataBase().NewSqlSugarClient().Queryable<object>().AS($"{tableName}").Where($"\"{key}\"='{val}'").ToDataTable();
            //List<Test> tt = DataTableToList.ConvertDataTableToList<Test>(data);
            List<object> oList = DataBase.db.Queryable<object>().AS($"{tableName}").Where($"\"{key}\"='{val}'").ToList();
            List<plantime> data = ListExtensions.ConvertAll<plantime>(oList);

            return data;
        }

        /// <summary>
        /// 指定实体使用‌‌Lambda表达式查询
        /// </summary>
        /// <param name="exp"></param>
        /// <returns></returns>
        public List<plantime> QueryDBobj(Expressionable<plantime> exp)
        {
            int page = 1; int pageSize = 20;
            List<plantime> sList = DataBase.db.Queryable<plantime>().Where(exp.ToExpression()).ToPageList(page, pageSize);
            return sList;
        }
    }
}
