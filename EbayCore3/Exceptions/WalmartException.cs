using System;
using System.Collections.Generic;
using System.Text;

namespace EbayCore3.Exceptions
{
    public class EbayException : Exception
    {
        public EbayException() { }
        public EbayException(string message) : base(message) { }
    }

}
