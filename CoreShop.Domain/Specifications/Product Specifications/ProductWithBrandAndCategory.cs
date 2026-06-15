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
        public ProductWithBrandAndCategory()
            :base()
        {
            AddInclude(P=> P.Brand);
            AddInclude(P => P.Category);
        }

        public ProductWithBrandAndCategory(int id)
            :base(p => p.Id == id)
        {
            AddInclude(P => P.Brand);
            AddInclude(P => P.Category);
        }
    }
}
