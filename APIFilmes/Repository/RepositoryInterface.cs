// Utiliza o pacote models
using APIFilmes.Models;

// Coloca IfilmeRepository no pacote repository
namespace APIFilmes.Repository;

// Cria interface para definir quais métodos serão utilizados
public interface IFilmeRepository
{
    Task<List<Filme>> ObterTodos();
    Task<Filme> ObterPorId(string id);
    Task Criar(Filme filme);
    Task Atualizar(string id, Filme filme);
    Task Deletar(string id);

    // TASK NOVA CRIADA PARA ADICIONAR FILMES EM LOTE
    // Define a task criar lote que espera um variavel do tipo lista de objetos filmes
    Task CriarLote(List<Filme> filmes);
}