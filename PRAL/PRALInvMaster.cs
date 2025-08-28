using System;
using System.Collections.Generic;

namespace FBR.PRAL
{
  public class PRALInvMaster
  {
    /// <summary>
    /// • Sales Invoice    • Debit Note
    /// </summary>
    public string invoiceType { get; set; } ="Sale Invoice" ;
    /// <summary>
    /// Date of Invoice   Issuance
    /// </summary>
    public DateTime invoiceDate { get; set; }
    /// <summary>
    /// Seller NTN/CNIC  Without Dashes 
    /// </summary>
    public string sellerNTNCNIC { get; set; }
    public string sellerBusinessName { get; set; }
    public string sellerProvince { get; set; } 
    public string sellerAddress { get; set; }
    public string buyerNTNCNIC { get; set; }
    public string buyerBusinessName { get; set; }
    public string buyerProvince { get; set; }
    public string buyerAddress { get; set; }
    public string scenarioId { get; set; }
    /// <summary>
    /// //Registered • Unregistered
    /// </summary>
    public string buyerRegistrationType { get; set; }
    public string invoiceRefNo { get; set; }
    public List<PRALItem> items { get; set; }
  }
}
