// Pacote
namespace APIFilmes.RabbitOBJ.FilmeRabbitMQ.DTO;

// Cria o DTO para o evento de criação de filme
public class FilmeCriadoEvent
{
    public string? Id { get; set; }
    public string? Titulo { get; set; }
    public string? Sinopse { get; set; }
    public double NotaImdb { get; set; }
    public bool Visto { get; set; }
}