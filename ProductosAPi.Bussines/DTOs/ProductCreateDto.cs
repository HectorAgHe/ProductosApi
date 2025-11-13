using ProductosApi.Data.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductosAPi.Bussines.DTOs
{
    public class ProductCreateDto
    {

        public int Id { get; set; }

        [Required (ErrorMessage = "Campo requerido")]
        public string Name { get; set; } = string.Empty;


        [Required(ErrorMessage = "Campo requerido")]
        public string Description { get; set; } = string.Empty;

        [Required]        
        public int Price { get; set; }
               
        public int Stock { get; set; }




        // Claves foraneas
        public int CategoryId { get; set; }

        public int ShipmentId { get; set; }


        //Propiedad de navegacion 
        public Category? Category { get; set; }
        public Shipment? Shipment { get; set; }

    }
}
