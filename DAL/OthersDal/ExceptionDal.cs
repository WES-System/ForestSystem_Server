using Model;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ExceptionDal
    {
        /// <summary>
        /// 单条数据插入
        /// </summary>
        /// <param name="data">插入的数据</param>
        public void Insert(exceptionrecord data)
        {
            DataBase.InsertDB(data);
        }

        /// <summary>
        /// 多条数据存list插入
        /// </summary>
        /// <param name="data">插入的list</param>
        public void InsertList(List<exceptionrecord> data)
        {
            DataBase.InsertDB(data);
        }
        /// <summary>
        /// 单条数据删除
        /// </summary>
        /// <param name="data">删除的数据</param>
        public void Delete(exceptionrecord data)
        {
            DataBase.DeleteDB(data);
        }

        /// <summary>
        /// 指定实体使用‌‌Lambda表达式查询
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="exp"></param>
        /// <returns></returns>
        public List<exceptionrecord> QueryDBobj(Expressionable<exceptionrecord> exp)
        {
            int page = 1; int pageSize = 20;
            List<exceptionrecord> sList = DataBase.db.Queryable<exceptionrecord>().Where(exp.ToExpression()).ToPageList(page, pageSize);
            return sList;
        }
    }
}
