 

namespace SBMI.FBR
{
  public class InvoiceItems
  {
    public string ItemCode { get; set; } 
    public string ItemName { get; set; } 
    public double Quantity { get; set; }
    //21061090  HS Code 
    public string PCTCode { get; set; }
    //percentage amount
    public float TaxRate { get; set; }
    //excluding gst 
    public double SaleValue { get; set; }
    //include  GST
    public double TotalAmount { get; set; }
    // tax amount 
    public double TaxCharged { get; set; }
    public double Discount { get; set; }
    public double FurtherTax { get; set; }
    //credit in case of Lake City
    // 1  new
    // 3  Credit
    // 11 3rd schedule now
    // 12  3rd schedule credit  now
    public int InvoiceType { get; set; }

    public string RefUSIN { get; set; }
  }
}
