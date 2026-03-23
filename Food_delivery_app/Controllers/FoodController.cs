using Microsoft.AspNetCore.Mvc;
using Backend.Data;
using Backend.Models;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FoodController : ControllerBase
{ 
    private readonly AppDbContext _context;

    public FoodController(AppDbContext context)
    {
        _context = context;
    }

    // CREATE FOOD
    [HttpPost]
    public IActionResult AddFood(Food food)
    {
        _context.Foods.Add(food);
        _context.SaveChanges();

        return Ok(new
        {
            message = "Food added successfully"
        });
    }

    // READ FOODS
    [HttpGet]
    public IActionResult GetFoods()
    {
        var foods = _context.Foods
            .Select(f => new
            {
                f.Id,
                f.Name,
                f.Price
            })
            .ToList();

        return Ok(foods);
    }

    // UPDATE FOOD
    [HttpPut("{id}")]
    public IActionResult UpdateFood(int id, Food updatedFood)
    {
        var food = _context.Foods.Find(id);

        if (food == null)
            return NotFound(new { message = "Food not found" });

        food.Name = updatedFood.Name;
        food.Price = updatedFood.Price;

        _context.SaveChanges();

        return Ok(new
        {
            message = "Food updated successfully"
        });
    }

    // DELETE FOOD
    [HttpDelete("{id}")]
    public IActionResult DeleteFood(int id)
    {
        var food = _context.Foods.Find(id);

        if (food == null)
            return NotFound(new { message = "Food not found" });

        _context.Foods.Remove(food);
        _context.SaveChanges();

        return Ok(new
        {
            message = "Food deleted successfully"
        });
    }
}