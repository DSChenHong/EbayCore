using System;
using System.Collections.Generic;
using System.Text;

namespace EbayCore3.Domain.Entities.Order.OrderAddress
{

    public class OrderAddressEntity
    {
        public string code { get; set; }
        public string msg { get; set; }
        public Info info { get; set; }
    }

    public class Info
    {
        public Receivemsglist[] receiveMsgList { get; set; }
        public object[] unProcessReason { get; set; }
    }

    public class Receivemsglist
    {
        public string orderNo { get; set; }
        public string lastName { get; set; }
        public object middleName { get; set; }
        public string firstName { get; set; }
        public string country { get; set; }
        public string province { get; set; }
        public string city { get; set; }
        public string district { get; set; }
        public string street { get; set; }
        public string address { get; set; }
        public string addressExt { get; set; }
        public string phone { get; set; }
        public string postCode { get; set; }
        public string taxNo { get; set; }
    }


}
