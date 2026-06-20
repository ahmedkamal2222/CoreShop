using CoreShop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreShop.Domain.Specifications.Product_Specifications
{
    public class ProductWithBrandAndCategorySpecification : BaseSpecification<Product>
    {
        public ProductWithBrandAndCategorySpecification(ProductSpecParams specParams)
            :base(p => 
                (!specParams.BrandId.HasValue || p.BrandId == specParams.BrandId) && 
                (!specParams.CategoryId.HasValue || p.CategoryId == specParams.CategoryId) &&
                (string.IsNullOrEmpty(specParams.Search) || p.Name.ToLower().Contains(specParams.Search))
            )
        {
            AddInclude(P=> P.Brand);
            AddInclude(P => P.Category);

            var sort = specParams.Sort?.ToLower();
            
                switch (sort)
                {
                    case "priceAsc":
                        AddOrderBy(P=> P.Price);
                        break;

                    case "priceDesc":
                        AddOrderByDescending(P=> P.Price);
                        break;

                    case "name":
                        AddOrderBy(P=> P.Name);
                        break;
                    default:
                        AddOrderBy(p => p.Name);
                        break;
                }
            

            ApplyPaging((specParams.PageIndex - 1) * specParams.PageSize, specParams.PageSize);
        }

        public ProductWithBrandAndCategorySpecification(int id)
            :base(p => p.Id == id)
        {
            AddInclude(P => P.Brand);
            AddInclude(P => P.Category);
        }
    }
}
