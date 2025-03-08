using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Package;
using SqlSugar;

namespace DAL
{
    public class TestSqlDal
    {
        /// <summary>
        /// 单条数据插入
        /// </summary>
        /// <param name="data">插入的数据</param>
        public void Insert(Test data)
        {
            DataBase.InsertDB(data);
        }

        /// <summary>
        /// 多条数据存list插入
        /// </summary>
        /// <param name="data">插入的list</param>
        public void InsertList(List<Test> data)
        {
            DataBase.InsertDB(data);
        }

        /// <summary>
        /// 单条数据删除
        /// </summary>
        /// <param name="data">删除的数据</param>
        public void Delete(Test data)
        {
            DataBase.DeleteDB(data);
        }

        /// <summary>
        /// 多条数据存list删除
        /// </summary>
        /// <param name="data">删除的list</param>
        public void DeleteList(List<Test> data)
        {
            DataBase.DeleteDB(data);
        }

        /// <summary>
        /// 按指定条件删除
        /// </summary>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public void DeleteDBobj(string tableName, string key, string val)
        {
            DataBase.DeleteDB(tableName, key, val);
        }

        /// <summary>
        /// 单条数据修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        public void Update(Test data)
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
        public void UpdateDBobj(Dictionary<string, object> data, string tableName, string key, string val)
        {
            DataBase.UpdataDB(data, tableName, key, val);
        }

        /// <summary>
        /// 查询整张表
        /// </summary>
        /// <returns>返回List<Test></returns>
        public List<Test> Query()
        {
            List<Test> data = DataBase.db.Queryable<Test>().ToList();//有实体查询
            return data;
        }

        /// <summary>
        /// 按指定条件查询
        /// </summary>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        /// <returns>返回List</returns>
        public List<Test> QueryDBobj(string tableName, string key, object val)
        {
            //DataTable data = new DataBase().NewSqlSugarClient().Queryable<object>().AS($"{tableName}").Where($"\"{key}\"='{val}'").ToDataTable();
            //List<Test> tt = DataTableToList.ConvertDataTableToList<Test>(data);
            List<object> oList = DataBase.db.Queryable<object>().AS($"{tableName}").Where($"\"{key}\"='{val}'").ToList();
            List<Test> data = ListExtensions.ConvertAll<Test>(oList);

            return data;
        }

        /// <summary>
        /// 指定实体使用‌‌Lambda表达式查询
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="exp"></param>
        /// <returns></returns>
        public List<Test> QueryDBobj(Expressionable<Test> exp)
        {
            //exp.And(o => o.Updatetime == DateTime.Now.ToString());  //and
            //exp.And(o => o.Starttime == DateTime.Now.ToString());  //and
            //exp.Or(o => o.Name == "11"); //or   写在BLL里面

            //List<Test> TList = new DataBase().NewSqlSugarClient().Queryable<Test>().Where(exp.ToExpression()).ToList();
            int page = 1; int pageSize = 20;
            List<Test> TList = DataBase.db.Queryable<Test>().Where(exp.ToExpression()).ToPageList(page, pageSize);
            return TList;
        }
    }
}
