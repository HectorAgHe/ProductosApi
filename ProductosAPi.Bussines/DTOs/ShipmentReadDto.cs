using ProductosApi.Data.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductosAPi.Bussines.DTOs
{
    public class ShipmentReadDto
    {

        public int ShipmentId { get; set; }


        [Display(Name = "Tipo de envio")]
        public string NameShipment { get; set; } = string.Empty;

        [Display(Name ="Descripcion del envio")]
        public string Description { get; set; } = string.Empty;

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
