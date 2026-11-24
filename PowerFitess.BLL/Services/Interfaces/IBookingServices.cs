using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.BookingDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Interfaces
{
    public interface IBookingServices
    { 
        Task<Result<IEnumerable<BookingDto>>> GetAllBookingAsync(CancellationToken ct = default);
        Task<Result<BookingDto>> GetBookingByIdAsync(int BookingId,CancellationToken ct = default);
        Task<Result<BookingDto>> CreatePrivateBookingAsync(CreatePrivateBookDto createPrivateBookDto, CancellationToken ct = default);
        Task<Result<BookingDto>> CreatePublicBookingAsync(CreatePublicBookDto createPublicBookDto , CancellationToken ct = default);
        Task<Result> CancelBookingAsync(int BookingId, CancellationToken ct = default);



    }
}
