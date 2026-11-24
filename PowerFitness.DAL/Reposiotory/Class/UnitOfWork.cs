using Microsoft.EntityFrameworkCore.Metadata.Internal;
using PowerFitness.DAL.Data;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Reposiotory.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Reposiotory.Class
{
    public class UnitOfWork : IunitOfWork
    {
        private readonly PoweFitnesDbContext dbContext;
        private readonly Dictionary<string, object> _repo = [];

        public UnitOfWork( PoweFitnesDbContext dbContext )
        {
            this.dbContext = dbContext;
            this.memberRepo = new MemberRepo(dbContext);
            this.sessionRepo = new SessionRepo(dbContext);
        }

        public IMemberRepo memberRepo { get; }
        public ISessionRepo sessionRepo { get; }

        public async Task<int> CompleteAysnc()
        {
            return await dbContext.SaveChangesAsync();
        }


        public IgenericRepo<TEntity, int> GetRepository<TEntity>() where TEntity : BaseEntities, new()
        {
           var typeName = typeof(TEntity).Name;
            if(_repo.TryGetValue(typeName , out object OldRepository))
            {

                return (IgenericRepo<TEntity,int>)OldRepository;
            }
            var NewRepo = new GenericRepo<TEntity , int>(dbContext);
            _repo[typeName] = NewRepo;
            return NewRepo;
        }
    }
}
