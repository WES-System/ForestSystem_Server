using Model;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class BoxRackCellSqlDal
    {
        /// <summary>
        /// 单条数据插入
        /// </summary>
        /// <param name="data">插入的数据</param>
        public async Task<int> Insert(boxrackcell data)
        {
            return await DataBase.InsertDB(data);
        }

        /// <summary>
        /// 多条数据存list插入
        /// </summary>
        /// <param name="data">插入的list</param>
        public async Task<int> InsertList(List<boxrackcell> data)
        {
            return await DataBase.InsertDB(data);
        }

        /// <summary>
        /// 单条数据删除
        /// </summary>
        /// <param name="data">删除的数据</param>
        public int Delete(boxrackcell data)
        {
            return DataBase.DeleteDB(data);
        }

        /// <summary>
        /// 多条数据存list删除
        /// </summary>
        /// <param name="data">删除的list</param>
        public int DeleteList(List<boxrackcell> data)
        {
            return DataBase.DeleteDB(data);
        }

        /// <summary>
        /// 单条数据修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        public int Update(boxrackcell data)
        {
            return DataBase.UpdataDB(data);
        }

        /// <summary>
        /// 多条数据修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        public int UpdateList(List<boxrackcell> data)
        {
            return DataBase.UpdataDB(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public int UpdateDBobj(Dictionary<string, object> data, string tableName, string key, object val)
        {
            return DataBase.UpdataDB(data, tableName, key, val);
        }

        /// <summary>
        /// 查询整张表
        /// </summary>
        /// <param name="page">当前页码</param>
        /// <param name="pageSize">每页多少条数据</param>
        /// <returns>返回List<UserInfo></returns>
        public List<boxrackcell> Query(int page, int pageSize)
        {
            using (var dbNew = DataBase.Instance.NewSqlSugarClient())
            {
                try
                {
                    List<boxrackcell> data = dbNew.Queryable<boxrackcell>().OrderBy(o => o.id).ToPageList(page, pageSize);
                    return data;
                }
                catch (Exception e)
                {
                    throw;
                }
            }
        }
        public List<boxrackcell> Query(int page, int pageSize, ref int totalNumber, ref int totalPage)
        {
            using (var dbNew = DataBase.Instance.NewSqlSugarClient())
            {
                try
                {
                    List<boxrackcell> data = dbNew.Queryable<boxrackcell>().OrderBy(o => o.id).ToPageList(page, pageSize, ref totalNumber, ref totalPage);
                    return data;
                }
                catch (Exception e)
                {
                    throw;
                }
            }
        }

        /// <summary>
        /// 按指定条件查询
        /// </summary>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        /// <param name="page">当前页码</param>
        /// <param name="pageSize">每页多少条数据</param>
        /// <returns>返回List</returns>
        public List<boxrackcell> QueryDBobj(string tableName, string key, object val, int page, int pageSize)
        {
            using (var dbNew = DataBase.Instance.NewSqlSugarClient())
            {
                try
                {
                    List<boxrackcell> data = dbNew.Queryable<boxrackcell>().AS($"{tableName}").Where($"\"{key}\"='{val}'").OrderBy(o => o.id).ToPageList(page, pageSize);
                    return data;
                }
                catch (Exception e)
                {
                    throw;
                }
            }
        }

        /// <summary>
        /// 指定实体使用‌‌Lambda表达式查询
        /// </summary>
        /// <param name="exp">条件</param>
        /// <param name="page">当前页码</param>
        /// <param name="pageSize">每页多少条数据</param>
        /// <returns></returns>
        public List<boxrackcell> QueryDBobj(Expressionable<boxrackcell> exp, int page, int pageSize)
        {
            using (var dbNew = DataBase.Instance.NewSqlSugarClient())
            {
                try
                {
                    List<boxrackcell> data = dbNew.Queryable<boxrackcell>().Where(exp.ToExpression()).OrderBy(o => o.id).ToPageList(page, pageSize);
                    return data;
                }
                catch (Exception e)
                {
                    throw;
                }
            }
        }
        public List<boxrackcell> QueryDBobj(Expressionable<boxrackcell> exp, int page, int pageSize, ref int totalNumber, ref int totalPage)
        {
            using (var dbNew = DataBase.Instance.NewSqlSugarClient())
            {
                try
                {
                    List<boxrackcell> data = dbNew.Queryable<boxrackcell>().Where(exp.ToExpression()).OrderBy(o => o.id).ToPageList(page, pageSize, ref totalNumber, ref totalPage);
                    return data;
                }
                catch (Exception e)
                {
                    throw;
                }
            }
        }

        /// <summary>
        /// [定制化开发] 指定实体使用‌‌Lambda表达式查询--按time排序
        /// </summary>
        /// <param name="exp">条件</param>
        /// <param name="page">当前页码</param>
        /// <param name="pageSize">每页多少条数据</param>
        /// <returns></returns>
        public List<boxrackcell> QueryDBobj_Time(Expressionable<boxrackcell> exp, int page, int pageSize)
        {
            using (var dbNew = DataBase.Instance.NewSqlSugarClient())
            {
                try
                {
                    List<boxrackcell> data = dbNew.Queryable<boxrackcell>().Where(exp.ToExpression()).OrderBy(o => o.time).ToPageList(page, pageSize);
                    return data;
                }
                catch (Exception e)
                {
                    throw;
                }
            }
        }
    }
}
