using FilmeConsumer.FilmeOBJ.Events;
using FilmeConsumer.FilmeOBJ.Repository.Interface;
using FilmeConsumer.FilmeOBJ.Services.Interface;
using FilmeConsumer.FilmeOBJ.Mapper;

namespace FilmeConsumer.FilmeOBJ.Services;

public class FilmeService : IFilmeService
{
    // Injeção de dependência do repositório
    private readonly IFilmeRepository _repository;

    // Construtor para injetar o repositório
    public FilmeService(IFilmeRepository repository)
    {
        _repository = repository;
    }

    // Método para processar o evento de criação de filme
    public async Task Processar(FilmeCriadoEvent evento)
    {
        var filme = evento.ToFilme();
        await _repository.Criar(filme);
    }
}