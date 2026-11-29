using GymMangmentSystem.Entities;
using GymMangmentSystem.Reprositories.Interfaces;
using GymMngementSystem.Contexts;
using Microsoft.EntityFrameworkCore;

namespace GymMangmentSystem.Reprositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        async Task<Plan?> IPlanRepository.GetByIdAsync(
    int id,
    CancellationToken ct)
        {
            return await _dbContext.Plans.FindAsync(new object[] { id }, ct);
        }

        async Task<int> IPlanRepository.UpdateAsync(CancellationToken ct)
        {
            try 
            {
                return await _dbContext.SaveChangesAsync(ct); 
            }
            catch(DbUpdateException ex) 
            {
                Console.WriteLine(ex);
                return 0;
            }
           
        }

        async Task<IEnumerable<Plan>> IPlanRepository.GetALLAsync(CancellationToken ct)
        {
            return await _dbContext.Plans.ToListAsync(ct);
        }

    }
}