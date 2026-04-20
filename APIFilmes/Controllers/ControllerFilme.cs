// Utiliza o pacote models
using APIFilmes.Models;
// Utiliza o pacote DTOs
using APIFilmes.DTOs;
// Utiliza o pacote services
using APIFilmes.Services;
// Pacote que permite que a classe seja conhecida como central de rotas
using Microsoft.AspNetCore.Mvc;

// Atribui a classe ao pacote controllers
namespace APIFilmes.Controllers;

/* 
Atributo que diz ao .NET que esta classe é uma API
Por esse atributo o sistema já retorna automaticamente 400(Bad request) caso alguma requisição venha errada
*/
[ApiController]
/*
Define a rota da API
[controller] -> Token que o .NET substitui automaticamente pelo nome da classe antes da palavra controller
no caso da nossa API, filmes. 
*/
[Route("api/[controller]")]
/*
ControllerBase é uma classe pronta que está no pacote AspNetCore.Mvc que possui os métodos OK, Not Found
*/
public class FilmesController : ControllerBase
{   
    // Cria uma variavel do tipo IFilmesService
    private readonly IFilmeService _service;
    // Cria uma variavel do tipo IRabbitService
    private readonly IRabbitService _rabbitService;

    // Atribui as interfaces nas variaveis criadas
    public FilmesController(
        IFilmeService service,
        IRabbitService rabbitService)
    {
        _service = service;
        _rabbitService = rabbitService;
    }

    // Define que o método abaixo será acessado via GET
    [HttpGet]
    /* 
    Cria um método que acessa o método "ObterTodos" do service.
    "ActionResult" retorna tanto os dados quanto o status HTTP
    */
    public async Task<ActionResult<List<Filme>>> Get()
    {
        /* 
        Define filmes como lista conforme está em <List<Filme>>. 
        "var" é um atalho para não escrever <List<Filme>> novamente.
        */
        var filmes = await _service.ObterTodos();
        /* 
        "OK" -> é o método do pacote AspNetCore.Mvc que retorna apenas o status 200
        Também já volta os dados em JSON
        */
        return Ok(filmes);
    }


    // Define que o método abaixo será acessado via GET mas será necessário um parâmetro
    [HttpGet("{id}")]
    // Cria um método que acessa o método "ObterPorID", que espera o parâmetro ID.
    public async Task<ActionResult<Filme>> GetById(string id)
    {
        // Cria a variavel Filme para receber o valor que corresponde ao ID solicitado.
        var filme = await _service.ObterPorId(id);

        // Se o valor for nulo(ausência do objeto no banco) retorna não encontrado
        if (filme == null)
            return NotFound();

        // Diferente de nulo retorna a variavel preenchida
        return Ok(filme);
    }

    // Define que o método será acessado via POST
    [HttpPost]
    /* 
    Cria um método para criar um novo filme.
    [FromBody] -> diz que o objeto filme não está na URL e sim no body da requisição JSON
    "ActionResult" -> da flexibilidade para a API retornar diferentes tipos de resposta HTTP(200, 201, 400 etc).
    */
    public async Task<ActionResult> Post([FromBody] Filme filme)
    {
        // Executa o método para criar um filme
        await _service.Criar(filme);
        /* 
        "CreatedAction" -> Retorna apenas o status 201, coloca o objeto filme criado no corpo da resposta
        Adiciona um cabeçalho chamado Location na resposta, que contém a URL para acessar esse filme específico.
        */
        return CreatedAtAction(nameof(GetById), new { id = filme.Id }, filme);
    }

    // Define que o método será acessado via PUT e que espera o parâmetro ID
    [HttpPut("{id}")]
    /* 
    Cria um método que utiliza o método "atualizar" do service que aguarda o parâmetro ID
    [FromBody] -> Define que o objeto virá no corpo da requisição
    "ActionResult" -> Flexibidade para a API retornar diferentes status http
    */
    public async Task<ActionResult> Put(string id, [FromBody] Filme filme)
    {
        // Executa o método "atualizar" utilizando o ID enviado como parâmetro
        await _service.Atualizar(id, filme);
        // "NoContent" -> Retorna o status HTTP 204(significa feito!)
        return NoContent();
    }

    // Define que o método será acessado via DELETE e que espera o parâmetro ID
    [HttpDelete("{id}")]
    // Cria o método que acessa o método "Deletar" de service que utiliza o parâmetro ID vindo na requisição
    public async Task<ActionResult> Delete(string id)
    {
        // Executa o método "Deletar" utilizando o ID enviado como parâmetro
        await _service.Deletar(id);
        // "NoContent" -> Retorna o status HTTP 204(significa feito!)
        return NoContent();
    }

    // Define que o método será acessado via POST no endpoint lote
    [HttpPost("lote")]
    // Cria o método que acessa o método "CriarLote" de service que utiliza a lista de filmes vindo no corpo da requisição
    public async Task<ActionResult> Post([FromBody] List<Filme> filmes)
    {
        await _service.CriarLote(filmes);
        return NoContent();
    }

    /* 
    CÓDIGO TESTE ENVIANDO MENSAGEM PARA O RABBIT
    [HttpGet("teste-rabbit")]
    public async Task<IActionResult> TesteRabbit()
    {
        var mensagem = new
        {
            Texto = "Teste RabbitMQ",
            Data = DateTime.Now
        };

        await _rabbitMqService.EnviarMensagem(mensagem);

        return Ok("Mensagem de teste enviada");
    } 
    */

    // Define que o método será acessado via POST no endpoint "async"
    [HttpPost("async")]
    // Cria um método que utiliza o método publicar do ServiceInterfaceRabbit
    public async Task<IActionResult> CriarAsync([FromBody] FilmeCriadoEvent dto)
    {
        // Utiliza o método "publicar" do ServiceInterfaceRabbit
        await _rabbitService.Publicar(dto);

        // Retorna que o filme foi enviado pra fila
        return Accepted(new
        {
            mensagem = "Filme enviado para processamento assíncrono"
        });
    }

}