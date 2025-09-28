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
    internal class AuthorSeed
    {
        public static bool DataSeeding(LibraryDbContext dbContext)
        {

            try
            {
                if (dbContext.Authors.Any()) return false;

                var AuthorData = File.ReadAllText("Authors.json");
                if (string.IsNullOrWhiteSpace(AuthorData)) return false;

                var Authors = JsonSerializer.Deserialize<List<Author>>(AuthorData, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (Authors is null || Authors.Count == 0) return false;

                dbContext.Authors.AddRange(Authors);
                return dbContext.SaveChanges() > 0;

            }
            catch
            {
                return false;
            }
        }
    }
}
