// Pacotes
using FilmeConsumer.FilmeOBJ.Model;
using FilmeConsumer.FilmeOBJ.Repository.Interface;
using MongoDB.Driver;
namespace FilmeConsumer.FilmeOBJ.Repository;

// Implementa a interface IFilmeRepository para definir o contrato do repositório de filmes
public class FilmeRepository : IFilmeRepository
{
    // Cria a variável _collection para acessar a coleção de filmes no MongoDB
    private readonly IMongoCollection<Filme> _collection;

    // Construtor para inicializar a conexão com o MongoDB e acessar a coleção de filmes
    public FilmeRepository()
    {
        var client = new MongoClient("mongodb://localhost:27017");
        var database = client.GetDatabase("FilmesDB");

        _collection = database.GetCollection<Filme>("filmes");
    }

    // Implementa o método Criar para inserir um novo filme na coleção do MongoDB
    public async Task Criar(Filme filme)
    {
        await _collection.InsertOneAsync(filme);
    }
}