using System.Data;

namespace HospitalManagementSystem.Helpers
{
    public static class DataTableExtensions
    {
        
        /// Converts a DataTable to a JSON-serializable list of dictionaries.
        /// Fixes: "Serialization of 'System.Type' instances is not supported."
        
        public static List<Dictionary<string, object?>> ToJsonList(
            this DataTable dt)
        {
            var result = new List<Dictionary<string, object?>>();

            foreach (DataRow row in dt.Rows)
            {
                var dict = new Dictionary<string, object?>();

                foreach (DataColumn col in dt.Columns)
                {
                    dict[col.ColumnName] =
                        row[col] == DBNull.Value ? null : row[col];
                }

                result.Add(dict);
            }

            return result;
        }
    }
}