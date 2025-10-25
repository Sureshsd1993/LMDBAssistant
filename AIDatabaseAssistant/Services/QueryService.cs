using Dapper;
using Microsoft.Data.SqlClient;
using System.Text.Json;

namespace AIDatabaseAssistant.Services
{
    public class QueryService
    {
        private readonly string _ConnectionString = string.Empty;
        public QueryService(IConfiguration config)
        {
            _ConnectionString = config.GetConnectionString("DefaultConnection");
        }

        public async Task<string> ExecuteQueryAsync(string sql)
        {
            using var connection = new SqlConnection(_ConnectionString);
            try
            {
                var result = await connection.QueryAsync(sql);
                return JsonSerializer.Serialize(result);
            }
            catch (Exception ex) { 
            }

            return "";
        }
    }
}
