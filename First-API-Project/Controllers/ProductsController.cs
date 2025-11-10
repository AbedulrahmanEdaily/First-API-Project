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
    public class ProductsController : ControllerBase
    {
        ApplicationDbContext context = new ApplicationDbContext();
        [HttpGet("getdata")]
        public IActionResult GetData()
        {
            var products = context.Products.Select(p => new ProductResponse()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                CategoryId = p.CategoryId ?? 0, 
            }).ToList();

            return Ok(new { products });
        }
        [HttpGet("getdata/{id}")]
        public IActionResult GetProduct (int id)
        {
            var product = context.Products.Find(id);
            var producDto = new ProductResponse()
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                CategoryId = product.CategoryId ?? 0,
            };
            return Ok(new { producDto });
        }
        [HttpDelete("{id}")]
        public IActionResult Remove(int id)
        {
            var product = context.Products.Find(id);
            context.Remove(product);
            context.SaveChanges();
            return Ok(new { message = "success" });
        }
        [HttpPost("")]
        public IActionResult Add(ProductRequest request)
        {
            var product = new Product()
            {
                Name = request.Name,
                Description = request.Description,
                CategoryId= request.CategoryId,
            };
            
            context.Products.Add(product);
            context.SaveChanges();
            return Ok(new { message = "success" });
        }
        [HttpPut("{id}")]
        public IActionResult Edit(ProductRequest request,int id) 
        {
            var products = context.Products.Find(id);
            products.Name = request.Name;
            products.Description = request.Description;
            context.SaveChanges();
            return Ok(new {message = "success"});
        }
    }
}
