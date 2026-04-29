using AutoMapper;
using APIFilmes.FilmeOBJ.DTOs.Request;
using APIFilmes.FilmeOBJ.DTOs.Response;
using APIFilmes.FilmeOBJ.Model;

namespace APIFilmes.FilmeOBJ.Mapper.ProfileMap;

public class FilmeProfile : Profile
{
    public FilmeProfile()
    {
        // "Ensina" o AutoMapper a converter o DTO que vem da Web para a Entidade do Banco
        CreateMap<FilmeRequestDTO, Filme>();

        // "Ensina" a converter a Entidade do Banco para o DTO de Resposta
        CreateMap<Filme, FilmeResponseDTO>();
    }
}
