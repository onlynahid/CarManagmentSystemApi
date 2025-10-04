using CarManagmentSystem.Domain.Entites;
using CarManagmentSystem.Domain.Interfaces;
using CarManagmentSystem.Infrascructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarManagmentSystem.Infrascructure.Repostories
{
    public class CarsRepostories : ICarRepostoriy
    {
        private readonly AppDbContext _context;

        public CarsRepostories(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Cars> AddCarAsync(Cars cars)
        {
            var entityEntry = await _context.Cars.AddAsync(cars);
            await _context.SaveChangesAsync();
            return entityEntry.Entity;
        }

        public async Task DeleteCarAsync(int id)
        {
           var car = await _context.Cars.FirstOrDefaultAsync(c => c.Id == id);
            if (car != null)
            {
                _context.Cars.Remove(car);
               await _context.SaveChangesAsync();
                return;
            }
       
        }

        public async Task<IEnumerable<Cars>> GetAllAsync()
        {
            var cars =  await _context.Cars.ToListAsync();
            await  _context.SaveChangesAsync();
            return cars;
        }

        public async Task<Cars> GetByIdAsync(int id)
        {
            var carid =  await _context.Cars.FirstOrDefaultAsync(c => c.Id == id);
            return carid;
        }

        public async Task UpdateCarAsync(Cars cars)
        {
            var existingCar = await _context.Cars.FirstOrDefaultAsync(c => c.Id == cars.Id);
            if(existingCar == null)
            {
                throw new Exception($"Car with ID {cars.Id} not found.");
            }
             _context.Update(cars);
            await _context.SaveChangesAsync();

        }
    }
}
