using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    class Wincc
    {
    }

    public class Testcccc
    {
        public string code { get; set; }
        public string msg { get; set; }
        public string data { get; set; }
    }
    public class RackDataModel
    {
        /// <summary>
        /// 货架编号
        /// </summary>
        public string rack { get; set; }

        /// <summary>
        /// 发送时间
        /// </summary>
        public string sendtime { get; set; }

        /// <summary>
        /// 货架仓位集合
        /// </summary>
        public List<RackCell> rackcells { get; set; }
    }

    public class RackCell
    {
        /// <summary>
        /// 架位仓位编号
        /// </summary>
        public string rackcell { get; set; }

        /// <summary>
        /// 料框对象
        /// </summary>
        public Box box { get; set; }
    }

    public class Box //: NotifyBase
    {
        private string _box;
        /// <summary>
        /// 料框编号
        /// </summary>
        public string box
        {
            get => _box;
            set
            {
                _box = value;
                //DoNotify();
            }
        }


        public List<BoxCell> boxcells { get; set; }
        //public List<BoxCell> _boxcells;
        ///// <summary>
        ///// 料框储位集合
        ///// </summary>
        //public List<BoxCell> boxcells
        //{
        //    get => _boxcells;
        //    set
        //    {
        //        _boxcells = value;
        //        //DoNotify();
        //    }
        //}
    }

    public class BoxCell// : NotifyBase
    {
        private string _boxcell;
        /// <summary>
        /// 料框编号
        /// </summary>
        public string boxcell
        {
            get => _boxcell;
            set
            {
                _boxcell = value;
                //DoNotify();
            }
        }

        private string _usn;
        /// <summary>
        /// 机台USN
        /// </summary>
        public string usn
        {
            get;
            set;
        }
    }
}
