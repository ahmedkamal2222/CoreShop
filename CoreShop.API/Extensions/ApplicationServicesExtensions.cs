using CoreShop.API.Errors;
using CoreShop.API.Helpers;
using CoreShop.Application.DTOs.Basket;
using CoreShop.Application.DTOs.Identity;
using CoreShop.Application.Validators.Basket;
using CoreShop.Application.Validators.Identity;
using CoreShop.Domain.Interfaces.Repositories;
using CoreShop.Infrastructure.Repositories;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CoreShop.API.Extensions
{
    public static class ApplicationServicesExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IBasketRepository, BasketRepository>();
            services.AddScoped<IValidator<BasketItemDto>, BasketItemDtoValidator>();

            services.AddScoped<IValidator<CustomerBasketDto>, CustomerBasketDtoValidator>();

            services.AddScoped<IValidator<RegisterDto>, RegisterDtoValidator>();
            services.AddScoped<IValidator<LoginDto>, LoginDtoValidator>();
            services.AddScoped<IValidator<ForgotPasswordDto>, ForgotPasswordDtoValidator>();
            services.AddScoped<IValidator<ResetPasswordDto>, ResetPasswordDtoValidator>();

            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = actionContext =>
                {
                    var errors = actionContext.ModelState
                        .Where(x => x.Value.Errors.Count() > 0)
                        .SelectMany(x => x.Value.Errors)
                        .Select(x => x.ErrorMessage)
                        .ToArray();

                    var errorResponse = new ApiValidationErrorResponse
                    {
                        Errors = errors
                    };

                    return new BadRequestObjectResult(errorResponse);

                };
            });


            services.AddAutoMapper(typeof(MappingProfiles));

            return services;
        }
    }
}
