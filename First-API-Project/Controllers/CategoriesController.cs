using First_API_Project.Data;
using First_API_Project.DTO.request;
using First_API_Project.DTO.response;
using First_API_Project.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace First_API_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        ApplicationDbContext context = new ApplicationDbContext();
        [HttpGet]
        public IActionResult GetAll() {

            var categories = context.Categories.Select(c => new CategoryResponse
            {
                Id = c.Id,
                Name = c.Name,
            }).ToList();


            return Ok(new { categories });
        }
        [HttpGet("{id}")]
        public IActionResult GetProduct(int id) {


            var category = context.Categories.Find(id);
            var categoryDto = new CategoryResponse()
            {
                Id = category.Id,
                Name = category.Name
            };


            return Ok(new { categoryDto });
        }

        [HttpPost]
        public IActionResult Create(CategoryRequest request)
        {
            var category = new Category()
            {
                Name = request.Name,
            };
            context.Categories.Add(category);
            context.SaveChanges();
            return Ok(new { message = "success" });
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id) {
            var category = context.Categories.Find(id);
            context.Remove(category);
            context.SaveChanges();
            return Ok(new { message = "success" });
        }
        [HttpPut("{id}")]
        public IActionResult Update(CategoryRequest request,int id) {
            var category = context.Categories.Find(id);
            category.Name = request.Name;
            context.SaveChanges();
            return Ok(new { message = "success" });
        }

    }
}
