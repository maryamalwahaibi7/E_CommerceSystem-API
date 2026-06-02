using E_CommerceSystem_API.Models;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceSystem_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        ApplicationDbContext context = new ApplicationDbContext();

        [HttpPost("AddNewProduct")]
        public IActionResult AddNewProduct(Product product)
        {
            context.Products.Add(product);
            context.SaveChanges();
            return Ok("Product added successfully"+ product.P_Id);
        }

        [HttpPut("UpdateProductDetails")]
        public IActionResult UpdateProductDetails(int id, Product product)
        {
            var productDetails = context.Products.Find(id);
            if (productDetails != null)
            {

                productDetails.Price=product.Price;
                productDetails.Description=product.Description;
                productDetails.Name=product.Name;   
                productDetails.Stock=product.Stock;
                productDetails.OverallRating=product.OverallRating; 
               
                context.Update(productDetails);
                context.SaveChanges();
                return Ok("Product updated successfully");

            }
            return NotFound("Product not found");
        }

        [HttpGet("GetProductsList")]
        public IActionResult GetProductsList()
        {
            var product = context.Products.ToList();
            return Ok(product);
        }

        [HttpGet("GetProductDetailsById")]
        public IActionResult GetProductDetailsById(int id)
        {
            var product = context.Products.Find(id);
            if (product != null)
            {
                return Ok(product);
            }
            return NotFound("Product not found"); 
        }
    }
}
