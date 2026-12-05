
using GymMangmentSystem.Entities;
using GymMangmentSystem.Reprositories.Interfaces;
using GymMngementSystem.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymMangmentSystem.Reprositories.Classes
{
    public class MemberRepository : GenericRepository<Member> ,IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext) : base(dbContext) 
        {
            _dbContext = dbContext;
        }

       }
}
