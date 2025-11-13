using Azure.Messaging;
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
    public class ProductReadDto
    {


        public int Id { get; set; }


        [Display(Name = "Nombre del producto")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Descripcion del producto")]
        public string Description { get; set; } = string.Empty;

        [Display(Name ="Precio")]
        public int Price { get; set; }

        [Display (Name= "Disponibles")]
        public int Stock { get; set; }




        // EL el Read DTO no es necesario tener las claves foraneas con las propiedades de navegacion ya se tienen esas propiedades
        //// Claves foraneas
        //public int CategoryId { get; set; }

        //public int ShipmentId { get; set; }




        //Propiedad de navegacion 
        [Display (Name  = "Categoria")]
        public CategoryReadDto? Category { get; set; }
        [Display (Name= "M. De Envio")]
        public ShipmentReadDto? Shipment { get; set; }
    }
}
