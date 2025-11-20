using FluentValidation;

namespace BibliotecaOnline.Domain.Entities
{
    /// <summary>
    /// Entidade que representa um autor
    /// </summary>
    public class Autor : BaseEntity
    {
        public string Nome { get; private set; }
        public string? Biografia { get; private set; }
        public DateTime? DataNascimento { get; private set; }
        public string? Nacionalidade { get; private set; }
        
        // Relacionamento
        public virtual ICollection<Livro> Livros { get; private set; }

        protected Autor() { }

        public Autor(string nome, string? biografia = null, DateTime? dataNascimento = null, string? nacionalidade = null)
        {
            Nome = nome;
            Biografia = biografia;
            DataNascimento = dataNascimento;
            Nacionalidade = nacionalidade;
            Livros = new List<Livro>();
            
            Validate();
        }

        public void Atualizar(string nome, string? biografia = null, DateTime? dataNascimento = null, string? nacionalidade = null)
        {
            Nome = nome;
            Biografia = biografia;
            DataNascimento = dataNascimento;
            Nacionalidade = nacionalidade;
            DataAtualizacao = DateTime.Now;
            
            Validate();
        }

        private void Validate()
        {
            var validator = new AutorValidator();
            var result = validator.Validate(this);
            if (!result.IsValid)
            {
                throw new ValidationException(result.Errors);
            }
        }
    }

    public class AutorValidator : AbstractValidator<Autor>
    {
        public AutorValidator()
        {
            RuleFor(a => a.Nome)
                .NotEmpty().WithMessage("O nome do autor é obrigatório")
                .MaximumLength(200).WithMessage("O nome do autor deve ter no máximo 200 caracteres");

            RuleFor(a => a.Biografia)
                .MaximumLength(2000).WithMessage("A biografia deve ter no máximo 2000 caracteres");

            RuleFor(a => a.Nacionalidade)
                .MaximumLength(100).WithMessage("A nacionalidade deve ter no máximo 100 caracteres");

            RuleFor(a => a.DataNascimento)
                .LessThan(DateTime.Now).WithMessage("A data de nascimento deve ser anterior à data atual")
                .When(a => a.DataNascimento.HasValue);
        }
    }
}