using RestSharp;
using System;
using System.Collections.Generic;
using System.Text;

namespace EbayCore3.Exceptions
{

    public class InternalServerErrorException : EbayException
    {
        public IRestResponse Response { get; set; }

        public InternalServerErrorException(string message, IRestResponse response) : base(message)
        {
            Response = response;
        }
    }
}
