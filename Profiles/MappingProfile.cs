
using AutoMapper;
using EF_CORE_T2_AutoMapper.Models;
using EF_CORE_T2_AutoMapper.DTOs;

namespace EF_CORE_T2_AutoMapper.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Employee, EmployeeDto>()
                .ForMember(dest => dest.DepartmentName,
                           opt => opt.MapFrom(src => src.Department.Name));

            CreateMap<EmployeeCreateUpdateDto, Employee>();

            CreateMap<Department, DepartmentDto>().ReverseMap();
        }
    }
}

