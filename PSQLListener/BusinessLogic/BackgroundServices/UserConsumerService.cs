namespace PSQLListener.BusinessLogic.BackgroundServices
{
    using Confluent.Kafka;

    namespace PSQLListener.BusinessLogic.BackgroundServices
    {
        public class UserConsumerService : BackgroundService
        {
            private readonly string _bootstrapServers;

            public UserConsumerService(IConfiguration configuration)
            {
                _bootstrapServers = configuration["Reciever"];
            }

            protected override async Task ExecuteAsync(CancellationToken stoppingToken)
            {
                var consumerConfig = new ConsumerConfig
                {
                    BootstrapServers = _bootstrapServers,
                    GroupId = "user-consumer-group",
                    AutoOffsetReset = AutoOffsetReset.Earliest
                };

                using var consumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
                consumer.Subscribe("users_topic");

                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var consumeResult = consumer.Consume(TimeSpan.FromSeconds(1));
                        if (consumeResult?.Message?.Value != null)
                        {
                            Console.WriteLine($"Received user update: {consumeResult.Message.Value}");
                            Console.Out.Flush();
                        }
                    }
                    catch (ConsumeException ex)
                    {
                        Console.WriteLine($"Kafka consume error: {ex.Message}");
                        Console.Out.Flush();
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }

                    await Task.Delay(100, stoppingToken);
                }
            }
        }
    }

}

