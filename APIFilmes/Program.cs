using APIFilmes.FilmeOBJ.Mapper;
using APIFilmes.FilmeOBJ.Mapper.ProfileMap;
using APIFilmes.FilmeOBJ.Repository;
using APIFilmes.FilmeOBJ.Repository.Interface;
using APIFilmes.FilmeOBJ.Services;
using APIFilmes.FilmeOBJ.Services.Interface;
using APIFilmes.RabbitOBJ.FilmeRabbitMQ.Services.Interface;
using AutoMapper;

var builder = WebApplication.CreateBuilder(args);

// Registrar DI
builder.Services.AddScoped<IFilmeRepository, FilmeRepository>();
builder.Services.AddScoped<IFilmeService, FilmeService>();
builder.Services.AddScoped<IRabbitService, RabbitService>();
// Adiciona os Mappers do AutoMapper, procurando por perfis na assembly onde está FilmeProfile
builder.Services.AddAutoMapper(typeof(FilmeProfile));

// Controllers
builder.Services.AddControllers();

// OpenAPI (Swagger)
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure a classe de extensão com o Mapper que o .NET injetou
var mapper = app.Services.GetRequiredService<IMapper>();
FilmeMapper.Configure(mapper);

// Swagger
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Middleware
app.UseHttpsRedirection();

//  Mapear controllers
app.MapControllers();

app.Run();