using CarManagmentSystem.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarManagmentSystem.Domain.Interfaces
{
    public interface ICarRepostoriy
    {
        Task<IEnumerable<Cars>> GetAllAsync();
        Task<Cars> GetByIdAsync(int id);
        Task<Cars> AddCarAsync(Cars cars);
        Task UpdateCarAsync(Cars cars);
        Task DeleteCarAsync(int id);
     }
}
