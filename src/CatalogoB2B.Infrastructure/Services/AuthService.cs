using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CatalogoB2B.Application.DTOs.Auth;
using CatalogoB2B.Application.Interfaces;
using CatalogoB2B.Domain.Enums;
using CatalogoB2B.Domain.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace CatalogoB2B.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;

        public AuthService(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
        }

        public async Task RegistrarAsync(RegistrarUsuarioDto dto)
        {
            var user = new IdentityUser { UserName = dto.Email, Email = dto.Email };
            var result =  await _userManager.CreateAsync(user, dto.Senha);
            if (!result.Succeeded)
                throw new DomainException(string.Join(" ", result.Errors.Select(e => e.Description)));                
            
            var roleName = dto.Perfil.ToString();
            if (!await _roleManager.RoleExistsAsync(roleName))
                await _roleManager.CreateAsync(new IdentityRole(roleName));
            
            await _userManager.AddToRoleAsync(user, roleName);
        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user is null || !await _userManager.CheckPasswordAsync(user, dto.Senha))
            {
                throw new DomainException("E-mail ou senha inválidos.");
            }

            var roles = await _userManager.GetRolesAsync(user);
            var perfilPrincipal = roles.FirstOrDefault() ?? PerfilUsuario.Operador.ToString();

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),                     // ID único do usuário
                new Claim(JwtRegisteredClaimNames.Email, user.Email!),               // E-mail
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),   // ID único do token
                new Claim(ClaimTypes.Role, perfilPrincipal)                          // Perfil (usado pelo [Authorize(Roles = "...")])
            };

            var secretKey = _configuration["Jwt:SecretKey"] 
                ?? throw new InvalidOperationException("Chave secreta JWT não configurada.");
            
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expiracao = DateTime.UtcNow.AddHours(2);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"] ?? "CatalogoB2B",
                audience: _configuration["Jwt:Audience"] ?? "CatalogoB2B.Clientes",
                claims: claims,
                expires: expiracao,
                signingCredentials: credentials
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return new LoginResponseDto(
                Token: tokenString,
                Expiracao: expiracao,
                Nome: user.UserName ?? dto.Email,
                Email: user.Email!,
                Perfil: Enum.Parse<PerfilUsuario>(perfilPrincipal)
            );
        }
    }
}