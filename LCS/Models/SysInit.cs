using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LCS.Models
{
    public class SysInfo
    {
        public HomeInfo homeInfo { get; set; }
        public LogoInfo logoInfo { get; set; }
        public List<MenuInfo> menuInfo { get; set; }
    }
    public class HomeInfo
    {
        public string title { get; set; }
        public string href { get; set; }
    }
    public class LogoInfo
    {
        public string title { get; set; }
        public string image { get; set; }
        public string href { get; set; }
    }
    public class MenuInfo
    {
        public string title { get; set; }
        public string href { get; set; }
        public string icon { get; set; }
        public string target { get; set; }
        public List<MenuChild> child { get; set; }
    }
    //public class Menu
    //{
    //    public List<MenuChild> child { get; set; }
    //}
    public class MenuChild
    {
        public string title { get; set; }
        public string href { get; set; }
        public string icon { get; set; }
        public string target { get; set; }
        public List<Child> child { get; set; }
    }
    //public class Child
    //{
    //    public List<Data> data { get; set; }
    //}
    public class Child
    {
        public string title { get; set; }
        public string href { get; set; }
        public string icon { get; set; }
        public string target { get; set; }
    }

}