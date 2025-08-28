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

public class PRALServiceClient : IPRALService
{
    private readonly HttpClient _client;
    private string FBR_TOKEN = ""; 
    private string PRODURL = "https://gw.fbr.gov.pk/di_data/v1/di/postinvoicedata";
    private string SANDURL = "https://gw.fbr.gov.pk/di_data/v1/di/postinvoicedata_sb";
    public PRALServiceClient(string prodURLPRAL , string sandURLPRAL , String token )
    {
        PRODURL = prodURLPRAL;
        SANDURL = sandURLPRAL; 
        FBR_TOKEN = token;
        _client = new HttpClient();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", FBR_TOKEN);
    } 
    public async Task<PRALResponse> PostInvoiceSandBoxPRAL(PRALInvMaster inv)
    {
        PRALResponse rdata = null;

        try
        {
            string json = JsonConvert.SerializeObject(inv);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            // Ignore SSL errors (not recommended for production)
            System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

            HttpResponseMessage response =await _client.PostAsync(SANDURL , content);

            if (response.IsSuccessStatusCode && response.RequestMessage != null)
            {
                string responseContent = response.Content.ReadAsStringAsync().Result;
                Console.WriteLine("Response from API");
                Console.WriteLine("———————————————");
                Console.WriteLine(responseContent);

                rdata = JsonConvert.DeserializeObject<PRALResponse>(responseContent);
            }
        }
        catch (Exception ex)
        {

            var res = new PRALResponse { dated = DateTime.Now.ToString("dd-MM-yyyy"), validationResponse = { error = ex.InnerException.ToString(), errorCode = ex.StackTrace } };
            // Handle or log the exception
            rdata = res;
        }

        return rdata;
    }
    public async Task<PRALResponse> PostInvoiceProductionPRAL(PRALInvMaster inv)
    {
        PRALResponse rdata = null;

        try
        {
            string json = JsonConvert.SerializeObject(inv);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            // Ignore SSL errors (not recommended for production)
            System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

            HttpResponseMessage response =  await _client.PostAsync(SANDURL, content);

            if (response.IsSuccessStatusCode && response.RequestMessage != null)
            {
                string responseContent = response.Content.ReadAsStringAsync().Result;
                Console.WriteLine("Response from API");
                Console.WriteLine("———————————————");
                Console.WriteLine(responseContent);

                rdata = JsonConvert.DeserializeObject<PRALResponse>(responseContent);
            }
        }
        catch (Exception ex)
        {
            var res = new PRALResponse { dated = DateTime.Now.ToString("dd-MM-yyyy"), validationResponse = { error = ex.InnerException.ToString(), errorCode = ex.StackTrace } };
            // Handle or log the exception
            rdata = res;
            // Handle or log the exception
            Console.WriteLine($"Error: {ex.Message}");
        }

        return rdata;
    }
}
