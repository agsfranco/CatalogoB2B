using CatalogoB2B.Domain.Enums;

namespace CatalogoB2B.Application.DTOs.Auth
{
    public record LoginResponseDto
    (
        string Token, 
        DateTime Expiracao, 
        string Nome, 
        string Email, 
        PerfilUsuario Perfil
    );
}