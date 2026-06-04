using AutoMapper;
using HospitalManagementSystem.DTO_s.PatientDtos;
using Models;
using Repositories.Interfaces;
using Services.Interfaces;
using Validations;

namespace Services.Implementations
{
    public class PatientService : IPatientService
    {
     


        private readonly IPatientRepo _repo;

        private readonly IMapper _mapper;

        public PatientService(IPatientRepo repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task AddPatientAsync(CreatePatientDto dto)
        {

            PatientValidations.ValidateAdd(dto);

            Patients patient =
                _mapper.Map<Patients>(dto);

            await _repo.AddAsync(patient);
        }

        public async Task<IEnumerable<PatientResposeDto>>GetAllPatientsAsync()
        {
            var patients =
                await _repo.GetAllAsync();

            return _mapper.Map<
                IEnumerable<PatientResposeDto>>
                (patients);
        }

        public async Task UpdatePatientAsync(UpdatePatientDto dto)
        {
            PatientValidations.ValidateUpdate(dto);

            Patients patient =
                _mapper.Map<Patients>(dto);

            await _repo.UpdateAsync(patient);
        }

        public async Task DeletePatientAsync(int id)
        {
            await _repo.DeleteAsync(id);
        }

       
    }

}

