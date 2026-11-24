using PowerFitness.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Reposiotory.Interfaces
{
    public interface IMemberRepo : IgenericRepo<Member , int>
    {
        Task<IEnumerable<Member>> GetPageDataAsync(CancellationToken ct = default);
        Task<Member?> GetDetailsAsync(int id, CancellationToken ct = default);
    }
}
