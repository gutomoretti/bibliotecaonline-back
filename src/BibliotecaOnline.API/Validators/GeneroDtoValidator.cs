using BibliotecaOnline.Application.DTOs;
using FluentValidation;

namespace BibliotecaOnline.API.Validators
{
    /// <summary>
    /// Validador para criação de gênero
    /// </summary>
    public class GeneroCreateDtoValidator : AbstractValidator<GeneroCreateDto>
    {
        public GeneroCreateDtoValidator()
        {
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("O nome do gênero é obrigatório")
                .MaximumLength(100).WithMessage("O nome do gênero deve ter no máximo 100 caracteres");

            RuleFor(x => x.Descricao)
                .MaximumLength(500).WithMessage("A descrição deve ter no máximo 500 caracteres");
        }
    }

    /// <summary>
    /// Validador para atualização de gênero
    /// </summary>
    public class GeneroUpdateDtoValidator : AbstractValidator<GeneroUpdateDto>
    {
        public GeneroUpdateDtoValidator()
        {
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("O nome do gênero é obrigatório")
                .MaximumLength(100).WithMessage("O nome do gênero deve ter no máximo 100 caracteres");

            RuleFor(x => x.Descricao)
                .MaximumLength(500).WithMessage("A descrição deve ter no máximo 500 caracteres");
        }
    }
}