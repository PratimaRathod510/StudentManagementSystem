using StudentManagementSystem.Controllers;
using StudentManagementSystem.DTOs;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories;
using System;

namespace StudentManagementSystem.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;
        private readonly ILogger<StudentsController> _logger;
        public StudentService(IStudentRepository repository, ILogger<StudentsController> logger)
        {
            _repository = repository;
            _logger = logger;
        }
     
        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            try
            {
                var students = await _repository.GetAllStudentAsync();

                if (students == null || !students.Any())
                {
                    _logger.LogWarning("No students found");
                    return Enumerable.Empty<Student>();
                }

                return students;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching students");
                throw;
            }
        }

        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    _logger.LogWarning("Invalid student ID");
                    return null;
                }

                var student = await _repository.GetStudentByIdAsync(id);

                if (student == null)
                {
                    _logger.LogWarning("Student not found");
                    return null;
                }

                return student;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching student");
                throw;
            }
        }

        public async Task<Student> AddStudentAsync(StudentDto dto)
        {
            try
            {
                if (dto == null)
                {
                    _logger.LogWarning("Student data is null");
                    return null!;
                }

                var student = await _repository.AddStudentAsync(dto);

                if (student == null)
                {
                    _logger.LogWarning("Failed to add student");
                    return null!;
                }

                return student;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while adding student");
                throw;
            }
        }

        public async Task<Student?> UpdateStudentAsync(int id, StudentDto dto)
        {
            try
            {
                if (id <= 0)
                {
                    _logger.LogWarning("Invalid student ID");
                    return null;
                }

                var existingStudent = await _repository.GetStudentByIdAsync(id);

                if (existingStudent == null)
                {
                    _logger.LogWarning("Student not found");
                    return null;
                }

                var updatedStudent = await _repository.UpdateStudentAsync(id, dto);

                if (updatedStudent == null)
                {
                    _logger.LogWarning("Failed to update student");
                    return null;
                }

                return updatedStudent;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating student");
                throw;
            }
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    _logger.LogWarning("Invalid student ID");
                    return false;
                }

                var existingStudent = await _repository.GetStudentByIdAsync(id);

                if (existingStudent == null)
                {
                    _logger.LogWarning("Student not found");
                    return false;
                }

                var result = await _repository.DeleteStudentAsync(id);

                if (!result)
                {
                    _logger.LogWarning("Failed to delete student");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting student");
                throw;
            }
        }

    }
}
