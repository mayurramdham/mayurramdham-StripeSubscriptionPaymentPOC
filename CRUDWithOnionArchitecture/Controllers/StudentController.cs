using AppCore;
using AppCore.Models;
using Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CRUDWithOnionArchitecture.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _sutdentService;

        public StudentController(IStudentService studentService)
        {
            _sutdentService = studentService;
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var stud = _sutdentService.GetStudentById(id);
            return Ok(stud);
        }
        [HttpGet]
        public IActionResult Get()
        {
            var stud = _sutdentService.GetAllStudents();
            return Ok(stud);
        }

        [HttpPost] 
        public IActionResult Post(Students  student)
        { 
            _sutdentService.AddStudent(student);
            return Ok(student);
        }
    }
}
