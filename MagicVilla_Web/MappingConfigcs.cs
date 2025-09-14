using AutoMapper;
using MagicVilla_Web.Models.Dto;


namespace MagicVilla_
{
    public class MappingConfigcs: Profile
    {
        public MappingConfigcs() {
            CreateMap<VillaDTO, VillaCreateDTO>().ReverseMap();
            CreateMap< VillaDTO, VillaUpdateDTO>().ReverseMap();




            CreateMap<VillaNumberDTO, VillaNumberCreateDTO>().ReverseMap();
            CreateMap<VillaNumberDTO, VillaNumberUpdateDTO>().ReverseMap();


        }
    }
}
