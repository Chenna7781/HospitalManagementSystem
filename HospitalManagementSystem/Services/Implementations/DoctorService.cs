using AutoMapper;
using HospitalManagementSystem.DTO_s.DoctorDtos;
using Repositories.Interfaces;
using Services.Interfaces;
using Models;
using Validations;

namespace Services.Implementations
{
    public class DoctorService:IDoctorService
    {
        private readonly IDoctorRepo _repository;
        private readonly IMapper _mapper;

        public DoctorService(
            IDoctorRepo repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        //add doctor service
        public async Task AddDoctorAsync(
           AddDoctorDto dto)
        {
            DoctorValidation.AddValidate(dto);

            Doctors doc = _mapper.Map<Doctors>(dto);

            await _repository.AddDoctorAsync(doc);
        }

        //update doctor service
        public async Task UpdateAvailabilityAsync(
    int doctorCode,
    UpdateDoctorDto dto)
        {
            DoctorValidation.ValidateAvailability(dto.IsAvailable);
            await _repository
                .UpdateAvailabilityAsync(
                    doctorCode,
                    dto.IsAvailable);
        }

        //fetch all doctors
        public async Task<IEnumerable<DoctorResponseDto>>
            GetAllDoctorsAsync()
        {
            var doctors =
                await _repository
                .GetAllDoctorsAsync();

            return _mapper.Map<IEnumerable<DoctorResponseDto>>(doctors);
        }

        //fetch doctors by specialization
        public async Task<IEnumerable<DoctorResponseDto>>
            GetDoctorsBySpecializationAsync(
                string specialization)
        {
            var doctors =
                await _repository
                .GetDoctorsBySpecializationAsync(
                    specialization);

            return _mapper.Map<IEnumerable<DoctorResponseDto>>(doctors);
        }
    }
}
