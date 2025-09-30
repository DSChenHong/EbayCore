using EbayCore3.Clients.Interfaces;
using EbayCore3.Domain.Args;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using EbayCore3.Domain.Entities;
using EbayCore3.Domain.Args.Shipment;
using EbayCore3.Domain.Entities.Shipment;

namespace EbayCore3.Clients
{
    public class Ship : ClientBase
    {
        private const string RESOURCE = "/sell/fulfillment";

        public Ship(Configuration configuration)
            : base(configuration)
        {
        }

        /// <summary>
        /// 获取订单
        /// </summary>
        /// <param name="orderArg"></param>
        /// <returns></returns>
        public async Task<ShipmentResult> CreateAsync(string orderId ,ShipmentArg arg = null)
        {
            try
            {
                base.BaseResource = $"/sell/fulfillment/v1/order/{orderId}/shipping_fulfillment";
                return await PostDataAsync<ShipmentArg, ShipmentResult>(arg);
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}

