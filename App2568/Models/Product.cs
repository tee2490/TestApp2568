using System;
using System.Collections.Generic;
using System.Text;

namespace App2568.Models
{
    public class Product
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public ProductCategory Category { get; set; }
        public Province Province { get; set; }
        public string Producer { get; set; } = "";
        public Double Cost { get; set; }
        public int Stock { get; set; }

        public Double Price => Cost * 1.07;
    }
}
