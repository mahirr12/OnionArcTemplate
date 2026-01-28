using AutoMapper;
using MHS.OnionArcTemplate.Contracts.DTOs;
using MHS.OnionArcTemplate.Contracts.DTOs.Employee;
using MHS.OnionArcTemplate.Contracts.DTOs.Enums;
using MHS.OnionArcTemplate.Domain.Entities;

namespace MHS.OnionArcTemplate.Application.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<EmployeeResponseDto, Employee>().ReverseMap();
            CreateMap<EmployeeRequestDto, Employee>().ReverseMap();
            CreateMap<UserDto, User>().ReverseMap();
            CreateMap<PositionDto, Position>().ReverseMap();
            CreateMap<DepartmentDto, Department>().ReverseMap();
            CreateMap<EnumCategoryDto, EnumCategory>().ReverseMap();
            CreateMap<EnumValueDto, EnumValue>().ReverseMap();

        }
    }
}
