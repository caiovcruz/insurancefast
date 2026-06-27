using DotNet.Testcontainers.Builders;
using Microsoft.Data.SqlClient;
using Testcontainers.MsSql;
using Testcontainers.RabbitMq;

namespace InsuranceFast.ContratacaoService.IntegrationTest.Fixtures
{
    public sealed class IntegrationFixture : IAsyncLifetime
    {
        public MsSqlContainer SqlContainer { get; private set; } = null!;
        public RabbitMqContainer RabbitMqContainer { get; private set; } = null!;

        public async Task InitializeAsync()
        {
            SqlContainer = 
                new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
                .Build();

            RabbitMqContainer = 
                new RabbitMqBuilder("rabbitmq:4-management")
                .WithUsername("guest")
                .WithPassword("guest")
                .Build();

            await SqlContainer.StartAsync();
            await RabbitMqContainer.StartAsync();

            await WaitForSqlServerAsync();
        }

        private async Task WaitForSqlServerAsync()
        {
            var timeout = DateTime.UtcNow.AddMinutes(1);

            while (DateTime.UtcNow < timeout)
            {
                try
                {
                    await using var conn = new SqlConnection(SqlContainer.GetConnectionString());
                    await conn.OpenAsync();
                    return;
                }
                catch
                {
                    await Task.Delay(1000);
                }
            }

            throw new TimeoutException("SQL Server não ficou disponível.");
        }

        public async Task DisposeAsync()
        {
            await RabbitMqContainer.DisposeAsync();
            await SqlContainer.DisposeAsync();
        }
    }
}
