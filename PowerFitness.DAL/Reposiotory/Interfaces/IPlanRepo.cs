using PowerFitness.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Reposiotory.Interfaces
{
    public interface IPlanRepo
    {
        Task<Plan?> GetDetailsAsync(int id, CancellationToken ct = default);
    }
}
