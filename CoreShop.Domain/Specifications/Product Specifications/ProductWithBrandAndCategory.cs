using CoreShop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreShop.Domain.Specifications.Product_Specifications
{
    public class ProductWithBrandAndCategory : BaseSpecification<Product>
    {
        public ProductWithBrandAndCategory(ProductSpecParams specParams)
            :base(p => 
                (!specParams.BrandId.HasValue || p.BrandId == specParams.BrandId) && 
                (!specParams.CategoryId.HasValue || p.CategoryId == specParams.CategoryId) &&
                (string.IsNullOrEmpty(specParams.Search) || p.Name.ToLower().Contains(specParams.Search))
            )
        {
            AddInclude(P=> P.Brand);
            AddInclude(P => P.Category);

            if (!string.IsNullOrEmpty(specParams.Sort))
            {
                switch (specParams.Sort)
                {
                    case "priceAsc":
                        AddOrderBy(P=> P.Price);
                        break;

                    case "priceDesc":
                        AddOrderByDesc(P=> P.Price);
                        break;

                    case "name":
                        AddOrderBy(P=> P.Name);
                        break;
                    default:
                        AddOrderBy(p => p.Name);
                        break;
                }
            }
        }

        public ProductWithBrandAndCategory(int id)
            :base(p => p.Id == id)
        {
            AddInclude(P => P.Brand);
            AddInclude(P => P.Category);
        }
    }
}
