using CatalogoB2B.Application.DTOs.Categorias;
using FluentValidation;

namespace CatalogoB2B.Application.Validators.Categorias
{
    public class AtualizarCategoriaValidator : AbstractValidator<AtualizarCategoriaDto>
    {
        public AtualizarCategoriaValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("O campo {PropertyName} é obrigatório");

            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("O campo {PropertyName} é obrigatório!")
                .Length(3,100).WithMessage("O campo {PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres.");
        }
    }
}