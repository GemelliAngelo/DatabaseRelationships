using Dapper;
using DatabaseRelationships.Entities;
using Microsoft.Data.SqlClient;
using System.Text.Json;

namespace DapperExample
{
    internal class Program
    {
        private static readonly string _connectionString = "Server=localhost;Database=LibraryDb;User Id=sa;Password=bitspa.1;TrustServerCertificate=true";

        static void Main(string[] args)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var categories = connection.Query<Category>("SELECT Id, Name FROM Categories");
            var category = connection.Query<Category>("SELECT Id, Name FROM Categories WHERE Id = @Id", new { Id = 1 });
            var newCategories = connection.Query<Category>("SELECT Id, Name FROM Categories WHERE Id IN @Ids", new { Ids = new int[] { 1, 2, 3 } });

            Console.WriteLine(JsonSerializer.Serialize(categories));
            Console.WriteLine(JsonSerializer.Serialize(newCategories));
            Console.WriteLine(JsonSerializer.Serialize(category));
        }
    }
}
