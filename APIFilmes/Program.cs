using APIFilmes.Repository;
using APIFilmes.Services;

var builder = WebApplication.CreateBuilder(args);

// Registrar DI
builder.Services.AddScoped<IFilmeRepository, FilmeRepository>();
builder.Services.AddScoped<IFilmeService, FilmeService>();
builder.Services.AddScoped<IRabbitService, RabbitService>();

// Controllers
builder.Services.AddControllers();

// OpenAPI (Swagger)
builder.Services.AddOpenApi();

var app = builder.Build();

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