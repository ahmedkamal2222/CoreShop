using CoreShop.Application.DTOs.Basket;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreShop.Application.Validators.Basket
{
    public class CustomerBasketDtoValidator : AbstractValidator<CustomerBasketDto>
    {
        public CustomerBasketDtoValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();

            RuleForEach(x => x.Items)
                .SetValidator(new BasketItemDtoValidator());
        }
    }
}
