using FBR;
using FBR.Models;
using SBMI.FBR;
using System.Collections.Generic;
using System.Threading.Tasks;
//using SBMI.Database;

namespace FBR
{
    public interface IFBRService
    {
       Task<resultData> postInvoice(InvoiceMaster mstr);
    }
}
