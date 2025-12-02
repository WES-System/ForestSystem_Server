using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using Model;
using Package;
using SqlSugar;
using Newtonsoft.Json;

namespace BLL
{
    public class UserSqlBll
    {

        /// <summary>
        /// 注册
        /// </summary>
        /// <param name="user">注册的对象</param>
        /// <returns></returns>
        public async Task<string> SignUp(userinfo user)
        {
            string str = "注册成功";
            try
            {
                Add(user);
            }
            catch (Exception e)
            {
                str = e.Message;
            }
            return str;
        }

        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="user">登录的对象</param>
        /// <returns></returns>
        public async Task<string> SignIn(userinfo user)
        {
            //List<userinfo> users = QueryObj(user.username);


            Expressionable<userinfo> exp = new Expressionable<userinfo>();
            if (!string.IsNullOrEmpty(user.username)) exp.And(o => o.username == user.username);
            var users = new UserSqlDal().QueryDBobj(exp, 1, 20);


            if (users.Count == 0)
            {
                return "账号不存在";
            }
            if (users[0].password != user.password)
            {
                return "密码不正确";
            }
            switch (users[0].role)
            {
                case 0:
                    return "0";
                case 1:
                    return "1";
                case 2:
                    return "2";
                case 3:
                    return "3";
                case 4:
                    return "4";
                case 5:
                    return "5";
                case 6:
                    return "6";
                case 7:
                    return "7";
                case 8:
                    return "8";
                case 9:
                    return "9";
                case 10:
                    return "10";
                default:
                    return "10";
            }
        }

        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="uj"></param>
        public void Add(userinfo uj)
        {
            uj.role = 10;
            new UserSqlDal().Insert(uj);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="u"></param>
        public void AddList(List<userinfo> u)
        {
            List<userinfo> uList = new List<userinfo>();
            foreach (var uj in u)
            {
                userinfo user = new userinfo();
                user.username = uj.username;
                user.password = uj.password;
                user.role = 10;
                uList.Add(user);
            }
            new UserSqlDal().InsertList(uList);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="user"></param>
        public void DeleteUser(userinfo user)
        {
            new UserSqlDal().Delete(user);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="uList"></param>
        public void DeleteUserList(List<userinfo> uList)
        {
            new UserSqlDal().DeleteList(uList);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="user"></param>
        public void UpdateUser(userinfo user)
        {
            new UserSqlDal().Update(user);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询整张表
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<userinfo> QueryUser(int page=1,int pageSize=1000000)
        {
            List<userinfo> uList = new UserSqlDal().Query(page, pageSize);
            return uList;
        }
        /// <summary>
        /// 条件查询
        /// </summary>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<userinfo> qq2(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new UserSqlDal().QueryDBobj("userinfo", key, val, page, pageSize);
            return data;
        }
        /// <summary>
        /// 条件查询
        /// </summary>
        /// <param name="name"></param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<userinfo> QueryObj(string name, int page = 1, int pageSize = 1000000)
        {
            Expressionable<userinfo> exp = new Expressionable<userinfo>();
            if (!string.IsNullOrEmpty(name)) exp.And(o => o.username == name);
            var data = new UserSqlDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        /// <summary>
        /// 条件模糊查询
        /// </summary>
        /// <param name="json">类的json字符串</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<userinfo> QueryExp(string json = "", int page = 1, int pageSize = 1000000)
        {
            userinfo uj = JsonConvert.DeserializeObject<userinfo>(json);
            Expressionable<userinfo> exp = new Expressionable<userinfo>();
            if (uj.userid != 0) exp.And(o => o.userid == uj.userid);
            if (!string.IsNullOrEmpty(uj.username)) exp.And(o => o.username.Contains(uj.username));
            if (!string.IsNullOrEmpty(uj.password)) exp.And(o => o.password.Contains(uj.password));

            var uList = new UserSqlDal().QueryDBobj(exp, page, pageSize);
            return uList;
        }
        #endregion
    }
}
