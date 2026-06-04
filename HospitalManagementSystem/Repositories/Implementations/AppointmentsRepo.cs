using Data;
using Microsoft.Data.SqlClient;
using Models;
using Repositories.Interfaces;
using System.Data;

namespace Repositories.Implementations
{
    public class AppointmentsRepo: IAppointmentsRepo
    {
        private readonly DatabaseConfig _config;
        public AppointmentsRepo(IConfiguration configuration)
        {
            _config = new DatabaseConfig(configuration);
        }

        public async Task BookAppointmentAsync(Appointments appointment)
        {
            using (SqlConnection con = _config.CreateConnection())
            {
                await con.OpenAsync();

                try
                {
                    using SqlCommand cmd =
                        new SqlCommand(
                            "sp_BookAppointment",
                            con);

                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@PatientCode",
                        appointment.PatientCode);

                    cmd.Parameters.AddWithValue(
                        "@DoctorCode",
                        appointment.DoctorCode);

                    cmd.Parameters.AddWithValue(
                        "@AppointmentDate",
                        appointment.AppointmentDate);

                   

                    int rows =
                        await cmd.ExecuteNonQueryAsync();

                    if (rows == 0)
                    {
                        throw new Exception(
                            "Appointment not booked.");
                    }
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        public async Task CancelBookingAsync(
            int appointmentId)
        {
            using (SqlConnection con = _config.CreateConnection())
            {
                await con.OpenAsync();

                try
                {
                    using SqlCommand cmd =
                        new SqlCommand(
                            "sp_CancelBooking",
                            con);

                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@AppointmentId",
                        appointmentId);

                   

                    await cmd.ExecuteNonQueryAsync();
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }


        public async Task<IEnumerable<Appointments>>
            GetAllAppointmentsAsync()
        {
            List<Appointments> appointments = new();

            using (SqlConnection con = _config.CreateConnection())
            {
                await con.OpenAsync();

                try
                {
                    using SqlCommand cmd =
                        new SqlCommand(
                            "sp_GetAllAppointments",
                            con);

                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    

                    SqlDataReader reader =
                        await cmd.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        appointments.Add(
                            new Appointments
                            {
                                AppointmentId =
                                    Convert.ToInt32(
                                        reader["AppointmentId"]),

                                PatientCode =
                                    Convert.ToInt32(
                                        reader["PatientCode"]),

                                DoctorCode =
                                    Convert.ToInt32(
                                        reader["DoctorCode"]),

                                AppointmentDate =
                                    Convert.ToDateTime(
                                        reader["AppointmentDate"]),

                                Status =
                                    Convert.ToString(
                                        reader["Status"]),

                                CancelledAt =reader["CancelledAt"] == DBNull.Value ? null
                                                             : Convert.ToDateTime(reader["CancelledAt"])

                            });
                    }

                    return appointments;
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        public async Task<DataTable>
            GetAppointmentsSpecificDocAsync(
                int doctorCode)
        {
            return await ExecuteDataTable(
                "sp_GetAppointmentsSpecificDoc",
                "@DoctorCode",
                doctorCode);
        }

        public async Task<DataTable>
            GetConsolidatedViewAsync()
        {
            return await ExecuteDataTable(
                "sp_ConsolidatedView");
        }

        public async Task<DataTable>
            GetDocMoreAppointmentsAsync()
        {
            return await ExecuteDataTable(
                "sp_DocMoreAppointments");
        }

        public async Task<DataTable>
            GetConsultationRevenueAsync()
        {
            return await ExecuteDataTable(
                "sp_ConsultationRevenue");
        }

        public async Task<DataTable>
            GetUpcomingAppointmentsAsync()
        {
            return await ExecuteDataTable(
                "sp_GetUpcomingAppointments");
        }

        public async Task<DataTable>
            GetSameDoctorSameDayAppointmentsAsync()
        {
            return await ExecuteDataTable(
                "sp_GetSameDoctorSameDayAppointments");
        }

        private async Task<DataTable>
            ExecuteDataTable(
                string procedure,
                string parameterName = null,
                object parameterValue = null)
        {
            DataTable dt = new();

            using SqlConnection con = _config.CreateConnection();
            using SqlCommand cmd =
                new SqlCommand(
                    procedure,
                    con);

            cmd.CommandType =
                CommandType.StoredProcedure;

            if (parameterName != null)
            {
                cmd.Parameters.AddWithValue(
                    parameterName,
                    parameterValue);
            }

            await con.OpenAsync();

            SqlDataReader reader =
                await cmd.ExecuteReaderAsync();

            dt.Load(reader);

            return dt;
        }
    }
}
