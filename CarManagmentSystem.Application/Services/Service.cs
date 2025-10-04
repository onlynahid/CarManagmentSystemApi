using CarManagmentSystem.Application.Dtos;
using CarManagmentSystem.Domain.Entites;
using CarManagmentSystem.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarManagmentSystem.Application.Services
{
    public class Service : ICarsService
    {
        private readonly ICarRepostoriy _carsrepostory;

        public Service(ICarRepostoriy carsrepostory)
        {
           _carsrepostory = carsrepostory;
        }

        public async Task<CarsDto> AddCarAsync(CarsCreateDto carsCreateDto)
        {

            var cars = new Cars
            {
                Model = carsCreateDto.Model,
                Year = carsCreateDto.Year,
                Color = carsCreateDto.Color,
                Price = carsCreateDto.Price,
                Brand = carsCreateDto.Brand
            };
            if(cars == null)
            {
                throw new ArgumentNullException(nameof(cars), "Car cannot be null");
            }
            await _carsrepostory.AddCarAsync(cars);
            return new CarsDto
            {
                Model = cars.Model,
                Year = cars.Year,
                Color = cars.Color,
                Price = cars.Price,
                Brand = cars.Brand
            };
        }

        public async Task DeleteCarAsync(int id)
        {
            await _carsrepostory.DeleteCarAsync(id);
        }

        public async Task UpdateCarAsync(CarsUpdateDto carsupdate)
        {
            var car = _carsrepostory.GetByIdAsync(carsupdate.Id);
            if (car == null)
            {
                throw new Exception($"Car with ID {carsupdate.Id} not found.");
            }
            car.Result.Model = carsupdate.Model;
            car.Result.Year = carsupdate.Year;
            car.Result.Color = carsupdate.Color;
            car.Result.Price = carsupdate.Price;
            car.Result.Brand = carsupdate.Brand;
            await _carsrepostory.UpdateCarAsync(car.Result);
        }

       async Task<IEnumerable<CarsDto>> ICarsService.GetAllAsync()
        {
            var cars =  await _carsrepostory.GetAllAsync();
            var carsDto = cars.Select(c => new CarsDto
            {
                Model = c.Model,
                Year = c.Year,
                Color = c.Color,
                Price = c.Price,
                Brand = c.Brand
            }).ToList();
            return carsDto;
        }

       async Task<CarsDto> ICarsService.GetByIdAsync(int id)
        {
            var cars= await _carsrepostory.GetByIdAsync(id);
            if (cars == null)
            {
                throw new Exception($"Car with ID {id} not found.");
            }
            var carsDto = new CarsDto
            {
                Model = cars.Model,
                Year = cars.Year,
                Color = cars.Color,
                Price = cars.Price,
                Brand = cars.Brand
            };
            return carsDto;

        }
    }
}
