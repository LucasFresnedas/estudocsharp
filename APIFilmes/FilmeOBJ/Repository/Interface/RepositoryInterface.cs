// Pacotes
using APIFilmes.FilmeOBJ.Model;
namespace APIFilmes.FilmeOBJ.Repository.Interface;

// Interface do repositório de filmes, define os métodos que serão implementados para manipular os dados dos filmes
public interface IFilmeRepository
{
    Task<List<Filme>> ObterTodos();
    Task<Filme> ObterPorId(string id);
    Task Criar(Filme filme);
    Task Atualizar(string id, Filme filme);
    Task Deletar(string id);
    Task CriarLote(List<Filme> filmes);
}