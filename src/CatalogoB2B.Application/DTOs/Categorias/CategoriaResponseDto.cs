namespace CatalogoB2B.Application.DTOs.Categorias
{
    public record CategoriaResponseDto
    (
        Guid Id,
        string Nome,
        bool Ativo
    );
}