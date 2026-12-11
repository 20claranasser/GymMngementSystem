
using GymMangmentSystem.Entities;
using GymMangmentSystem.Reprositories.Interfaces;
using GymMngementSystem.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymMangmentSystem.Reprositories.Classes
{
    public class GenericRepository<TEntity>
        : IGenericRepository<TEntity>
        where TEntity : BaseEntitiy<int>
    {
        private readonly GymDbContext _dbContext;

        public GenericRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> AddAsync(
            TEntity entity,
            CancellationToken ct = default)
        {
            await _dbContext.Set<TEntity>().AddAsync(entity, ct);

            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<bool> AnyAsync(
            Expression<Func<TEntity, bool>> predicate,
            CancellationToken ct = default)
        {
            return await _dbContext.Set<TEntity>()
                .AnyAsync(predicate, ct);
        }

        public async Task<int> DeleteAsync(
            TEntity entity,
            CancellationToken ct = default)
        {
            _dbContext.Set<TEntity>().Remove(entity);

            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<TEntity?> FirstOrDefaultAsync(
            Expression<Func<TEntity, bool>> predicate,
            bool tracking = false,
            CancellationToken ct = default)
        {
            var query = _dbContext.Set<TEntity>().AsQueryable();

            if (!tracking)
                query = query.AsNoTracking();

            return await query.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(
            CancellationToken ct = default)
        {
            return await _dbContext.Set<TEntity>()
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(
            int id,
            CancellationToken ct = default)
        {
            return await _dbContext.Set<TEntity>()
                .FindAsync(new object[] { id }, ct);
        }

        public async Task<int> CountAsync(
            Expression<Func<TEntity, bool>>? predicate = null,
            CancellationToken ct = default)
        {
            var query = _dbContext.Set<TEntity>().AsNoTracking();

            return predicate is null
                ? await query.CountAsync(ct)
                : await query.CountAsync(predicate, ct);
        }

        public async Task<int> UpdateAsync(
            TEntity entity,
            CancellationToken ct = default)
        {
            _dbContext.Set<TEntity>().Update(entity);

            return await _dbContext.SaveChangesAsync(ct);
        }
    }
}