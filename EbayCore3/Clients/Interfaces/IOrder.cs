using EbayCore3.Domain.Args;
using EbayCore3.Domain.Args.Order;
using EbayCore3.Domain.Entities;
using EbayCore3.Domain.Entities.Order;
using EbayCore3.Domain.Entities.Order.OrderDetail;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace EbayCore3.Clients.Interfaces
{
    public interface IOrder
    {
        /// <summary>
        /// 查询订单信息
        /// </summary>
        /// <param name="orderCodeArr"></param>
        /// <returns></returns>
        public Task<OrderEntity> GetListAsync(OrderArg orderArg = null);


        /// <summary>
        /// 查询订单信息
        /// </summary>
        /// <param name="orderCodeArr"></param>
        /// <returns></returns>
        public Task<OrderDetailEntity> GetOrderDetailsAsync(OrderDetailArg detail);



    }
}
