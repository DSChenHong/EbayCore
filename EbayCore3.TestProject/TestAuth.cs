using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;
using EbayCore3.Common;
using Xunit;

namespace EbayCore3.TestProject
{
    public class TestAuth : TestBase
    {
        [Fact]
        public async void TestToken()
        {
            //string query = "?limit=200&hasMoreElements=true&soIndex=5101&poIndex=200&partnerId=10000011519&sellerId=11525&createdStartDate=2022-01-01&createdEndDate=2022-08-24T06:13:41.945Z&shipNodeType=WFSFulfilled";            
            //var rs = await Client.Order.GetListAsync(query);
            //Assert.NotNull(rs);

            //家婷的授权
            //var appId = "1103746694802A896B2CE1D60C52C";
            //var appSecretKey = "41124CFB0D1B49AB8DCA02A39326A2B7";
            //string tempToken = "b5bef362-2ba0-4591-ad89-34733dcee69d";

            ////俞瑜的授权
            //var appId = "1103746694802A896B2CE1D60C52C";
            //var appSecretKey = "41124CFB0D1B49AB8DCA02A39326A2B7";
            //string tempToken = "2995f4c7-ed20-4903-867b-d25aa949cc08";

            //var restoken = ApiSignDemoUtil.GetByTokenMock(appId, appSecretKey, tempToken);



            //var sig = restoken.info.secretKey;
            //var secretKey = AESTools.Decrypt(sig, appSecretKey);
            //Assert.NotNull("");
        }


    }
}
