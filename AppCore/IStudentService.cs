using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
namespace AppCore
{
    public interface IStudentService
    {
        void AddStudent(Students students);

        Students GetStudentById(int id);
    
        List<Students> GetAllStudents();
    }
}
