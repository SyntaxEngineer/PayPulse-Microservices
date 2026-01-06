using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayPulse.Contracts
{
    
        // 1. Command to start the process
        public interface SubmitPayment
        {
            Guid OrderId { get; }
            decimal Amount { get; }
        }

        // 2. Event when payment works
        public interface PaymentSuccess
        {
            Guid OrderId { get; }
        }

        // 3. Event when payment fails (Trigger Compensation)
        public interface PaymentFailed
        {
            Guid OrderId { get; }
            string Reason { get; }
        }
    
}
