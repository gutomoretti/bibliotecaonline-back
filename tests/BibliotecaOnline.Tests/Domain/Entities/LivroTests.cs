using BibliotecaOnline.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace BibliotecaOnline.Tests.Domain.Entities
{
    /// <summary>
    /// Testes unitários para a entidade Livro
    /// </summary>
    public class LivroTests
    {
        [Fact]
        public void Deve_Criar_Livro_Valido()
        {
            // Arrange & Act
            var livro = new Livro(
                "Dom Casmurro", 
                1899, 
                1, 
                1, 
                "Um romance sobre ciúmes", 
                "9788535906438", 
                256, 
                "Editora Garnier", 
                "Romance sobre ciúmes e traição", 
                "Português"
            );

            // Assert
            livro.Should().NotBeNull();
            livro.Titulo.Should().Be("Dom Casmurro");
            livro.AnoPublicacao.Should().Be(1899);
            livro.AutorId.Should().Be(1);
            livro.GeneroId.Should().Be(1);
            livro.Subtitulo.Should().Be("Um romance sobre ciúmes");
            livro.ISBN.Should().Be("9788535906438");
            livro.NumeroPaginas.Should().Be(256);
            livro.Editora.Should().Be("Editora Garnier");
            livro.Sinopse.Should().Be("Romance sobre ciúmes e traição");
            livro.Idioma.Should().Be("Português");
            livro.Ativo.Should().BeTrue();
        }

        [Fact]
        public void Deve_Criar_Livro_Somente_Com_Dados_Obrigatorios()
        {
            // Arrange & Act
            var livro = new Livro("O Cortiço", 1890, 1, 1);

            // Assert
            livro.Should().NotBeNull();
            livro.Titulo.Should().Be("O Cortiço");
            livro.AnoPublicacao.Should().Be(1890);
            livro.AutorId.Should().Be(1);
            livro.GeneroId.Should().Be(1);
            livro.Subtitulo.Should().BeNull();
            livro.ISBN.Should().BeNull();
            livro.NumeroPaginas.Should().BeNull();
            livro.Editora.Should().BeNull();
            livro.Sinopse.Should().BeNull();
            livro.Idioma.Should().BeNull();
        }

        [Fact]
        public void Deve_Lancar_Excecao_Quando_Titulo_Vazio()
        {
            // Arrange, Act & Assert
            var action = () => new Livro("", 2000, 1, 1);
            action.Should().Throw<FluentValidation.ValidationException>()
                  .WithMessage("*título*obrigatório*");
        }

        [Fact]
        public void Deve_Lancar_Excecao_Quando_Ano_Publicacao_Invalido()
        {
            // Arrange, Act & Assert
            var action = () => new Livro("Título", 999, 1, 1);
            action.Should().Throw<FluentValidation.ValidationException>()
                  .WithMessage("*1000*");
        }

        [Fact]
        public void Deve_Lancar_Excecao_Quando_ISBN_Invalido()
        {
            // Arrange, Act & Assert
            var action = () => new Livro("Título", 2000, 1, 1, null, "12345");
            action.Should().Throw<FluentValidation.ValidationException>()
                  .WithMessage("*10*13*dígitos*");
        }

        [Fact]
        public void Deve_Lancar_Excecao_Quando_Numero_Paginas_Invalido()
        {
            // Arrange, Act & Assert
            var action = () => new Livro("Título", 2000, 1, 1, null, null, 0);
            action.Should().Throw<FluentValidation.ValidationException>()
                  .WithMessage("*maior*zero*");
        }

        [Fact]
        public void Deve_Atualizar_Livro_Corretamente()
        {
            // Arrange
            var livro = new Livro("Memórias Póstumas de Brás Cubas", 1881, 1, 1);

            // Act
            livro.Atualizar(
                "Memórias Póstumas", 
                1881, 
                1, 
                1, 
                "De Brás Cubas", 
                "9788535906445", 
                208, 
                "Editora Garnier", 
                "Obra-prima do realismo brasileiro", 
                "Português"
            );

            // Assert
            livro.Titulo.Should().Be("Memórias Póstumas");
            livro.Subtitulo.Should().Be("De Brás Cubas");
            livro.ISBN.Should().Be("9788535906445");
            livro.NumeroPaginas.Should().Be(208);
            livro.Editora.Should().Be("Editora Garnier");
            livro.Sinopse.Should().Be("Obra-prima do realismo brasileiro");
            livro.Idioma.Should().Be("Português");
            livro.DataAtualizacao.Should().NotBeNull();
        }

        [Fact]
        public void Deve_Inativar_Livro()
        {
            // Arrange
            var livro = new Livro("Quincas Borba", 1891, 1, 1);

            // Act
            livro.Inativar();

            // Assert
            livro.Ativo.Should().BeFalse();
            livro.DataAtualizacao.Should().NotBeNull();
        }
    }
}