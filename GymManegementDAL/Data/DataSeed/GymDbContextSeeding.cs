using GymManegementDAL.Data.Contexts;
using GymManegementDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GymManegementDAL.Data.DataSeed
{
    public class GymDbContextSeeding
    {
        public static bool SeedData(GymDbContext dbcontext)
        {
            try
            {
                var HasPlans = dbcontext.Plans.Any();
                var HasCategories = dbcontext.Categories.Any();
                if (HasPlans && HasCategories) return false;
                if (!HasPlans)
                {
                    var Plans = LoudDataFromJsonFile<Plan>("plans.json");
                    if (Plans.Any())
                        dbcontext.Plans.AddRange(Plans);

                }
                if (!HasCategories)
                {
                    var Categories = LoudDataFromJsonFile<Category>("categories.json");
                    if (Categories.Any())
                        dbcontext.Categories.AddRange(Categories);
                }
                return dbcontext.SaveChanges() > 0;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seeding Failed: {ex}");
                return false;
            }

        }

        private static List<T> LoudDataFromJsonFile<T>(string FileName)
        {
            var FilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Files", FileName);
            if (!File.Exists(FilePath)) throw new FileNotFoundException();
            string Data = File.ReadAllText(FilePath);
            var Options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<List<T>>(Data, Options) ?? new List<T>();
        }
    }
}
