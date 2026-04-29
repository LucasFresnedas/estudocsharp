// Pacotes
using APIFilmes.FilmeOBJ.Model;
namespace APIFilmes.FilmeOBJ.Services.Interface;

// Cria a interface para definir quais métodos serão utilizados no service
public interface IFilmeService
{
    Task<List<Filme>> ObterTodos();
    Task<Filme> ObterPorId(string id);
    Task Criar(Filme filme);
    Task Atualizar(string id, Filme filme);
    Task Deletar(string id);
    Task CriarLote(List<Filme> filmes);
}