using System;
using System.Collections.Generic;
using System.Text;

namespace EbayCore3.Domain.Entities.Order.OrderDetail
{

    public class OrderDetailEntity
    {
        public string code { get; set; }
        public string msg { get; set; }
        public Info[] info { get; set; }
        public Bbl bbl { get; set; }
    }

    public class Bbl
    {
    }

    public class Info
    {
        public string orderNo { get; set; }
        public int? orderType { get; set; }
        public int? performanceType { get; set; }
        public int? orderStatus { get; set; }
        public int? isCod { get; set; }
        public int? isOverLimitOrder { get; set; }
        public object unpackingStatus { get; set; }
        public int? orderTag { get; set; }
        public int? deliveryType { get; set; }
        public int? printOrderStatus { get; set; }
        public int? invoiceStatus { get; set; }
        public Ordergoodsinfolist[] orderGoodsInfoList { get; set; }
        public Packagewaybilllist[] packageWaybillList { get; set; }
        public string orderCurrency { get; set; }
        public  decimal? productTotalPrice { get; set; }
        public  decimal? storeDiscountTotalPrice { get; set; }
        public  decimal? promotionDiscountTotalPrice { get; set; }
        public  decimal? totalCommission { get; set; }
        public  decimal? totalServiceCharge { get; set; }
        public  decimal? totalPerformanceServiceCharge { get; set; }
        public  decimal? estimatedGrossIncome { get; set; }
        public  decimal? totalSaleTax { get; set; }
        public DateTime? orderTime { get; set; }
        public DateTime? paymentTime { get; set; }
        public DateTime? orderAllocateTime { get; set; }
        public DateTime? requestDeliveryTime { get; set; }
        public string sellerDeliveryTime { get; set; }
        public string warehouseDeliveryTime { get; set; }
        public string printingTime { get; set; }
        public string scheduleDeliveryTime { get; set; }
        public string pickUpTime { get; set; }
        public string orderReceiptTime { get; set; }
        public string orderRejectionTime { get; set; }
        public string orderReportedLossTime { get; set; }
        public string orderReturnTime { get; set; }
        public DateTime? orderMsgUpdateTime { get; set; }
        public string billNo { get; set; }
        public int? salesArea { get; set; }
        public int? stockMode { get; set; }
        public string salesSite { get; set; }
        public long? storeCode { get; set; }
        public object settleActuallyPrice { get; set; }
        public object[] unProcessReason { get; set; }
        public Packageinvoiceproblem[] packageInvoiceProblems { get; set; }
        public string expectedCollectTime { get; set; }
    }

    public class Ordergoodsinfolist
    {
        public long? goodsId { get; set; }
        public string skuCode { get; set; }
        public string skc { get; set; }
        public string goodsSn { get; set; }
        public string sellerSku { get; set; }
        public int? goodsStatus { get; set; }
        public int? newGoodsStatus { get; set; }
        public Skuattribute[] skuAttribute { get; set; }
        public string goodsTitle { get; set; }
        public string spuPicURL { get; set; }
        public  decimal? goodsWeight { get; set; }
        public int? storageTag { get; set; }
        public int? performanceTag { get; set; }
        public int? goodsExchangeTag { get; set; }
        public string unpackingGroupNo { get; set; }
        public object unpackingGroupInvoiceStatus { get; set; }
        public long? beExchangeEntityId { get; set; }
        public string orderCurrency { get; set; }
        public  decimal? sellerCurrencyPrice { get; set; }
        public  decimal? orderCurrencyStoreCouponPrice { get; set; }
        public  decimal? orderCurrencyPromotionPrice { get; set; }
        public  decimal? commission { get; set; }
        public  decimal? commissionRate { get; set; }
        public  decimal? serviceCharge { get; set; }
        public  decimal? performanceServiceCharge { get; set; }
        public  decimal? estimatedIncome { get; set; }
        public string spuName { get; set; }
        public  decimal? saleTax { get; set; }
        public object warehouseCode { get; set; }
        public object warehouseName { get; set; }
        public  decimal? sellerCurrencyDiscountPrice { get; set; }
    }

    public class Skuattribute
    {
        public string attrValueId { get; set; }
        public string attrName { get; set; }
        public string language { get; set; }
    }

    public class Packagewaybilllist
    {
        public string packageNo { get; set; }
        public string waybillNo { get; set; }
        public string carrier { get; set; }
        public string carrierCode { get; set; }
        public Productinventorylist[] productInventoryList { get; set; }
        public string packageLabel { get; set; }
        public string sortingCode { get; set; }
        public string expressSortingCode { get; set; }
        public int? isCutOffSeller { get; set; }
    }

    public class Productinventorylist
    {
        public string productId { get; set; }
    }

    public class Packageinvoiceproblem
    {
        public object problemCode { get; set; }
        public string problemDescEnglish { get; set; }
        public object problemField { get; set; }
        public object proposalEnglish { get; set; }
        public string packageNo { get; set; }
    }

}
