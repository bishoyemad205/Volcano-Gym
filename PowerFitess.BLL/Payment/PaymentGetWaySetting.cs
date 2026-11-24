using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Payment
{
    public class PaymentGetWaySetting
    {
        public string SecretKey { get; set; } = default!;
        public string Currency { get; set; } = "USD";
    }

    public class PricingSetting
    {
        public decimal PrivateSessionPrice { get; set; }
    }
}
