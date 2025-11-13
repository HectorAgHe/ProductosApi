using ProductosApi.Data.Entities;
using ProductosAPi.Bussines.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductosAPi.Bussines.Services.Interfaces
{
    public interface IProductService
    {

        Task<IEnumerable<ProductReadDto>> GetALlAsync();

        Task<ProductReadDto?> GetByIdAsync(int id);

        Task<Product> AddAsync(ProductCreateDto productCreateDTO);

        Task UpdateAsync(int id, ProductCreateDto productCreateDTO);

        Task DeleteAsync(int id);


    }
}
