using Magic_Villa_Web.Models;
using Magic_Villa_Web.Services.IServices;
using MagicVilla_Utility;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;

namespace Magic_Villa_Web.Services
{
    public class BaseService : IBaseService
    {
        //genaric base service
        public APIResponse responseModel { get; set; }
        //to call api
        public IHttpClientFactory _httpClient { get; set; }
        public BaseService(IHttpClientFactory httpClient)
        {
            this.responseModel = new ();
            this._httpClient = httpClient;
        }

        public async Task<T> SendAsync<T>(APIRequest apiRequest)
        {

            try
            {
                var client = _httpClient.CreateClient("MagicAPI");
                HttpRequestMessage message = new HttpRequestMessage();
                message.Headers.Add("Accept", "application/json");
                message.RequestUri = new Uri(apiRequest.Url);
                //in put and post
                if (apiRequest.Data != null)
                {
                    message.Content = new StringContent(JsonConvert.SerializeObject(apiRequest.Data),
                        Encoding.UTF8, "application/json");
                }
                switch (apiRequest.ApiType)
                {
                    case SD.APiType.POST:
                        message.Method = HttpMethod.Post;
                        break;
                    case SD.APiType.PUT:
                        message.Method = HttpMethod.Put;
                        break;
                    case SD.APiType.DELETE:
                        message.Method = HttpMethod.Delete;
                        break;
                    default:
                        message.Method = HttpMethod.Get;
                        break;
                }

                HttpResponseMessage apiResponse = null;
                apiResponse =await client.SendAsync(message);
                var apiContent = await apiResponse.Content.ReadAsStringAsync();
                //deserializing that and return it back
                var APIRespone = JsonConvert.DeserializeObject<T>(apiContent);
                return APIRespone;
            }
            catch
            {
                var dto = new APIResponse
                {
                    ErrorMessages = new List<string> { Convert.ToString(e.Message) },
                    IsSuccess = false
                };
                var res = JsonConvert.SerializeObject(dto);
                var APIResponse = JsonConvert.DeserializeObject<T>(res);
                return APIResponse;
            }
        }
    }
}
