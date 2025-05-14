using AutoMapper;
using MagicVilla_VillaAPI.Models;
using MagicVilla_VillaAPI.Models.DTO;

namespace MagicVilla_VillaAPI
{
    //Profile it is a class inside outoMapper!
    public class MappingConfig:Profile
    {
        //as we have DTOSs 
        //and every method has its own
        //but  in the final we wanna mapping the 
        //DTO object to Villa object 
        //or vice versa 
        // so we need to create a mapping config
        public MappingConfig()
        {
            //mapping the Villa to VillaDTO and inverse that by 2 ways 
            //either by manual or using ReverseMap()

            //the main penifite of the mapper that the mapper make the other object as they have the 
            //same populated data 
            CreateMap<Villa, VillaDTO>();
            CreateMap<VillaDTO, Villa>();


            CreateMap<Villa, VillaCreateDTO>().ReverseMap();
            CreateMap<Villa, VillaUpdateDTO>().ReverseMap();


            CreateMap<VillaNumber, VillaNumberDTO>();
            CreateMap<VillaNumberDTO, VillaNumber>();


            CreateMap<VillaNumber, VillaNumberCreateDTO>().ReverseMap();
            CreateMap<VillaNumber, VillaNumberUpdateDTO>().ReverseMap();
        }
    }
}
