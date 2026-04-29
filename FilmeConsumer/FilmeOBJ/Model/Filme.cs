// Extensões para usar o mongoDB
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

// Coloca a classe Filme dentro do pacote models
namespace FilmeConsumer.FilmeOBJ.Model;

// Cria a classe Filme e define os atributos
public class Filme
{
    // Indica que será o ID ao mongoDB
    [BsonId]
    // Indica ao mongo DB que será armazenado como ObjectID no banco mas no C# será tratado como String
    [BsonRepresentation(BsonType.ObjectId)]
    // "?" -> Indica que pode ser nulo
    public string? Id { get; set; }
    public string? Titulo { get; set; }
    public string? Sinopse { get; set; }
    public double NotaImdb { get; set; }
    public bool Visto { get; set; }
}