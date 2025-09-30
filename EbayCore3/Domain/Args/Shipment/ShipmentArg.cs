using System;
using System.Collections.Generic;
using System.Text;

namespace EbayCore3.Domain.Args.Shipment
{
    public class ShipmentArg
    {
        public Lineitem[] lineItems { get; set; }
        public DateTime shippedDate { get; set; }
        public string shippingCarrierCode { get; set; }
        public string trackingNumber { get; set; }
    }

    public class Lineitem
    {
        public string lineItemId { get; set; }
        public int quantity { get; set; }
    }

}
