using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APITestProject1.Models
{
    // One line of the request body: which product and how many.
    public class CartItem
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
    }

    public class CartProduct
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Total { get; set; }                 // price x quantity, before discount
        public decimal DiscountPercentage { get; set; }
    }

    public class Cart
    {
        public int Id { get; set; }
        public List<CartProduct> Products { get; set; } = new();
        public decimal Total { get; set; }                 // before discount
        public decimal DiscountedTotal { get; set; }       // after discount (an amount of money, NOT a percentage)
        public int UserId { get; set; }
        public int TotalProducts { get; set; }
        public int TotalQuantity { get; set; }
        public bool? IsDeleted { get; set; }
        public string? DeletedOn { get; set; }
    }

}
