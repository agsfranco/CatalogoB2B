using FluentValidation;
using CatalogoB2B.Application.DTOs.Produtos;

namespace CatalogoB2B.Application.Validators.Produtos
{
    public class AtualizarProdutoValidator : AbstractValidator<AtualizarProdutoDto>
    {
        public AtualizarProdutoValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("O campo {PropertyName} é obrigatório");

            RuleFor(x => x.CodigoSKU)
                .NotEmpty().WithMessage("O campo {PropertyName} é obrigatório!")
                .Length(3,50).WithMessage("O campo {PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres.");
            
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("O campo {PropertyName} é obrigatório!")
                .Length(3,100).WithMessage("O campo {PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres.");
                
            RuleFor(x => x.DescricaoTecnica)
                .MaximumLength(255).WithMessage("O campo {PropertyName} deve ter no máximo {MaxLength} caracteres.");
            
            RuleFor(x => x.Preco)
                .PrecisionScale(18,2,false).WithMessage("O campo {PropertyName} deve ter no máximo {ExpectedPrecision} dígitos no total, com até {ExpectedScale} casas decimais.");
        
            RuleFor(x => x.UnidadeMedida)
                .IsInEnum().WithMessage("O valor '{PropertyValue}' não é válido para o campo {PropertyName}.");
        
            RuleFor(x => x.Estoque)
                .PrecisionScale(18,4,false).WithMessage("O campo {PropertyName} deve ter no máximo {ExpectedPrecision} dígitos no total, com até {ExpectedScale} casas decimais.");

            RuleFor(x => x.FornecedorId)
                .NotEmpty().WithMessage("O campo {PropertyName} é obrigatório!");

            RuleFor(x => x.CategoriaId)
                .NotEmpty().WithMessage("O campo {PropertyName} é obrigatório!");
        }
    }
}