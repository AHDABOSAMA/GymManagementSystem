using GymManegementDAL.Data.Contexts;
using GymManegementDAL.Entities;
using GymManegementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManegementDAL.Repositories.Classes
{
    internal class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;
        public PlanRepository (GymDbContext dbcontext)
        {
            _dbContext = dbcontext;
        }


        public IEnumerable<Plan> GetAll() => _dbContext.Plans.ToList();


        public Plan? GetById(int Id) => _dbContext.Plans.Find(Id);

        public int Update(Plan plan)
        {
            _dbContext.Plans.Update(plan);
            return _dbContext.SaveChanges();
        }
    }
}
