using Microsoft.AspNetCore.Mvc;
using Module6_StudentApi.Models;

namespace Module6_StudentApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private static readonly List<Student> Students =
    [
        new() { Id = 1, Name = "Arun", Department = "CSE" },
        new() { Id = 2, Name = "Priya", Department = "IT" },
        new() { Id = 3, Name = "Kavin", Department = "ECE" }
    ];

    [HttpGet]
    public ActionResult<IEnumerable<Student>> GetAll()
        => Ok(Students);

    [HttpGet("{id:int}")]
    public ActionResult<Student> GetById(int id)
    {
        var student = Students.FirstOrDefault(s => s.Id == id);
        return student is null ? NotFound() : Ok(student);
    }

    [HttpPost]
    public ActionResult<Student> Create(Student student)
    {
        if (student.Id <= 0 || string.IsNullOrWhiteSpace(student.Name) ||
            string.IsNullOrWhiteSpace(student.Department))
            return BadRequest("Id, Name and Department are required.");

        if (Students.Any(s => s.Id == student.Id))
            return Conflict($"A student with ID {student.Id} already exists.");

        Students.Add(student);
        return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var student = Students.FirstOrDefault(s => s.Id == id);
        if (student is null)
            return NotFound();

        Students.Remove(student);
        return Ok(new { message = $"Student {id} deleted successfully." });
    }
}
