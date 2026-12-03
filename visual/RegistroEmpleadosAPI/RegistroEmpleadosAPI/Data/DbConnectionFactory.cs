/*using System;
using System.Collections.Generic;
using System.Text;

namespace RegistroEmpleadosAPI.Data
{
    internal class DbConnectionFactory
    {
    }
}
*/
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace RegistroEmpleadosAPI.Data
{
    public class DbConnectionFactory
    {
        private readonly string _connectionString;

        public DbConnectionFactory(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Postgres")
                ?? throw new InvalidOperationException(
                    "No se encontró la conexión Postgres");
        }

        public NpgsqlConnection CreateConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }
    }
}
