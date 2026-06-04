using Microsoft.Data.SqlClient;

namespace Data
{
    public class DatabaseConfig
    {
        private readonly IConfiguration
        _configuration;

        public DatabaseConfig(
            IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // sql connection method
        public SqlConnection CreateConnection()
        {
            return new SqlConnection(
                _configuration
                    .GetConnectionString(
                        "DefaultConnection"));
        }
    }
}
