using Application.Feature.Command.User.Create;
using AutoMapper;
using Domain.Entity;

namespace Infrastructure.Mapping;

public class MappingProfile :  Profile
{
    public MappingProfile()
    {
        CreateMap<RegisterRequest, Kullanici>().ReverseMap();
    }
}