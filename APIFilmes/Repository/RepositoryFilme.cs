// Utiliza o pacote models
using APIFilmes.Models;
// Extensão para usar o mongoDB
using MongoDB.Driver;

// Coloca a classe FilmeRepository dentro do pacote repository
namespace APIFilmes.Repository;

// Cria a classe FilmeRepository Utilizando a interface IFilmeRepository 
public class FilmeRepository : IFilmeRepository
{
    /* Define uma variável privada(somente essa classe pode usa-la) do tipo 
    ImongoColletion(coleção mongo que acessa o banco) com o objeto filme e definiu o nome _filmes.
    */
    private readonly IMongoCollection<Filme> _filmes;

    // Cria o construtor com a conexão do banco
    public FilmeRepository()
    {
        // Define endereço
        var client = new MongoClient("mongodb://localhost:27017");
        // Define o banco
        var database = client.GetDatabase("FilmesDB");

        // Atribui endereço e banco a coleção do mongo DB para encontrar a tabela do model criado e atribui a _filme
        _filmes = database.GetCollection<Filme>("filmes");
    }

    // Cria um método assincrono que busca todos os filmes no banco
    public async Task<List<Filme>> ObterTodos()
    {
        // "F" significa filtro -> F = TRUE significa para trazer todos e colocar em uma lista(lista comum, mas ele faz a lista de forma assincrona).
        return await _filmes.Find(f => true).ToListAsync();
    }

    // Cria um método assincrono que retorna apenas 1 dado(oque for compativel com o ID)
    public async Task<Filme> ObterPorId(string id)
    {
        /* 
        Retorna o objeto cujo o id é igual o solicitado. 
        "FirstOrDefaultAsync" -> Significa que é um método que retorna o primeiro valor listado ou retorna algo padrão
        o valor padrão é "NULL" 
        */
        return await _filmes.Find(f => f.Id == id).FirstOrDefaultAsync();
    }

    // Cria um método assincrono para criar um dado
    public async Task Criar(Filme filme)
    {
        // "InsertOneAsync" -> Comando oficial do driver do MongoDB para inserir no banco.
        await _filmes.InsertOneAsync(filme);
    }

    // Cria um método Assincrono para alterar um dado, esse método espera 1 ID e o parâmetro filme.
    public async Task Atualizar(string id, Filme filme)
    {
        // "ReplaceOneAsync" -> comando oficial do driver do mongo DB para atualizar 1 documento no banco. 
        await _filmes.ReplaceOneAsync(f => f.Id == id, filme);
    }

    // Cria um método assincrono para deletar no banco
    public async Task Deletar(string id)
    {
        // "DeleteOneAsync" -> comando oficial do driver do mongo DB para excluir 1 documento no banco.
        await _filmes.DeleteOneAsync(f => f.Id == id);
    }

    // -------------------------------------------------
    // CÓDIGO NOVO ABAIXO - CRIADO PARA CADASTRAR FILMES EM LOTE
    // -------------------------------------------------

    // Cria um método assincrono para cadastrar uma lista de objetos filmes
    public async Task CriarLote(List<Filme> filmes)
    {
        // "InsertManyAsync" -> Comando oficial do driver do mongo DB para cadastrar uma lista de objetos de forma assincrona
        await _filmes.InsertManyAsync(filmes);
    }
}