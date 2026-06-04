using Data;
using Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using Models;
using System.Data;

namespace Repositories.Implementations
{
    public class DoctorRepo : IDoctorRepo
    {
        private readonly DatabaseConfig _config;
        public DoctorRepo(IConfiguration configuration)
        {
            _config = new DatabaseConfig(configuration);

        }

        //add doctor
        public async Task AddDoctorAsync(
            Doctors doctor)
        {

            using (SqlConnection con = _config.CreateConnection())
            {
                await con.OpenAsync();
                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    using SqlCommand cmd =
               new SqlCommand(
                   "sp_AddDoctor",
                   con,transaction);

                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@FullName",
                        doctor.FullName);

                    cmd.Parameters.AddWithValue(
                        "@Specialization",
                        doctor.Specialization);

                    cmd.Parameters.AddWithValue(
                        "@Phone",
                        doctor.Phone);

                    cmd.Parameters.AddWithValue(
                        "@ConsultationFee",
                        doctor.ConsultationFee);



                    int rows = await cmd.ExecuteNonQueryAsync();

                    if (!(rows > 0))
                        throw new Exception("Not added : Doctor");

                    transaction.Commit();

                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }



            }

        }

        //update the availability of doctor
        public async Task UpdateAvailabilityAsync(
           int doctorCode,
           string isAvailable)
        {
            using (SqlConnection con = _config.CreateConnection())
            {
                await con.OpenAsync();

                try
                {
                    using SqlCommand cmd =
                        new SqlCommand(
                            "sp_UpdateAvailability",
                            con);

                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@DoctorCode",
                        doctorCode);

                    cmd.Parameters.AddWithValue(
                        "@IsAvailable",
                        isAvailable);



                    int rows =
                        await cmd.ExecuteNonQueryAsync();

                    if (rows == 0)
                    {
                        throw new Exception(
                            "Availability not updated.");
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception(
                        $"Database Error : {ex.Message}");
                }
                catch (Exception ex)
                {
                    throw new Exception(
                        ex.Message);
                }

            }
        }

        //to fetch all the doctors
        public async Task<IEnumerable<Doctors>>
            GetAllDoctorsAsync()
        {
            List<Doctors> doctors = new();

            using (SqlConnection con = _config.CreateConnection())
            {
                await con.OpenAsync();


                try
                {
                    using SqlCommand cmd =
                        new SqlCommand(
                            "sp_GetAllDoctors",
                            con);

                    cmd.CommandType =
                        CommandType.StoredProcedure;

             
                    SqlDataReader reader =
                        await cmd.ExecuteReaderAsync();

                   

                    while (await reader.ReadAsync())
                    {
                        //int feeIndex = reader.GetOrdinal("ConsultationFee");

                        doctors.Add(new Doctors
                        {
                            DoctorCode =
                                Convert.ToInt32(
                                    reader["DoctorCode"]),

                            FullName =
                                Convert.ToString(
                                    reader["FullName"]),

                            Specialization =
                                Convert.ToString(
                                    reader["Specialization"]),

                            Phone =
                                Convert.ToString(
                                    reader["Phone"]),

                            //ConsultationFee =
                            //    Convert.ToDecimal(
                            //        feeIndex),

                            ConsultationFee =  reader["ConsultationFee"] != DBNull.Value ? Convert.ToDecimal(reader["ConsultationFee"]): 0,

                            IsAvailable =
                                Convert.ToString(
                                    reader["IsAvailable"])
                        });
                    }

                    return doctors;
                }
                catch (SqlException ex)
                {
                    throw new Exception(
                        $"Database Error : {ex.Message}");
                }
                catch (Exception ex)
                {
                    throw new Exception(
                        ex.Message);
                }

            }
        }

        public async Task<IEnumerable<Doctors>>
            GetDoctorsBySpecializationAsync(
                string specialization)
        {
            List<Doctors> doctors = new();

            using (SqlConnection con = _config.CreateConnection())
            {

                try
                {
                    using SqlCommand cmd =
                        new SqlCommand(
                            "sp_GetDocBySpecialization",
                            con);

                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@Specialization",
                        specialization);

                    await con.OpenAsync();

                    SqlDataReader reader =
                        await cmd.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        doctors.Add(new Doctors
                        {
                            DoctorCode =
                                Convert.ToInt32(
                                    reader["DoctorCode"]),

                            FullName =
                                Convert.ToString(
                                    reader["FullName"]),

                            Specialization =
                                Convert.ToString(
                                    reader["Specialization"]),

                            Phone =
                                Convert.ToString(
                                    reader["Phone"]),

                            ConsultationFee =
                                Convert.ToDecimal(
                                    reader["ConsultationFee"]),

                            IsAvailable =
                                Convert.ToString(
                                    reader["IsAvailable"])
                        });
                    }

                    return doctors;


                }
                catch (SqlException ex)
                {
                    throw new Exception(
                        $"Database Error : {ex.Message}");
                }
                catch (Exception ex)
                {
                    throw new Exception(
                        ex.Message);
                }
            }
        }
    }
}
