using AppContact.Data;
using AppContact.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppContact.Controller
{
    [ApiController]
    [Route("api/student")]
    public class StudentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create(Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return Ok(student);
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var list = await _context.Students.ToListAsync();
            return Ok(list);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            if (id != student.Id)
            {
                return BadRequest();
            }

            var existing = await _context.Students.FindAsync(id);

            if (existing == null)
            {
                return NotFound();
            }

            existing.Names = student.Names;
            existing.Lastnames = student.Lastnames;
            existing.BirthDate = student.BirthDate;
            existing.Adress = student.Adress;
            existing.PhoneNumber = student.PhoneNumber;

            await _context.SaveChangesAsync();

            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _context.Students.FindAsync(id);

            if (existing == null)
            {
                return NotFound();
            }

            _context.Students.Remove(existing);
            await _context.SaveChangesAsync();

            return Ok("Eliminado correctamente");
        }
    }
}
