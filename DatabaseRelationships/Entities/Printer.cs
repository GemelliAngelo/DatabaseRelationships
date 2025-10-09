using Microsoft.Data.SqlClient;
using System.Data;
using System.Text;

namespace DatabaseRelationships.Entities
{
    internal static class Printer
    {
        private static readonly string _connectionString = "Server=localhost;Database=LibraryDb;User Id=sa;Password=bitspa.1;TrustServerCertificate=true";

        /// <summary>
        /// Retrieves a collection of books along with their associated categories, authors, and details.
        /// </summary>
        /// <remarks>This method queries the database to retrieve information about books, including their
        /// categories,  authors, ISBN, and publication dates. Each book may have multiple authors, and the method
        /// ensures  that all authors are associated with the correct book in the returned collection.</remarks>
        /// <returns>A dictionary where the key is the book's unique identifier, and the value is a <see cref="Book"/> object
        /// containing the book's details, category, and associated authors.</returns>
        /// <exception cref="Exception">Thrown if no records are found in the database.</exception>
        internal static Dictionary<int, Book> GetBooks()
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

        /// <summary>
        /// Retrieves a list of books, including their categories, authors, and additional details, from the database.
        /// </summary>
        /// <remarks>This method executes a SQL query to fetch book data, including associated categories,
        /// authors, and book details. Each book in the returned list includes its category and a collection of authors.
        /// If multiple authors are associated with the same book, they are grouped under the book's <see
        /// cref="Book.Authors"/> property.</remarks>
        /// <returns>A list of <see cref="Book"/> objects, each containing details about the book, its category, and its authors.</returns>
        /// <exception cref="Exception">Thrown if no records are found in the database.</exception>
        internal static List<Book> GetBooksLinq()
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
