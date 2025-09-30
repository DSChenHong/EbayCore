using EbayCore3.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EbayCore3
{
    public class Configuration
    {
        public string BaseUri = "https://openapi.Ebaycorp.com";
#if DEBUG
        public string AuthUri = "https://api.sandbox.ebay.com/identity/v1/oauth2/token";
#else
        public string AuthUri = "https://api.ebay.com/identity/v1/oauth2/token";
#endif


        public bool FromCache { get; set; } = true;

        public string AppId { get; set; }
        public string AppSecret { get; set; }

        //请求接口使用到的两个head
        public string openKeyId { get; set; }

        public string secretKey { get; set; } 


        /// <summary>
        ///  token 缓存键
        /// </summary>
        public string Cache_Key_Ebay_Token { get; set; }


        public int ApiLimit { get; set; }
        public int RecordsPerPage { get; set; }

        //public string RedisConn { get; set; }

        public Configuration()
        {
            ApiLimit = 10;
            RecordsPerPage = 20;
        }

    
    }

}
