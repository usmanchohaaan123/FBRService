using System.Collections.Generic;
using System;

namespace SBMI.FBR
{
  public class InvoiceMaster
  {
    public string? InvoiceNumber { get; set; } 
    public Int64 POSID { get; set; }
        // By default  USIN0  or /1006SRO
        public string USIN { get; set; } = "1006SRO";
    public DateTime DateTime { get; set; }
    public string? BuyerName { get; set; }
    /// <summary>
    /// 1234567-8
    /// </summary>
    public string? BuyerNTN { get; set; }
    /// <summary>
    /// xxxxxxxxxxxxx
    /// </summary>
    public string? BuyerCNIC { get; set; }
    /// <summary>
    /// 92XXXXXXXXXX
    /// </summary>
    public string? BuyerPhoneNumber { get; set; }
    // Total amount including tax 
    public double TotalBillAmount { get; set; } 
    public double TotalQuantity { get; set; }
    //total amount excluding sale tax  and discount 
    public double TotalSaleValue { get; set; }
    // Total tax charged amount 
    public double TotalTaxCharged { get; set; }
    //discount
    public double? Discount { get; set; }
    //furture tax
    public double? FurtherTax { get; set; }
    /// <summary>
    /// 1 Cash
    /// 2 Card
    /// 3 Gift Voucher
    /// 4 Loyality Card
    /// 5 Mixed
    /// 6 Cheque
    /// </summary>
    public int PaymentMode { get; set; }
        // use Blank 
        public string? RefUSIN { get; set; } = "";
    /// <summary>
    /// 1 New
    /// 2 Debit
    /// 3 Credit
    /// 
    /// </summary>
    public int InvoiceType { get; set; }
    public List<InvoiceItems> items { get; set; }
    //percentage 18 
    public float TaxRate { get; set; }  
 
  
   

    
  }
}
