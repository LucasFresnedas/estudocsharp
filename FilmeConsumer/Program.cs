using FilmeConsumer.Repository;
using FilmeConsumer.Services;
using FilmeConsumer.Consumers;
using FilmeConsumer;

var builder = Host.CreateApplicationBuilder(args);

// DI do Mongo
builder.Services.AddSingleton<IFilmeRepository, FilmeRepository>();

// DI do Service
builder.Services.AddScoped<IFilmeService, FilmeService>();

// Consumer (RabbitMQ listener)
builder.Services.AddSingleton<FilmeConsumerService>();

// Worker que mantém app vivo
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();