using FilmeConsumer.FilmeOBJ.Model;
using FilmeConsumer.FilmeOBJ.Events;
using AutoMapper;

namespace FilmeConsumer.FilmeOBJ.Mapper;

public static class FilmeMapper
{
    private static IMapper _mapper;

    // Esse método será chamado uma única vez no Program.cs para configurar a classe
    public static void Configure(IMapper mapper)
    {
        _mapper = mapper;
    }

    // Método de extensão para converter FilmeCriadoEvent em Filme
    public static Filme ToFilme(this FilmeCriadoEvent evento)
    {
        return _mapper.Map<Filme>(evento);
    }

}
