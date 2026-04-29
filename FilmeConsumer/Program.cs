using AutoMapper;
using FilmeConsumer;
using FilmeConsumer.FilmeOBJ.Consumers;
using FilmeConsumer.FilmeOBJ.Mapper;
using FilmeConsumer.FilmeOBJ.Mapper.ProfileMap;
using FilmeConsumer.FilmeOBJ.Repository;
using FilmeConsumer.FilmeOBJ.Repository.Interface;
using FilmeConsumer.FilmeOBJ.Services;
using FilmeConsumer.FilmeOBJ.Services.Interface;

var builder = Host.CreateApplicationBuilder(args);

// Registrar os Mappers do AutoMapper, procurando por perfis na assembly onde está FilmeProfile
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<FilmeProfile>();
});

// DI do Mongo
builder.Services.AddSingleton<IFilmeRepository, FilmeRepository>();

// DI do Service
builder.Services.AddScoped<IFilmeService, FilmeService>();

// Consumer (RabbitMQ listener)
builder.Services.AddSingleton<FilmeConsumerService>();

// Worker que mantém app vivo
builder.Services.AddHostedService<Worker>();

var host = builder.Build();

// 2. Configurar a sua classe estática com o Mapper
using (var scope = host.Services.CreateScope())
{
    var mapper = scope.ServiceProvider.GetRequiredService<IMapper>();
    FilmeMapper.Configure(mapper);
}

host.Run();