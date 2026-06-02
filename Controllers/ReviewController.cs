using E_CommerceSystem_API.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Diagnostics.Metrics;

namespace E_CommerceSystem_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewController : ControllerBase
    {
        ApplicationDbContext context = new ApplicationDbContext();

        [HttpPost("AddReviewForProduct")]
        public IActionResult AddReviewForProduct(Review review)
        {
            context.Reviews.Add(review);
            context.SaveChanges();
            return Ok("Review added successfully"+ review.R_Id);
        }

        [HttpGet("GetAllReviewsForProduct")]
        public IActionResult GetAllReviewsForProduct(int ProductId)
        {
            var review = context.Reviews.Where(r => r.P_Id == ProductId).ToList();
            if (review == null)
            {
                return NotFound("No Reviews Found");
            }
            return Ok(review);
        }

        [HttpPut("UpdateReview")]
        public IActionResult UpdateReview(int id, Review review)
        {
            var updateReview = context.Reviews.Find(id);
            if (updateReview != null)
            {
                updateReview.Rating = review.Rating;
                updateReview.Comment = review.Comment;
                updateReview.ReviewDate = DateTime.Now;
                context.Update(updateReview);
                context.SaveChanges();
                return Ok("Review updated successfully");

            }
            return NotFound("Review not found");

        }

        [HttpDelete("DeleteReview")]
        public IActionResult DeleteReview(int id)
        {
            var review = context.Reviews.Find(id);
            if (review != null)
            {
                context.Reviews.Remove(review);
                context.SaveChanges();
                return Ok("Reviews removed successfully");
            }

            return NotFound("Review not found");
        }
    }
}
