using RestSharp;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

namespace EbayCore3.Exceptions
{
    public class BadRequestException : EbayException
    {
        public IRestResponse Response { get; set; }

        public BadRequestException(string message, IRestResponse response) : base(message)
        {
            Response = response;
        }
    }
}
