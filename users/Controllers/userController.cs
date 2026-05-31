using  Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.JsonPatch;
namespace users.Controllers;

[ApiController]
[Route("api/[controller]")]

public class userController : ControllerBase{
    private static List<users.Models.Users> users = new()
{
    new users.Models.Users
    {
        Id = 1,
        FirstName = "John",
        LastName = "Doe",
        Email = "john@gmail.com"
    },
    new users.Models.Users
    {
        Id = 2,
        FirstName = "Mary",
        LastName = "Smith",
        Email = "mary@gmail.com"
    }
};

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
      
        return Ok(users);
    }

    [HttpPost]
   public IActionResult CreateUser(users.Models.Users user){
        users.Add(user);
        return Ok(user);
    }
    [HttpPut("{id}")]
    public IActionResult updateUser(int id , users.Models.Users updateUser){
        var user = users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        { return NotFound();
        }
        user.FirstName = updateUser.FirstName;
        user.LastName = updateUser.LastName;   
        user.Email = updateUser.Email;
        return Ok(user);

    }
    [HttpDelete("{id}")]
    public IActionResult DeleteUser(int id){
        var user = users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        { return NotFound();
        }
        users.Remove(user);
        return Ok(user);
    }

    [HttpPatch("{id}")]
    public IActionResult PatchUser(int id, [FromBody] JsonPatchDocument<users.Models.Users> patchDoc){
        var user = users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        { return NotFound();
        }
        patchDoc.ApplyTo(user, ModelState);
        return Ok(user);
    }
}