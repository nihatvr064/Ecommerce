using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.DataAccessLayer.Models
{
    public class Product : Entity
    {
        public required string Name { get; set; }
        public decimal Price { get; set; }
        public Category Category { get; set; }
    }
}
