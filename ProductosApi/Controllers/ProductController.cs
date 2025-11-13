using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using ProductosApi.Data.Entities;
using ProductosAPi.Bussines.DTOs;
using ProductosAPi.Bussines.Services.Interfaces;

namespace ProductosApi.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {

        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productService.GetALlAsync();
            return Ok(products);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "El producto no existe" });
            }
            return Ok(product);
        }



        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductCreateDto productCreateDTO)
        {


            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var product = await _productService.AddAsync(productCreateDTO);
                return CreatedAtAction(
                    nameof(GetById),
                    new { id = product.Id },
                    product
                    );
            }
            catch (Exception ex)
            {

                return StatusCode(500, "Error del servidor");
            }

        }




        [HttpPut("{id}")]

        public async Task<IActionResult> Update(int id, ProductCreateDto productCreateDTO)
        {
            if (id != productCreateDTO.Id)
            {
                return BadRequest(new { message = "El ID de la ruta no coincide con el ID del producto" }); // Respuesta HTTP 400 Bad Request con un mensaje.
            }


            var existingProduct = await _productService.GetByIdAsync(id);
            if (existingProduct == null)
            {
                return NotFound(new { message = "Producto no encontrado" });    // Respuesta HTTP 404 Not Found con un mensaje.
            }

            try
            {
                await _productService.UpdateAsync(id, productCreateDTO);

                return NoContent();                                             // Retorna 204 No Content para indicar que la operación fue exitosa.
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Hubo un error al actualizar el producto: {ex.Message}" });  // Retorna 400 Bad Request con un mensaje de error.

            }

        }


        [HttpDelete("{id}")]

        public async Task<IActionResult> Delete(int id)
        {

            try { 
                var existingProduct = await _productService.GetByIdAsync(id);
            if (existingProduct == null)
            {
                return NotFound(new { message = "Producto no encontrado" });    // Respuesta HTTP 404 Not Found con un mensaje.
            }

            await _productService.DeleteAsync(id);

            return NoContent();                                                 // Retorna 204 No Content para indicar que la operación fue exitosa.
            }
            catch(Exception ex) {

                return StatusCode(StatusCodes.Status500InternalServerError, new { message = $"Error al eliminar el producto: {ex.Message}" });
            }



        }



    }
}
