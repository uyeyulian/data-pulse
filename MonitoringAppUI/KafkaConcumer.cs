using Confluent.Kafka;
using System.Net.Http;
using System.Text;

public class KafkaConsumer
{
    private readonly AppConfig _config;
    private readonly HttpClient _http = new();

    public KafkaConsumer(AppConfig config)
    {
        _config = config;
    }

    public void Start()
    {
        var conf = new ConsumerConfig
        {
            BootstrapServers = _config.Kafka.BootstrapServers,
            GroupId = _config.Kafka.GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest
        };

        using var consumer = new ConsumerBuilder<Ignore, string>(conf).Build();
        consumer.Subscribe(_config.Kafka.Topic);

        Logger.Info($"Subscribed to Kafka topic: {_config.Kafka.Topic}");

        while (true)
        {
            var cr = consumer.Consume();
            Logger.Info($"Received Kafka message: {cr.Message.Value}");

            var content = new StringContent(cr.Message.Value, Encoding.UTF8, "application/json");
            var response = _http.PostAsync(_config.Api.Url, content).Result;

            if (response.IsSuccessStatusCode)
                Logger.Info("Forwarded event successfully.");
            else
                Logger.Error($"Forward failed: {response.StatusCode}");
        }
    }
}
