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
    public class DepartmentController : ControllerBase
    {
        UniDbContext db;
        IMapper mapper;
        public DepartmentController(UniDbContext db, IMapper mapper) 
        { 
            this.db= db;
            this.mapper = mapper;
        }

        [HttpPost]
        public IActionResult Create(DepartmentModel d)
        {
            var data=mapper.Map<Department>(d);

            db.Departments.Add(data);
            db.SaveChanges();
            return Created();
        }
        [HttpGet("All")]
        public IActionResult All() {
            var data = db.Departments.ToList();
            var mapped = mapper.Map<List<DepartmentModel>>(data);
            return Ok(mapped);
        }
        [HttpGet("{id}")]
        public IActionResult Get(int id) 
        {
            var data= db.Departments.Find(id);
            var mapped = mapper.Map<DepartmentModel>(data);
            return Ok(mapped);
        
        }
        [HttpGet("{id}/students")]
        public IActionResult GetWithStudent(int id) { 
            var data= (from d in db.Departments.Include(dp=>dp.Students)
                       where d.Id == id
                       select d).SingleOrDefault();
            var mapped= mapper.Map<DepartmentStudentModel>(data);
            return Ok(mapped);
        
        }
        [HttpGet("{id}/courses")]
        public IActionResult GetWithCourses(int id) { 
            var data= (from d in db.Departments.Include(dp=>dp.Courses)
                       where d.Id == id
                       select d).SingleOrDefault();
            var mapped= mapper.Map<DepartmentCourseModel>(data);
            return Ok(mapped);
        
        }
        [HttpGet("{id}/counts")]
        public IActionResult GetCount(int id) {
            var dept = (from d in db.Departments.
                      Include(dp => dp.Courses).
                      Include(dp => dp.Students)
                        where d.Id == id
                        select d).SingleOrDefault();
            var mapped = mapper.Map<DepartmentInfoModel>(dept);
            return Ok(mapped);
        }

    }
}
