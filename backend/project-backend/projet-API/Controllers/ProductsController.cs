using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_context;
using project_entities;
using projet_API.DTOs;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projet_API.Controllers
{
    [ApiController]
    [Route("products")] // User requested http://localhost:5000/products/
    public class ProductsController : ControllerBase
    {
        private readonly DataContext _context;

        public ProductsController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetProducts()
        {
            var products = await _context.Products.Include(p => p.Category).ToListAsync();

            var productDtos = products.Select(p => new ProductResponseDto
            {
                _id = p.Id.ToString(), // Or map actual ID if persistent
                image = p.Image,
                name = p.Name,
                description = p.Description,
                rating = new RatingDto
                {
                    stars = p.RatingStars,
                    count = p.RatingCount
                },
                priceCents = (int)(p.Price * 100),
                keywords = string.IsNullOrEmpty(p.Keywords) 
                            ? new List<string>() 
                            : p.Keywords.Split(',', System.StringSplitOptions.RemoveEmptyEntries).ToList(),
                type = p.Category != null ? p.Category.Name : null, // Assuming mapping if Category exists, or user JSON "type" which was "clothing"
                sizeChartLink = "images/clothing-size-chart.png" // Hardcoded for now or based on category
            }).ToList();

            return Ok(productDtos);
        }
    }
}
