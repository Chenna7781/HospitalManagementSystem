using Data;
using Microsoft.Data.SqlClient;
using Models;
using Repositories.Interfaces;
using System.Data;

namespace Repositories.Implementations
{
    public class PatientRepo:IPatientRepo
    {
        private readonly DatabaseConfig _config;

        public PatientRepo(IConfiguration configuration)
        {
            _config = new DatabaseConfig(configuration);
            
        }

        // to add patients
        public async Task AddAsync(Patients patient)
        {
   

            using(SqlConnection con = _config.CreateConnection())
            {
                // to open the sql connection asynchronusly
                await con.OpenAsync();

                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    SqlCommand cmd = new SqlCommand("sp_AddPatient", con,transaction);

                   

                    //to specify its a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;

                  
                    cmd.Parameters.AddWithValue("@FullName", patient.FullName);
                    cmd.Parameters.AddWithValue("@DOB", patient.DOB);
                    cmd.Parameters.AddWithValue("@Email", patient.Email);
                    cmd.Parameters.AddWithValue("@Phone", patient.Phone);
                    cmd.Parameters.AddWithValue("@Gender", patient.Gender);

                    int rows = await cmd.ExecuteNonQueryAsync();

                   if(!(rows>0))
                        throw new Exception("Insertion Failed");

                    transaction.Commit();

                }
                catch
                {
                    
                    transaction.Rollback();
                    throw;
                    
                }
            }

            
        }

        //to deactivate patient
        public async Task DeleteAsync(int id)
        {
           using(SqlConnection con = _config.CreateConnection())
            {
               
                await con.OpenAsync();
                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    SqlCommand cmd = new SqlCommand("sp_DeactivatePatient", con,transaction);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PatientCode", id);

                    int rows = await cmd.ExecuteNonQueryAsync();

                    if (!(rows > 0))
                        throw new Exception("Deactivation Failed !!!");

                    transaction.Commit();
                }

                catch
                {

                    transaction.Rollback();
                    throw; 

                }
            }
        }

        public async Task<IEnumerable<Patients>> GetAllAsync()
        {
          List<Patients> patient = new List<Patients>();

          using(SqlConnection con = _config.CreateConnection())

            {
                
                await con.OpenAsync();
                //SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    SqlCommand cmd = new SqlCommand("sp_GetAllPatients", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataReader reader =
                        await cmd.ExecuteReaderAsync(CommandBehavior.CloseConnection);

                    if (reader.HasRows)
                    {
                        while (await reader.ReadAsync())
                        {
                            patient.Add(new Patients
                            {
                             PatientCode = Convert.ToInt32(reader["PatientCode"]),
                             FullName = Convert.ToString(reader["FullName"]),
                             DOB = DateOnly.FromDateTime( Convert.ToDateTime(reader["DOB"])),
                                Phone = (reader["Phone"]).ToString(),
                                Gender = Convert.ToString(reader["Gender"]),
                                Email = Convert.ToString(reader["Email"]) ?? "",
                                IsActive = Convert.ToBoolean(reader["IsActive"])

                            });
                        }
                    }
                   await reader.CloseAsync();

                    //transaction.Commit();
                }
                catch
                {
                    //transaction.Rollback();
                    throw;
                }
            }

            return patient;

        }

        public async Task UpdateAsync(Patients patient)
        {
            using(SqlConnection con = _config.CreateConnection())
            {
               
                await con.OpenAsync();
                SqlTransaction trans = con.BeginTransaction();

                try
                {
                    SqlCommand cmd = new SqlCommand("sp_UpdatePatient", con,trans);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PatientCode", patient.PatientCode);
                    cmd.Parameters.AddWithValue("@FullName", patient.FullName);
                    cmd.Parameters.AddWithValue("@Gender", patient.Gender);
                    cmd.Parameters.AddWithValue("@Phone", patient.Phone);
                    cmd.Parameters.AddWithValue("@Email", patient.Email);
                    //cmd.Parameters.AddWithValue("@DOB", patient.DOB);

                   int rows = await cmd.ExecuteNonQueryAsync();

                    if (rows <= 0)
                        throw new Exception("Not Updated");

                    trans.Commit();

                    //return rows > 0;
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }

               
            }

            

        }
    }
}
