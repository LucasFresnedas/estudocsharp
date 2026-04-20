// Utiliza o pacote DTOs
using APIFilmes.DTOs;

// Coloca o arquivo dentro do pacote services
namespace APIFilmes.Services;

public interface IRabbitService
{
    Task Publicar(FilmeCriadoEvent evento);
}