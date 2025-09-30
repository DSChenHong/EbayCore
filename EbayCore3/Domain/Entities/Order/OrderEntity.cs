using System;
using System.Collections.Generic;
using System.Text;

namespace EbayCore3.Domain.Entities.Order
{
    public class OrderEntity
    {
        public string code { get; set; }
        public string msg { get; set; }
        public Info info { get; set; }
        public Bbl bbl { get; set; }
    }

    public class Info
    {
        public int count { get; set; }
        public Orderlist[] orderList { get; set; }
    }

    public class Orderlist
    {
        public string orderNo { get; set; }
        public string orderStatus { get; set; }
        public string orderCreateTime { get; set; }
        public string orderUpdateTime { get; set; }
    }

    public class Bbl
    {
    }

}
