using E_CommerceSystem_API.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceSystem_API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        ApplicationDbContext context = new ApplicationDbContext();

        [HttpPost("Register")]
        public IActionResult Register(User user)
        {
            context.Users.Add(user);
            context.SaveChanges();
            return Ok ("User added successfully"+ user.U_Id); 
        }

        [HttpPost("login")]
        public IActionResult Login(string userName, string password)
        {
            var foundUser = context.Users.FirstOrDefault (u => u.Name == userName && u.Password == password);

            if (foundUser == null)
            {
                return BadRequest("Invalid Username or Password");
            }

            return Ok(foundUser.U_Id);
        }

        [HttpGet("UserDetails")]
        public IActionResult UserDetails(int id)
        {
            var foundUser = context.Users.Find(id);

            if (foundUser == null)
            {
                return NotFound("User Not Found");
            }

            return Ok(foundUser);
        }
    }
}
