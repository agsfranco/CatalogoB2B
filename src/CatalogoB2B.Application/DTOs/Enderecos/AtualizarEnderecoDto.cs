using CatalogoB2B.Domain.Enums;

namespace CatalogoB2B.Application.DTOs.Enderecos
{
    public record AtualizarEnderecoDto
    (
        Guid Id,
        TipoEndereco TipoEndereco,
        string Logradouro,
        string Numero,
        string? Complemento,
        string Bairro,
        string Cidade,
        EstadoBrasil Estado,
        string CEP,
        string Pais,
        Guid FornecedorId
    );
}