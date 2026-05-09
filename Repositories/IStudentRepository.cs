using StudentManagementSystem.DTOs;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Repositories
{
    public interface IStudentRepository
    {
       public Task<IEnumerable<Student>> GetAllStudentAsync();   
       public Task<Student?> GetStudentByIdAsync(int id);       
       public Task<Student> AddStudentAsync(StudentDto dto);     
       public Task<Student?> UpdateStudentAsync(int id, StudentDto dto); 
       public Task<bool> DeleteStudentAsync(int id);             
    }
}
