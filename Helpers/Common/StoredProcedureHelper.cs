using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System;
using WebAPI.Helpers.Common.Contracts;

namespace WebAPI.Helpers.Common
{
    public class StoredProcedureHelper : IStoredProcedureHelper
    {
        private readonly IConfiguration _configuration;

        public StoredProcedureHelper(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<DataSet> ExecuteStoredProcedureAsync(string storedProcedureName, Dictionary<string, object> parameters)
        {
            var dataSet = new DataSet();

            try
            {
                string connectionString = _configuration.GetConnectionString("DefaultConnection");
                using (var connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    using (var command = new SqlCommand(storedProcedureName, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        // Add parameters to the command
                        if (parameters != null)
                        {
                            foreach (var param in parameters)
                            {
                                command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                            }
                        }

                        using (var adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dataSet); // Fill DataSet with multiple result sets
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                // Log and rethrow the SQL exception
                throw new Exception($"SQL Error: {sqlEx.Message}", sqlEx);
            }
            catch (Exception ex)
            {
                // Log and rethrow general exceptions
                throw new Exception($"Error executing stored procedure '{storedProcedureName}': {ex.Message}", ex);
            }

            return dataSet;
        }
    }
}
