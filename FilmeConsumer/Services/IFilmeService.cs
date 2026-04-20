using FilmeConsumer.Events;
namespace FilmeConsumer.Services;

public interface IFilmeService
{
    Task Processar(FilmeCriadoEvent evento);
}