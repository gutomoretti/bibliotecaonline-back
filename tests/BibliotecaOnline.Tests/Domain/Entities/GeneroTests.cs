using BibliotecaOnline.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace BibliotecaOnline.Tests.Domain.Entities
{
    /// <summary>
    /// Testes unitários para a entidade Gênero
    /// </summary>
    public class GeneroTests
    {
        [Fact]
        public void Deve_Criar_Genero_Valido()
        {
            // Arrange & Act
            var genero = new Genero("Ficção Científica", "Livros de ficção científica");

            // Assert
            genero.Should().NotBeNull();
            genero.Nome.Should().Be("Ficção Científica");
            genero.Descricao.Should().Be("Livros de ficção científica");
            genero.Ativo.Should().BeTrue();
            genero.DataCriacao.Should().BeCloseTo(DateTime.Now, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void Deve_Lancar_Excecao_Quando_Nome_Vazio()
        {
            // Arrange, Act & Assert
            var action = () => new Genero("");
            action.Should().Throw<FluentValidation.ValidationException>()
                  .WithMessage("*nome*obrigatório*");
        }

        [Fact]
        public void Deve_Lancar_Excecao_Quando_Nome_Muito_Longo()
        {
            // Arrange
            var nomeMuitoLongo = new string('A', 101);

            // Act & Assert
            var action = () => new Genero(nomeMuitoLongo);
            action.Should().Throw<FluentValidation.ValidationException>()
                  .WithMessage("*máximo*100*caracteres*");
        }

        [Fact]
        public void Deve_Atualizar_Genero_Corretamente()
        {
            // Arrange
            var genero = new Genero("Romance", "Livros românticos");

            // Act
            genero.Atualizar("Romance Policial", "Livros de romance policial");

            // Assert
            genero.Nome.Should().Be("Romance Policial");
            genero.Descricao.Should().Be("Livros de romance policial");
            genero.DataAtualizacao.Should().NotBeNull();
        }

        [Fact]
        public void Deve_Inativar_Genero()
        {
            // Arrange
            var genero = new Genero("Terror", "Livros de terror");

            // Act
            genero.Inativar();

            // Assert
            genero.Ativo.Should().BeFalse();
            genero.DataAtualizacao.Should().NotBeNull();
        }

        [Fact]
        public void Deve_Ativar_Genero()
        {
            // Arrange
            var genero = new Genero("Suspense", "Livros de suspense");
            genero.Inativar();

            // Act
            genero.Ativar();

            // Assert
            genero.Ativo.Should().BeTrue();
            genero.DataAtualizacao.Should().NotBeNull();
        }
    }
}