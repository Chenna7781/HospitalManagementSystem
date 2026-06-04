using Models;
using AutoMapper;
using HospitalManagementSystem.DTO_s.AppointmentDtos;

namespace Mappers
{
    public class AppointmentProfile:Profile
    {

        public AppointmentProfile()
        {
            CreateMap<AddAppointmentDto,Appointments>();

            //CreateMap< UpdateAppointmentDto,Appointments>();

            CreateMap<Appointments,AppointmentResponseDto>();
        }
    }
}
