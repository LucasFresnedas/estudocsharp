// Pacote
namespace APIFilmes.FilmeOBJ.DTOs.Request;

// Cria o DTO de request para o filme, ou seja, o que será necessário para criar um filme
public class FilmeRequestDTO
{
    public string? Titulo { get; set; }
    public string? Sinopse { get; set; }
    public double NotaImdb { get; set; }
    public bool Visto { get; set; }

}
