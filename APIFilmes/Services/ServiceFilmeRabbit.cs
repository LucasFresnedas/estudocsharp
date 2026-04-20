// Traz as classes que fazem a conexão com rabbitmq
using RabbitMQ.Client;
// Transforma o objeto C# em texto no formato Json
using System.Text.Json;
// Utiliza a classe "Encoding.UTF8" para trasnformar o texto json em um array de bites para enviar ao rabbitmq
using System.Text;
// Utiliza o pacote DTOs
using APIFilmes.DTOs;
// Utiliza o pacote services
using APIFilmes.Services;

public class RabbitService : IRabbitService
{
    public async Task Publicar(FilmeCriadoEvent evento)
    {
        // Cria a conexão com o rabbitmq
        var factory = new ConnectionFactory()
        {
            HostName = "localhost"
        };

        // Define as conexões 
        await using var connection = await factory.CreateConnectionAsync();
        await using var channel = await connection.CreateChannelAsync();

        // Define saída de dados
        await channel.ExchangeDeclareAsync(
            exchange: "filmes.exchange",
            type: ExchangeType.Direct,
            durable: true
        );

        // Transforma o evento em Json
        var mensagem = JsonSerializer.Serialize(evento);
        // Transforma o Json em bites
        var body = Encoding.UTF8.GetBytes(mensagem);

        // Implementa a saída com bites
        await channel.BasicPublishAsync(
            exchange: "filmes.exchange",
            routingKey: "filme.criado",
            body: body
        );
    }
}