using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.AttendsDTO
{
    public class AttendsDto
    {
        public int BookingId { get; set; }

        public string MemberName { get; set; } = default!;

        public string SessionName { get; set; } = default!;

        public DateTime SessionTime { get; set; }

        public DateTime? CheckinTime { get; set; }

        public AttendsStatus Status { get; set; }

        public string? Note { get; set; }



    }
}
