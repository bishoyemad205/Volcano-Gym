using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.BookingDTO
{
    public class BookingDto
    {


        public int Id { get; set; }

        public BookingStatus Status { get; set; }

        public DateTime? CancelledAt { get; set; }

        // Member
        public int MemberId { get; set; }
        public string MemberName { get; set; } = default!;
        public string? MemberPhoto { get; set; }

        // Session
        public int SessionId { get; set; }
        public string SessionTitle { get; set; } = default!;
        public string sessionName { get; set; } = default!;
        public string TrainerName { get; set; } = default!;
        public string CategoryName { get; set; } = default!;

        // Booking Information
        public string BookedBy { get; set; } = default!;

        // Session Schedule
        public DateTime StartDateTime { get; set; }
        public Duration Duration { get; set; }

        // Payment
        public PaymentMethod? PaymentMethod { get; set; }


    }
}
