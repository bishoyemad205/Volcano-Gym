using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Reposiotory.Interfaces
{
    public interface ITrainerRepo
    {
        Task<IEnumerable<Trainer>> GetPageAsync (CancellationToken ct = default);
        Task<Trainer> GetDetailsAsync(int TrainerId, CancellationToken ct = default);
        Task<IEnumerable<Trainer>> FilterTrainerBySpeciality(Specialties? specialties, CancellationToken ct = default);
        Task<Trainer?> GetTrainerAvailabilty(int trainerid, CancellationToken ct = default);
    }
}
