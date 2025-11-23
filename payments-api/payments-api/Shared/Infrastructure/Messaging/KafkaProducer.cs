using System.Text.Json;
using Confluent.Kafka;

namespace payments_api.Shared.Infrastructure.Messaging;

public class KafkaProducer : IKafkaProducer
{
    private readonly IProducer<string, string> _producer;

    public KafkaProducer(IConfiguration configuration)
    {
        var server = configuration["Kafka:Server"];

        var config = new ProducerConfig
        {
            BootstrapServers = server
        };
        
        _producer = new ProducerBuilder<string, string>(config).Build();
    }
    
    public async Task SendAsync<T>(string topic, T message)
    {
        var josn = JsonSerializer.Serialize(message);

        var kafkaMessage = new Message<string, string>
        {
            Key = Guid.NewGuid().ToString(),
            Value = josn
        };
            
        await _producer.ProduceAsync(topic, kafkaMessage);
    }
}