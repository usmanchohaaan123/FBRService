 
using FBR.Models;
using FBR.PRAL;
using Newtonsoft.Json;
using SBMI.FBR;
using SBMI.FBR.Repository;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace FBR.Service
{
  public class FBRService : IFBRService
  {
   
  
        private readonly HttpClient _client;
        private string POSID = "182031";
        private string FBR_TOKEN = "b1c49020-0a4d-3342-a1ba-c34a151515e1";
        private string PRODURL = "https://gw.fbr.gov.pk/di_data/v1/di/postinvoicedata"; 
        public FBRService(string produrl, string token, string? posId = null)
        {
            PRODURL = produrl;
            FBR_TOKEN = token;
            POSID = posId;
            _client = new HttpClient();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", FBR_TOKEN);
        }

        public async Task<resultData> postInvoice(InvoiceMaster inv)
        {
            resultData rdata = null;

            try
            {
                string json = JsonConvert.SerializeObject(inv);
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                // Ignore SSL errors (not recommended for production)
                System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

                HttpResponseMessage response = _client.PostAsync(PRODURL, content).Result;

                if (response.IsSuccessStatusCode && response.RequestMessage != null)
                {
                    string responseContent = response.Content.ReadAsStringAsync().Result;
                    Console.WriteLine("Response from API");
                    Console.WriteLine("———————————————");
                    Console.WriteLine(responseContent);

                    rdata = JsonConvert.DeserializeObject<resultData>(responseContent);
                }
            }
            catch (Exception ex)
            {
                // Handle or log the exception
                Console.WriteLine($"Error: {ex.Message}");
            }

            return rdata;
        }

    }
}
