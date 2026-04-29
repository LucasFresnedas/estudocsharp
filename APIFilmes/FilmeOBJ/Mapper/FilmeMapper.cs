using APIFilmes.FilmeOBJ.DTOs.Request;
using APIFilmes.FilmeOBJ.DTOs.Response;
using APIFilmes.FilmeOBJ.Model;
using AutoMapper;
namespace APIFilmes.FilmeOBJ.Mapper;
public static class FilmeMapper
{
    private static IMapper _mapper;

    // Esse método será chamado uma única vez no Program.cs para configurar a classe
    public static void Configure(IMapper mapper)
    {
        _mapper = mapper;
    }

    public static Filme ToFilme(this FilmeRequestDTO dto)
    {
        return _mapper.Map<Filme>(dto);
    }

    public static FilmeResponseDTO ToResponse(this Filme model)
    {
        return _mapper.Map<FilmeResponseDTO>(model);
    }

}
