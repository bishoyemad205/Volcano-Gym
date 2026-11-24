using PowerFitness.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Reposiotory.Interfaces
{
    public interface IBookingRepo
    {
        Task<IEnumerable<Booking>> GetPageDataAsync(CancellationToken ct = default);
        Task<Booking?> GetDetailsAsync(int id, CancellationToken ct = default);
        Task<Trainer?> GetTrainerAvailabilty(int trainerid, CancellationToken ct = default);
        Task<bool> HasTrainerConfilctAsync(int TrainerId, DateTime startDate, DateTime endDate, CancellationToken ct = default);


    }
}
