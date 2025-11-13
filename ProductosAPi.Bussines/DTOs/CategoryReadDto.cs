using ProductosApi.Data.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductosAPi.Bussines.DTOs
{
    public class CategoryReadDto
    {
        public int CategoryId { get; set; }


        [Display (Name ="NombreCategoria")]
        public string NameCategory { get; set; } = string.Empty;

        [Display(Name ="Descripcion Categoria")]
        public string DescriptionCategory { get; set; } = string.Empty;

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
