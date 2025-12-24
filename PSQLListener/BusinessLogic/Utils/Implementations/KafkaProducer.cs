using Confluent.Kafka;
using PSQLListener.BusinessLogic.Utils.Interfaces;

namespace PSQLListener.BusinessLogic.Utils.Implementations
{
    public class KafkaProducer : IKafkaProducer
    {
        private readonly IProducer<string, string> _producer;

        public KafkaProducer(IConfiguration configuration)
        {
            var config = new ProducerConfig { BootstrapServers = configuration["Reciever"] };
            _producer = new ProducerBuilder<string, string>(config).Build();
        }

        public async Task SendMessageAsync(string topic, string key, string value)
        {
            await _producer.ProduceAsync(topic, new Message<string, string>
            {
                Key = key,
                Value = value
            });
        }
    }
}
