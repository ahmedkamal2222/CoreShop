using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreShop.Domain.Specifications.Product_Specifications
{
     public class ProductSpecParams
    {
        public int? BrandId { get; set; }
        public int? CategoryId { get; set; }
        public string? Search { get; set; }
        public string? Sort { get; set; }
    }
}
