using Magic_Villa_Web.Models;
using Magic_Villa_Web.Models.DTO;
using Magic_Villa_Web.Services.IServices;
using MagicVilla_Utility;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Magic_Villa_Web.Services
{
    public class VillaService : BaseService, IVillaService
    {
        public IHttpClientFactory _httpClient { get; set; }
        //for api url
        private string villaUrl;
        public VillaService(IHttpClientFactory httpClient,IConfiguration configuration) : base(httpClient)
        {
            _httpClient = httpClient;
            villaUrl = configuration.GetValue<string>("ServiceUrls:VillaAPI");
        }
        public Task<T> CreateAsync<T>(VillaCreateDTO createDTO)
        {
            return SendAsync<T>(new APIRequest()
            {
                ApiType = SD.APiType.POST,
                Data = createDTO,
                Url = villaUrl + "/api/VillaAPI"
            });
        }

        public Task<T> DeleteAsync<T>(int id)
        {
            return SendAsync<T>(new APIRequest()
            {
                ApiType = SD.APiType.DELETE,
                Url = villaUrl + "/api/VillaAPI/" + id
            });
        }

       

        public Task<T> GetAsync<T>(int id)
        {
            return SendAsync<T>(new APIRequest()
            {
                ApiType = SD.APiType.GET,
                Url = villaUrl + "/api/VillaAPI/"+ id
            });
        }

        public Task<T> UpdateAsync<T>(VillaUpdateDTO updateDTO)
        {
            return SendAsync<T>(new APIRequest()
            {
                ApiType = SD.APiType.PUT,
                Url = villaUrl + "/api/VillaAPI" + updateDTO.Id,
            });
        }

        public Task<T> GetAllAsync<T>()
        {
            return SendAsync<T>(new APIRequest()
            {
                ApiType = SD.APiType.GET,
                Url = villaUrl + "/api/VillaAPI"
            });
        }
    }
}
