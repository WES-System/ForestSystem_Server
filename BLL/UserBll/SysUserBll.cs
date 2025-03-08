using DAL;
using Model;
using Newtonsoft.Json;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class SysUserBll
    {

        /// <summary>
        /// 注册
        /// </summary>
        /// <param name="user">注册的对象</param>
        /// <returns></returns>
        public async Task<string> SignUp(sysuser user)
        {
            string str = "注册成功";
            try
            {
                AddUser(user);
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
        public async Task<string> SignIn(sysuser user)
        {
            //List<sysuser> users = QueryObj(user.username);

            Expressionable<sysuser> exp = new Expressionable<sysuser>();
            if (!string.IsNullOrEmpty(user.accountnumber)) exp.And(o => o.accountnumber == user.accountnumber);
            var users = new SysUserDal().QueryDBobj(exp, 1, 20);


            if (users.Count == 0)
            {
                return "账号不存在";
            }
            else if (users[0].password != user.password)
            {
                return "密码不正确";
            }
            else
            {
                return users.First().userid.ToString();
            }
            //switch (users[0].role)
            //{
            //    case 0:
            //        return "0";
            //    case 1:
            //        return "1";
            //    case 2:
            //        return "2";
            //    case 3:
            //        return "3";
            //    case 4:
            //        return "4";
            //    case 5:
            //        return "5";
            //    case 6:
            //        return "6";
            //    case 7:
            //        return "7";
            //    case 8:
            //        return "8";
            //    case 9:
            //        return "9";
            //    case 10:
            //        return "10";
            //    default:
            //        return "10";
            //}
        }

        #region 增
        /// <summary>
        /// 单次增加
        /// </summary>
        /// <param name="data"></param>
        public void AddUser(sysuser data)
        {
            new SysUserDal().Insert(data);
        }
        /// <summary>
        /// 批量增加
        /// </summary>
        /// <param name="uList"></param>
        public void AddUserList(List<sysuser> data)
        {
            //List<sysuser> uList = new List<sysuser>();
            //foreach (var uj in u)
            //{
            //    sysuser user = new sysuser();
            //    user.username = uj.username;
            //    user.password = uj.password;
            //    user.role = 10;
            //    uList.Add(user);
            //}
            //new SysUserDal().InsertList(uList);
            new SysUserDal().InsertList(data);
        }
        #endregion

        #region 删
        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="data"></param>
        public void DeleteUser(sysuser data)
        {
            new SysUserDal().Delete(data);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="data"></param>
        public void DeleteUserList(List<sysuser> data)
        {
            new SysUserDal().DeleteList(data);
        }
        #endregion

        #region 改
        /// <summary>
        /// 主键修改
        /// </summary>
        /// <param name="data"></param>
        public void UpdateUser(sysuser data)
        {
            new SysUserDal().Update(data);
        }

        /// <summary>
        /// 按指定条件修改
        /// </summary>
        /// <param name="data">修改的数据</param>
        /// <param name="tableName">指定表名</param>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        public void UpdateUserObj(Dictionary<string, object> data, string tableName, string key, object val)
        {
            new SysUserDal().UpdateDBobj(data, tableName, key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为10000</param>
        /// <returns></returns>
        public List<sysuser> QueryUser(int page = 1, int pageSize = 10000)
        {
            List<sysuser> data = new SysUserDal().Query(page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准单条件查询
        /// </summary>
        /// <param name="key">指定字段</param>
        /// <param name="val">指定数据</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为10000</param>
        /// <returns></returns>
        public List<sysuser> QueryUserObj(string key, object val, int page = 1, int pageSize = 10000)
        {
            var data = new SysUserDal().QueryDBobj("sysuser", key, val, page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="accountnumber">账号</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为10000</param>
        /// <returns></returns>
        public List<sysuser> QueryUserExp(string accountnumber, int page = 1, int pageSize = 10000)
        {
            Expressionable<sysuser> exp = new Expressionable<sysuser>();
            if (!string.IsNullOrEmpty(accountnumber)) exp.And(o => o.accountnumber == accountnumber);
            var data = new SysUserDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="user">user</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为10000</param>
        /// <returns></returns>
        public List<sysuser> QueryUserExpFuzzy(sysuser user, int page = 1, int pageSize = 10000)
        {
            Expressionable<sysuser> exp = new Expressionable<sysuser>();
            if (user.userid != 0) exp.And(o => o.userid == user.userid);
            if (!string.IsNullOrEmpty(user.accountnumber)) exp.And(o => o.accountnumber.Contains(user.accountnumber));
            if (!string.IsNullOrEmpty(user.password)) exp.And(o => o.password.Contains(user.password));

            var data = new SysUserDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        #endregion
    }
}
