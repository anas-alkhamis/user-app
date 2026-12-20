using Microsoft.AspNetCore.Mvc;

namespace UserApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    // in-memory "database"
    private static readonly List<User> Users =
    [
        new User { Id = 1, Name = "Ada", Email = "ada@example.com", Age = 36 },
        new User { Id = 2, Name = "Alan", Email = "alan@example.com", Age = 41 }
    ];

    [HttpGet]
    public IActionResult GetAll() => Ok(Users);

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user == null) return NotFound($"User {id} not found.");
        return Ok(user);
    }

    [HttpPost]
    public IActionResult Create(User user)
    {
        if (string.IsNullOrWhiteSpace(user.Name))
            return BadRequest("Name is required.");
        if (string.IsNullOrWhiteSpace(user.Email) || !user.Email.Contains('@'))
            return BadRequest("A valid email is required.");
        if (user.Age < 18 || user.Age > 120)
            return BadRequest("Age must be between 18 and 120.");

        user.Id = Users.Count == 0 ? 1 : Users.Max(u => u.Id) + 1;
        Users.Add(user);
        return Ok(user);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, User input)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user == null) return NotFound($"User {id} not found.");

        if (string.IsNullOrWhiteSpace(input.Name))
            return BadRequest("Name is required.");
        if (string.IsNullOrWhiteSpace(input.Email) || !input.Email.Contains('@'))
            return BadRequest("A valid email is required.");
        if (input.Age < 18 || input.Age > 120)
            return BadRequest("Age must be between 18 and 120.");

        user.Name = input.Name;
        user.Email = input.Email;
        user.Age = input.Age;
        return Ok(user);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user == null) return NotFound($"User {id} not found.");

        Users.Remove(user);
        return Ok($"User {id} deleted.");
    }
}
