// Pacotes
using APIFilmes.FilmeOBJ.Model;
using Microsoft.AspNetCore.Mvc;
using APIFilmes.FilmeOBJ.Services.Interface;
using APIFilmes.FilmeOBJ.DTOs.Request;
using APIFilmes.FilmeOBJ.DTOs.Response;
using APIFilmes.FilmeOBJ.Mapper;
using APIFilmes.RabbitOBJ.FilmeRabbitMQ.DTO;
using APIFilmes.RabbitOBJ.FilmeRabbitMQ.Services.Interface;
namespace APIFilmes.FilmeOBJ.Controller;
 
// Atributo que diz ao .NET que esta classe é uma API
[ApiController]

// Define a rota da API
[Route("api/[controller]")]

// Cria a classe do controller que herda de ControllerBase, que é a classe base para controladores de API no ASP.NET Core
public class FilmesController : ControllerBase
{   
    // Cria uma variavel do tipo IFilmesService
    private readonly IFilmeService _service;
    // Cria uma variavel do tipo IRabbitService
    private readonly IRabbitService _rabbitService;

    // Injetando as dependências do service e do RabbitService no construtor da classe
    public FilmesController(
        IFilmeService service,
        IRabbitService rabbitService)
    {
        _service = service;
        _rabbitService = rabbitService;
    }

    // Cria um método que acessa o método "ObterTodos" do service.
    [HttpGet]
    public async Task<ActionResult<List<FilmeResponseDTO>>> Get()
    {
        var filmes = await _service.ObterTodos();

        // Transforma a lista de Filmes em lista de DTOs
        var filmesResponse = filmes.Select(f => f.ToResponse()).ToList();
        return Ok(filmesResponse);
    }


    // Cria um método que acessa o método "ObterPorID", que espera o parâmetro ID.
    [HttpGet("{id}")]
    public async Task<ActionResult<FilmeResponseDTO>> GetById(string id)
    {
        var filme = await _service.ObterPorId(id);
        if (filme == null)
            return NotFound();
        FilmeResponseDTO filmeResponse = FilmeMapper.ToResponse(filme);

        return Ok(filmeResponse);
    }

    // Cria um método para criar um novo filme.
    [HttpPost]
    public async Task<ActionResult> Post([FromBody] FilmeRequestDTO filmeDTO)
    {
        Filme filme = FilmeMapper.ToFilme(filmeDTO);
        await _service.Criar(filme);
        FilmeResponseDTO filmeResponse = FilmeMapper.ToResponse(filme);
        return CreatedAtAction(nameof(GetById), new { id = filmeResponse.Id }, filmeResponse);
    }

    // Cria um método que utiliza o método "atualizar" do service que aguarda o parâmetro ID
    [HttpPut("{id}")]
    public async Task<ActionResult> Put(string id, [FromBody] FilmeRequestDTO filmeDTO)
    {
        Filme filme = FilmeMapper.ToFilme(filmeDTO);
        await _service.Atualizar(id, filme);
        FilmeResponseDTO filmeResponse = FilmeMapper.ToResponse(filme);
        return Ok(filmeResponse);
    }

    // Cria o método que acessa o método "Deletar" de service que utiliza o parâmetro ID vindo na requisição
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(string id)
    {
        await _service.Deletar(id);
        return NoContent();
    }

    // Cria o método que acessa o método "CriarLote"
    [HttpPost("lote")]
    public async Task<ActionResult> Post([FromBody] List<Filme> filmes)
    {
        await _service.CriarLote(filmes);
        return NoContent();
    }

    // Cria um método que utiliza o método publicar do ServiceInterfaceRabbit
    [HttpPost("async")]
    public async Task<IActionResult> CriarAsync([FromBody] FilmeCriadoEvent dto)
    {
        await _rabbitService.Publicar(dto);
        return Accepted(new
        {
            mensagem = "Filme enviado para processamento assíncrono"
        });
    }

}