using Exam.DbContexts;
using Exam.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Exam.DataSeeders
{
    internal class MemberSeed
    {
        public static bool DataSeeding(LibraryDbContext dbContext)
        {
            try
            {
                if (dbContext.Members.Any()) return false;

                var MemberData = File.ReadAllText("Members.json");
                if (string.IsNullOrWhiteSpace(MemberData)) return false;

                var Members = JsonSerializer.Deserialize<List<Member>>(MemberData, new JsonSerializerOptions { PropertyNameCaseInsensitive = true , Converters = { new JsonStringEnumConverter() } });
                if (Members is null || Members.Count == 0) return false;

                dbContext.Members.AddRange(Members);
                return dbContext.SaveChanges() > 0;

            }
            catch
            {
                return false;
            }
        }
    }
}
