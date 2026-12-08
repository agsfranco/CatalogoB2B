using CatalogoB2B.Application.DTOs.Fornecedores;
using CatalogoB2B.Application.Validators.Enderecos;
using FluentValidation;

namespace CatalogoB2B.Application.Validators.Fornecedores
{
    public class AdicionarFornecedorValidator : AbstractValidator<AdicionarFornecedorDto>
    {
        public AdicionarFornecedorValidator()
        {
            RuleFor(f => f.Nome)
                .NotEmpty().WithMessage("O campo {PropertyName} é obrigatório!")
                .Length(3,100).WithMessage("O campo {PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres.");
            RuleFor(f => f.NomeFantasia)
                .Length(3,100)
                .When(x => !string.IsNullOrWhiteSpace(x.NomeFantasia))
                .WithMessage("O campo {PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres.");
            RuleFor(f => f.Documento)
                .NotEmpty().WithMessage("O campo {PropertyName} é obrigatório!")
                .Matches(@"^\d{14}$").WithMessage("O campo {PropertyName} deve ter exatamente 14 dígitos numéricos.");
            RuleFor(f => f.TipoFornecedor)
                .IsInEnum().WithMessage("O campo {PropertyName} é obrigatório!");
            RuleFor(f => f.Email)
                .EmailAddress().WithMessage("Informe um endereço de e-mail válido.");
            RuleFor(f => f.Telefone)
                .Length(3,100)
                .When(x => !string.IsNullOrWhiteSpace(x.Telefone))
                .WithMessage("O campo {PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres.");
            RuleForEach(x => x.Enderecos).SetValidator(new AdicionarEnderecoValidator());
        }
    }
}