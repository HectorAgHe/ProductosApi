using Microsoft.EntityFrameworkCore;
using ProductosApi.Data.Data;
using ProductosApi.Data.Entities;
using ProductosAPi.Bussines.DTOs;
using ProductosAPi.Bussines.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductosAPi.Bussines.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }



        public async Task<IEnumerable<ProductReadDto>> GetALlAsync()
        {
            var productos = await _context.Products
                .Select(p => new ProductReadDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Stock = p.Stock,
                    


                }).ToListAsync();
            return productos;
                
        }


        public async Task<ProductReadDto?> GetByIdAsync(int id)
        {
            var product = await _context.Products
                .Where(p => p.Id == id)
                .Select(p => new ProductReadDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Stock = p.Stock,
                    Category = p.Category != null ? new CategoryReadDto
                    {
                        CategoryId = p.CategoryId,
                        NameCategory = p.Category.NameCategory
                    } : null,
                    Shipment = p.Shipment != null ? new ShipmentReadDto
                    {
                        ShipmentId = p.Shipment.ShipmentId,
                        NameShipment = p.Shipment.NameShipment
                    } : null
                }).FirstOrDefaultAsync();

            return product;
        }

        public async Task<Product> AddAsync(ProductCreateDto productCreateDTO)
        {
            var product = new Product
            {
                Name = productCreateDTO.Name,
                Description = productCreateDTO.Description,
                Price = productCreateDTO.Price,
                Stock = productCreateDTO.Stock,
                CategoryId = productCreateDTO.CategoryId,
                ShipmentId = productCreateDTO.ShipmentId,
            };
            await _context.AddAsync(product);
            await _context.SaveChangesAsync();

            return product;
        }


        public async Task UpdateAsync(int id, ProductCreateDto productCreateDTO)
        {
            var updateProduct = await _context.Products.FindAsync(id);

            if (updateProduct == null)
                throw new ApplicationException("No se encuentra el producto");

            updateProduct.Name = productCreateDTO.Name;
            updateProduct.Description = productCreateDTO.Description;
            updateProduct.Price = productCreateDTO.Price;            
            updateProduct.Stock = productCreateDTO.Stock;
            updateProduct.CategoryId = productCreateDTO.CategoryId;
            updateProduct.ShipmentId = productCreateDTO.ShipmentId;

            _context.Products.Update(updateProduct);
            await _context.SaveChangesAsync();




        }


        public async Task DeleteAsync(int id)
        {

            var product = await _context.Products
                .FindAsync(id);
            if (product == null)
                throw new ApplicationException($"No se encuentra este is{id}");

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            
        }

    }
}
