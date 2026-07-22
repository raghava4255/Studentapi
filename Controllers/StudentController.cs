using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using StudentManagementSystem.DTOs;
using StudentManagementSystem.Interfaces;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly ILogger<StudentController> _logger;

        public StudentController(
            IStudentService studentService,
            ILogger<StudentController> logger)
        {
            _studentService = studentService;
            _logger = logger;
        }

        // GET: api/student
        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            _logger.LogInformation("Getting all students.");

            var students = await _studentService.GetAllAsync();

            _logger.LogInformation("Retrieved {Count} students.", students.Count());

            return Ok(students);
        }

        // GET: api/student/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            _logger.LogInformation("Getting student with ID {Id}.", id);

            var student = await _studentService.GetByIdAsync(id);

            if (student == null)
            {
                _logger.LogWarning("Student with ID {Id} not found.", id);
                return NotFound("Student not found.");
            }

            _logger.LogInformation("Student with ID {Id} found.", id);

            return Ok(student);
        }

        // POST: api/student
        [HttpPost]
        public async Task<IActionResult> AddStudent(CreateStudentDto dto)
        {
            _logger.LogInformation("Creating a new student.");

            var student = new Student
            {
                Name = dto.Name,
                Email = dto.Email,
                Age = dto.Age,
                Course = dto.Course
            };

            var result = await _studentService.AddAsync(student);

            _logger.LogInformation("Student created successfully with ID {Id}.", result.Id);

            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = result.Id },
                result);
        }

        // PUT: api/student/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, UpdateStudentDto dto)
        {
            _logger.LogInformation("Updating student with ID {Id}.", id);

            var student = new Student
            {
                Name = dto.Name,
                Email = dto.Email,
                Age = dto.Age,
                Course = dto.Course
            };

            var updated = await _studentService.UpdateAsync(id, student);

            if (!updated)
            {
                _logger.LogWarning("Student with ID {Id} not found.", id);
                return NotFound("Student not found.");
            }

            _logger.LogInformation("Student with ID {Id} updated successfully.", id);

            return Ok("Student updated successfully.");
        }

        // DELETE: api/student/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            _logger.LogInformation("Deleting student with ID {Id}.", id);

            var deleted = await _studentService.DeleteAsync(id);

            if (!deleted)
            {
                _logger.LogWarning("Student with ID {Id} not found.", id);
                return NotFound("Student not found.");
            }

            _logger.LogInformation("Student with ID {Id} deleted successfully.", id);

            return Ok("Student deleted successfully.");
        }
    }
}