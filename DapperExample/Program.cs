using Dapper;
using DatabaseRelationships.Entities;
using Microsoft.Data.SqlClient;
using System.Text.Json;

namespace DapperExample
{
    internal class Program
    {
        private static readonly string _connectionString = "Server=localhost;Database=LibraryDb;User Id=sa;Password=bitspa.1;TrustServerCertificate=true";

        static async Task Main(string[] args)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var categories = connection.Query<Category>("SELECT Id, Name FROM Categories");
            var category = connection.Query<Category>("SELECT Id, Name FROM Categories WHERE Id = @Id", new { Id = 1 });
            var newCategories = connection.Query<Category>("SELECT Id, Name FROM Categories WHERE Id IN @Ids", new { Ids = new int[] { 1, 2, 3 } });
            var categoriesAsync = await GetCategoriesAsync();

            Console.WriteLine(JsonSerializer.Serialize(categories));
            Console.WriteLine(JsonSerializer.Serialize(newCategories));
            Console.WriteLine(JsonSerializer.Serialize(category));
            Console.WriteLine(JsonSerializer.Serialize(categoriesAsync));
        }

        static async Task<IEnumerable<Category>> GetCategoriesAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            return await connection.QueryAsync<Category>("SELECT Id, Name FROM Categories");
        }
    }
}
