using ForestSystem_Server.Entities;
using ForestSystem_Server.Helper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ForestSystem_Server.Dao
{
    /// <summary>
    /// 用户管理 业务逻辑处理中心
    /// </summary>
    public class ManageUsers
    {
        public static ManageUsers Instance = new ManageUsers();
        public async Task<int> SignIn(string username, string password)
        {
            try
            {
                List<UserInfo> Infos = DB.Instance.UserSelect(new UserInfo { Name = username });
                if (Infos != null && Infos.Count != 0)
                {
                    if (Infos[0].Password != password)
                    {
                        return 3;               //密码错误
                    }
                    if (Infos[0].Enable == false)
                    {
                        return 4;               //账号被禁用
                    }
                    return 1;                   //正常状态，允许登录
                }
                else
                {
                    return 2;                   //账号为空
                }
            }
            catch (Exception e)
            {
                return 404;
            }
        }

        /// <summary>
        /// 保存用户账户数据
        /// </summary>
        public async Task<string> AddUsersInfo(string name, string passWord, string userName, string role, bool enable, string scenarioCode, string department, string phone)
        {
            string res = "";
            try
            {
                UserInfo userInfo = new UserInfo() { Name = name,UserName = userName, Password = passWord, Role = role, Enable = enable, ScenarioCode = scenarioCode, Department = department, Phone = phone };
                //long l = DatabaseOperation.Insert(userInfo);
                res = DB.Instance.Insert(typeof(UserInfo), userInfo);
                return res;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"保存用户账户数据出现错误！{ex.Message}");
                if (ex.Message.Contains("23505:"))
                {
                    res = "增加数据主键重复";
                }
                else
                {
                    res = "数据库异常";
                }
                return res;
            }
        }
        /// <summary>
        /// 删除用户账户数据
        /// </summary>
        public int DelUsersInfo(string name)
        {
            try
            {
                List<UserInfo> Infos = DB.Instance.UserSelect(new UserInfo { Name = name });
                if (Infos.Count <= 0) return 2;
                //DatabaseOperation.Delete<UserInfo>(userInfo);
                string res = DB.Instance.Delete(typeof(UserInfo), Infos[0]);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"删除用户账户数据出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 根据用户名，加载用户信息
        /// </summary>
        public async Task<UserInfo> SelectUserInfo(string userName)
        {
            try
            {
                if (string.IsNullOrEmpty(userName)) return null;
                List<UserInfo> Infos = DB.Instance.UserSelect(new UserInfo { Name = userName });
                return Infos[0];
            }
            catch (Exception ex)
            {
                LoggerHelper.Info($"数据库没有信息！{ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 加载数据库中所有用户信息
        /// </summary>
        public List<UserInfo> SelectUsersInfo(string scenarioCode = "", string department="")
        {
            try
            {
                List<UserInfo> Infos = DB.Instance.UserSelect(new UserInfo { ScenarioCode = scenarioCode,Department=department });//DatabaseOperation.Select<UserInfo>(a => true);
                return Infos;
            }
            catch (Exception ex)
            {
                LoggerHelper.Info($"数据库没有信息！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 加载数据库中所有用户信息
        /// </summary>
        public List<UserInfo> SelectUsersInfo(string role,string scenarioCode = "",string department="")
        {
            try
            {
                List<UserInfo> Infos = DB.Instance.UserSelect(new UserInfo { ScenarioCode = scenarioCode,Role=role,Department= department });//DatabaseOperation.Select<UserInfo>(a => true);
                return Infos;
            }
            catch (Exception ex)
            {
                LoggerHelper.Info($"数据库没有信息！{ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// 修改用户密码
        /// </summary>
        public int ChangeUserInfo(UserInfo user, string password)
        {
            try
            {
                if (!string.IsNullOrEmpty(password))
                    user.Password = password;
                string res = DB.Instance.Update(typeof(UserInfo), user);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改用户信息出现错误！{ex.Message}");
                return 1;
            }
        }
        /// <summary>
        /// 修改用户信息
        /// </summary>
        public int ChangeUserInfo(string name, string passWord,string userName, string role, bool enable, string scenarioCode, string department, string phone)
        {
            try
            {
                List<UserInfo> Infos = DB.Instance.UserSelect(new UserInfo { Name = name });//DatabaseOperation.Select<UserInfo>(a => a.Name == name);

                if (Infos == null || Infos.Count <= 0)
                    return 2;
                if (!string.IsNullOrEmpty(passWord))
                    Infos[0].Password = passWord;
                if (!string.IsNullOrEmpty(userName))
                    Infos[0].UserName = userName;
                if (!string.IsNullOrEmpty(role))
                    Infos[0].Role = role;
                if (Infos[0].Enable != enable)
                    Infos[0].Enable = enable;
                if (!string.IsNullOrEmpty(scenarioCode))
                    Infos[0].ScenarioCode = scenarioCode;
                if (!string.IsNullOrEmpty(department))
                    Infos[0].Department = department;
                if (!string.IsNullOrEmpty(phone))
                    Infos[0].Phone = phone;
                string res = DB.Instance.Update(typeof(UserInfo), Infos[0]);
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"修改用户信息出现错误！{ex.Message}");
                return 1;
            }
        }

    }
}
