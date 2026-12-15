using System.Text.Json.Serialization;

namespace CatalogoB2B.Application.DTOs.Enderecos
{
    public record CepResponseDto
    (
        string? CEP,
        string? Logradouro,
        string? Complemento,
        string? Bairro,
        string? Localidade,
        string? Uf,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string? Erro
    );
}