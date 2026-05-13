using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public IActionResult GetAll()
        {
            var data = _context.mis_product.ToList();

            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product prod)
        {
            //var data = await _context.mis_product.ToListAsync();
            await _context.mis_product.AddAsync(prod);

            await _context.SaveChangesAsync();

            return Ok("Data Added Successfully");
        }


        [HttpPut]
        public async Task<IActionResult> Update(int id, Product prod)
        {
            var data = await _context.mis_product.Where(x => x.Id == id).ToListAsync();

            data[0].Price = prod.Price;

            _context.mis_product.Update(data[0]);

            await _context.SaveChangesAsync();
            return Ok("Data Updated Successfully");
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _context.mis_product.Where(x => x.Id == id).ToListAsync();

            

            _context.mis_product.Remove(data[0]);

            await _context.SaveChangesAsync();
            return Ok("Data Removed Successfully");
        }
    }
}
