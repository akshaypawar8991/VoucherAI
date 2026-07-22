using Dapper;
using Microsoft.Data.SqlClient;
using VoucherAI.Models;

namespace VoucherAI.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("VoucherDB");
        }

        // Now runs AI generated SQL directly!
        public async Task<List<VoucherRecord>> RunQueryAsync(
            string sql)
        {
            using var connection =
                new SqlConnection(_connectionString);

            var result = await connection
                .QueryAsync<VoucherRecord>(sql);

            return result.ToList();
        }
    }
}