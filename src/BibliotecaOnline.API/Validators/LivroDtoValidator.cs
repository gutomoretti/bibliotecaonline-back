using BibliotecaOnline.Application.DTOs;
using FluentValidation;

namespace BibliotecaOnline.API.Validators
{
    /// <summary>
    /// Validador para criação de livro
    /// </summary>
    public class LivroCreateDtoValidator : AbstractValidator<LivroCreateDto>
    {
        public LivroCreateDtoValidator()
        {
            RuleFor(x => x.Titulo)
                .NotEmpty().WithMessage("O título do livro é obrigatório")
                .MaximumLength(300).WithMessage("O título deve ter no máximo 300 caracteres");

            RuleFor(x => x.Subtitulo)
                .MaximumLength(200).WithMessage("O subtítulo deve ter no máximo 200 caracteres");

            RuleFor(x => x.ISBN)
                .MaximumLength(20).WithMessage("O ISBN deve ter no máximo 20 caracteres")
                .Matches(@"^(\d{10}|\d{13})$").WithMessage("O ISBN deve conter 10 ou 13 dígitos")
                .When(x => !string.IsNullOrEmpty(x.ISBN));

            RuleFor(x => x.AnoPublicacao)
                .InclusiveBetween(1000, DateTime.Now.Year).WithMessage($"O ano de publicação deve estar entre 1000 e {DateTime.Now.Year}");

            RuleFor(x => x.NumeroPaginas)
                .GreaterThan(0).WithMessage("O número de páginas deve ser maior que zero")
                .When(x => x.NumeroPaginas.HasValue);

            RuleFor(x => x.Editora)
                .MaximumLength(200).WithMessage("A editora deve ter no máximo 200 caracteres");

            RuleFor(x => x.Sinopse)
                .MaximumLength(2000).WithMessage("A sinopse deve ter no máximo 2000 caracteres");

            RuleFor(x => x.Idioma)
                .MaximumLength(50).WithMessage("O idioma deve ter no máximo 50 caracteres");

            RuleFor(x => x.AutorId)
                .GreaterThan(0).WithMessage("O ID do autor é obrigatório");

            RuleFor(x => x.GeneroId)
                .GreaterThan(0).WithMessage("O ID do gênero é obrigatório");
        }
    }

    /// <summary>
    /// Validador para atualização de livro
    /// </summary>
    public class LivroUpdateDtoValidator : AbstractValidator<LivroUpdateDto>
    {
        public LivroUpdateDtoValidator()
        {
            RuleFor(x => x.Titulo)
                .NotEmpty().WithMessage("O título do livro é obrigatório")
                .MaximumLength(300).WithMessage("O título deve ter no máximo 300 caracteres");

            RuleFor(x => x.Subtitulo)
                .MaximumLength(200).WithMessage("O subtítulo deve ter no máximo 200 caracteres");

            RuleFor(x => x.ISBN)
                .MaximumLength(20).WithMessage("O ISBN deve ter no máximo 20 caracteres")
                .Matches(@"^(\d{10}|\d{13})$").WithMessage("O ISBN deve conter 10 ou 13 dígitos")
                .When(x => !string.IsNullOrEmpty(x.ISBN));

            RuleFor(x => x.AnoPublicacao)
                .InclusiveBetween(1000, DateTime.Now.Year).WithMessage($"O ano de publicação deve estar entre 1000 e {DateTime.Now.Year}");

            RuleFor(x => x.NumeroPaginas)
                .GreaterThan(0).WithMessage("O número de páginas deve ser maior que zero")
                .When(x => x.NumeroPaginas.HasValue);

            RuleFor(x => x.Editora)
                .MaximumLength(200).WithMessage("A editora deve ter no máximo 200 caracteres");

            RuleFor(x => x.Sinopse)
                .MaximumLength(2000).WithMessage("A sinopse deve ter no máximo 2000 caracteres");

            RuleFor(x => x.Idioma)
                .MaximumLength(50).WithMessage("O idioma deve ter no máximo 50 caracteres");

            RuleFor(x => x.AutorId)
                .GreaterThan(0).WithMessage("O ID do autor é obrigatório");

            RuleFor(x => x.GeneroId)
                .GreaterThan(0).WithMessage("O ID do gênero é obrigatório");
        }
    }
}