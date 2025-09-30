using RestSharp;
using System;
using System.Collections.Generic;
using System.Text;

namespace EbayCore3.Exceptions
{
    public class NotFoundException : EbayException
    {
        public IRestResponse Response { get; set; }

        public NotFoundException(string message, IRestResponse response) : base(message)
        {
            Response = response;
        }
    }
}
