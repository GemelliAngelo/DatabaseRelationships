using DatabaseRelationships.Entities;
using System.Text.Json;

namespace DatabaseRelationships
{
    internal class Program
    {

        static void Main(string[] args)
        {
            var books = Printer.GetBooks();
            foreach (KeyValuePair<int, Book> book in books)
            {
                Console.WriteLine("---------------------------------------");
                Console.WriteLine(JsonSerializer.Serialize(book.Value));
            }

            Console.WriteLine("---------------------------------------");

            var booksLinq = Printer.GetBooksLinq();
            foreach (var book in books)
            {
                Console.WriteLine("---------------------------------------");
                Console.WriteLine(JsonSerializer.Serialize(book));
            }
        }


    }
}
