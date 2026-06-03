using System;
using System.Collections.Generic;
using System.Text;

namespace TestDemo2.models
{
    public class Product
    {
        public string Articul { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public double Price { get; set; }
        public string Dealer { get; set; }
        public string Creator { get; set; }
        public string Category { get; set; }
        public double Discount { get; set; }
        public double Count { get; set; }
        public string Description { get; set; }
        public Image Picture { get; set; }

        public Product(string articul, string name, string unit, double price, string dealer, string creator, string category, double discount, double count, string description, Image picture)
        {
            Articul = articul;
            Name = name;
            Unit = unit;
            Price = price;
            Dealer = dealer;
            Creator = creator;
            Category = category;
            Discount = discount;
            Count = count;
            Description = description;
            Picture = picture;
        }
    }
}
