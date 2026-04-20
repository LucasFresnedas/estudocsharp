// Utiliza o pacote models
using APIFilmes.Models;
// Utiliza o pacote repository
using APIFilmes.Repository;

// Define que a classe pertence ao pacote service
namespace APIFilmes.Services;

// Cria a classe utilizando a interface
public class FilmeService : IFilmeService
{   
    /*
    Cria uma variavel privada do tipo IFilmeRepository
    */
    private readonly IFilmeRepository _repository;

    /* 
    Cria um método que insere a interface "IFilmeRepository" na variavel criada.
    OBS: Atribuimos a Interface do Repositorio de Filme na variavel _repository
    na execução o C# busca que utiliza a interface e fornece acesso ao banco de dados 
    */
    public FilmeService(IFilmeRepository repository)
    {
        _repository = repository;
    }

    // Cria um método assincrono que retorna o método "obterTodos" do repositório
    public async Task<List<Filme>> ObterTodos()
    {
        // "await" significa que o método retorna o dado e não somente a promessa do dado.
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