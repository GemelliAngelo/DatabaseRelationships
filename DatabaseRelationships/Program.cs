using DatabaseRelationships.Entities;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.Json;

namespace DatabaseRelationships
{
    internal class Program
    {
        private static readonly string _connectionString = "Server=localhost;Database=LibraryDb;User Id=sa;Password=bitspa.1;TrustServerCertificate=true";

        static void Main(string[] args)
        {
            //var books = GetBooks();
            //foreach (KeyValuePair<int, Book> book in books)
            //{
            //    Console.WriteLine("---------------------------------------");
            //    Console.WriteLine(JsonSerializer.Serialize(book.Value));
            //}

            var books = GetBooksLinq();
            foreach (var book in books)
            {
                Console.WriteLine("---------------------------------------");
                Console.WriteLine(JsonSerializer.Serialize(book));
            }
        }

        static Dictionary<int, Book> GetBooks()
        {
            var query = "SELECT B.Id, B.Name, C.Id AS CategoryId, C.Name AS Category, BD.ISBN, BD.PublicationDate, A.Id AS AuthorId, A.FirstName, A.LastName" +
                " FROM BookAuthors AS BA" +
                " INNER JOIN Books AS B ON B.Id = BA.BookId" +
                " INNER JOIN Categories AS C ON C.Id = B.CategoryId" +
                " INNER JOIN BookDetails BD ON BD.BookId = B.Id" +
                " INNER JOIN Authors AS A ON A.Id = BA.AuthorId";

            using var connection = new SqlConnection(_connectionString);
            var cmd = new SqlCommand(query, connection);
            connection.Open();
            var dr = cmd.ExecuteReader();

            if (!dr.HasRows)
            {
                throw new Exception("No records found!");
            }

            var books = new Dictionary<int, Book>();

            while (dr.Read())
            {
                var book = new Book()
                {
                    Id = dr.GetInt32("Id"),
                    Name = dr.GetString("Name"),
                    Category = new Category() { Id = dr.GetInt32("CategoryId"), Name = dr.GetString("Category") },
                    ISBN = dr.GetString("ISBN"),
                    PublicationDate = dr.GetDateTime("PublicationDate"),
                    Authors = [new Author() {
                        Id = dr.GetInt32("AuthorId"),
                        FirstName = dr.GetString("FirstName"),
                        LastName = dr.GetString("LastName") }
                    ]
                };

                if (books.ContainsKey(book.Id))
                {
                    books[book.Id].Authors.Add(new Author()
                    {
                        Id = dr.GetInt32("AuthorId"),
                        FirstName = dr.GetString("FirstName"),
                        LastName = dr.GetString("LastName")
                    });
                }
                else
                {
                    books.Add(book.Id, book);
                }
            }

            return books;
        }

        static List<Book> GetBooksLinq()
        {
            var query = "SELECT B.Id, B.Name, C.Id AS CategoryId, C.Name AS Category, BD.ISBN, BD.PublicationDate, A.Id AS AuthorId, A.FirstName, A.LastName" +
               " FROM BookAuthors AS BA" +
               " INNER JOIN Books AS B ON B.Id = BA.BookId" +
               " INNER JOIN Categories AS C ON C.Id = B.CategoryId" +
               " INNER JOIN BookDetails BD ON BD.BookId = B.Id" +
               " INNER JOIN Authors AS A ON A.Id = BA.AuthorId";

            using var connection = new SqlConnection(_connectionString);
            var cmd = new SqlCommand(query, connection);
            connection.Open();
            var dr = cmd.ExecuteReader();

            if (!dr.HasRows)
            {
                throw new Exception("No records found!");
            }

            var books = new List<Book>();

            while (dr.Read())
            {
                var book = new Book()
                {
                    Id = dr.GetInt32("Id"),
                    Name = dr.GetString("Name"),
                    Category = new Category() { Id = dr.GetInt32("CategoryId"), Name = dr.GetString("Category") },
                    ISBN = dr.GetString("ISBN"),
                    PublicationDate = dr.GetDateTime("PublicationDate"),
                    Authors = [new Author() {
                        Id = dr.GetInt32("AuthorId"),
                        FirstName = dr.GetString("FirstName"),
                        LastName = dr.GetString("LastName") }
                    ]
                };


                if (books.Count != 0)
                {
                    if (new BookDistinctComparer().Equals(book, books[books.Count - 1]))
                    {
                        books[books.Count - 1].Authors.Add(new Author()
                        {
                            Id = dr.GetInt32("AuthorId"),
                            FirstName = dr.GetString("FirstName"),
                            LastName = dr.GetString("LastName")
                        });
                        continue;
                    }
                }

                books.Add(book);
            }

            return books.Distinct(new BookDistinctComparer()).ToList();
        }

    }
}
