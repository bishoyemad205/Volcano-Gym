using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.HealthRecordDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Interfaces
{
    public interface IHealthRecordServices
    {
        Task<Result<HealthRecoedDTO>> GetHealthRecordByIdAsync(int recordid, CancellationToken ct = default);
        Task<Result<HealthRecoedDTO>> CreateHealthRecord(int memberid,CreateHealthRecordDTO createHealthRecordDTO, CancellationToken ct = default);
        Task<Result<HealthRecoedDTO>> UpdateHealthRecord(UpDateHealthRecordDto upDateHealthRecordDto, int id, CancellationToken ct = default);
    }
}
