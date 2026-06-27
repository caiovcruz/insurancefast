using FluentAssertions;
using InsuranceFast.ContratacaoService.Domain.Entities;
using InsuranceFast.ContratacaoService.Domain.Errors;
using InsuranceFast.Shared.Wrapper;

namespace InsuranceFast.ContratacaoService.Test.Domain.Entities
{
    public class ContratacaoTests
    {
        [Fact]
        public void Create_ShouldReturnSuccess_WhenPropostaIdIsValid()
        {
            // Arrange
            var propostaId = Guid.NewGuid();

            // Act
            var result = Contratacao.Create(propostaId);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Status.Should().Be(ResultStatus.Created);

            result.Data.Should().NotBeNull();
            result.Data!.PropostaId.Should().Be(propostaId);

            result.Data.Id.Should().NotBe(Guid.Empty);
            result.Data.DataContratacao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        }

        [Fact]
        public void Create_ShouldReturnFailure_WhenPropostaIdIsEmpty()
        {
            // Arrange
            var propostaId = Guid.Empty;

            // Act
            var result = Contratacao.Create(propostaId);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Status.Should().Be(ResultStatus.BadRequest);

            result.Errors.Should()
                .Contain(ContratacaoErrors.PropostaInvalida);

            result.Data.Should().BeNull();
        }

        [Fact]
        public void Create_ShouldSetDataContratacao()
        {
            // Arrange
            var propostaId = Guid.NewGuid();

            // Act
            var result = Contratacao.Create(propostaId);

            // Assert
            result.Data!.DataContratacao.Should().NotBe(default);
        }
    }
}
