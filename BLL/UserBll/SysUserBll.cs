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
    /// <summary>
    /// 用户 BLL
    /// </summary>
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
        public async Task<(string, string)> SignIn(sysuser user)
        {
            //List<sysuser> users = QueryObj(user.username);

            Expressionable<sysuser> exp = new Expressionable<sysuser>();
            if (!string.IsNullOrEmpty(user.accountnumber)) exp.And(o => o.accountnumber == user.accountnumber);
            var users = new SysUserDal().QueryDBobj(exp, 1, 20);


            if (users.Count == 0)
            {
                return ("账号不存在", "");
            }
            else if (users[0].password != user.password)
            {
                return ("密码不正确", "");
            }
            else
            {
                Dictionary<string, object> dict = new Dictionary<string, object>();
                dict.Add("ip", user.ip);
                int i = UpdateUserObj(dict, "sysuser", "accountnumber", user.accountnumber);
                return (users.First().userid.ToString(), users.First().name.ToString());
            }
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
        public int UpdateUserObj(Dictionary<string, object> data, string tableName, string key, object val)
        {
            return new SysUserDal().UpdateDBobj(data, tableName, key, val);
        }
        #endregion

        #region 查
        /// <summary>
        /// 查询所有数据
        /// </summary>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<sysuser> QueryUser(int page = 1, int pageSize = 1000000)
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
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<sysuser> QueryUserObj(string key, object val, int page = 1, int pageSize = 1000000)
        {
            var data = new SysUserDal().QueryDBobj("sysuser", key, val, page, pageSize);
            return data;
        }
        /// <summary>
        /// 精准多条件查询
        /// </summary>
        /// <param name="accountnumber">账号</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<sysuser> QueryUserExp(sysuser user, int page = 1, int pageSize = 1000000)
        {
            Expressionable<sysuser> exp = new Expressionable<sysuser>();
            if (user.userid != 0) exp.And(o => o.userid == user.userid);
            if (!string.IsNullOrEmpty(user.accountnumber)) exp.And(o => o.accountnumber == user.accountnumber);
            if (!string.IsNullOrEmpty(user.name)) exp.And(o => o.name == user.name);
            if (!string.IsNullOrEmpty(user.password)) exp.And(o => o.password == user.password);
            if (!string.IsNullOrEmpty(user.ip)) exp.And(o => o.ip == user.ip);
            if (!string.IsNullOrEmpty(user.emailaddress)) exp.And(o => o.emailaddress == user.emailaddress);
            if (!string.IsNullOrEmpty(user.department)) exp.And(o => o.department == user.department);
            var data = new SysUserDal().QueryDBobj(exp, page, pageSize);
            return data;
        }
        /// <summary>
        /// 模糊多条件查询
        /// </summary>
        /// <param name="user">user</param>
        /// <param name="page">当前页码，默认为1</param>
        /// <param name="pageSize">每页显示条数，默认为1000000</param>
        /// <returns></returns>
        public List<sysuser> QueryUserExpFuzzy(sysuser user, int page = 1, int pageSize = 1000000)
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
