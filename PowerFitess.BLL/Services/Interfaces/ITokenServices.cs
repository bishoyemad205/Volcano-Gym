using PowerFitess.BLL.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Interfaces
{
    public interface ITokenServices
    {
        string CreateToken(string userid, string Email, string username, IReadOnlyList<string> roles);
    }
}
