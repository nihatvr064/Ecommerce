using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.DataAccessLayer.Models
{
    public class Category : Entity
    {
        public required string Name { get; set; }
        public List<Product> Products { get; set; }
    }
}
