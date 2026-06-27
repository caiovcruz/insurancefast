using InsuranceFast.ContratacaoService.Application.DTOs;
using InsuranceFast.ContratacaoService.Application.Ports.Out;
using InsuranceFast.ContratacaoService.IntegrationTest.Fixtures;
using InsuranceFast.Shared.Domain.Enum;
using InsuranceFast.Shared.Wrapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;

namespace InsuranceFast.ContratacaoService.IntegrationTest.Factory
{
    public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        private readonly IntegrationFixture _fixture;

        public CustomWebApplicationFactory(IntegrationFixture fixture)
        {
            _fixture = fixture;
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((_, config) =>
            {
                var settings = new Dictionary<string, string?>
                {
                    ["ConnectionStrings:SqlServerConnection"] = _fixture.SqlContainer.GetConnectionString(),

                    ["RabbitMq:Host"] = _fixture.RabbitMqContainer.Hostname,

                    ["RabbitMq:Port"] = _fixture.RabbitMqContainer
                        .GetMappedPublicPort(5672)
                        .ToString(),

                    ["RabbitMq:UserName"] = "guest",
                    ["RabbitMq:Password"] = "guest",
                };

                config.AddInMemoryCollection(settings);
            });

            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IPropostaGateway>();

                var gateway = Substitute.For<IPropostaGateway>();

                gateway.GetPropostaByIdAsync(Arg.Any<Guid>())
                    .Returns(Result<PropostaDto>.Success(
                        new PropostaDto
                        {
                            Id = Guid.NewGuid(),
                            Status = StatusProposta.Aprovada
                        }));

                services.AddSingleton(gateway);
            });
        }
    }
}
