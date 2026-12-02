namespace Api.Messaging.Exceptions;

public class UnroutableMessageException(string queue, Guid messageId, Exception innerException)
    : Exception($"A fila {queue} não existe ou não tem rota para a mensagem {messageId}.", innerException)
{
    public string Queue { get; } = queue;
}
