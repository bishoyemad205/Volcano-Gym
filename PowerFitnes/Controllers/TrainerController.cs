using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PowerFitess.BLL.Dtos.TrainerDto;
using PowerFitess.BLL.Services.Interfaces;

namespace PowerFitnes.Controllers
{
  
    public class TrainerController : BaseContrllers
    {
        private readonly ITrainerServices trainerServices;
        private readonly ILogger<TrainerController> logger;

        public TrainerController(ITrainerServices trainerServices , ILogger<TrainerController> logger)
        {
            this.trainerServices = trainerServices;
            this.logger = logger;
        }


        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<TrainerDto>>> GetAllTrainerAsync(CancellationToken ct = default)
        { 
          var trainer = await trainerServices.GetAllAsync(ct);
            return ToActionResult(trainer);
        }

        [HttpGet("{Trainerid:int}")]
        [Authorize]
        public async Task<ActionResult<TrainerDto>>GetTrainerById (int Trainerid,CancellationToken ct = default)
        {
            var trainer = await trainerServices.GetTrainerByIdAsync(Trainerid,ct);
            return ToActionResult(trainer);
        }


        [HttpPost]
        [Authorize]
        public async Task<ActionResult<TrainerDto>> CreateTraineAsync([FromBody]CreateTrainerDto createTrainerDto, CancellationToken ct = default)
        {
            var trainer = await trainerServices.CreateTrainerAsync(createTrainerDto, ct);
            return ToActionResult(trainer);
        }

        [HttpPut("{TrainerId:int}")]
        [Authorize]
        public async Task<ActionResult<TrainerDto>> UpDateTranerAsync([FromRoute] int TrainerId,[FromBody]UpDateTrainerDto upDateTrainerDto, CancellationToken ct = default)
        {
            var trainer = await trainerServices.UpDateAsync(upDateTrainerDto, TrainerId, ct);
            return ToActionResult(trainer);
        }

        [HttpDelete("{TrainerId:int}")]
        [Authorize]
        public async Task<ActionResult<TrainerDto>> DeleteTrainerAsync([FromRoute] int TrainerId, CancellationToken ct = default)
        {
            var trainer = await trainerServices.DeleteAsync( TrainerId, ct);
            return ToActionResult(trainer);
        }

        [HttpGet("filter")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<TrainerDto>>> FilterTrainerAsync(TrainerFilterDto trainerFilterDto, CancellationToken ct = default)
        {
            var trainer = await trainerServices.FilterTrainer(trainerFilterDto, ct);
            return ToActionResult(trainer);
        }


    }
}
