# InsuranceFast

Sistema desenvolvido para gerenciamento de propostas de seguro e efetivação de contratações, utilizando uma arquitetura baseada em microsserviços, comunicação síncrona e assíncrona, persistência independente e mensageria orientada a eventos.

---

## Tecnologias Utilizadas

* .NET 8
* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* RabbitMQ
* Docker & Docker Compose
* xUnit
* FluentAssertions
* NSubstitute
* Testcontainers
* Serilog
* Swagger / OpenAPI
* FluentValidation

---

# Arquitetura

A solução segue uma abordagem baseada em **Arquitetura Hexagonal (Ports and Adapters)**, buscando o desacoplamento entre regras de negócio e infraestrutura.
<img width="1536" height="1024" alt="image" src="https://github.com/user-attachments/assets/32b2a8f9-1ab5-4670-b06a-5665c4ee6a8a" />

---

## Princípios adotados

* SOLID
* Separation of Concerns
* Dependency Inversion
* DRY (Don't Repeat Yourself)
* Event-Driven Architecture
* Shared Kernel

---

## Design Patterns aplicados

* Repository Pattern
* Unit of Work
* Factory Method
* Result Pattern
* Gateway Pattern
* Publisher / Subscriber
* Domain Events
* Outbox Pattern
* Template Method (Consumers)
* Dependency Injection
* Background Processing

---

# Estrutura da Solução

```text
src
├── BuildingBlocks
│
├── PropostaService
│   ├── InsuranceFast.PropostaService.Api
│   ├── InsuranceFast.PropostaService.Application
│   ├── InsuranceFast.PropostaService.Domain
│   └── InsuranceFast.PropostaService.Adapters
│   └── InsuranceFast.PropostaService.Test
│
└── ContratacaoService
    ├── InsuranceFast.ContratacaoService.Api
    ├── InsuranceFast.ContratacaoService.Application
    ├── InsuranceFast.ContratacaoService.Domain
    └── InsuranceFast.ContratacaoService.Adapters
    └── InsuranceFast.ContratacaoService.Test
    └── InsuranceFast.ContratacaoService.IntegrationTest
```

## Api

Composition Root da aplicação.

Responsável por:

* configuração da aplicação;
* injeção de dependências;
* middlewares;
* Swagger;
* logging;
* inicialização dos Hosted Services.

---

## Application

Contém os casos de uso da aplicação.

* DTOs;
* Use Cases;
* Ports (In / Out);
* Requests;
* Validators.

---

## Domain

Contém as regras de negócio.

* Entidades;
* Eventos de domínio;
* Enums;

---

## Adapters

Implementações de infraestrutura.

### Inbound

* Controllers;
* RabbitMQ Consumers.

### Outbound

* Repositories;
* Gateways HTTP;
* RabbitMQ Publisher;
* Outbox Dispatcher.

---

## BuildingBlocks

Foi criado um projeto compartilhado para centralizar componentes reutilizáveis entre os microsserviços.

```text
BuildingBlocks
├── Contracts
├── Messaging
├── Outbox
└── Shared
    ├── Domain
    ├── Exceptions
    ├── Filters
    ├── Repositories
    ├── Serialization
    └── Wrapper
```

---

## Contracts

Contratos compartilhados entre os serviços: 

* PropostaAprovadaEvent
* PropostaRejeitadaEvent
* ContratacaoEfetuadaEvent

---

## Messaging

Infraestrutura compartilhada de mensageria:

* abstrações de publisher;
* abstrações de consumer;
* configuração de exchanges;
* filas de retry;
* dead-letter queue (DLQ).

---

## Outbox

Implementação do padrão Outbox Pattern para garantir consistência entre:

* persistência em banco;
* publicação de eventos.

---

## Shared

### Domain

Objetos comuns:

* Entity;
* AggregateRoot;
* Error;
* Enum.

### Exception

Handler de exceções compartilhado.

### Filters

Action filter reutilizáveis.

### Repository

Abstrações de persistência.

### Serialization

Configurações compartilhadas de serialização.

### Wrapper

Implementação do Result Pattern:

```csharp
Result.Success(...)
Result.Failure(...)
```

---

# Microsserviços

## PropostaService

Responsável por:

* Criar propostas;
* Consultar propostas;
* Aprovar propostas;
* Rejeitar propostas;
* Publicar eventos de domínio.

---

## ContratacaoService

Responsável por:

* Efetivar contratações;
* Consultar propostas no PropostaService;
* Processar eventos de proposta aprovada;
* Realizar contratação automática;
* Publicar eventos de domínio.

---

# Comunicação Entre Serviços

## Síncrona

HTTP:

```text
ContratacaoService
        ↓
    PropostaService
```

---

## Assíncrona

RabbitMQ:

```text
PropostaService
        ↓
      RabbitMQ
        ↓
ContratacaoService
```

---

# Garantia de Consistência

Foi implementado o padrão **Outbox Pattern** para garantir consistência entre:

* Persistência em banco de dados;
* Publicação de eventos no RabbitMQ.

---

# Mensageria

Eventos publicados:

* PropostaAprovadaEvent
* PropostaRejeitadaEvent
* ContratacaoEfetuadaEvent

Cada fila possui:

* Queue principal;
* Retry Queue;
* Dead Letter Queue (DLQ).

---

# Persistência

Cada microsserviço possui seu próprio banco de dados:

* PropostaDb
* ContratacaoDb

---

# Validação

As entradas da API são validadas utilizando:

* FluentValidation
* Action Filters globais

As regras de negócio permanecem encapsuladas no domínio.

---

# Observabilidade

Foi utilizado:

* Serilog
* Logging estruturado
* Correlation através do TraceIdentifier do ASP.NET Core

Exemplo:

```text
[13:10:24 INF]
[InsuranceFast.ContratacaoService.Application.UseCases.EfetuarContratacaoUseCase]
Contratação criada com sucesso.
```

---

# Testes

## Testes Unitários

Cobrem:

* Entidades de domínio;
* Use Cases;
* Consumers;
* Gateways.

Tecnologias:

* xUnit
* FluentAssertions
* NSubstitute

---

## Teste de Integração

Foi implementado um teste de integração utilizando:

* Testcontainers
* SQL Server em container
* RabbitMQ em container
* WebApplicationFactory

Objetivo:

Validar o fluxo completo:

```text
Proposta aprovada
        ↓
RabbitMQ
        ↓
Consumer
        ↓
Contratação criada
        ↓
Persistência em banco
```

---

# Executando Localmente

## Pré-requisitos

* .NET SDK 8
* Docker Desktop

---

# Restaurar pacotes

```bash
dotnet restore
```

---

# Build

```bash
dotnet build
```

---

# Executar APIs localmente

PropostaService:

```bash
dotnet run --project src/PropostaService/InsuranceFast.PropostaService.Api
```

ContratacaoService:

```bash
dotnet run --project src/ContratacaoService/InsuranceFast.ContratacaoService.Api
```

---

# Executar testes

```bash
dotnet test
```

---

# Executando com Docker

## Build e subida completa do ambiente

```bash
docker compose up -d --build
```

---

## Parar ambiente

```bash
docker compose down
```

---

## Remover inclusive os volumes

```bash
docker compose down -v
```

---

# Serviços Disponíveis

## PropostaService

```text
http://localhost:5001/swagger
```

---

## ContratacaoService

```text
http://localhost:5002/swagger
```

---

## RabbitMQ Management

```text
http://localhost:15672
```

Usuário:

```text
guest
```

Senha:

```text
guest
```

---

# Banco de Dados

SQL Server:

```text
localhost,1433
```

Usuário:

```text
sa
```

Senha:

```text
1nSuR4nC3f45T@2026
```

---

# Migrations

As migrations são aplicadas automaticamente durante a inicialização das APIs:

```csharp
db.Database.Migrate();
```

Não é necessário executar comandos adicionais.

---

# Diferenciais Implementados

Além dos requisitos solicitados, foram implementados:

* Outbox Pattern;
* FluentValidation;
* RabbitMQ com Retry e Dead Letter Queue;
* Logging estruturado com Serilog;
* Testes de integração com Testcontainers;
* Containers Docker para toda a infraestrutura;
* Result Pattern para tratamento de falhas sem uso de exceções de fluxo;
* Observabilidade e rastreabilidade de requisições.
* Shared Kernel através do projeto BuildingBlocks;
* Contratos de integração compartilhados.
* Migrations automáticas;


---

# Possíveis Evoluções

* Health Checks;
* OpenTelemetry;
* Distributed Tracing;
* Cache distribuído;
* Versionamento de APIs;
* Autenticação e autorização;
* Circuit Breaker e Retry Policies com Polly;
* CI/CD Pipeline.
