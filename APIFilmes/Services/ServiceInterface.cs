// Utiliza o pacote models
using APIFilmes.Models;

// Coloca a classe ServiceInterface dentro do pacote service
namespace APIFilmes.Services;

// Cria a interface para definir quais métodos serão utilizados no service(responsável pela regra de negócio)
public interface IFilmeService
{
    Task<List<Filme>> ObterTodos();
    Task<Filme> ObterPorId(string id);
    Task Criar(Filme filme);
    Task Atualizar(string id, Filme filme);
    Task Deletar(string id);
    Task CriarLote(List<Filme> filmes);
}