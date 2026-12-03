using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using NextStepMVC.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace NextStepMVC.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly string _connectionString;
        private readonly string _tableName;

        public Repository(IConfiguration configuration, string tableName)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _tableName = tableName;
        }

        public List<T> GetAll()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string query = $"SELECT * FROM {_tableName}";

                return connection.Query<T>(query).ToList();
            }
        }

        public T GetById(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string query = $"SELECT * FROM {_tableName} WHERE Id = @Id";

                return connection.QueryFirstOrDefault<T>(
                    query, new { Id = id });
            }
        }

        public void Add(T entity)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var properties = typeof(T).GetProperties()
                    .Where(p => p.Name != "Id")
                    .ToList();

                string columns = string.Join(", ", properties.Select(p => p.Name));
                string values = string.Join(", ", properties.Select(p => "@" + p.Name));

                string query = $"INSERT INTO {_tableName} ({columns}) VALUES ({values})";

                connection.Execute(query, entity);
            }
        }

        public void Update(T entity)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var properties = typeof(T).GetProperties()
                    .Where(p => p.Name != "Id")
                    .ToList();

                string setValues = string.Join(", ",
                    properties.Select(p => p.Name + " = @" + p.Name));

                string query = $"UPDATE {_tableName} SET {setValues} WHERE Id = @Id";

                connection.Execute(query, entity);
            }
        }

        public void Delete(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string query = $"DELETE FROM {_tableName} WHERE Id = @Id";

                connection.Execute(query, new { Id = id });
            }
        }
    }
}
