using Exam.DbContexts;
using Exam.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Exam.DataSeeders
{
    internal class BookSeed
    {
        public static bool DataSeeding(LibraryDbContext dbContext)
        {

            try
            {
                if (dbContext.Books.Any()) return false;

                var BookData = File.ReadAllText("Books.json");
                if (string.IsNullOrWhiteSpace(BookData)) return false;

                var Books = JsonSerializer.Deserialize<List<Book>>(BookData, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (Books is null || Books.Count == 0) return false;

                dbContext.Books.AddRange(Books);
                return dbContext.SaveChanges() > 0;

            }
            catch
            {
                return false;
            }
        }
    }
}
