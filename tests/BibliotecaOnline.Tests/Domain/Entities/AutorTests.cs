using BibliotecaOnline.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace BibliotecaOnline.Tests.Domain.Entities
{
    /// <summary>
    /// Testes unitários para a entidade Autor
    /// </summary>
    public class AutorTests
    {
        [Fact]
        public void Deve_Criar_Autor_Valido()
        {
            // Arrange & Act
            var autor = new Autor(
                "Machado de Assis", 
                "Escritor brasileiro", 
                new DateTime(1839, 6, 21), 
                "Brasileiro"
            );

            // Assert
            autor.Should().NotBeNull();
            autor.Nome.Should().Be("Machado de Assis");
            autor.Biografia.Should().Be("Escritor brasileiro");
            autor.DataNascimento.Should().Be(new DateTime(1839, 6, 21));
            autor.Nacionalidade.Should().Be("Brasileiro");
            autor.Ativo.Should().BeTrue();
        }

        [Fact]
        public void Deve_Criar_Autor_Somente_Com_Nome_Obrigatorio()
        {
            // Arrange & Act
            var autor = new Autor("José de Alencar");

            // Assert
            autor.Should().NotBeNull();
            autor.Nome.Should().Be("José de Alencar");
            autor.Biografia.Should().BeNull();
            autor.DataNascimento.Should().BeNull();
            autor.Nacionalidade.Should().BeNull();
        }

        [Fact]
        public void Deve_Lancar_Excecao_Quando_Nome_Vazio()
        {
            // Arrange, Act & Assert
            var action = () => new Autor("");
            action.Should().Throw<FluentValidation.ValidationException>()
                  .WithMessage("*nome*obrigatório*");
        }

        [Fact]
        public void Deve_Lancar_Excecao_Quando_Data_Nascimento_Futura()
        {
            // Arrange
            var dataFutura = DateTime.Now.AddDays(1);

            // Act & Assert
            var action = () => new Autor("Nome Teste", null, dataFutura);
            action.Should().Throw<FluentValidation.ValidationException>()
                  .WithMessage("*anterior*data atual*");
        }

        [Fact]
        public void Deve_Atualizar_Autor_Corretamente()
        {
            // Arrange
            var autor = new Autor("Clarice Lispector", "Escritora ucraniana-brasileira");

            // Act
            var novaData = new DateTime(1920, 12, 10);
            autor.Atualizar("Clarice Lispector", "Escritora ucraniana-brasileira, naturalizada brasileira", novaData, "Ucrânia/Brasil");

            // Assert
            autor.Nome.Should().Be("Clarice Lispector");
            autor.Biografia.Should().Be("Escritora ucraniana-brasileira, naturalizada brasileira");
            autor.DataNascimento.Should().Be(novaData);
            autor.Nacionalidade.Should().Be("Ucrânia/Brasil");
            autor.DataAtualizacao.Should().NotBeNull();
        }

        [Fact]
        public void Deve_Inativar_Autor()
        {
            // Arrange
            var autor = new Autor("Graciliano Ramos", "Escritor brasileiro");

            // Act
            autor.Inativar();

            // Assert
            autor.Ativo.Should().BeFalse();
            autor.DataAtualizacao.Should().NotBeNull();
        }
    }
}