using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.TrainerDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Interfaces
{
    public interface ITrainerServices
    {
        Task<Result<IEnumerable<TrainerDto>>> GetAllAsync(CancellationToken ct  = default);
        Task<Result<TrainerDto>> GetTrainerByIdAsync(int TrainerId, CancellationToken ct = default);
        Task<Result<TrainerDto>> DeleteAsync(int Trainerid, CancellationToken ct = default);
        Task<Result<TrainerDto>> UpDateAsync(UpDateTrainerDto upDateTrainerDto, int trainerid, CancellationToken ct = default);
        Task<Result<TrainerDto>> CreateTrainerAsync(CreateTrainerDto createTrainerDto, CancellationToken ct = default);
        Task<Result<IEnumerable<TrainerDto>>> FilterTrainer(TrainerFilterDto trainerFilterDto,CancellationToken ct = default);
    }
}
