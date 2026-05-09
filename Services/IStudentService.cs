using StudentManagementSystem.DTOs;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Services
{
    public interface IStudentService
    {
       public Task<IEnumerable<Student>> GetAllStudentsAsync();
       public Task<Student?> GetStudentByIdAsync(int id);
       public Task<Student> AddStudentAsync(StudentDto dto);
       public Task<Student?> UpdateStudentAsync(int id, StudentDto dto);
        public Task<bool> DeleteStudentAsync(int id);
    }
}
