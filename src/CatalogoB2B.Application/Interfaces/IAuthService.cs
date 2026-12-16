using CatalogoB2B.Application.DTOs.Auth;

namespace CatalogoB2B.Application.Interfaces
{
    public interface IAuthService
    {
        Task RegistrarAsync(RegistrarUsuarioDto dto);
        Task<LoginResponseDto> LoginAsync(LoginDto dto);
    }
}