using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.DTOs;
using StudentManagementSystem.Services;
using System;

namespace StudentManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] 
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _service;
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(IStudentService service,
            ILogger<StudentsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                _logger.LogInformation("Fetching all students");

                var students = await _service.GetAllStudentsAsync();

                if (students == null || !students.Any())
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = "No students found"
                    });
                }

                return Ok(new
                {
                    Success = true,
                    Message = "Students fetched successfully",
                    Data = students
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching students");

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while fetching students."
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Invalid student ID!"
                    });
                }

                var student = await _service.GetStudentByIdAsync(id);

                if (student == null)
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = "Student not found!"
                    });
                }

                return Ok(new
                {
                    Success = true,
                    Message = "Student fetched successfully!",
                    Data = student
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching student");

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while fetching the student."
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] StudentDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Invalid student data!"
                    });
                }

                _logger.LogInformation("Adding a new student");

                var student = await _service.AddStudentAsync(dto);

                if (student == null)
                {
                    return StatusCode(500, new
                    {
                        Success = false,
                        Message = "Failed to add student!"
                    });
                }

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = student.Id },
                    new
                    {
                        Success = true,
                        Message = "Student added successfully!",
                        Data = student
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while adding student");

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while adding the student."
                });
            }
        }
    
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] StudentDto dto)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Invalid student ID!"
                    });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Invalid student data!"
                    });
                }

                _logger.LogInformation("Updating student details");

                var student = await _service.UpdateStudentAsync(id, dto);

                if (student == null)
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = "Student not found!"
                    });
                }

                return Ok(new
                {
                    Success = true,
                    Message = "Student updated successfully!",
                    Data = student
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating student");

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while updating the student."
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Invalid student ID!"
                    });
                }

                _logger.LogInformation("Deleting student");

                var result = await _service.DeleteStudentAsync(id);

                if (!result)
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = "Student not found!"
                    });
                }

                return Ok(new
                {
                    Success = true,
                    Message = "Student deleted successfully!"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting student");

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while deleting the student."
                });
            }
        }

    }
}