using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.IdentityDTO
{
    public class AdminDto
    {
        public string Id { get; set; } = default!;
        public string DisplayName { get; set; } = default!;
        public string UserName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public string Token { get; set; } = default!;
        public IList<string> Roles { get; set; } = new List<string>();
    }
}
