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
            var newCategories = connection.Query<Category>("SELECT Id, Name FROM Categories WHERE Id IN @Ids", new { Ids = new int[] { 1, 2, 4 } });
            var categoriesAsync = await GetCategoriesAsync();

            Console.WriteLine(JsonSerializer.Serialize(categories));
            Console.WriteLine(JsonSerializer.Serialize(newCategories));
            Console.WriteLine(JsonSerializer.Serialize(category));
            Console.WriteLine(JsonSerializer.Serialize(categoriesAsync));
            Console.WriteLine(JsonSerializer.Serialize(GetBooks()));


        }

        static async Task<IEnumerable<Category>> GetCategoriesAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            return await connection.QueryAsync<Category>("SELECT Id, Name FROM Categories");
        }

        static IEnumerable<Book> GetBooks()
        {
            using SqlConnection connection = new(_connectionString);
            connection.Open();

            var query = "SELECT B.Id, B.Name, BD.ISBN, BD.PublicationDate, C.Id AS CategoryId, C.Name, A.Id AS AuthorId, A.FirstName, A.LastName" +
                " FROM BookAuthors AS BA" +
                " INNER JOIN Books AS B ON B.Id = BA.BookId" +
                " INNER JOIN Categories AS C ON C.Id = B.CategoryId" +
                " INNER JOIN BookDetails BD ON BD.BookId = B.Id" +
                " INNER JOIN Authors AS A ON A.Id = BA.AuthorId";

            var books = connection.Query<Book, Category, Author, Book>(query, (book, category, author) =>
            {

                book.Category = category;
                book.Authors.Add(author);

                return book;

            }, splitOn: "CategoryId, AuthorId");

            return books;
        }

        static void AddRecord(Book book)
        {
            using SqlConnection connection = new(_connectionString);
            connection.Open();

            var query = "INSERT INTO Books VALUES(@name, @categoryId)";
            connection.Execute(query, new { book.Name, categoryId = book.Category?.Id });

            query = "INSERT INTO BookDetails VALUES(@bookId, @isbn, @publicationDate)";
            connection.Execute(query, new { book.Id, book.ISBN, book.PublicationDate });
        }
    }
}
