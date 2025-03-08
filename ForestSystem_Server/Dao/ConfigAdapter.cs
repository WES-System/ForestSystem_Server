using ForestSystem_Server.Entities;
using ForestSystem_Server.Helper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ForestSystem_Server.Dao
{
    /// <summary>
    /// 配置文件加载模块
    /// </summary>
    public class ConfigAdapter
    {
        public static ConfigAdapter Instance = new ConfigAdapter();
        private const string filename = "\\configure.xml";

        public ConfigEntity Config = new ConfigEntity();
        /// <summary>
        /// 日志
        /// </summary>
        public void InitLogger()
        {
            LoggerHelper.Init("\\log4net-main.xml");
        }
        /// <summary>
        /// XML配置文件
        /// </summary>
        public void LoadConfigXML()
        {
            try
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(ConfigEntity));
                using (var fs = File.OpenRead(AppDomain.CurrentDomain.BaseDirectory + filename))
                {
                    Config = (ConfigEntity)xmlSerializer.Deserialize(fs);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format("加载参数异常,{0}", ex.Message));
            }

        }
        /// <summary>
        /// config配置文件
        /// </summary>
        public void LoadConfig()
        {
            try
            {
                Config.SQLIP = ConfigurationManager.AppSettings["SQLIP"].ToString();
                Config.SQLStorehouse= ConfigurationManager.AppSettings["SQLStorehouse"].ToString();
                Config.RCSEnable = ConfigurationManager.AppSettings["RCSEnable"].ToString();
                Config.WMSUrl = ConfigurationManager.AppSettings["WMSUrl"].ToString();
                Config.LMSUrl = ConfigurationManager.AppSettings["LMSUrl"].ToString();

                Config.WsPort = Convert.ToInt32( ConfigurationManager.AppSettings["WsPort"]);
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format("加载参数异常,{0}", ex.Message));
            }
        }

    }
}
