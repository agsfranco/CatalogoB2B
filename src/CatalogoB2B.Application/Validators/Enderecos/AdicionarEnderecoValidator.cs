using CatalogoB2B.Application.DTOs.Enderecos;
using FluentValidation;

namespace CatalogoB2B.Application.Validators.Enderecos
{
    public class AdicionarEnderecoValidator : AbstractValidator<AdicionarEnderecoDto>
    {
        public AdicionarEnderecoValidator()
        {
            RuleFor(x => x.TipoEndereco)
                .IsInEnum().WithMessage("O valor '{PropertyValue}' não é válido para o campo {PropertyName}.");
            RuleFor(x => x.Logradouro)
                .NotEmpty().WithMessage("O campo {PropertyName} é obrigatório!")
                .Length(3,200).WithMessage("O campo {PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres.");
            RuleFor(x => x.Numero)
                .NotEmpty().WithMessage("O campo {PropertyName} é obrigatório!")
                .Length(1,20).WithMessage("O campo {PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres.");
            RuleFor(x => x.Complemento)
                .Length(3,100)
                .When(x => !string.IsNullOrWhiteSpace(x.Complemento))
                .WithMessage("O campo {PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres.");
            RuleFor(x => x.Bairro)
                .NotEmpty().WithMessage("O campo {PropertyName} é obrigatório!")
                .Length(3,100).WithMessage("O campo {PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres.");
            RuleFor(x => x.Cidade)
                .NotEmpty().WithMessage("O campo {PropertyName} é obrigatório!")
                .Length(3,100).WithMessage("O campo {PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres.");                
            RuleFor(x => x.Estado)
                .IsInEnum().WithMessage("O valor '{PropertyValue}' não é válido para o campo {PropertyName}.");
            RuleFor(x => x.CEP)
                .NotEmpty().WithMessage("O campo {PropertyName} é obrigatório!")
                .Matches(@"^\d{8}$").WithMessage("O campo {PropertyName} deve ter exatamente 8 dígitos numéricos.");
            RuleFor(x => x.Pais)
                .NotEmpty().WithMessage("O campo {PropertyName} é obrigatório!")
                .Length(3,60).WithMessage("O campo {PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres.");
        }
    }
}