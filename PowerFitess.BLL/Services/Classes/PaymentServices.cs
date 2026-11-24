using AutoMapper;
using Microsoft.Extensions.Options;
using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.PaymentDTO;
using PowerFitess.BLL.Payment;
using PowerFitess.BLL.Services.Interfaces;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Enums;
using PowerFitness.DAL.Reposiotory.Interfaces;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PaymentEntity = PowerFitness.DAL.Entities.Payment;

namespace PowerFitess.BLL.Services.Classes
{
    public class PaymentServices : IPaymentServices
    {
        private readonly IunitOfWork unitOfWork;
        private readonly IPaymentRepo paymentRepo;
        private readonly IPaymentGetAway paymentGetAway;
        private readonly IMapper mapper;
        private readonly IOptions<PaymentGetWaySetting> options;
        private readonly IOptions<PricingSetting> pricing;

        public PaymentServices(IunitOfWork UnitOfWork , IPaymentRepo paymentRepo ,IPaymentGetAway paymentGetAway , IMapper mapper , IOptions<PaymentGetWaySetting> options, IOptions<PricingSetting> pricing)
        {
            unitOfWork = UnitOfWork;
            this.paymentRepo = paymentRepo;
            this.paymentGetAway = paymentGetAway;
            this.mapper = mapper;
            this.options = options;
            this.pricing = pricing;
        }
        public async Task<Result<PaymentDto>> CreatePaymentAsync(CreatePaymentDTO createPaymentDTO, CancellationToken ct = default)
        {
            //Check Paymen tType
            var Paymentkind = createPaymentDTO.paymentType;
            decimal amount;
            if (Paymentkind is null || !Enum.IsDefined(typeof(PaymentType), Paymentkind.Value))
            {
                return Result<PaymentDto>.Fail(default!,"Invalid Payment Type");
            }

            // check Member
            var member = await unitOfWork.GetRepository<Member>().GetByIdAsync(createPaymentDTO.MemberId);
            if (member is null)
            {
                return Result<PaymentDto>.NotFound(default!, "Member Not Found");
            }

            // 3. Validate Membership or Booking

            if (Paymentkind == PaymentType.Membership)
            {
                if (createPaymentDTO.MembershipId is null)
                {
                    return Result<PaymentDto>.Fail(default!, "MembershipId is Required");
                }

                if (createPaymentDTO.BookingId is not null)
                {
                    return Result<PaymentDto>.Fail(default!, "Invalid Payment Data");
                }

                var membership = await paymentRepo.GetMembershipWithPlanAsync(createPaymentDTO.MembershipId.Value, ct);
                if (membership is null)
                {
                    return Result<PaymentDto>.NotFound(default!, "Membership Not Found");
                }

                if (membership.MemberId != createPaymentDTO.MemberId)
                {
                    return Result<PaymentDto>.Fail(default!, "Membership does not belong to this Member");
                }

                amount = pricing.Value.PrivateSessionPrice;


            }


            else if (Paymentkind == PaymentType.PrivateSession)
            {
               

                if (createPaymentDTO.BookingId is null)
                {
                    return Result<PaymentDto>.Fail(default!, "BookingId is Required");
                }
                if (createPaymentDTO.MembershipId is not null)
                {
                    return Result<PaymentDto>.Fail(default!, "Invalid Payment Data");
                }
                var booking = await paymentRepo.GetBookingWithSessionAsync(createPaymentDTO.BookingId.Value, ct);
                if (booking is null)
                {
                    return Result<PaymentDto>.NotFound(default!, "Booking Not Found");
                }
                if (booking.MemberId != createPaymentDTO.MemberId)
                {
                    return Result<PaymentDto>.Fail(default!, "Booking does not belong to this Member");
                }

                if (booking.Status == BookingStatus.Cancelled)
                {
                    return Result<PaymentDto>.Fail(default!, "Cannot pay for a cancelled booking");
                }

                if (booking.Session.SessionType != SessionType.Private)
                {
                    return Result<PaymentDto>.Fail(default!, "This booking is not a Private Session");
                }

                amount = pricing.Value.PrivateSessionPrice;

            }



            else
            {
                return Result<PaymentDto>.Fail(default!, "Invalid Payment Type");
            }

            //  Check Payment Method

            if (!Enum.IsDefined(typeof(PowerFitness.DAL.Enums.PaymentMethod), createPaymentDTO.PaymentMethod))
            {
                return Result<PaymentDto>.Fail(default!, "Invalid Payment Method");
            }

            PaymentStatus paymentStatus;

            

            if (createPaymentDTO.PaymentMethod == PowerFitness.DAL.Enums.PaymentMethod.Cash)
            {
                paymentStatus = PaymentStatus.Paid;
            }
            else
            {
                paymentStatus = PaymentStatus.Pending;
            }

            var payment = mapper.Map<PaymentEntity>(createPaymentDTO);

            payment.Amount = amount;
            payment.PaymentStatus = paymentStatus;

            if (Paymentkind == PaymentType.Membership)
            {
                payment.MembershipId = createPaymentDTO.MembershipId.Value;
            }
            else if (Paymentkind == PaymentType.PrivateSession)
            {
                payment.BookingId = createPaymentDTO.BookingId.Value;
            }

            //  Check duplicate successful payment

            var hasPaid = await paymentRepo.HasSuccessfulPaymentAsync(createPaymentDTO.MembershipId, createPaymentDTO.BookingId, ct);

            if (hasPaid)
            {
                return Result<PaymentDto>.Fail(default!, "Payment has already been completed");
            }


            var paymentMapper = mapper.Map<PaymentEntity>(createPaymentDTO);

            payment.Amount = amount;
            payment.PaymentStatus = createPaymentDTO.PaymentMethod == PowerFitness.DAL.Enums.PaymentMethod.Cash
                    ? PaymentStatus.Paid
                    : PaymentStatus.Pending;

            if (Paymentkind == PaymentType.Membership)
            {
                payment.MembershipId = createPaymentDTO.MembershipId!.Value;
                payment.BookingId = null;
            }
            else
            {
                payment.BookingId = createPaymentDTO.BookingId!.Value;
                payment.MembershipId = null;
            }



            // Stripe Payment Intent for Visa

            string? clientSecret = null;

            if (createPaymentDTO.PaymentMethod == PowerFitness.DAL.Enums.PaymentMethod.Visa)
            {
                try
                {
                    var intent = await paymentGetAway.CreatePaymentIntentAsync(amount, options.Value.Currency, ct);

                    payment.TransactionReference = intent.PaymentIntentId;
                    clientSecret = intent.ClientSecret;
                }
                catch (StripeException)
                {
                    return Result<PaymentDto>.Fail(
                        default!, "Unable to create payment through Stripe");
                }
            }

            // Save Payment
            unitOfWork.GetRepository<PaymentEntity>().Add(payment);

            await unitOfWork.CompleteAysnc();

            // 9. Map response
            var result = mapper.Map<PaymentDto>(payment);

            result.ClientSecret = clientSecret;

            return Result<PaymentDto>.ok(result);


        }










        public async Task<Result<IEnumerable<PaymentDto>>> FilterPaymentAsync(PaymentFilterDto filter, CancellationToken ct = default)
        {
            var payments = await paymentRepo.FilterPaymentAsync(filter.PaymentType, filter.PaymentMethod, filter.PaymentStatus, ct);
            if (!payments.Any())
            {
                return Result<IEnumerable<PaymentDto>>.NotFound(default!, "No Payments Found");
            }
            var result = mapper.Map<IEnumerable<PaymentDto>>(payments);
            return Result<IEnumerable<PaymentDto>>.ok(result);


        }

        public async Task<Result<IEnumerable<PaymentDto>>> GetAllPaymentAsync(CancellationToken ct = default)
        {
          var payment = await paymentRepo.GetAllPaymentAsync(ct);
            if (!payment.Any())
            {
                return Result<IEnumerable<PaymentDto>>.NotFound(default!, "Not Found Any Payment");
            }
            var PaymentMapper = mapper.Map<IEnumerable<PaymentDto>>(payment);
            return Result<IEnumerable<PaymentDto>>.ok(PaymentMapper);
        }

        public async Task<Result<IEnumerable<PaymentDto>>> GetAllPaymentByMemberAsync(int memberId, CancellationToken ct = default)
        {
            var member = await unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);
            if (member is null)
            {
                return Result<IEnumerable<PaymentDto>>.NotFound(default!, "Member is Not Found");
            }
            var payment = await paymentRepo.GetAllPaymentByMember(memberId, ct);
            if (!payment.Any())
            {
                return Result<IEnumerable<PaymentDto>>.NotFound(default!, "No Payments Found For This Member");
            }
            var result = mapper.Map<IEnumerable<PaymentDto>>(payment);
            return Result<IEnumerable<PaymentDto>>.ok(result);
        }
                            
        public async Task<Result<PaymentDto>> GetPaymentByIdAsync(int paymentId, CancellationToken ct = default)
        {
            var payment = await paymentRepo.GetPageDataPaymentDetails(paymentId, ct);
            if (payment is null)
            {
                return Result<PaymentDto>.NotFound(default!, "No Found Payment");
            }
            var result = mapper.Map<PaymentDto>(payment);
            return Result<PaymentDto>.ok(result);
        }
    }
} 