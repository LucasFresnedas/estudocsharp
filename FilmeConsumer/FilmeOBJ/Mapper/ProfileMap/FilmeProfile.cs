
using AutoMapper;
using FilmeConsumer.FilmeOBJ.Events;
using FilmeConsumer.FilmeOBJ.Model;

namespace FilmeConsumer.FilmeOBJ.Mapper.ProfileMap;

public class FilmeProfile : Profile
{
    public FilmeProfile()
    {
        // "Ensina" o AutoMapper a converter o DTO que vem da Web para a Entidade do Banco
        CreateMap<FilmeCriadoEvent, Filme>();
    }
}
