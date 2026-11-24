using PowerFitness.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Reposiotory.Interfaces
{
    public interface IunitOfWork
    {
        public IgenericRepo<TEntity , int> GetRepository<TEntity>() where TEntity : BaseEntities, new();
        public IMemberRepo memberRepo { get; }
        Task<int> CompleteAysnc();
    }
}
