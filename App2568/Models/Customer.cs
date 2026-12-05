using System;
using System.Collections.Generic;
using System.Text;

namespace App2568.Models
{
    public class Customer
    {
        public string Id { get; set; } = "";

        public PaymentType Payment { get; set; }

        public List<CartItem> Items { get; set; } = new();

        public int Quantity => Items.Sum(x => x.Quantity);

        public double Total => Items.Sum(x => x.Total);

        public double Discount => Payment == PaymentType.HalfPayment
            ? Math.Min(Total / 2, 200)
            : 0;

        public double NetTotal => Total - Discount;
    }
}
