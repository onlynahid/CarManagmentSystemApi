using CarManagmentSystem.Application.Dtos;
using CarManagmentSystem.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarManagmentSystem.Application.Services
{
    public interface ICarsService
    {
        Task<IEnumerable<CarsDto>> GetAllAsync();
        Task<CarsDto> GetByIdAsync(int id);
        Task<CarsDto> AddCarAsync(CarsCreateDto carsCreateDto);
        Task UpdateCarAsync(CarsUpdateDto carsupdatedto);
        Task DeleteCarAsync(int id);
    }
}
