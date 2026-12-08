
using GymMangmentSystem.Entities;
using GymMangmentSystem.Reprositories.Interfaces;
using GymMngementSystem.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymMangmentSystem.Reprositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext): base(dbContext)
        {
            _dbContext = dbContext;
        }

       
    }
}