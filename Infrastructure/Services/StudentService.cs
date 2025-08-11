using AppCore;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _appDbContext;

        public StudentService(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public void AddStudent(Students students)
        {
           _appDbContext.Students.Add(students); 
            _appDbContext.SaveChanges();
        }

        public Students GetStudentById(int id)
        {
            var stud = _appDbContext.Students.FirstOrDefault(s => s.Id == id);
            return stud;
        }

        public List<Students> GetAllStudents()
        {
            return _appDbContext.Students.ToList();
        }
    }
}
