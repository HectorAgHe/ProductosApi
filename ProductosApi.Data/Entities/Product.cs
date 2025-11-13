using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductosApi.Data.Entities
{
    public class Product
    {
        public int Id { get; set; }        
        public string Name { get; set; } = string.Empty;        
        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        public int Price { get; set; }
        
        [Range(0, 100)]
        public int Stock { get; set; }
       

        // Claves foraneas
        public int CategoryId { get; set; }

        public int ShipmentId {  get; set; }


        //Propiedad de navegacion 
        public Category? Category { get; set; }
        public Shipment? Shipment { get; set; }


    }
}
