using System.ComponentModel.DataAnnotations;

namespace MagicVilla_VillaAPI.Models.DTO
{
    public class VillaCreateDTO
    {

        //we do not need the id 
        // public int Id { get; set; }
        //these dataAnotation ->API Controller handle them
        //i we wanna use them without ApiController attribute
        //in the top of controller we must use if(!ModelState.IsValid)
        [Required]
        [MaxLength(30)]
        public string Name { get; set; }
        public string Details { get; set; }
        [Required]
        public double Rate { get; set; }
        public int Occupancy { get; set; }
        public int Sqft { get; set; }
        public string ImageUrl { get; set; }
        public string Amenity { get; set; }
    }
}
