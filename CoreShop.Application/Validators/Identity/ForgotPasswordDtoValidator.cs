using CoreShop.Application.DTOs.Identity;
using FluentValidation;

namespace CoreShop.Application.Validators.Identity
{
    public class ForgotPasswordDtoValidator : AbstractValidator<ForgotPasswordDto>
    {
        public ForgotPasswordDtoValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
        }
    }
}
