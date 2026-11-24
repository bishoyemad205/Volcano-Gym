using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.MembeDTO
{
    public class MemberDTO
    {
        public int Id { get; set; }
        public string? Photo { get; set; }
        public string? Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Gender { get; set; } = default!;
        public string Goal { get; set; } = default!; 

        public DateOnly DateOfBirth { get; set; } = default!;
        public string Street { get; set; } = default!;
        public string City { get; set; } = default!;
        public string BuildingNumber { get; set; } = default!;

        public string? PlanName { get; set; } = default!;
        public string? MembershipStartDate { get; set; } = default!;
        public string? MembershipEndDate { get; set; } = default!;
    }
}
