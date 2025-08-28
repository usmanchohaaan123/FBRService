namespace FBR.PRAL
{
  public class PRALResponse
  {
    public string dated { get; set; }
    public ValidationResponse validationResponse { get; set; }
  }
  public class ValidationResponse
  {
    public string statusCode { get; set; }
    public string status { get; set; }
    public string errorCode { get; set; }
    public string error { get; set; }
    public string invoiceStatuses { get; set; }
  }


}
