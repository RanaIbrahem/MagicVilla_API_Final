using AutoMapper;
using Magic_Villa_Web.Models;
using Magic_Villa_Web.Models.DTO;
using Magic_Villa_Web.Services.IServices;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Magic_Villa_Web.Controllers
{
    public class VillaController : Controller
    {
        private readonly IMapper _mapper;
            private readonly IVillaService _villaService;
        //for api url
        private string villaUrl;
        public VillaController(IVillaService villaService, IMapper mapper) 
        {
            _mapper = mapper;
            _villaService = villaService;
        }
        public async Task<IActionResult> IndexVilla()
        {
            List<VillaDTO> list = new();
            var response = await _villaService.GetAllAsync<APIResponse>();
            if(response != null&& response.IsSuccess)
            {
                list = JsonConvert.DeserializeObject<List<VillaDTO>>(Convert.ToString(response.Result));
            }
            return View();
        }
    }
}
