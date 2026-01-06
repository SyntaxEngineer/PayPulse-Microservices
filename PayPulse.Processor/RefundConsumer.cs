using MassTransit;
using PayPulse.Contracts;

namespace PayPulse.Processor
{
    // This listens for "PaymentFailed" events and undoes the damage
    public class RefundConsumer : IConsumer<PaymentFailed>
    {
        public Task Consume(ConsumeContext<PaymentFailed> context)
        {
            var orderId = context.Message.OrderId;
            var reason = context.Message.Reason;

            // In a real app, you would call your DB to add money back
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[COMPENSATING] ↩️ Initiating REFUND for Order {orderId}.");
            Console.WriteLine($"[REASON] {reason}");
            Console.ResetColor();

            return Task.CompletedTask;
        }
    }
}