using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PowerFitess.BLL.Dtos.PaymentDTO;
using PowerFitess.BLL.Services.Interfaces;
using System.Buffers.Text;

namespace PowerFitnes.Controllers
{

    public class PaymentController : BaseContrllers
    {
        private readonly IPaymentServices paymentServices;

        public PaymentController(IPaymentServices paymentServices )
        {
            this.paymentServices = paymentServices;
        }
        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<IEnumerable<PaymentDto>>> GetAllPaymentAsync(CancellationToken ct = default)
        { 
          var payment = await paymentServices.GetAllPaymentAsync(ct);   
            return ToActionResult(payment);
        }

        [HttpGet("member/{memberId:int}")]
        [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<ActionResult<IEnumerable<PaymentDto>>> GetAllPaymentByMemberAsync([FromRoute]int memberId, CancellationToken ct = default)
        {
            var payment = await paymentServices.GetAllPaymentByMemberAsync(memberId, ct);
            return ToActionResult(payment);
        }


        [HttpGet("filter")]
        [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<ActionResult<IEnumerable<PaymentDto>>> FilterPaymentAsync([FromQuery]PaymentFilterDto paymentFilterDto, CancellationToken ct = default)
        {
            var payment = await paymentServices.FilterPaymentAsync(paymentFilterDto, ct);
            return ToActionResult(payment);
        }
        [HttpPost]
        [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<ActionResult<PaymentDto>> CreatePaymentAsync([FromBody]CreatePaymentDTO createPaymentDTO, CancellationToken ct = default)
        {
            var payment = await paymentServices.CreatePaymentAsync(createPaymentDTO, ct);
            return ToActionResult(payment);
        }


    }
}
