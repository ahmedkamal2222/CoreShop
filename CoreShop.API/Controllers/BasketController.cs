using AutoMapper;
using CoreShop.API.Errors;
using CoreShop.Application.DTOs.Basket;
using CoreShop.Domain.Entities.Basket;
using CoreShop.Domain.Interfaces.Repositories;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CoreShop.API.Controllers
{

    public class BasketController : BaseApiController
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper;
        private readonly IValidator<CustomerBasketDto> _validator;

        public BasketController(IBasketRepository basketRepository, IMapper mapper, IValidator<CustomerBasketDto> validator)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
            _validator = validator;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerBasketDto>> GetBasket(string id)
        {
            var basket = await _basketRepository.GetBasketAsync(id);

            if (basket is null)
                return Ok(new CustomerBasketDto { Id = id });

            return Ok(_mapper.Map<CustomerBasketDto>(basket));
        }

        [HttpPost]
        public async Task<ActionResult<CustomerBasketDto>> UpdateBasket(CustomerBasketDto basketDto)
        {
            var validationResult = await _validator.ValidateAsync(basketDto);

            if (!validationResult.IsValid)
            {
                return BadRequest(new ApiValidationErrorResponse
                {
                    Errors = validationResult.Errors
                        .Select(e => e.ErrorMessage)
                        .ToArray()
                });
            }

            var basket = _mapper.Map<CustomerBasket>(basketDto);

            var createdOrUpdatedBasket = await _basketRepository.UpdateBasketAsync(basket);

            if (createdOrUpdatedBasket is null) return BadRequest(new ApiResponse(400));

            return Ok(_mapper.Map<CustomerBasketDto>(createdOrUpdatedBasket));
        }

        [HttpDelete("{id}")]
        public async Task DeleteBasket(string id)
        {
            await _basketRepository.DeleteBasketAsync(id);
        }
    }
}
