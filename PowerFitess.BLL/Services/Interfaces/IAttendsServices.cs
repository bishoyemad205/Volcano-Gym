using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.AttendsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PowerFitess.BLL.Services.Interfaces
{
    public interface IAttendsServices
    {
        Task<Result<IEnumerable<AttendsDto>>> GetAllAsync(CancellationToken ct = default);
        Task<Result<AttendsDto>> GetAttendsByIdAsync(int AttendId, CancellationToken ct = default);
        Task<Result<AttendsDto>> UpDateAttendAsync(UpdateAttendDto updateAttendDto, int Attendid, CancellationToken ct = default);
        Task<Result<IEnumerable<AttendsDto>>> FilterAttendByBook(AttendFilterDto attendFilterDto, CancellationToken ct = default);
        Task<Result<IEnumerable<AttendsDto>>> GetAttendanceByDateAsync(DateOnly date, CancellationToken ct = default);
        Task<Result<AttendsDto>> MarkAttendesAsync(int BookingId, CancellationToken ct = default);







    }
}
