using CatalogoB2B.Application.DTOs.Auth;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace CatalogoB2B.Application.Validators.Auth
{
    public class LoginValidator : AbstractValidator<LoginDto>
    {
        public LoginValidator(IOptions<IdentityOptions> identityOptions)
        {
            var pwdOptions = identityOptions.Value.Password;

            RuleFor(x => x.Senha)
                .NotEmpty().WithMessage("O campo {PropertyName} é obrigatório!");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("O campo {PropertyName} é obrigatório!")
                .EmailAddress().WithMessage("Informe um {PropertyName} válido.");
        }
    }
}