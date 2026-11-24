using Microsoft.Extensions.Options;
using PowerFitess.BLL.Services.Interfaces;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Payment
{
    public class StripePaymentGetAway : IPaymentGetAway
    {
        public StripePaymentGetAway(IOptions<PaymentGetWaySetting> options)
        {
           StripeConfiguration.ApiKey = options.Value.SecretKey;
        }
        private readonly PaymentIntentService paymentIntentService = new();
        public async Task<PaymentIntentResult> CreatePaymentIntentAsync(decimal amount, string currency, CancellationToken ct = default)
        {
            var intentOptions = new PaymentIntentCreateOptions
            {
                Amount = (long)(amount * 100),
                Currency = currency,
                AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions
                {
                    Enabled = true
                }                 

            };
            var intent = await paymentIntentService.CreateAsync(intentOptions);
            return new PaymentIntentResult(intent.Id, intent.ClientSecret);
        }

        public async Task<PaymentIntentResult> UpDatePaymentIntent(string PaymentIntentId, decimal amount, CancellationToken ct = default)
        {
            var IntentOPtions = new PaymentIntentUpdateOptions
            {
                Amount = (long)amount,

            };
            var intent = await paymentIntentService.UpdateAsync(PaymentIntentId, IntentOPtions);

            return new PaymentIntentResult(intent.Id, intent.ClientSecret);
        }
    }
}
