using EbayCore3.Clients.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using EbayCore3.Domain.Entities;
using EbayCore3.Domain.Entities.Order;
using EbayCore3.Domain.Args.Order;
using EbayCore3.Domain.Args;
using EbayCore3.Domain.Entities.Order.OrderDetail;
using EbayCore3.Domain.Entities.Order.OrderAddress;

namespace EbayCore3.Clients
{
    public class Order : ClientBase, IOrder
    {
        private const string RESOURCE = "v3/orders";

        public Order(Configuration configuration)
            : base(configuration)
        {
        }

        /// <summary>
        /// 获取订单
        /// </summary>
        /// <param name="orderArg"></param>
        /// <returns></returns>
        public async Task<OrderEntity> GetListAsync(OrderArg orderArg = null)
        {
            try
            {

                if (orderArg != null)
                {

                }
                else
                {

                }

                base.BaseResource = "/open-api/order/order-list";
                return await PostDataAsync<OrderArg, OrderEntity>(orderArg);
            }
            catch (Exception)
            {
                throw;
            }
        }





        /// <summary>
        /// 获取地址
        /// </summary>
        /// <param name="orderArg"></param>
        /// <returns></returns>
        public async Task<OrderAddressEntity> GetAddressAsync(OrderAddressArg orderArg = null)
        {
            try
            {
                base.BaseResource = "/open-api/order/export-address";
                return await PostDataAsync<OrderAddressArg, OrderAddressEntity>(orderArg);
            }
            catch (Exception)
            {
                throw;
            }
        }


        /// <summary>
        /// 虎丘订单详细信息
        /// </summary>
        /// <param name="orderQuery"></param>
        /// <returns></returns>
        public async Task<OrderDetailEntity> GetOrderDetailsAsync(OrderDetailArg detail)
        {
            try
            {
                base.BaseResource = "/open-api/order/order-detail";
                return await PostDataAsync<OrderDetailArg, OrderDetailEntity>(detail);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}

