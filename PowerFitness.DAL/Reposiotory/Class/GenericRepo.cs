using Microsoft.EntityFrameworkCore;
using PowerFitness.DAL.Data;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Reposiotory.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Reposiotory.Class
{
    public class GenericRepo<TEntity, TKey> : IgenericRepo<TEntity, TKey> where TEntity : BaseEntities
    {
        protected readonly PoweFitnesDbContext dbContext;
        private readonly DbSet<TEntity>_set;
        public GenericRepo(PoweFitnesDbContext _dbContext  )
        {
            dbContext = _dbContext;
            _set = dbContext.Set<TEntity>(); 
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(bool istracked, CancellationToken ct = default)
        {
            var item = istracked ? dbContext.Set<TEntity>(): dbContext.Set<TEntity>().AsNoTracking();
           return await item.ToListAsync();
        }

        public  async Task<TEntity> GetByIdAsync(int Id, CancellationToken ct = default)
        {
            var item = await  dbContext.Set<TEntity>().FirstOrDefaultAsync(i => i.Id == Id , ct);
            return item;

        }


        public void Add(TEntity entity)
        {
            dbContext.Set<TEntity>().Add(entity);
        }
        public void UpDate(TEntity entity)
        {
            dbContext.Set<TEntity>().Update(entity);
        }

        public async Task Delete(int id)
        {
            var item = await dbContext.Set<TEntity>().FirstOrDefaultAsync(i => i.Id == id);
            if(item != null)
            {
                dbContext.Remove(item);
            }
        }

        public async Task<bool>? AnyAsync(Expression<Func<TEntity, bool>> expression, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().AnyAsync(expression, ct);
        }


        public async Task<TEntity?> FirstOrDefault(Expression<Func<TEntity, bool>> expression, bool istracted = false, CancellationToken ct = default)
        {
            var item = istracted ? dbContext.Set<TEntity>() : dbContext.Set<TEntity>().AsNoTracking();
            return await item.FirstOrDefaultAsync(expression, ct);
        }

        public async Task<int> CompleteAysnc()
        {
            return await dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<TEntity>>? IncludeAsync(Expression<Func<TEntity, object>> Includes, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().Include(Includes).ToListAsync(ct);
           
        }
    }
}
