namespace PSQLListener.BusinessLogic.Utils.Interfaces
{
    public interface IKafkaProducer
    {
        Task SendMessageAsync(string topic, string key, string value);
    }
}
