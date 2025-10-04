using CarManagmentSystem.Application.Dtos;
using CarManagmentSystem.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace CarManagmentSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarsController : ControllerBase
    {
        private readonly ICarsService _carsService;
        public CarsController(ICarsService carsService)
        {
            _carsService = carsService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllCars()
        {
            var cars = await _carsService.GetAllAsync();
            return Ok(cars);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCarById(int id)
        {
            var car = await _carsService.GetByIdAsync(id);
            if (car == null)
            {
                return NotFound();
            }
            return Ok(car);
        }
        [HttpPost]
        public async Task<IActionResult> AddCar([FromBody] CarsCreateDto carsCreateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var createdCar = await _carsService.AddCarAsync(carsCreateDto);
            if (createdCar == null)
                {
                return BadRequest("Could not create car");
            }
            return CreatedAtAction(nameof(GetCarById), new { id = createdCar}, createdCar);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCar(int id, [FromBody] CarsUpdateDto carsUpdateDto)
        {
            if (id != carsUpdateDto.Id)
            {
                return BadRequest("ID mismatch");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                await _carsService.UpdateCarAsync(carsUpdateDto);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCar(int id)
        {
            await _carsService.DeleteCarAsync(id);
            return NoContent();
        }


    }
}
