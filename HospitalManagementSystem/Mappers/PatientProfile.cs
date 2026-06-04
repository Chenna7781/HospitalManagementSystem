using HospitalManagementSystem.DTO_s.PatientDtos;
using AutoMapper;
using Models;

namespace Mappers
{
    public class PatientProfile:Profile
    {
        public PatientProfile()
        {
            CreateMap<CreatePatientDto, Patients>();

            CreateMap<UpdatePatientDto, Patients>();

            CreateMap<Patients, PatientResposeDto>();
        }
    }
}
