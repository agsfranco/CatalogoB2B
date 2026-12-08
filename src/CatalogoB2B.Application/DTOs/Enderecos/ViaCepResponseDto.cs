using CatalogoB2B.Domain.Enums;

namespace CatalogoB2B.Application.DTOs.Enderecos
{
    public record ViaCepResponseDto
    (
        string? CEP,
        string? Logradouro,
        string? Complemento,
        string? Bairro,
        string? Localidade,
        string? Uf,
        bool? Erro
    );
}