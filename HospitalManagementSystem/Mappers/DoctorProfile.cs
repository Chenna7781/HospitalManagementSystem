using AutoMapper;
using HospitalManagementSystem.DTO_s.DoctorDtos;
using Models;

namespace Mappers
{
    public class DoctorProfile:Profile
    {
        public DoctorProfile()
        {
            CreateMap<AddDoctorDto, Doctors>();

            CreateMap<UpdateDoctorDto, Doctors>();

            CreateMap<Doctors, DoctorResponseDto>();
        }
    }
}
