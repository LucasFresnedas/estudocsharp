/* 
DTO -> Data Transfer Objects
Quando a API só vai gerar eventos, não vai cadastrar nada no banco se usa DTO e não Model.
DTO = formato da mensagem
Model = formato do banco

o evento não precisa de tudo
o evento não tem regra
o evento não pertence ao banco
*/

// Coloca o arquivo dentro do pacote DTOs
namespace APIFilmes.DTOs;

public class FilmeCriadoEvent
{
    public string? Id { get; set; }
    public string? Titulo { get; set; }
    public string? Sinopse { get; set; }
    public double NotaImdb { get; set; }
    public bool Visto { get; set; }
}