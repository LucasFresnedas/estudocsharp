using FilmeConsumer.Services;
using FilmeConsumer.Events;
using FilmeConsumer.Repository;
using FilmeConsumer.Models;

namespace FilmeConsumer.Services;

public class FilmeService : IFilmeService
{
    private readonly IFilmeRepository _repo;

    public FilmeService(IFilmeRepository repo)
    {
        _repo = repo;
    }

    public async Task Processar(FilmeCriadoEvent evento)
    {
        var filme = new Filme
        {
            Id = evento.Id,
            Titulo = evento.Titulo,
            Sinopse = evento.Sinopse,
            NotaImdb = evento.NotaImdb,
            Visto = evento.Visto
        };

        await _repo.Criar(filme);
    }
}