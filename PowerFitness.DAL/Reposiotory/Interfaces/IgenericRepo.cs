using PowerFitness.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Reposiotory.Interfaces
{
    public interface IgenericRepo<TEntity, TKey> where TEntity : BaseEntities 
    {
        Task<IEnumerable<TEntity>> GetAllAsync(bool istracked, CancellationToken ct = default);
        Task<TEntity> GetByIdAsync(int Id, CancellationToken ct = default);
        void Add(TEntity entity);
        void UpDate(TEntity entity );
        Task Delete(int id);
        Task<TEntity>? FirstOrDefault(Expression<Func<TEntity, bool>> expression, bool istracted = false, CancellationToken ct = default);
        Task<bool>? AnyAsync(Expression<Func<TEntity, bool>> expression, CancellationToken ct = default);
        Task<int> CompleteAysnc();
        Task<IEnumerable<TEntity>>? IncludeAsync(Expression<Func<TEntity, object>> Includes, CancellationToken ct = default);
       
    }
    
  
}
