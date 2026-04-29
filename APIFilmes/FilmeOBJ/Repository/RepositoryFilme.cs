// Pacotes
using APIFilmes.FilmeOBJ.Repository.Interface;
using APIFilmes.FilmeOBJ.Model;

// Extensão para usar o mongoDB
using MongoDB.Driver;

// Coloca a classe FilmeRepository dentro do pacote repository
namespace APIFilmes.FilmeOBJ.Repository;

// Cria a classe FilmeRepository Utilizando a interface IFilmeRepository 
public class FilmeRepository : IFilmeRepository
{
    // Define variavel privada do tipo IMongoCollection para acessar a coleção de filmes no banco de dados
    private readonly IMongoCollection<Filme> _filmes;

    // Injeção de dependência para conectar ao banco de dados MongoDB e acessar a coleção de filmes
    public FilmeRepository()
    {
        var client = new MongoClient("mongodb://localhost:27017");
        var database = client.GetDatabase("FilmesDB");
        _filmes = database.GetCollection<Filme>("filmes");
    }

    // Cria um método assincrono que busca todos os filmes no banco
    public async Task<List<Filme>> ObterTodos()
    {
        return await _filmes.Find(f => true).ToListAsync();
    }

    // Cria um método assincrono que retorna apenas 1 dado(oque for compativel com o ID)
    public async Task<Filme> ObterPorId(string id)
    {
        return await _filmes.Find(f => f.Id == id).FirstOrDefaultAsync();
    }

    // Cria um método assincrono para criar um filme
    public async Task Criar(Filme filme)
    {
        await _filmes.InsertOneAsync(filme);
    }

    // Cria um método Assincrono para alterar um dado, esse método espera 1 ID e o parâmetro filme.
    public async Task Atualizar(string id, Filme filme)
    {
        await _filmes.ReplaceOneAsync(f => f.Id == id, filme);
    }

    // Cria um método assincrono para deletar no banco
    public async Task Deletar(string id)
    {
        await _filmes.DeleteOneAsync(f => f.Id == id);
    }

    // Cria um método assincrono para cadastrar uma lista de objetos filmes
    public async Task CriarLote(List<Filme> filmes)
    {
        await _filmes.InsertManyAsync(filmes);
    }
}