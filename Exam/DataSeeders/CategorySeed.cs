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
    internal class CategorySeed
    {
        public static bool DataSeeding(LibraryDbContext dbContext)
        {

            try
            {
                if (dbContext.Categories.Any()) return false;

                var CategoryData = File.ReadAllText("Categories.json");
                if (string.IsNullOrWhiteSpace(CategoryData)) return false;

                var Categories = JsonSerializer.Deserialize<List<Category>>(CategoryData, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (Categories is null || Categories.Count == 0) return false;

                dbContext.Categories.AddRange(Categories);
                return dbContext.SaveChanges() > 0;

            }
            catch
            {
                return false;
            }
        }
    }
}
