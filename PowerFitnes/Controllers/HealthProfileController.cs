using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PowerFitess.BLL.Dtos.HealthProfileDTO;
using PowerFitess.BLL.Dtos.HealthRecordDTO;
using PowerFitess.BLL.Services.Interfaces;

namespace PowerFitnes.Controllers
{
  
    public class HealthProfileController : BaseContrllers
    {
        private readonly IHealthRecordServices healthRecordServices;
        private readonly IhealthProfileServicescs ihealthProfileServicescs;

        public HealthProfileController(IHealthRecordServices healthRecordServices , IhealthProfileServicescs ihealthProfileServicescs)
        {
            this.healthRecordServices = healthRecordServices;
            this.ihealthProfileServicescs = ihealthProfileServicescs;
        }
        [HttpGet("{Healthrecordid :int}")]
        [Authorize]
        public async Task<ActionResult<HealthRecoedDTO>> GetHealthRecordByIdAsync(int Healthrecordid, CancellationToken ct = default)
        {
            var record = await healthRecordServices.GetHealthRecordByIdAsync(Healthrecordid ,ct);
            return ToActionResult(record);
        }


        [HttpGet("{Healthrecordid :int} / CreateHealthRecord")]
        [Authorize]
        public async Task<ActionResult<HealthRecoedDTO>> CreateHealthRecordAsync(int Healthrecordid,CreateHealthRecordDTO createHealthRecordDTO, CancellationToken ct = default)
        {
            var record = await healthRecordServices.CreateHealthRecord(Healthrecordid, createHealthRecordDTO, ct);
            return ToActionResult(record);
        }

        [HttpPut("{Healthrecordid :int} / UpDateHealthRecord")]
        [Authorize]
        public async Task<ActionResult<HealthRecoedDTO>> UpDateHealthRecordAsync(int Healthrecordid, UpDateHealthRecordDto upDateHealthRecordDto, CancellationToken ct = default)
        {
            var record = await healthRecordServices.UpdateHealthRecord(upDateHealthRecordDto, Healthrecordid, ct);
            return ToActionResult(record);
        }

        /*=========================================================================*/



        [HttpGet("{HealtheProfileid :int} / CreateHealthProfile")]
        [Authorize]
        public async Task<ActionResult<HealthProfileDTo>> CreateHealthProfileAsync(int HealtheProfileid,  CreateHealthProfileDTO createHealthProfileDTO, CancellationToken ct = default)
        {
            var record = await ihealthProfileServicescs.CreateHealthProfileAsync(HealtheProfileid, createHealthProfileDTO, ct);
            return ToActionResult(record);
        }

        [HttpPut("{HealtheProfileid :int} / UpDateHealthProfile")]
        [Authorize]
        public async Task<ActionResult<HealthProfileDTo>> UpDateHealthProfileAsync(int HealtheProfileid,  UpdateHealthProfileDTO updateHealthProfileDTO, CancellationToken ct = default)
        {
            var record = await ihealthProfileServicescs.UpDateHealthProfile(updateHealthProfileDTO, HealtheProfileid, ct);
            return ToActionResult(record);
        }
    }
}
