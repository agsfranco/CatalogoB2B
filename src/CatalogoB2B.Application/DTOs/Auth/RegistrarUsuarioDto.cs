using CatalogoB2B.Domain.Enums;

namespace CatalogoB2B.Application.DTOs.Auth
{
    public record RegistrarUsuarioDto
    (
        string Nome, 
        string Email, 
        string Senha,
        PerfilUsuario Perfil
    );
}