using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreShop.Domain.Entities.Basket
{
    public class CustomerBasket
    {

        public string Id { get; set; }
        public List<BasketItem> Items { get; set; } = new();

        public CustomerBasket()
        {
        }

        public CustomerBasket(string id)
        {
            Id = id;
        }
    }
}
