namespace payments_api.Shared.Infrastructure.Messaging;

public interface IKafkaProducer
{
    Task SendAsync<T>(string topic, T message);   
}