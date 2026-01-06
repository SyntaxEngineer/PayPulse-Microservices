using MassTransit;
using PayPulse.Contracts;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// 1. Configure MassTransit with CloudAMQP
builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        //CLOUD AMQP URL HERE
        cfg.Host("amqps://wyzqprzc:RNv80oqSbBZEXtRNxL5J67bqY277jFjq@puffin.rmq2.cloudamqp.com/wyzqprzc");

    });
});


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// 2. Simple Endpoint to Start a Saga
app.MapPost("/pay", async (IPublishEndpoint publishEndpoint, decimal amount) =>
{
    var orderId = Guid.NewGuid();

    // Send the message to the Cloud Queue
    await publishEndpoint.Publish<SubmitPayment>(new
    {
        OrderId = orderId,
        Amount = amount
    });

    return Results.Ok(new { Status = "Processing", OrderId = orderId });
});

app.Run();
