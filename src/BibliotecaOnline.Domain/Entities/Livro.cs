using FluentValidation;

namespace BibliotecaOnline.Domain.Entities
{
    /// <summary>
    /// Entidade que representa um livro
    /// </summary>
    public class Livro : BaseEntity
    {
        public string Titulo { get; private set; }
        public string? Subtitulo { get; private set; }
        public string? ISBN { get; private set; }
        public int AnoPublicacao { get; private set; }
        public int? NumeroPaginas { get; private set; }
        public string? Editora { get; private set; }
        public string? Sinopse { get; private set; }
        public string? Idioma { get; private set; }
        
        // Chaves estrangeiras
        public int AutorId { get; private set; }
        public int GeneroId { get; private set; }
        
        // Relacionamentos
        public virtual Autor Autor { get; private set; }
        public virtual Genero Genero { get; private set; }

        protected Livro() { }

        public Livro(string titulo, int anoPublicacao, int autorId, int generoId, 
                    string? subtitulo = null, string? isbn = null, int? numeroPaginas = null, 
                    string? editora = null, string? sinopse = null, string? idioma = null)
        {
            Titulo = titulo;
            Subtitulo = subtitulo;
            ISBN = isbn;
            AnoPublicacao = anoPublicacao;
            NumeroPaginas = numeroPaginas;
            Editora = editora;
            Sinopse = sinopse;
            Idioma = idioma;
            AutorId = autorId;
            GeneroId = generoId;
            
            Validate();
        }

        public void Atualizar(string titulo, int anoPublicacao, int autorId, int generoId, 
                             string? subtitulo = null, string? isbn = null, int? numeroPaginas = null, 
                             string? editora = null, string? sinopse = null, string? idioma = null)
        {
            Titulo = titulo;
            Subtitulo = subtitulo;
            ISBN = isbn;
            AnoPublicacao = anoPublicacao;
            NumeroPaginas = numeroPaginas;
            Editora = editora;
            Sinopse = sinopse;
            Idioma = idioma;
            AutorId = autorId;
            GeneroId = generoId;
            DataAtualizacao = DateTime.Now;
            
            Validate();
        }

        private void Validate()
        {
            var validator = new LivroValidator();
            var result = validator.Validate(this);
            if (!result.IsValid)
            {
                throw new ValidationException(result.Errors);
            }
        }
    }

    public class LivroValidator : AbstractValidator<Livro>
    {
        public LivroValidator()
        {
            RuleFor(l => l.Titulo)
                .NotEmpty().WithMessage("O título do livro é obrigatório")
                .MaximumLength(300).WithMessage("O título deve ter no máximo 300 caracteres");

            RuleFor(l => l.Subtitulo)
                .MaximumLength(200).WithMessage("O subtítulo deve ter no máximo 200 caracteres");

            RuleFor(l => l.ISBN)
                .MaximumLength(20).WithMessage("O ISBN deve ter no máximo 20 caracteres")
                .Matches(@"^(\d{10}|\d{13})$").WithMessage("O ISBN deve conter 10 ou 13 dígitos")
                .When(l => !string.IsNullOrEmpty(l.ISBN));

            RuleFor(l => l.AnoPublicacao)
                .InclusiveBetween(1000, DateTime.Now.Year).WithMessage($"O ano de publicação deve estar entre 1000 e {DateTime.Now.Year}");

            RuleFor(l => l.NumeroPaginas)
                .GreaterThan(0).WithMessage("O número de páginas deve ser maior que zero")
                .When(l => l.NumeroPaginas.HasValue);

            RuleFor(l => l.Editora)
                .MaximumLength(200).WithMessage("A editora deve ter no máximo 200 caracteres");

            RuleFor(l => l.Sinopse)
                .MaximumLength(2000).WithMessage("A sinopse deve ter no máximo 2000 caracteres");

            RuleFor(l => l.Idioma)
                .MaximumLength(50).WithMessage("O idioma deve ter no máximo 50 caracteres");

            RuleFor(l => l.AutorId)
                .GreaterThan(0).WithMessage("O ID do autor é obrigatório");

            RuleFor(l => l.GeneroId)
                .GreaterThan(0).WithMessage("O ID do gênero é obrigatório");
        }
    }
}