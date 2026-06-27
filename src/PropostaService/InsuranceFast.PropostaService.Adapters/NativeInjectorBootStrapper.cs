using FluentValidation;
using InsuranceFast.Outbox;
using InsuranceFast.PropostaService.Application.Ports.In;
using InsuranceFast.PropostaService.Application.UseCases;
using InsuranceFast.PropostaService.Application.Validators;
using InsuranceFast.PropostaService.Domain.Repositories;
using InsuranceFast.Shared.Repository;
using InsuranceFast.Shared.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using InsuranceFast.PropostaService.Adapters.Outbound.Persistence.Repositories;
using InsuranceFast.PropostaService.Adapters.Outbound.Persistence.Contexts;
using InsuranceFast.PropostaService.Adapters.Outbound.Messaging;
using InsuranceFast.PropostaService.Adapters.Outbound.BackgroundServices;

namespace InsuranceFast.PropostaService.Adapters
{
    public static class NativeInjectorBootStrapper
    {
        public static void RegisterServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<PropostaDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("SqlServerConnection")));

            ///  INSTANCIAS DE USE CASES
            services.AddScoped<ICreatePropostaUseCase, CreatePropostaUseCase>();
            services.AddScoped<IApprovePropostaUseCase, ApprovePropostaUseCase>();
            services.AddScoped<IRejectPropostaUseCase, RejectPropostaUseCase>();
            services.AddScoped<IGetPropostaUseCase, GetPropostaUseCase>();
            services.AddScoped<IGetAllPropostaUseCase, GetAllPropostaUseCase>();

            ///  INSTANCIAS DE HANDLERS
            services.AddValidatorsFromAssembly(typeof(CreatePropostaRequestValidator).Assembly);

            /// INSTANCIAS DE SERVICES
            services.AddScoped<IIntegrationEventService, IntegrationEventService<PropostaDbContext>>();
            services.AddScoped<IOutboxDispatcher, PropostaOutboxDispatcher>();
            services.AddHostedService<PropostaOutboxPublisherService>();

            ///  INSTANCIAS DE REPOSITORY
            services.AddScoped<IUnitOfWork, UnitOfWork<PropostaDbContext>>();
            services.AddScoped<IPropostaRepository, PropostaRepository>();
        }
    }
}
