using CatalogoB2B.Domain.Enums;

namespace CatalogoB2B.Application.DTOs.Produtos
{
    public record AtualizarProdutoDto
    (
        Guid Id,
        string CodigoSKU,
        string Nome,
        string? DescricaoTecnica,
        decimal Preco,
        UnidadeMedida UnidadeMedida,
        decimal Estoque,
        Guid FornecedorId,
        Guid CategoriaId        
    );
}