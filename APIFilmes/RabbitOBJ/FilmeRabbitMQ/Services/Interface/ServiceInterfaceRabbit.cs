// Pacotes
using APIFilmes.RabbitOBJ.FilmeRabbitMQ.DTO;
namespace APIFilmes.RabbitOBJ.FilmeRabbitMQ.Services.Interface;

// Cria a interface para definir quais métodos serão utilizados no service de RabbitMQ
public interface IRabbitService
{
    Task Publicar(FilmeCriadoEvent evento);
}