using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using EbayCore3.Domain.Args;
using EbayCore3.Domain.Args.Shipment;
using EbayCore3.Domain.Entities;
using Xunit;

namespace EbayCore3.TestProject
{
    public class TestShip : TestBase
    {
        [Fact]
        public async void Shipment()
        {

            //Infolist infolist = new Infolist()
            //{
            //    expressCode = "",
            //    expressIdCode = "",
            //    goodsId = 1,
            //    status = 2,
            //};
            //List<Infolist> infolists = new List<Infolist> { infolist };
            //ShipmentArg shipmentArg = new ShipmentArg()
            //{
            //    orderNo = "",
            //    infoList = infolists.ToArray()
            //};

            var json = @"{
    ""lineItems"": [
        { 
            ""lineItemId"": ""9876543210"", 
            ""quantity"": 1 
        }
    ],
    ""shippedDate"": ""2016-07-20T00:00:00.000Z"",
    ""shippingCarrierCode"": ""USPS"",
    ""trackingNumber"": ""123456789012345678""
}";
            var shipmentArg = JsonConvert.DeserializeObject<ShipmentArg>(json);
            var rs = await Client.Ship.CreateAsync( "",shipmentArg);

            Assert.NotNull(rs);
        }





    }
}
