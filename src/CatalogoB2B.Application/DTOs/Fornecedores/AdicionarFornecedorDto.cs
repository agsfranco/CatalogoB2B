using CatalogoB2B.Application.DTOs.Enderecos;
using CatalogoB2B.Domain.Enums;

namespace CatalogoB2B.Application.DTOs.Fornecedores
{
    public record AdicionarFornecedorDto
    (
        string Nome,
        string? NomeFantasia,
        TipoFornecedor TipoFornecedor,        
        string Documento,
        string? Email,
        string? Telefone,
        IEnumerable<AdicionarEnderecoDto> Enderecos
    );
}