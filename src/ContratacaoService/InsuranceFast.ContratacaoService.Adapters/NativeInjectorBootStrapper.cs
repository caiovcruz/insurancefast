using FluentValidation;
using InsuranceFast.ContratacaoService.Application.Ports.In;
using InsuranceFast.ContratacaoService.Application.Ports.Out;
using InsuranceFast.ContratacaoService.Application.UseCases;
using InsuranceFast.ContratacaoService.Application.Validators;
using InsuranceFast.ContratacaoService.Domain.Repositories;
using InsuranceFast.ContratacaoService.Adapters.Gateways;
using InsuranceFast.Outbox;
using InsuranceFast.Shared.Repository;
using InsuranceFast.Shared.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using InsuranceFast.ContratacaoService.Adapters.Outbound.Messaging;
using InsuranceFast.ContratacaoService.Adapters.Outbound.BackgroundServices;
using InsuranceFast.ContratacaoService.Adapters.Outbound.Persistence.Repositories;
using InsuranceFast.ContratacaoService.Adapters.Outbound.Persistence.Contexts;
using InsuranceFast.ContratacaoService.Adapters.Inbound.Messaging.Consumers;

namespace InsuranceFast.ContratacaoService.Adapters
{
    public static class NativeInjectorBootStrapper
    {
        public static void RegisterServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ContratacaoDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("SqlServerConnection")));

            services.Configure<PropostaApiOptions>(configuration.GetSection(PropostaApiOptions.SectionName));

            services.AddHttpClient<IPropostaGateway, PropostaGateway>((provider, client) =>
            {
                var options = provider.GetRequiredService<IOptions<PropostaApiOptions>>().Value;
                client.BaseAddress = new Uri(options.BaseUrl);
            });

            ///  INSTANCIAS DE USE CASES
            services.AddScoped<IEfetuarContratacaoUseCase, EfetuarContratacaoUseCase>();
            services.AddScoped<IGetAllContratacaoUseCase, GetAllContratacaoUseCase>();
            services.AddScoped<IGetContratacaoUseCase, GetContratacaoUseCase>();
            services.AddScoped<IProcessarPropostaAprovadaUseCase, ProcessarPropostaAprovadaUseCase>();
            services.AddScoped<IProcessarPropostaRejeitadaUseCase, ProcessarPropostaRejeitadaUseCase>();
            services.AddScoped<IProcessarContratacaoEfetuadaUseCase, ProcessarContratacaoEfetuadaUseCase>();

            ///  INSTANCIAS DE HANDLERS
            services.AddValidatorsFromAssembly(typeof(EfetuarContratacaoRequestValidator).Assembly);

            /// INSTANCIAS DE SERVICES
            services.AddScoped<IIntegrationEventService, IntegrationEventService<ContratacaoDbContext>>();
            services.AddScoped<IOutboxDispatcher, ContratacaoOutboxDispatcher>();
            services.AddHostedService<PropostaAprovadaConsumer>();
            services.AddHostedService<PropostaRejeitadaConsumer>();
            services.AddHostedService<ContratacaoEfetuadaConsumer>();
            services.AddHostedService<ContratacaoOutboxPublisherService>();

            ///  INSTANCIAS DE REPOSITORY
            services.AddScoped<IUnitOfWork, UnitOfWork<ContratacaoDbContext>>();
            services.AddScoped<IContratacaoRepository, ContratacaoRepository>();
        }
    }
}
