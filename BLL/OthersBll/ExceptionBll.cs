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
    public class ExceptionBll
    {
        public void Insert(exceptionrecord ex)
        {
            new ExceptionDal().Insert(ex);
        }

        public void Delete(exceptionrecord ex)
        {
            new ExceptionDal().Delete(ex);
        }

        /// <summary>
        /// 全字段模糊查询。
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
        public List<exceptionrecord> Select(exceptionrecord ex)
        {
            Expressionable<exceptionrecord> exp = new Expressionable<exceptionrecord>();
            if (!string.IsNullOrEmpty(ex.excmessage)) exp.And(o => o.excmessage.Contains(ex.excmessage));
            if (!string.IsNullOrEmpty(ex.stacktrace)) exp.And(o => o.stacktrace.Contains(ex.stacktrace));
            if (!string.IsNullOrEmpty(ex.thentime)) exp.And(o => o.thentime.Contains(ex.thentime));

            var data = new ExceptionDal().QueryDBobj(exp);
            return data;
        }
    }
}
