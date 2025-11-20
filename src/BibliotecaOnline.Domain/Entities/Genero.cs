using FluentValidation;

namespace BibliotecaOnline.Domain.Entities
{
    /// <summary>
    /// Entidade que representa um gênero de livro
    /// </summary>
    public class Genero : BaseEntity
    {
        public string Nome { get; private set; }
        public string? Descricao { get; private set; }
        
        // Relacionamento
        public virtual ICollection<Livro> Livros { get; private set; }

        protected Genero() { }

        public Genero(string nome, string? descricao = null)
        {
            Nome = nome;
            Descricao = descricao;
            Livros = new List<Livro>();
            
            Validate();
        }

        public void Atualizar(string nome, string? descricao = null)
        {
            Nome = nome;
            Descricao = descricao;
            DataAtualizacao = DateTime.Now;
            
            Validate();
        }

        private void Validate()
        {
            var validator = new GeneroValidator();
            var result = validator.Validate(this);
            if (!result.IsValid)
            {
                throw new ValidationException(result.Errors);
            }
        }
    }

    public class GeneroValidator : AbstractValidator<Genero>
    {
        public GeneroValidator()
        {
            RuleFor(g => g.Nome)
                .NotEmpty().WithMessage("O nome do gênero é obrigatório")
                .MaximumLength(100).WithMessage("O nome do gênero deve ter no máximo 100 caracteres");

            RuleFor(g => g.Descricao)
                .MaximumLength(500).WithMessage("A descrição deve ter no máximo 500 caracteres");
        }
    }
}