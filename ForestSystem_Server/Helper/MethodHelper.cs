using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ForestSystem_Server.Helper
{
    public class MethodHelper
    {
        public static MethodHelper Instance = new MethodHelper();
        //汉字的UNICODE编码范围是4e00-9fbb
        /// <summary>
        /// 判断是否有汉字，有true，无false
        /// </summary>
        /// <param name="chinese"></param>
        /// <returns></returns>
        public bool IsChineseByReg(string chinese)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(chinese, @"[\u4e00-\u9fbb]");
        }
        /// <summary>
        /// 复制文件夹
        /// </summary>
        /// <param name="oldFolder">旧文件夹路径</param>
        /// <param name="newFolder">新文件夹路径</param>
        /// <returns></returns>
        public int CopyFolder(string oldFolder, string newFolder)
        {
            try
            {
                if (!System.IO.Directory.Exists(newFolder))
                {
                    System.IO.Directory.CreateDirectory(newFolder);
                }
                string[] files = System.IO.Directory.GetFiles(oldFolder);
                foreach (string file in files)
                {
                    string name = System.IO.Path.GetFileName(file);
                    string dest = System.IO.Path.Combine(newFolder, name);
                    System.IO.File.Copy(file, dest);
                }
                string[] folders = System.IO.Directory.GetDirectories(oldFolder);
                foreach (string folder in folders)
                {
                    string name = System.IO.Path.GetFileName(folder);
                    string dest = System.IO.Path.Combine(newFolder, name);
                    CopyFolder(folder, dest);
                }
                return 0;
            }
            catch (Exception ex)
            {
                LoggerHelper.Warn("复制文件夹异常:" + ex.Message);
                return 1;
            }
        }

        /// <summary>
        /// MD5加密
        /// </summary>
        /// <param name="password"></param>
        /// <returns></returns>
        public string MD5Encrypt64(string password)
        {
            try
            {
                if (!string.IsNullOrEmpty(password))
                {
                    string cl = password;
                    //string pwd = "";
                    System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create(); //实例化一个md5对像
                    // 加密后是一个字节类型的数组，这里要注意编码UTF8/Unicode等的选择　
                    byte[] s = md5.ComputeHash(Encoding.UTF8.GetBytes(cl));
                    return Convert.ToBase64String(s);
                }
                return "";
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"MD5加密出现错误！{ex.Message}");
                return "";
            }
        }
        /// <summary>
        /// 获得唯一标识
        /// </summary>
        /// <returns></returns>
        public string GetUUID(string header = "")
        {
            Random random = new Random();
            TimeSpan ts = DateTime.Now.ToUniversalTime() - new DateTime(1970, 1, 1);//ToUniversalTime()转换为标准时区的时间,去掉的话直接就用北京时间
            //随机数
            string strRandomResult = random.Next(0, 9).ToString();

            string randonTime = "FS" + header + (long)ts.TotalMilliseconds + strRandomResult;//13位当前时间戳+1位随机数"FS 17237199776583

            //string randonTime = "FS"+ Guid.NewGuid().ToString("N").ToUpper();//FS66 42FC9 BA4DD 49508 12BD6 E92A8 4233E
            return randonTime;
        }

        /// <summary>
        /// 获取枚举描述
        /// </summary>
        /// <param name="enumType"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetEnumKey(Type enumType, int value)
        {
            try
            {
                FieldInfo[] fields = enumType.GetFields();
                string sa = "";
                foreach (var field in fields)
                {
                    if (field.FieldType.IsEnum)
                    {
                        var key = field.Name; // 枚举名
                        var enumValue = Enum.Parse(enumType, key); // 枚举值
                        if (Convert.ToInt32(enumValue) == value)
                        {
                            DescriptionAttribute aa = field.GetCustomAttribute(typeof(DescriptionAttribute)) as DescriptionAttribute;
                            sa = aa.Description;
                        }
                    }
                    else
                    {
                        sa = "状态未知";
                    }
                }
                return sa;
            }
            catch
            {
                return "状态未知";
            }

        }
        /// <summary>
        /// 获取枚举描述
        /// </summary>
        /// <param name="enumValue"></param>
        /// <returns></returns>
        public static string GetEnumDes(Enum enumValue)
        {
            try
            {
                string value = enumValue.ToString();
                FieldInfo field = enumValue.GetType().GetField(value);
                object[] objs = field.GetCustomAttributes(typeof(DescriptionAttribute), false);    //获取描述属性
                if (objs == null || objs.Length == 0)    //当描述属性没有时，直接返回名称
                {
                    return value;
                }
                DescriptionAttribute descriptionAttribute = (DescriptionAttribute)objs[0];
                return descriptionAttribute.Description;
            }
            catch { return "未知指令"; }
        }

    }
    public enum AGVStatus
    {
        /// <summary>
        /// 1 任务完成
        /// </summary>
        [Description("任务完成")]
        TaskCompleted = 1,
        /// <summary>
        /// 2 任务执行中 
        /// </summary>
        [Description("任务执行中")]
        ExecutingTask = 2,

    }

}
