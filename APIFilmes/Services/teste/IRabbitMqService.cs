public interface IRabbitMqService
{
    Task EnviarMensagem(object mensagem);
}