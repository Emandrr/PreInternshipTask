using Npgsql;

namespace PSQLListener.BusinessLogic.BackgroundServices
{
    public class UserListenerService : BackgroundService
    {
        private readonly string _connectionString;

        public UserListenerService(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("Default");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await using var conn = new NpgsqlConnection(_connectionString);
            await conn.OpenAsync(stoppingToken);

            conn.Notification += (_, e) =>
            {
                Console.WriteLine($"Users updated: {e.Payload}");
            };

            await using var cmd = new NpgsqlCommand("LISTEN users_channel;", conn);
            await cmd.ExecuteNonQueryAsync(stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                await conn.WaitAsync(stoppingToken);
            }
        }
    }
}
