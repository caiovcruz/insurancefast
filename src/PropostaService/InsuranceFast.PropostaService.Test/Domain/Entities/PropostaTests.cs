using FluentAssertions;
using InsuranceFast.PropostaService.Domain.Entities;
using InsuranceFast.PropostaService.Domain.Errors;
using InsuranceFast.Shared.Domain.Enum;
using InsuranceFast.Shared.Wrapper;

namespace InsuranceFast.PropostaService.Test.Domain.Entities
{
    public class PropostaTests
    {
        [Fact]
        public void Create_ShouldCreateProposal_WhenDataIsValid()
        {
            // Act
            var result = Proposta.Create(
                "João Silva",
                100000,
                true);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Status.Should().Be(ResultStatus.Created);

            result.Data.Should().NotBeNull();

            var proposta = result.Data!;

            proposta.NomeSegurado.Should().Be("João Silva");
            proposta.ValorSegurado.Should().Be(100000);
            proposta.ContratacaoAutomatica.Should().BeTrue();
            proposta.Status.Should().Be(StatusProposta.EmAnalise);

            proposta.Id.Should().NotBeEmpty();

            proposta.DataCriacao.Should()
                .BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void Create_ShouldFail_WhenNomeSeguradoIsInvalid(string nomeSegurado)
        {
            // Act
            var result = Proposta.Create(
                nomeSegurado,
                100000,
                false);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Status.Should().Be(ResultStatus.BadRequest);

            result.Errors.Should()
                .Contain(PropostaErrors.NomeObrigatorio);

            result.Data.Should().BeNull();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-100)]
        public void Create_ShouldFail_WhenValorSeguradoIsInvalid(decimal valorSegurado)
        {
            // Act
            var result = Proposta.Create(
                "João",
                valorSegurado,
                false);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Status.Should().Be(ResultStatus.BadRequest);

            result.Errors.Should()
                .Contain(PropostaErrors.ValorInvalido);

            result.Data.Should().BeNull();
        }

        [Fact]
        public void Aprovar_ShouldApproveProposal_WhenStatusIsEmAnalise()
        {
            // Arrange
            var proposta = Proposta.Create(
                "João",
                100000,
                false).Data!;

            // Act
            var result = proposta.Aprovar();

            // Assert
            result.IsSuccess.Should().BeTrue();

            proposta.Status.Should()
                .Be(StatusProposta.Aprovada);
        }

        [Fact]
        public void Aprovar_ShouldFail_WhenProposalIsAlreadyApproved()
        {
            // Arrange
            var proposta = Proposta.Create(
                "João",
                100000,
                false).Data!;

            proposta.Aprovar();

            // Act
            var result = proposta.Aprovar();

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Status.Should().Be(ResultStatus.Conflict);

            result.Errors.Should()
                .Contain(PropostaErrors.JaProcessada);

            proposta.Status.Should()
                .Be(StatusProposta.Aprovada);
        }

        [Fact]
        public void Aprovar_ShouldFail_WhenProposalIsRejected()
        {
            // Arrange
            var proposta = Proposta.Create(
                "João",
                100000,
                false).Data!;

            proposta.Rejeitar();

            // Act
            var result = proposta.Aprovar();

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Status.Should().Be(ResultStatus.Conflict);

            result.Errors.Should()
                .Contain(PropostaErrors.JaProcessada);

            proposta.Status.Should()
                .Be(StatusProposta.Rejeitada);
        }

        [Fact]
        public void Rejeitar_ShouldRejectProposal_WhenStatusIsEmAnalise()
        {
            // Arrange
            var proposta = Proposta.Create(
                "João",
                100000,
                false).Data!;

            // Act
            var result = proposta.Rejeitar();

            // Assert
            result.IsSuccess.Should().BeTrue();

            proposta.Status.Should()
                .Be(StatusProposta.Rejeitada);
        }

        [Fact]
        public void Rejeitar_ShouldFail_WhenProposalIsAlreadyRejected()
        {
            // Arrange
            var proposta = Proposta.Create(
                "João",
                100000,
                false).Data!;

            proposta.Rejeitar();

            // Act
            var result = proposta.Rejeitar();

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Status.Should().Be(ResultStatus.Conflict);

            result.Errors.Should()
                .Contain(PropostaErrors.JaProcessada);

            proposta.Status.Should()
                .Be(StatusProposta.Rejeitada);
        }

        [Fact]
        public void Rejeitar_ShouldFail_WhenProposalIsApproved()
        {
            // Arrange
            var proposta = Proposta.Create(
                "João",
                100000,
                false).Data!;

            proposta.Aprovar();

            // Act
            var result = proposta.Rejeitar();

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Status.Should().Be(ResultStatus.Conflict);

            result.Errors.Should()
                .Contain(PropostaErrors.JaProcessada);

            proposta.Status.Should()
                .Be(StatusProposta.Aprovada);
        }

        [Fact]
        public void Create_ShouldAlwaysStartInEmAnalise()
        {
            var proposta = Proposta.Create(
                "João",
                100000,
                false).Data!;

            proposta.Status.Should()
                .Be(StatusProposta.EmAnalise);
        }
    }
}
