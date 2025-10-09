using DatabaseRelationships.Entities;
using System.Text.Json;

namespace DatabaseRelationships
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var books = Printer.GetBooks();
            Console.WriteLine("Tutti i libri:\n------------------------------");
            foreach (KeyValuePair<int, Book> book in books)
            {
                Console.WriteLine(JsonSerializer.Serialize(book.Value));
                Console.WriteLine("------------------------------");
            }


            var booksLinq = Printer.GetBooksLinq();
            Console.WriteLine("\nTutti i libri:\n------------------------------");
            foreach (var book in books)
            {
                Console.WriteLine(JsonSerializer.Serialize(book.Value));
                Console.WriteLine("------------------------------");
            }
        }
    }
}
