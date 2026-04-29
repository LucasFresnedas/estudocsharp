// Pacotes
using FilmeConsumer.FilmeOBJ.Events;
namespace FilmeConsumer.FilmeOBJ.Services.Interface;

// Cria a interface IFilmeService para definir o contrato do serviço de processamento de filmes
public interface IFilmeService
{
    Task Processar(FilmeCriadoEvent evento);
}