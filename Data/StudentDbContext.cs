using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.DTOs;
using StudentManagementSystem.Models;
using System;

namespace StudentManagementSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Student> Students { get; set; }
    }
}
