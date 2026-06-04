using Models;

namespace Repositories.Interfaces
{
    public interface IPatientRepo
    {
        
        Task<IEnumerable<Patients>>GetAllAsync();

        Task AddAsync(Patients patient);

        Task UpdateAsync(Patients patient);

        Task DeleteAsync(int id);


    }
}
