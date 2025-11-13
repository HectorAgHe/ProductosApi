using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductosApi.Data.Entities
{
    public class Category
    {
        public int CategoryId { get; set; }

        
        public string NameCategory { get; set; } = string.Empty;
       
        public string DescriptionCategory { get; set; } = string.Empty;

        public ICollection<Product> Products { get; set; } = new List<Product>();

    }
}
