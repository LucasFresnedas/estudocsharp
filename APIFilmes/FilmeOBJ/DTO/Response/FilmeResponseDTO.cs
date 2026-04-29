// Pacotes
namespace APIFilmes.FilmeOBJ.DTOs.Response;
// Cria o DTO de response para o filme, ou seja, o que será retornado quando um filme for criado ou atualizado
public class FilmeResponseDTO
{
    public string? Id { get; set; }
    public string? Titulo { get; set; }
    public string? Sinopse { get; set; }
    public double NotaImdb { get; set; }
    public bool Visto { get; set; }
}
