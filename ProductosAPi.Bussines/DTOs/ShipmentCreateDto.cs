using ProductosApi.Data.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductosAPi.Bussines.DTOs
{
    public class ShipmentCreateDto
    {

        public int ShipmentId { get; set; }

        [Required (ErrorMessage ="Informacion Requerida")]
        public string NameShipment { get; set; } = string.Empty;

        [Required(ErrorMessage ="Campo requerido")]
        public string Description { get; set; } = string.Empty;


        public ICollection<Product> Products { get; set; } = new List<Product>();

    }
}
