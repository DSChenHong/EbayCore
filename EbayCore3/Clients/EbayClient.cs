using System;
using System.Collections.Generic;
using System.Text;

namespace EbayCore3.Clients
{
    public class EbayClient
    {
        protected readonly Configuration Configuration;

        public EbayClient(Configuration configuration) { 
            Configuration = configuration;
        }

       

        private Order _Order;

        public Order Order
        {
            get
            {
                if (_Order == null)
                {
                    _Order = new Order(Configuration);
                }

                return _Order;
            }
        }



        private Ship _Ship;

        public Ship Ship
        {
            get
            {
                if (_Ship == null)
                {
                    _Ship = new Ship(Configuration);
                }

                return _Ship;
            }
        }



    }
}
