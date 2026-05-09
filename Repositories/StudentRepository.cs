using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.DTOs;
using StudentManagementSystem.Models;
using System;

namespace StudentManagementSystem.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;
        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Student> AddStudentAsync(StudentDto dto)
        {
            try
            {
                var student = new Student
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Age = dto.Age,
                    Course = dto.Course,
                    CreatedDate = DateTime.Now
                };

                await _context.Students.AddAsync(student);

                var result = await _context.SaveChangesAsync();

                if (result <= 0)
                    throw new Exception("Failed to add student!");

                return student;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<IEnumerable<Student>> GetAllStudentAsync()
        {
            try
            {
                var students = await _context.Students
                    .OrderByDescending(x => x.CreatedDate)
                    .ToListAsync();

                if (students == null || !students.Any())
                    throw new Exception("No students found!");

                return students;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            try
            {
                if (id <= 0)
                    throw new Exception("Invalid student ID!");

                var student = await _context.Students.FindAsync(id);

                if (student == null)
                    throw new Exception("Student not found!");

                return student;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<Student?> UpdateStudentAsync(int id, StudentDto dto)
        {
            try
            {
                if (dto == null)
                    throw new Exception("Student data is required!");

                var student = await _context.Students.FindAsync(id);

                if (student == null)
                    throw new Exception("Student not found!");

                student.Name = dto.Name;
                student.Email = dto.Email;
                student.Age = dto.Age;
                student.Course = dto.Course;

                var result = await _context.SaveChangesAsync();

                if (result <= 0)
                    throw new Exception("Failed to update student!");

                return student;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            try
            {
                if (id <= 0)
                    throw new Exception("Invalid student ID!");

                var student = await _context.Students.FindAsync(id);

                if (student == null)
                    throw new Exception("Student not found!");

                _context.Students.Remove(student);

                var result = await _context.SaveChangesAsync();

                if (result <= 0)
                    throw new Exception("Failed to delete student!");

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    }
}
