// Pacotes
using APIFilmes.FilmeOBJ.Repository.Interface;
using APIFilmes.FilmeOBJ.Model;
using APIFilmes.FilmeOBJ.Services.Interface;
namespace APIFilmes.FilmeOBJ.Services;

// Cria a classe FilmeService utilizando a interface IFilmeService
public class FilmeService : IFilmeService
{

    // Cria a variavel privada do tipo IFilmeRepository para acessar os métodos do repositório
    private readonly IFilmeRepository _repository;

    // Injeção de dependência para acessar o repositório de filmes
    public FilmeService(IFilmeRepository repository)
    {
        _repository = repository;
    }

    // Cria um método assincrono que retorna o método "obterTodos" do repositório
    public async Task<List<Filme>> ObterTodos()
    {
        return await _repository.ObterTodos();
    }

    // Cria um método assincrono que espera um ID e retorna o método "ObterPorID" do repositório.
    public async Task<Filme> ObterPorId(string id)
    {
        return await _repository.ObterPorId(id);
    }

    // Cria um método assincrono que faz a criação de um objeto filme.
    public async Task Criar(Filme filme)
    {
        await _repository.Criar(filme);
    }

    // Cria um método assincrono que espera um ID e um novo objeto filme e chama o método "atualizar" do repositório.
    public async Task Atualizar(string id, Filme filme)
    {
        await _repository.Atualizar(id, filme);
    }

    // Cria um método assincrono que espera um ID e chama o método "deletar" do repositório.
    public async Task Deletar(string id)
    {
        await _repository.Deletar(id);
    }

    // Cria um método assincrono que espera uma lista de filmes e chama o método "CriarLote" do repositorio
    public async Task CriarLote(List<Filme> filmes)
    {
        await _repository.CriarLote(filmes);
    }
}