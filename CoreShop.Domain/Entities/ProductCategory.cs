using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreShop.Domain.Entities
{
    public class ProductCategory : BaseEntity
    {
        public string Name { get; set; }

        //public ICollection<Product> Products { get; set; } = new HashSet<Product>();

        // Navigation property for the one-to-many relationship with Product.
        // The relationship configuration will be handled using Fluent API.
    }
}
