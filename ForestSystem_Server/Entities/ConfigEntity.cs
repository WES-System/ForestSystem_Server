using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ForestSystem_Server.Entities
{
    /// <summary>
    /// 本地配置参数
    /// </summary>
    [XmlRoot("configure")]
    public class ConfigEntity
    {
        /// <summary>
        /// 数据库地址
        /// </summary>
        [XmlElement(ElementName = "SQLIP")]
        public string SQLIP { get; set; }
        /// <summary>
        /// 数据库，库名
        /// </summary>
        [XmlElement(ElementName = "SQLStorehouse")]
        public string SQLStorehouse { get; set; }

        /// <summary>
        /// RCS使用
        /// </summary>
        [XmlElement(ElementName = "RCSEnable")]
        public string RCSEnable { get; set; }

        /// <summary>
        /// WMS地址
        /// </summary>
        [XmlElement(ElementName = "WMSUrl")]
        public string WMSUrl { get; set; }

        /// <summary>
        /// LMS地址
        /// </summary>
        [XmlElement(ElementName = "LMSUrl")]
        public string LMSUrl { get; set; }

        /// <summary>
        /// Websocket服务监听地址
        /// </summary>
        [XmlElement(ElementName = "wsPort")]
        public int WsPort { get; set; }


    }
}
