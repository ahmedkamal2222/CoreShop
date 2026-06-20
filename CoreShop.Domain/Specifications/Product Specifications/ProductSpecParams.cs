using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreShop.Domain.Specifications.Product_Specifications
{
     public class ProductSpecParams
    {
        private const int MaxPageSize = 50;
        public int? BrandId { get; set; }
        public int? CategoryId { get; set; }
        public string? Sort { get; set; }
        public int PageIndex { get; set; } = 1;

        private int pageSize = 5;

        public int PageSize
        {
            get => pageSize;
            set => pageSize = value > MaxPageSize ? MaxPageSize : value;
        }

        private string? search;

        public string? Search
        {
            get => search;
            set => search = value?.ToLower();
        }



    }
}
