using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.SessionDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Interfaces
{
    public interface ISessionServices
    {
        Task<Result<IEnumerable<SessionDto>>> GetAllSessionAsync(CancellationToken ct = default);
        Task<Result<SessionDto>> GetSessionById(int sessionId, CancellationToken ct = default);
        Task<Result<SessionDto>> CreateSessionAsnc(CreateSessionDto createSessionDto, CancellationToken ct = default);
        Task<Result<SessionDto>>UpDateSessionAsync(UpDateSessionDto upDateSessionDto , int sessionId, CancellationToken ct = default);
        Task<Result> DeleteAsync(int sessionId, CancellationToken ct = default);


    }
}
