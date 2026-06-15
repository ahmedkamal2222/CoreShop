using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreShop.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string PictureUrl { get; set; }
        public decimal Price { get; set; }

        public int BrandId { get; set; } // Foregin Key Coulmn ==> ProductBrand

        public int CategoryId { get; set; } // Foregin Key Coulmn ==> ProductCategory

        public ProductBrand Brand { get; set; } // Navigational Property [ONE]

        public ProductCategory Category { get; set; } // Navigational Property [ONE]


    }
}
