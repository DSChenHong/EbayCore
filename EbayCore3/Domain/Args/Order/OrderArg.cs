using System;
using System.Collections.Generic;
using System.Text;

namespace EbayCore3.Domain.Args.Order
{

    public class OrderArg
    {
        public int queryType { get; set; }
        public string startTime { get; set; }
        public string endTime { get; set; }
        public int page { get; set; }
        public int pageSize { get; set; }
        /// <summary>
        /// 状态：Order Status, Status{code}:Pending{1}, To Be Shipped{2}, To Be Collected by Ebay{7}, To Be Shipped by Ebay{3}, Shipped{4}, Received{5}, Refund{6}
        /// </summary>
        public int? orderStatus { get; set; }
    }

}
