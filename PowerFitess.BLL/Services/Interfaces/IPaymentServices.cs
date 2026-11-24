using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.PaymentDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Interfaces
{
    public interface IPaymentServices
    {
        Task<Result<PaymentDto>> CreatePaymentAsync(CreatePaymentDTO createPaymentDTO, CancellationToken ct = default);

        Task<Result<PaymentDto>> GetPaymentByIdAsync(int paymentId, CancellationToken ct = default);

        Task<Result<IEnumerable<PaymentDto>>> GetAllPaymentAsync(CancellationToken ct = default);

        Task<Result<IEnumerable<PaymentDto>>> GetAllPaymentByMemberAsync(int memberId, CancellationToken ct = default);


        Task<Result<IEnumerable<PaymentDto>>> FilterPaymentAsync(PaymentFilterDto filter, CancellationToken ct = default);


    }
}
