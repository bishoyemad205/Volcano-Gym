using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.HealthProfileDTO;
using PowerFitness.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Interfaces
{
    public interface IhealthProfileServicescs
    {
        Task<Result<HealthProfileDTo>> CreateHealthProfileAsync(int id, CreateHealthProfileDTO createHealthProfileDTO, CancellationToken ct = default);
        Task<Result<HealthProfileDTo>> UpDateHealthProfile(UpdateHealthProfileDTO updateHealthProfileDTO, int id, CancellationToken ct = default);

    }
}
