// Coloca o arquivo no pacote event
namespace FilmeConsumer.FilmeOBJ.Events;

public class FilmeCriadoEvent
{
    public string? Id { get; set; }
    public string? Titulo { get; set; }
    public string? Sinopse { get; set; }
    public double NotaImdb { get; set; }
    public bool Visto { get; set; }
}