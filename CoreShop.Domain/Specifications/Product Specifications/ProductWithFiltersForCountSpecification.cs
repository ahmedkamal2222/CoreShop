using CoreShop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreShop.Domain.Specifications.Product_Specifications
{
    public class ProductWithFiltersForCountSpecification : BaseSpecification<Product>
    {
        public ProductWithFiltersForCountSpecification(ProductSpecParams specParams)
            : base(p =>
                (!specParams.BrandId.HasValue || p.BrandId == specParams.BrandId) &&
                (!specParams.CategoryId.HasValue || p.CategoryId == specParams.CategoryId) &&
                (string.IsNullOrEmpty(specParams.Search) || p.Name.ToLower().Contains(specParams.Search)))
        {
            
        }
    }
}
