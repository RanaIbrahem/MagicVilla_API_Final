using AutoMapper;
using MagicVilla_VillaAPI.Data;
using MagicVilla_VillaAPI.Models;
using MagicVilla_VillaAPI.Models.DTO;
using MagicVilla_VillaAPI.Repository.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace MagicVilla_VillaAPI.Controllers
{
    [Route("api/VillaAPI")]
    //[Route("api/[controller]")]
    [ApiController]


    public class VillaAPIController : ControllerBase
    {
        protected APIResponse _response;
        private readonly IMapper _mapper;
        //now we use good practice 
        private readonly IVillaRepository _dbVilla;

        //we can use the mapper in our controller
        //by calling IMapper from the dependency injection
        //and the implementation of it is MappingConfig class

        public VillaAPIController(IVillaRepository dbVilla, IMapper mapper)
        {
            _dbVilla = dbVilla;
            _mapper = mapper;
            this._response = new APIResponse();
        }





        [HttpGet]
        //EF core recommended to use Async
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<APIResponse>> GetVillas()
        {
            try
            {
                IEnumerable<Villa> villaList = await _dbVilla.GetAllAsync();
                _response.Result = _mapper.Map<List<VillaDTO>>(villaList);
                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.ToString() };
                return _response;
            }


        }






        //the first method we must define 
        //to it the HTTP verb but here
        //if we don't define it the default is GET
        //we can not use 2 http get in the same 
        //controller . everyone of them must have different httpGet
        //from the other one to prevent the Ambages names
        [HttpGet("{id:int}", Name = "GetVilla")]
        //we wanna document the possible status code in our method
        //[ProducesResponseType(200, Type=typeof(VillaDTO))]
        //[ProducesResponseType(404)]
        //[ProducesResponseType(400)]
        //to make the code the code more cleaner
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(VillaDTO))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<APIResponse>> GetVilla(int id)
        {
            try
            {


                if (id == 0)
                {
                    return BadRequest("the id should not be zero");
                }
                var villa = await _dbVilla.GetAsync(v => v.Id == id);
                if (villa == null)
                {
                    return NotFound("there is no villa founded to display ");
                }
                _response.Result = _mapper.Map<VillaDTO>(villa);
                _response.StatusCode = HttpStatusCode.OK;
                _response.IsSuccess = true;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.ToString() };
                return _response;
            }
        }







        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse>> CreateVilla([FromBody] VillaCreateDTO createDTO)
        {
            //we can use it if we remove the [APIController]
            //make attention that the  the Model State
            //is done through APIController before reach the eternal code
            //if (!ModelState.IsValid)
            //{
            //    return BadRequest(ModelState);
            //}
            try
            {

                if (await _dbVilla.GetAsync(v => v.Name.ToLower() == createDTO.Name.ToLower()) != null)
                {
                    //custom validation
                    ModelState.AddModelError("CustomError", "Villa already exists!");
                    return BadRequest(ModelState);
                }
                if (createDTO == null)
                {
                    return BadRequest("the villa can not be null!");
                }

                //we do not need to check the id because 
                //we make another DTO that does not contain id
                //and it is identity
                //if (villaDTO.Id > 0)
                //{
                //    return StatusCode(StatusCodes.Status500InternalServerError);
                //}
                //i made this object because the method take VillaDTO
                //but in the database we add Villa Class


                Villa villa = _mapper.Map<Villa>(createDTO);
                //this is the same meaning with mapper 
                //but if in other case have a lot of props 
                //this is a bad practice
                //Villa model = new()
                //{
                //    Amenity = createDTO.Amenity,
                //    Details = createDTO.Details,
                //    ImageUrl = createDTO.ImageUrl,
                //    Name = createDTO.Name,
                //    Rate = createDTO.Rate,
                //    Occupancy = createDTO.Occupancy,
                //    Sqft = createDTO.Sqft,
                //};

                await _dbVilla.CreateAsync(villa);
                _response.Result = _mapper.Map<VillaDTO>(villa);
                _response.StatusCode = HttpStatusCode.Created;
                _response.IsSuccess = true;
                return CreatedAtRoute("GetVilla", new { id = villa.Id }, _response);
                //return Ok(villaDTO);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.ToString() };
                return _response;
            }
        }






        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpDelete("{id:int}", Name = "DeleteVilla")]
        //i use IActionResult becaus i do not wanna define the 
        //return type
        public async Task<ActionResult<APIResponse>> DeleteVilla(int id)
        {
            try
            {


                if (id == 0)
                {
                    return BadRequest("the id should not be zero");
                }
                var villa = await _dbVilla.GetAsync(v => v.Id == id);
                if (villa == null)
                {
                    return NotFound("No Villa Founded to Delete!");
                }
                await _dbVilla.RemoveAsync(villa);
                _response.Result = _mapper.Map<VillaDTO>(villa);
                _response.StatusCode = HttpStatusCode.NoContent;
                _response.IsSuccess = true;

                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.ToString() };
                return _response;
            }
        }








        //this name for the internal routing to use for example CreatedAtRoute
        [HttpPut("{id:int}", Name = "UpdateVilla")]
        // [HttpPut("UpdateVilla/{id:int}")]

        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<APIResponse>> UpdateVilla(int id, [FromBody] VillaUpdateDTO villaUpdateDTO)
        {
            try
            {


                if (villaUpdateDTO == null)
                {
                    return BadRequest("the villa can not be null!");
                }
                if (id != villaUpdateDTO.Id)
                {
                    return BadRequest("the id is not valid");
                }
                if (await _dbVilla.GetAsync(v => v.Id == villaUpdateDTO.Id) == null)
                {

                    return BadRequest("there is no object to update it!");
                }

                Villa villa = _mapper.Map<Villa>(villaUpdateDTO);
                //Villa model = new()
                //{
                //    Amenity = villaDTO.Amenity,
                //    Details = villaDTO.Details,
                //    Id = villaDTO.Id,
                //    ImageUrl = villaDTO.ImageUrl,
                //    Name = villaDTO.Name,
                //    Rate = villaDTO.Rate,
                //    Occupancy = villaDTO.Occupancy,
                //    Sqft = villaDTO.Sqft,
                //};
                await _dbVilla.UpdateAsync(villa);
                _response.Result = _mapper.Map<VillaDTO>(villa);
                _response.StatusCode = HttpStatusCode.NoContent;
                _response.IsSuccess = true;
                return Ok(_response);
                // return CreatedAtRoute("UpdateVilla", new { id = model.Id }, model);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = new List<string> { ex.ToString() };
                return _response;
            }


        }


        //in this method we need op , path and value
        //we can go to Json.Patch.com to Know more
        //[
        //  {
        //    "path": "/name",
        //    "op": "replace",
        //    "value": "new rana and Nayef"
        //  }
        //]
        [HttpPatch("{id:int}", Name = "UpdatePartialVilla")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdatePartialVilla(int id, JsonPatchDocument<VillaUpdateDTO> patchDto)
        {

            if (patchDto == null)
            {
                return BadRequest("the villa can not be null!");
            }
            if (id == 0)
            {
                return BadRequest("the id is not valid");
            }
            //EF Core make track to 2 id in the same time 
            //so if wa do not use AsNoTracking  it will give us an error
            //because the id is already tracked
            //but actually we wanna track the model id
            var villa = await _dbVilla.GetAsync(v => v.Id == id);
            if (villa == null)
            {
                return NotFound("No Villa Founded to Update!");
            }

            //i wanna convert the villa object to VillaUpdateDTO
            //so i can use the ApplyTo method
            //because the ApplyTo method take the object of type VillaUpdateDTO


            VillaUpdateDTO villaUpdate = _mapper.Map<VillaUpdateDTO>(villa);
            //VillaUpdateDTO villaDTO = new()
            //{
            //    Amenity = villa.Amenity,
            //    Details = villa.Details,
            //    Id = villa.Id,
            //    ImageUrl = villa.ImageUrl,
            //    Name = villa.Name,
            //    Rate = villa.Rate,
            //    Occupancy = villa.Occupancy,
            //    Sqft = villa.Sqft,
            //};
            patchDto.ApplyTo(villaUpdate, ModelState);
            //then convert it back to Villa to update the specific
            //row in the DB
            Villa model = _mapper.Map<Villa>(villaUpdate);

            //Villa model = new()
            //{
            //    Amenity = villaDTO.Amenity,
            //    Details = villaDTO.Details,
            //    Id = villaDTO.Id,
            //    ImageUrl = villaDTO.ImageUrl,
            //    Name = villaDTO.Name,
            //    Rate = villaDTO.Rate,
            //    Occupancy = villaDTO.Occupancy,
            //    Sqft = villaDTO.Sqft,
            //};
            await _dbVilla.UpdateAsync(model);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return NoContent();
        }
    }
}

