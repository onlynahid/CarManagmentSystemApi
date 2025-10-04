using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarManagmentSystem.Domain.Entites
{
    public class Cars:BaseEntity
    {
        public string Model { get; set; }
        public string Brand { get; set; }
        public string Color { get; set; }
        public int Year { get; set; }
        public decimal Price { get; set; }
        public DateTime CreateAt { get; set; }
    }
}
