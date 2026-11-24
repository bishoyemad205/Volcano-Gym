using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PowerFitess.BLL.Dtos.BookingDTO;
using PowerFitess.BLL.Services.Classes;
using PowerFitess.BLL.Services.Interfaces;

namespace PowerFitnes.Controllers
{

    public class BookingController : BaseContrllers
    {
        private readonly IBookingServices bookingServices;
        private readonly ILogger<BookingController> logger;

        public BookingController(IBookingServices bookingServices, ILogger<BookingController> logger)
        {
            this.bookingServices = bookingServices;
            this.logger = logger;
        }
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<BookingDto>>> GetAllBookingAsync(CancellationToken ct = default)
        {
            var booking = await bookingServices.GetAllBookingAsync(ct);
            return ToActionResult(booking);
        }

        [HttpGet("{bookingId:int}")]
        [Authorize]
        public async Task<ActionResult<BookingDto>> GetBookingByIdAsync(int BookingId, CancellationToken ct = default)
        {
            var booking = await bookingServices.GetBookingByIdAsync(BookingId, ct);
            return ToActionResult(booking);
        }

        [HttpPost("private")]
        [Authorize]
        public async Task<ActionResult<BookingDto>> CreatePrivateBookingAsync(CreatePrivateBookDto createPrivateBookDto, CancellationToken ct = default)
        { 
         var privatebook = await bookingServices.CreatePrivateBookingAsync(createPrivateBookDto, ct);
            return ToActionResult(privatebook);
        }


        [HttpPost("public")]
        [Authorize]
        public async Task<ActionResult<BookingDto>> CreatePublicBookingAsync( CreatePublicBookDto createPublicBookDto, CancellationToken ct = default)
        {
            var publicebook = await bookingServices.CreatePublicBookingAsync(createPublicBookDto, ct);
            return ToActionResult(publicebook);
        }

        [HttpPatch("{bookingId:int}/cancel")]
        [Authorize]
        public async Task<ActionResult<BookingDto>> CancelBookingSync(int bookingid, CancellationToken ct = default)
        {
            var book = await bookingServices.CancelBookingAsync(bookingid, ct);
            return ToActionResult(book);
        }
    }
}
