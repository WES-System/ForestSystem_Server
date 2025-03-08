using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
//using static System.Net.Mime.MediaTypeNames;
using System.Collections;
using System.Data;
using Package;
using SqlSugar;

namespace BLL
{
    public class TestSqlBll
    {
        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="json"></param>
        public void tt1(string json = "")
        {
            for (int i = 1; i < 100; i++)
            {
                Test test = new Test();
                test.Name = i.ToString();
                test.Content = "内容为：" + i;
                test.Starttime = DateTime.Now.ToString();
                test.Updatetime = DateTime.Now.ToString();
                string jsonString = JsonConvert.SerializeObject(test);

                Test t = JsonConvert.DeserializeObject<Test>(jsonString);//(json);
                new TestSqlDal().Insert(t);
            }
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="json"></param>
        public void tt2(string json = "")
        {
            List<Test> TList = new List<Test>();
            for (int i = 100; i < 200; i++)
            {
                Test test = new Test();
                test.Name = i.ToString();
                test.Content = "内容为：" + i;
                test.Starttime = DateTime.Now.ToString();
                test.Updatetime = DateTime.Now.ToString();
                TList.Add(test);
            }
            string jsonString = JsonConvert.SerializeObject(TList);


            List<Test> t = JsonConvert.DeserializeObject<List<Test>>(jsonString);//(json);
            new TestSqlDal().InsertList(t);
        }
        /// <summary>
        /// 无实体增加
        /// </summary>
        public void tt3()
        {
            Dictionary<string, object> dc = new Dictionary<string, object>();
            dc.Add("name", "123");
            dc.Add("content", "321");
            dc.Add("starttime", "321");
            dc.Add("updatetime", "321");
            DataBase.InsertDB(dc, "Test");
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="json"></param>
        public void dd1(string json = "")
        {
            Test test = new Test();
            test.Id = 55;
            test.Name = "104";
            test.Content = "内容为：";
            test.Starttime = DateTime.Now.ToString();
            test.Updatetime = DateTime.Now.ToString();
            string jsonString = JsonConvert.SerializeObject(test);

            Test t = JsonConvert.DeserializeObject<Test>(jsonString);//(json);
            new TestSqlDal().Delete(t);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="json"></param>
        public void dd2(string json = "")
        {
            List<Test> TList = new List<Test>();
            for (int i = 0; i < 10; i++)
            {
                Test test = new Test();
                test.Id = i;
                test.Name = "104";
                test.Content = "内容为：";
                test.Starttime = DateTime.Now.ToString();
                test.Updatetime = DateTime.Now.ToString();
                TList.Add(test);
            }
            string jsonString = JsonConvert.SerializeObject(TList);

            List<Test> t = JsonConvert.DeserializeObject<List<Test>>(jsonString);//(json);
            new TestSqlDal().DeleteList(t);
        }
        /// <summary>
        /// 条件删除
        /// </summary>
        /// <param name="json"></param>
        public void dd3(string json = "")
        {
            new TestSqlDal().DeleteDBobj("Test", "content", "内容为：97");
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="json"></param>
        public void uu1(string json = "")
        {
            Test test = new Test();
            test.Id = 11;
            test.Name = "104";
            test.Content = "内容为：";
            test.Starttime = DateTime.Now.ToString();
            test.Updatetime = DateTime.Now.ToString();
            string jsonString = JsonConvert.SerializeObject(test);

            Test t = JsonConvert.DeserializeObject<Test>(jsonString);//(json);
            new TestSqlDal().Update(t);
        }
        /// <summary>
        /// 条件修改
        /// </summary>
        /// <param name="json"></param>
        public void uu2(string json = "")
        {
            Dictionary<string, object> dc = new Dictionary<string, object>();
            dc.Add("id", 1);
            dc.Add("name", "zyc");
            dc.Add("content", "104");
            dc.Add("starttime", "104");
            dc.Add("updatetime", "104");
            string jsonString = JsonConvert.SerializeObject(dc);

            Dictionary<string, object> t = JsonConvert.DeserializeObject<Dictionary<string, object>>(jsonString);//(json);
            new TestSqlDal().UpdateDBobj(t, "Test", "name", "104");
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询整张表
        /// </summary>
        /// <returns></returns>
        public List<Test> qq1()
        {
            List<Test> tt = new TestSqlDal().Query();
            return tt;
        }
        /// <summary>
        /// 条件查询
        /// </summary>
        /// <returns></returns>
        public List<Test> qq2()
        {
            var data = new TestSqlDal().QueryDBobj("Test", "name", "zyc");
            return data;
        }
        /// <summary>
        /// 条件查询
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public List<Test> qq3(string json = "")
        {
            Test tt = new Test { Starttime = "2024/9/10 16:14:41", Updatetime = "2024/9/10 16:14:41" };
            string jsonString = JsonConvert.SerializeObject(tt);

            Test test = JsonConvert.DeserializeObject<Test>(jsonString);//(json);
            Expressionable<Test> exp = new Expressionable<Test>();
            if (test.Id != 0) exp.And(o => o.Id == test.Id);
            if (!string.IsNullOrEmpty(test.Name)) exp.And(o => o.Name == test.Name);
            if (!string.IsNullOrEmpty(test.Content)) exp.And(o => o.Content == test.Content);
            if (!string.IsNullOrEmpty(test.Starttime)) exp.And(o => o.Starttime == test.Starttime);
            if (!string.IsNullOrEmpty(test.Updatetime)) exp.And(o => o.Updatetime == test.Updatetime);

            var data = new TestSqlDal().QueryDBobj(exp);
            return data;
        }
        /// <summary>
        /// 条件模糊查询
        /// </summary>
        /// <param name="test"></param>
        /// <returns></returns>
        public List<Test> qq4(string json = "")
        {
            Test tt = new Test { Name = "y" };
            string jsonString = JsonConvert.SerializeObject(tt);

            Test test = JsonConvert.DeserializeObject<Test>(jsonString);//(json);
            Expressionable<Test> exp = new Expressionable<Test>();
            //if (test.Id != 0) exp.And(o => o.Id == test.Id);
            if (!string.IsNullOrEmpty(test.Name)) exp.And(o => o.Name.Contains(test.Name));
            if (!string.IsNullOrEmpty(test.Content)) exp.And(o => o.Content.Contains(test.Content));
            //if (!string.IsNullOrEmpty(test.Starttime)) exp.And(o => o.Starttime == test.Starttime);
            //if (!string.IsNullOrEmpty(test.Updatetime)) exp.And(o => o.Updatetime == test.Updatetime);

            var data = new TestSqlDal().QueryDBobj(exp);
            return data;
        }
        #endregion

    }
}


