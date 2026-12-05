using System;
using System.Collections.Generic;
using System.Text;

namespace App2568.Models
{
    public class CartItem
    {
        public string ProductId { get; set; } = "";
        public string ProductName { get; set; } = "";
        public double Price { get; set; }
        public int Quantity { get; set; }
        public Day Day { get; set; }

        public double Total => Price * Quantity;
    }
}
