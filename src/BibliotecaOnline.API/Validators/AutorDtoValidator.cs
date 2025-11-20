using BibliotecaOnline.Application.DTOs;
using FluentValidation;

namespace BibliotecaOnline.API.Validators
{
    /// <summary>
    /// Validador para criação de autor
    /// </summary>
    public class AutorCreateDtoValidator : AbstractValidator<AutorCreateDto>
    {
        public AutorCreateDtoValidator()
        {
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("O nome do autor é obrigatório")
                .MaximumLength(200).WithMessage("O nome do autor deve ter no máximo 200 caracteres");

            RuleFor(x => x.Biografia)
                .MaximumLength(2000).WithMessage("A biografia deve ter no máximo 2000 caracteres");

            RuleFor(x => x.Nacionalidade)
                .MaximumLength(100).WithMessage("A nacionalidade deve ter no máximo 100 caracteres");

            RuleFor(x => x.DataNascimento)
                .LessThan(DateTime.Now).WithMessage("A data de nascimento deve ser anterior à data atual")
                .When(x => x.DataNascimento.HasValue);
        }
    }

    /// <summary>
    /// Validador para atualização de autor
    /// </summary>
    public class AutorUpdateDtoValidator : AbstractValidator<AutorUpdateDto>
    {
        public AutorUpdateDtoValidator()
        {
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("O nome do autor é obrigatório")
                .MaximumLength(200).WithMessage("O nome do autor deve ter no máximo 200 caracteres");

            RuleFor(x => x.Biografia)
                .MaximumLength(2000).WithMessage("A biografia deve ter no máximo 2000 caracteres");

            RuleFor(x => x.Nacionalidade)
                .MaximumLength(100).WithMessage("A nacionalidade deve ter no máximo 100 caracteres");

            RuleFor(x => x.DataNascimento)
                .LessThan(DateTime.Now).WithMessage("A data de nascimento deve ser anterior à data atual")
                .When(x => x.DataNascimento.HasValue);
        }
    }
}