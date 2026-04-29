namespace APIFilmes.RabbitOBJ.FilmeRabbitMQ.Testes.Interface;

public interface IRabbitMqService
{
    Task EnviarMensagem(object mensagem);
}