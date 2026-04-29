// Pacotes
using FilmeConsumer.FilmeOBJ.Model;
namespace FilmeConsumer.FilmeOBJ.Repository.Interface;

// Cria a interface para o repositório de filmes, onde será definido os métodos que serão usados para manipular os dados dos filmes
public interface IFilmeRepository
{
    Task Criar(Filme filme);
}
