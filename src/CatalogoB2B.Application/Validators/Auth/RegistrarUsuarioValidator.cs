using CatalogoB2B.Application.DTOs.Auth;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace CatalogoB2B.Application.Validators.Auth
{
    public class RegistrarUsuarioValidator : AbstractValidator<RegistrarUsuarioDto>
    {
        public RegistrarUsuarioValidator(IOptions<IdentityOptions> identityOptions)
        {
            var pwdOptions = identityOptions.Value.Password;

            RuleFor(x => x.Senha)
                .NotEmpty().WithMessage("O campo {PropertyName} é obrigatório!")
                .MinimumLength(pwdOptions.RequiredLength)
                .WithMessage($"A senha deve ter no mínimo {pwdOptions.RequiredLength} caracteres.");

            if (pwdOptions.RequireDigit)
            {
                RuleFor(x => x.Senha)
                    .Matches(@"[0-9]").WithMessage("A senha deve conter pelo menos um número.");
            }

            if (pwdOptions.RequireLowercase)
            {
                RuleFor(x => x.Senha)
                    .Matches(@"[a-z]").WithMessage("A senha deve conter pelo menos uma letra minúscula.");
            }

            if (pwdOptions.RequireUppercase)
            {
                RuleFor(x => x.Senha)
                    .Matches(@"[A-Z]").WithMessage("A senha deve conter pelo menos uma letra maiúscula.");
            }

            if (pwdOptions.RequireNonAlphanumeric)
            {
                RuleFor(x => x.Senha)
                    .Matches(@"[^a-zA-Z0-9]").WithMessage("A senha deve conter pelo menos um caractere especial.");
            }

            if (pwdOptions.RequiredUniqueChars > 1)
            {
                RuleFor(x => x.Senha)
                    .Must(s => s is not null && s.Distinct().Count() >= pwdOptions.RequiredUniqueChars)
                    .WithMessage($"A senha deve conter pelo menos {pwdOptions.RequiredUniqueChars} caracter(es) distinto(s).");
            }

            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("O campo {PropertyName} é obrigatório!")
                .Length(3,100).WithMessage("O campo {PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres.");
            
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("O campo {PropertyName} é obrigatório!")
                .MaximumLength(150).WithMessage("O {PropertyName} deve ter no máximo 150 caracteres.")
                .EmailAddress().WithMessage("Informe um {PropertyName} válido.");
                
            RuleFor(x => x.Perfil)
                .NotEmpty().WithMessage("O campo {PropertyName} é obrigatório!")
                .IsInEnum().WithMessage("O valor '{PropertyValue}' não é válido para o campo {PropertyName}.");
        }
    }
}