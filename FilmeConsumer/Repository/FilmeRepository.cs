using FilmeConsumer.Models;
using MongoDB.Driver;

namespace FilmeConsumer.Repository;

public class FilmeRepository : IFilmeRepository
{
    private readonly IMongoCollection<Filme> _collection;

    public FilmeRepository()
    {
        var client = new MongoClient("mongodb://localhost:27017");
        var database = client.GetDatabase("FilmesDB");

        _collection = database.GetCollection<Filme>("filmes");
    }

    public async Task Criar(Filme filme)
    {
        await _collection.InsertOneAsync(filme);
    }
}