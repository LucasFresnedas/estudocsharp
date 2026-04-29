using FilmeConsumer.FilmeOBJ.Consumers;

namespace FilmeConsumer;

public class Worker : BackgroundService
{
    private readonly FilmeConsumerService _consumer;

    public Worker(FilmeConsumerService consumer)
    {
        _consumer = consumer;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await _consumer.Iniciar();
    }
}