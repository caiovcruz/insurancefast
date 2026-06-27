using FluentAssertions;
using InsuranceFast.Contracts.Events;
using InsuranceFast.ContratacaoService.Adapters.Outbound.Persistence.Contexts;
using InsuranceFast.ContratacaoService.IntegrationTest.Collections;
using InsuranceFast.ContratacaoService.IntegrationTest.Factory;
using InsuranceFast.ContratacaoService.IntegrationTest.Fixtures;
using InsuranceFast.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace InsuranceFast.ContratacaoService.IntegrationTest.Consumers
{
    [Collection(nameof(IntegrationCollection))]
    public class PropostaAprovadaConsumerTests
    {
        private readonly CustomWebApplicationFactory _factory;
        private readonly IntegrationFixture _fixture;

        public PropostaAprovadaConsumerTests(IntegrationFixture fixture)
        {
            _fixture = fixture;
            _factory = new CustomWebApplicationFactory(fixture);

            using var scope = _factory.Services.CreateScope();

            var db = scope.ServiceProvider.GetRequiredService<ContratacaoDbContext>();

            db.Database.Migrate();
        }

        [Fact]
        public async Task Deve_Criar_Contratacao_Quando_Receber_Evento_Aprovado()
        {
            // Arrange
            var propostaId = Guid.NewGuid();

            var evt = new PropostaAprovadaEvent(
                propostaId,
                DateTime.UtcNow,
                true);

            await PublishAsync(evt);

            // Act
            using var scope = _factory.Services.CreateScope();

            var db = scope.ServiceProvider.GetRequiredService<ContratacaoDbContext>();

            Domain.Entities.Contratacao? contratacao = null;

            var timeout = DateTime.UtcNow.AddSeconds(20);

            while (DateTime.UtcNow < timeout)
            {
                contratacao = await db.Contratacoes.FirstOrDefaultAsync(x => x.PropostaId == propostaId);

                if (contratacao != null)
                    break;

                await Task.Delay(500);
            }

            // Assert
            contratacao.Should().NotBeNull();
            contratacao!.PropostaId.Should().Be(propostaId);
        }

        private async Task PublishAsync(PropostaAprovadaEvent evt)
        {
            var factory = new ConnectionFactory
            {
                HostName = _fixture.RabbitMqContainer.Hostname,
                Port = _fixture.RabbitMqContainer.GetMappedPublicPort(5672),
                UserName = "guest",
                Password = "guest"
            };

            await using var connection = await factory.CreateConnectionAsync();

            await using var channel = await connection.CreateChannelAsync();

            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(evt));

            await channel.BasicPublishAsync(
                RabbitMqConstants.Exchange,
                RabbitMqConstants.PropostaAprovadaRoutingKey,
                body);
        }
    }
}
