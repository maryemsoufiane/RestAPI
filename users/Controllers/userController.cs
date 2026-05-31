using  Microsoft.AspNetCore.Mvc;

namespace users.Controllers;

[ApiController]
[Route("api/[controller]")]

public class userController : ControllerBase{

    [HttpGet]
    public IActionResult GetUser(){
        var users= new List<users.Models.Users>{
            new users.Models.Users{Id=1, 
            FirstName="John", 
            LastName="Doe", 
            Email="john.doe@example.com"
            }
        };
        return Ok(users);
    }
    [HttpGet("all")]
    public IActionResult GetAllUsers(){
        var users= new List<users.Models.Users>{
            new users.Models.Users{Id=1, 
            FirstName="John", 
            LastName="Doe", 
            Email="john.doe@example.com"
            },
            new users.Models.Users{Id=2, FirstName="Jane", LastName="Smith", Email="jane.smith@example.com"}
        };
        return Ok(users);
    }
}