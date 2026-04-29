namespace APIFilmes.RabbitOBJ.FilmeRabbitMQ.Testes;

using APIFilmes.RabbitOBJ.FilmeRabbitMQ.Testes.Interface;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

public class RabbitMqService : IRabbitMqService
{
    public async Task EnviarMensagem(object mensagem)
    {
        var factory = new ConnectionFactory()
        {
            HostName = "localhost"
        };

        await using var connection = await factory.CreateConnectionAsync();
        await using var channel = await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(
            queue: "filmes",
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(mensagem));

        await channel.BasicPublishAsync(
            exchange: "",
            routingKey: "filmes",
            body: body
        );
    }
}