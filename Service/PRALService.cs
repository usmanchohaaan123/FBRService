using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using FBR.PRAL;

using SBMI.FBR.Repository;

namespace SBMI.FBR.Service
{
  public class PRALService : IPRALService
  { 
    string TOKEN = ""; 
    string POSID = "";  
    public PRALService(  string token,string? posId=null)
    {
      TOKEN = token;
      POSID = posId;  
    }

        public Task<PRALResponse> PostInvoiceProductionPRAL(PRALInvMaster inv)
        {
            throw new System.NotImplementedException();
        }

        public Task<PRALResponse> PostInvoiceSandBoxPRAL(PRALInvMaster inv)
        {
            throw new System.NotImplementedException();
        }

    //    public async Task<PRALResponse>  postInvoicesPRALProduction( PRALInvMaster invMaster)
    //{

              
    //}
  }
}
