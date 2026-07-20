using AutoMapper;
using CoreShop.Application.DTOs;
using CoreShop.Domain.Entities;

namespace CoreShop.API.Helpers
{
    public class ProductPictureUrlResolver : IValueResolver<Product, ProductToReturnDto, string>
    {
        private readonly IConfiguration _configuration;

        public ProductPictureUrlResolver(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string Resolve(Product source, ProductToReturnDto destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.PictureUrl))
            {
                return string.Empty;
            }

            return $"{_configuration["ApiUrl"]}{source.PictureUrl}";
        }
    }
}
