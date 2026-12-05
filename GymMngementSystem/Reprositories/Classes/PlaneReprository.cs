using GymMangmentSystem.Entities;
using GymMangmentSystem.Reprositories.Interfaces;
using GymMngementSystem.Contexts;
using Microsoft.EntityFrameworkCore;

namespace GymMangmentSystem.Reprositories.Classes
{
    public class PlanRepository : GenericRepository<Plan> ,IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext) :base(dbContext)
        {
            _dbContext = dbContext;
        }

        

    }
}