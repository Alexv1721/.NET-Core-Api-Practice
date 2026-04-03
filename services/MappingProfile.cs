using AutoMapper;
using backend.Models;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
         CreateMap<UserDTO,UserModel>().ReverseMap();
    
    }
}