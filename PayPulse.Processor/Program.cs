//using PayPulse.Processor;

//var builder = Host.CreateApplicationBuilder(args);
//builder.Services.AddHostedService<Worker>();

//var host = builder.Build();
//host.Run();

using MassTransit;
using PayPulse.Contracts;
using PayPulse.Processor;

IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureServices(services =>
    {
        services.AddMassTransit(x =>
        {
            // Register the Consumer (The Logic)
            x.AddConsumer<PaymentConsumer>();
            x.AddConsumer<RefundConsumer>();

            x.UsingRabbitMq((context, cfg) =>
            {
                // PCLOUD AMQP URL HERE
                cfg.Host("amqps://wyzqprzc:RNv80oqSbBZEXtRNxL5J67bqY277jFjq@puffin.rmq2.cloudamqp.com/wyzqprzc");

                cfg.ConfigureEndpoints(context);
            });
        });
    })
    .Build();

await host.RunAsync();


// --- The Logic Class ---
public class PaymentConsumer : IConsumer<SubmitPayment>
{
    public async Task Consume(ConsumeContext<SubmitPayment> context)
    {
        var amount = context.Message.Amount;
        Console.WriteLine($"[Received] Payment Request for ${amount}. Processing...");

        // Simulate "Banking Logic"
        await Task.Delay(2000); // Fake delay

        if (amount < 1000)
        {
            Console.WriteLine("✅ Payment Approved!");
            await context.Publish<PaymentSuccess>(new { context.Message.OrderId });
        }
        else
        {
            Console.WriteLine("❌ Payment Rejected (Limit Exceeded).");
            await context.Publish<PaymentFailed>(new { context.Message.OrderId, Reason = "Over Limit" });
        }
    }
}
