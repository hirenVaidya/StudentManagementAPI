using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Data;
using StudentManagementAPI.DTOs;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]  
public class StudentsController : ControllerBase
{
    private readonly AppDbContext _db;

    public StudentsController(AppDbContext db)
    {
        _db = db;
    }

    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new InvalidOperationException("User ID claim missing"));

    private static StudentResponse ToResponse(Student s) => new(
        s.Id,
        s.Name,
        s.Email,
        s.Phone,
        s.CreatedBy,
        s.Creator?.Name ?? "Unknown",
        s.CreatedAt,
        s.UpdatedAt
    );

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var students = await _db.Students
            .Include(s => s.Creator)
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => ToResponse(s))
            .ToListAsync();

        return Ok(students);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var student = await _db.Students
            .Include(s => s.Creator)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student is null)
            return NotFound(new { message = $"Student with ID {id} not found." });

        return Ok(ToResponse(student));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] StudentRequest request)
    {
        var student = new Student
        {
            Name = request.Name,
            Email = request.Email,
            Phone = request.Phone,
            CreatedBy = CurrentUserId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.Students.Add(student);
        await _db.SaveChangesAsync();

        // Reload with creator info
        await _db.Entry(student).Reference(s => s.Creator).LoadAsync();

        return CreatedAtAction(nameof(GetById), new { id = student.Id }, ToResponse(student));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] StudentRequest request)
    {
        var student = await _db.Students
            .Include(s => s.Creator)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student is null)
            return NotFound(new { message = $"Student with ID {id} not found." });

        student.Name = request.Name;
        student.Email = request.Email;
        student.Phone = request.Phone;
        student.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return Ok(ToResponse(student));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await _db.Students.FindAsync(id);

        if (student is null)
            return NotFound(new { message = $"Student with ID {id} not found." });

        _db.Students.Remove(student);
        await _db.SaveChangesAsync();

        return Ok(new { message = $"Student with ID {id} deleted successfully." });
    }
}
