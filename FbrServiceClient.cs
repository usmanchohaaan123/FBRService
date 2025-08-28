using FBR;
using FBR.Models;
using FBR.PRAL;
using Newtonsoft.Json;
using SBMI.FBR;
using SBMI.FBR.Repository;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

//public class FBRServiceClient :IFBRService
//{
//    private readonly HttpClient _client;
//    private string FBR_TOKEN = ""; 
//    private string PRODURL = "https://gw.fbr.gov.pk/di_data/v1/di/postinvoicedata"; 
//    public FBRServiceClient(string prodURL ,   String token )
//    {
//        PRODURL = prodURL; 
//        FBR_TOKEN = token;
//        _client = new HttpClient();
//        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", FBR_TOKEN);
//    }

//    public async Task<resultData> postInvoice(InvoiceMaster inv)
//    {
//        resultData rdata = null;

//        try
//        {
//            string json = JsonConvert.SerializeObject(inv);
//            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

//            // Ignore SSL errors (not recommended for production)
//            System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

//            HttpResponseMessage response = _client.PostAsync(PRODURL, content).Result;

//            if (response.IsSuccessStatusCode && response.RequestMessage != null)
//            {
//                string responseContent = response.Content.ReadAsStringAsync().Result;
//                Console.WriteLine("Response from API");
//                Console.WriteLine("———————————————");
//                Console.WriteLine(responseContent);

//                rdata = JsonConvert.DeserializeObject<resultData>(responseContent);
//            }
//        }
//        catch (Exception ex)
//        {
//            // Handle or log the exception
//            Console.WriteLine($"Error: {ex.Message}");
//        }

//        return rdata;
//    }

    
     
//}
