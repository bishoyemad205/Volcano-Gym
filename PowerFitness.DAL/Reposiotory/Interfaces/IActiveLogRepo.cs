using PowerFitness.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Reposiotory.Interfaces
{
    public interface IActiveLogRepo
    {
        Task<(List<ActiveLOg> Items, int Total)> GetPageAsync(ActivityLogFilter filter, int page, int pageSize, CancellationToken ct = default);


    }
}
