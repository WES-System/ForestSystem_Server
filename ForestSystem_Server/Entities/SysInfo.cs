using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ForestSystem_Server.Entities
{
    public class SysInfo
    {
        public HomeInfo homeInfo;
        public LogoInfo logoInfo;
        public List<MenuInfo> menuInfo;
    }
    public class HomeInfo
    {
        public string title;
        public string href;
    }
    public class LogoInfo
    {
        public string title;
        public string image;
        public string href;
    }
    public class MenuInfo
    {
        public string title;
        public string icon;
        public string href;
        public string target;
        public List<MenuChild> child;
    }
    public class MenuChild
    {
        public string title;
        public string icon;
        public string href;
        public string target;
        public List<Child> child;
    }
    public class Child
    {
        public string title;
        public string icon;
        public string href;
        public string target;
    }
}