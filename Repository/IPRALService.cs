using System.Collections.Generic;
using System.Threading.Tasks;
using FBR.PRAL; 

namespace SBMI.FBR.Repository
{
  public interface IPRALService
    {
        Task<PRALResponse> PostInvoiceSandBoxPRAL(PRALInvMaster inv);
        Task<PRALResponse> PostInvoiceProductionPRAL(PRALInvMaster inv);
  }
}
