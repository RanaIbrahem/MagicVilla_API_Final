using MagicVilla_VillaAPI.Data;
using MagicVilla_VillaAPI.DTO;
using MagicVilla_VillaAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MagicVilla_VillaAPI.Controllers
{
    [Route("api/VillaAPI")]
    //[Route("api/[controller]")]
    [ApiController]


    public class VillaAPIController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public VillaAPIController(ApplicationDbContext db)
        {
           _db = db;
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<VillaDTO>> GetVillas()
        {
            return Ok(_db.Villas.AsNoTracking());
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
        public ActionResult GetVilla(int id)
        {
            if (id == 0)
            {
                return BadRequest("the id should not be zero");
            }
            var villa = _db.Villas.AsNoTracking().FirstOrDefault(v => v.Id == id);
            if (villa == null)
            {
                return NotFound("there is no villa founded to display ");
            }
            return Ok(villa);
        }







        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<VillaDTO> CreateVilla([FromBody] VillaDTO villaDTO)
        {
            //we can use it if we remove the [APIController]
            //meke attention that the  the Model State
            //is done throught APIController before reach the enternal code
            //if (!ModelState.IsValid)
            //{
            //    return BadRequest(ModelState);
            //}

            if (_db.Villas.FirstOrDefault(v => v.Name.ToLower() == villaDTO.Name.ToLower()) != null)
            {
                //custome validation
                ModelState.AddModelError("CustomError", "Villa already exists!");
                return BadRequest(ModelState);
            }
            if (villaDTO == null)
            {
                return BadRequest("the villa can not be null!");
            }

            if (villaDTO.Id > 0)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            //i made this object because the method take VillaDTO
            //but in the database we add Villa Class
            Villa model = new()
            {
                Amenity = villaDTO.Amenity,
                Details = villaDTO.Details,
                Id = villaDTO.Id,
                ImageUrl = villaDTO.ImageUrl,
                Name = villaDTO.Name,
                Rate = villaDTO.Rate,
                Occupancy = villaDTO.Occupancy,
                Sqft = villaDTO.Sqft,
            };
            _db.Villas.Add(model);
            _db.SaveChanges();
            return CreatedAtRoute("GetVilla", new { id = model.Id }, model);
            //return Ok(villaDTO);
        }






        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpDelete("{id:int}", Name = "DeleteVilla")]
        //i use IActionResult becaus i do not wanna define the 
        //return type
        public IActionResult DeleteVilla(int id)
        {
            if (id == 0)
            {
                return BadRequest("the id should not be zero");
            }
            var villa = _db.Villas.FirstOrDefault(v => v.Id == id);
            if (villa == null)
            {
                return NotFound("No Villa Founded to Delete!");
            }
            _db.Villas.Remove(villa);
            _db.SaveChanges();
            return NoContent();
        }








        //this name for the internal routing to use for example CreatedAtRoute
        [HttpPut("{id:int}", Name = "UpdateVilla")]
       // [HttpPut("UpdateVilla/{id:int}")]

        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public IActionResult UpdateVilla(int id, [FromBody] VillaDTO villaDTO)
        {
            if (villaDTO == null)
            {
                return BadRequest("the villa can not be null!");
            }
            if (id != villaDTO.Id)
            {
                return BadRequest("the id is not valid");
            }
            Villa model = new()
            {
                Amenity = villaDTO.Amenity,
                Details = villaDTO.Details,
                Id = villaDTO.Id,
                ImageUrl = villaDTO.ImageUrl,
                Name = villaDTO.Name,
                Rate = villaDTO.Rate,
                Occupancy = villaDTO.Occupancy,
                Sqft = villaDTO.Sqft,
            };
            _db.Villas.Update(model);
            _db.SaveChanges();
            return NoContent();
          // return CreatedAtRoute("UpdateVilla", new { id = model.Id }, model);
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
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public IActionResult UpdatePartialVilla(int id, JsonPatchDocument<VillaDTO> patchDto)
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
            var villa = _db.Villas.AsNoTracking().FirstOrDefault(v => v.Id == id);
            if (villa == null)
            {
                return NotFound("No Villa Founded to Update!");
            }

            //i wanna convert the villa object to VillaDTO
            //so i can use the ApplyTo method
            //because the ApplyTo method take the object of type VillaDTO
            VillaDTO villaDTO = new()
            {
                Amenity = villa.Amenity,
                Details = villa.Details,
                Id = villa.Id,
                ImageUrl = villa.ImageUrl,
                Name = villa.Name,
                Rate = villa.Rate,
                Occupancy = villa.Occupancy,
                Sqft = villa.Sqft,
            };
            patchDto.ApplyTo(villaDTO, ModelState);
            //then convert it back to Villa to update the specific
            //row in the DB
            Villa model = new()
            {
                Amenity = villaDTO.Amenity,
                Details = villaDTO.Details,
                Id = villaDTO.Id,
                ImageUrl = villaDTO.ImageUrl,
                Name = villaDTO.Name,
                Rate = villaDTO.Rate,
                Occupancy = villaDTO.Occupancy,
                Sqft = villaDTO.Sqft,
            };
            _db.Villas.Update(model);
            _db.SaveChanges();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return NoContent();
        }
    }
}
