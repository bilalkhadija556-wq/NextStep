using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using NextStepMVC.Models;
using NextStepMVC.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace NextStepMVC.Repositories
{
    public class OpportunityRepository : Repository<Opportunity>, IOpportunityRepository
    {
        private readonly string _connectionString;

        public OpportunityRepository(IConfiguration configuration)
            : base(configuration, "Opportunities")
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Opportunity> Search(string search)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string query = @"SELECT * FROM Opportunities
                                 WHERE Title LIKE @Search
                                 OR Organization LIKE @Search";

                return connection.Query<Opportunity>(
                    query, new { Search = "%" + search + "%" }).ToList();
            }
        }
    }
}
