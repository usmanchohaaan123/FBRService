 
namespace FBR.PRAL
{
  public class PRALItem
  {
    /// <summary>
    /// Harmonized System (HS) Code   of the product.
    /// </summary>
    public string hsCode { get; set; }
    /// <summary>
    /// Details of the product or  service sold
    /// </summary>
    public string productDescription { get; set; }
    public string rate { get; set; }
    public string uoM { get; set; }
    public double quantity { get; set; }
    public double totalValues { get; set; }
    public double valueSalesExcludingST { get; set; }
    public double fixedNotifiedValueOrRetailPrice { get; set; }
    public double salesTaxApplicable { get; set; }
    public double salesTaxWithheldAtSource { get; set; }
    public double? extraTax { get; set; }
    public double? furtherTax { get; set; }
    public string sroScheduleNo { get; set; } = "SRO123";
    public double? fedPayable { get; set; }
    public double discount { get; set; }
    //"Goods at
    //  standard rate
    // (default)"

    public string saleType { get; set; } = "Goods at standard rate";
    public string sroItemSerialNo { get; set; } = "";
  }
}
