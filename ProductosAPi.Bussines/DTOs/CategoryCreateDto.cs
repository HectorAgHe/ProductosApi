using ProductosApi.Data.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductosAPi.Bussines.DTOs
{
    public class CategoryCreateDto
    {
        public int CategoryId { get; set; }

        [Required (ErrorMessage ="El nombre de la categoria es necesario")]
        public string NameCategory { get; set; } = string.Empty;


        [Required(ErrorMessage = "La Descripcion es necesaria")]
        public string DescriptionCategory { get; set; } = string.Empty;

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
