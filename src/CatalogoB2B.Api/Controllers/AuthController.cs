using CatalogoB2B.Application.DTOs.Auth;
using CatalogoB2B.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoB2B.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar(RegistrarUsuarioDto usuarioDto)
        {
            await _authService.RegistrarAsync(usuarioDto);
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDto>> Login(LoginDto loginDto)
        {
            return await _authService.LoginAsync(loginDto);
        }
    }
}