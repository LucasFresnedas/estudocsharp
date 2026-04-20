using FilmeConsumer.Models;
// Coloca o arquivo no pacote Repository Interfaces
namespace FilmeConsumer.Repository;

public interface IFilmeRepository
{
    Task Criar(Filme filme);
}
