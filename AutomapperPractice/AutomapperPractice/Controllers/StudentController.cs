using AutoMapper;
using AutomapperPractice.EF;
using AutomapperPractice.EF.Tables;
using AutomapperPractice.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutomapperPractice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        UniDbContext db;
        IMapper mapper;
        public StudentController(UniDbContext db, IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }

        [HttpPost("Create")]
        public IActionResult Create (StudentModel s) 
        {
            var obj= mapper.Map<Student>(s);
            db.Students.Add(obj);
            db.SaveChanges();
            return Created();
        }
        [HttpPost("Update")]
        public IActionResult Update(StudentModel s) { 
            var exobj= db.Students.Find(s.Id);
            //var mapped=mapper.Map<Student>(exobj);
            //Auto update hoi -- for advance work
            //db.Entry(exobj).CurrentValues.SetValues(mapped);
            exobj.Name = s.Name;
            exobj.DeptId = s.DeptId;
            exobj.Address = s.Address;
            db.SaveChanges();
            return Ok("Updated");
        
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id) {
            var data= (from s in db.Students.Include(st=>st.Dept)
                      where s.Id == id
                      select s).SingleOrDefault();
            var mapped= mapper.Map<StudentInfoModel>(data);

            return Ok(mapped);
        
        }
    }
}
