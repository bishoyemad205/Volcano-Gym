using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Reposiotory.Interfaces
{
    public interface IAttendRepo
    {
        Task<IEnumerable<Booking>> GetAttendanceByDateAsync(DateOnly date, CancellationToken ct = default);
        Task<IEnumerable<Attend>> GetPageDataAsync(CancellationToken ct = default);
        Task<Attend?> GetDetailsAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<Booking>> FilterAttendByBookAsync(DateOnly? Date , AttendsStatus? Status, string MemberName, CancellationToken ct = default);

    }
}
