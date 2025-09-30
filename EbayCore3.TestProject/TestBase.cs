using Newtonsoft.Json;
using System.IO;
using EbayCore3;
using EbayCore3.Clients;

namespace EbayCore3.TestProject
{
    public class TestBase
    {
        protected readonly Configuration Configuration;
        protected AuthToken authToken;
        protected EbayClient Client;
        public TestBase()
        {
            authToken = new AuthToken(GetConfigurationFromFile());
            Client = new EbayClient(GetConfigurationFromFile());
        }

        protected Configuration GetConfigurationFromFile()
        {
            var rs= JsonConvert.DeserializeObject<Configuration>(File.ReadAllText("configuration.json"));
            return rs;
        }
    }

}
