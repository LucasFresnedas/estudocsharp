// Pacotes
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text.Json;
using System.Text;
using FilmeConsumer.FilmeOBJ.Events;
using FilmeConsumer.FilmeOBJ.Services.Interface;
namespace FilmeConsumer.FilmeOBJ.Consumers;

public class FilmeConsumerService
{
    // Injeção de dependência do serviço
    private readonly IServiceScopeFactory _scopeFactory;

    // Construtor para injetar o serviço
    public FilmeConsumerService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    // Método para iniciar o consumidor
    public async Task Iniciar()
    {

        // Configuração da conexão com RabbitMQ
        var factory = new ConnectionFactory()
        {
            HostName = "localhost"
        };

        var connection = await factory.CreateConnectionAsync();
        var channel = await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(
            queue: "filmes.criar",
            durable: true,
            exclusive: false,
            autoDelete: false
        );

        await channel.QueueBindAsync(
            queue: "filmes.criar",
            exchange: "filmes.exchange",
            routingKey: "filme.criado"
        );

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (sender, ea) =>
        {
            var body = ea.Body.ToArray();
            var json = Encoding.UTF8.GetString(body);

            var evento = JsonSerializer.Deserialize<FilmeCriadoEvent>(json);

            if (evento != null)
            {
                using var scope = _scopeFactory.CreateScope();

                var service = scope.ServiceProvider.GetRequiredService<IFilmeService>();

                await service.Processar(evento);
            }
        };

        await channel.BasicConsumeAsync(
            queue: "filmes.criar",
            autoAck: true,
            consumer: consumer
        );
    }
}