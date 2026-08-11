using Library.EF;
using Library.EF.Tables;
using Library.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        LibraryContext db;

        public UserController(LibraryContext db)
        {
            this.db = db;
        }

        [HttpPost("create")]
        public IActionResult Create(UserModel u)
        {
            var data = new User
            {
                Id = u.Id,
                Name = u.Name,
                BookCount = u.BookCount,
                BorrowDate = u.BorrowDate,
                ReturnDate = u.ReturnDate
            };
            db.Users.Add(data);
            db.SaveChanges();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id) 
        {
            var data = (from s in db.Users
                        where s.Id == id
                        select s).FirstOrDefault();
            if (data == null)
            {
                return NotFound();
            }
            return Ok(data);

        }
        
[HttpDelete("delete/{id}")]
public IActionResult Delete(int id)
{
    var data = (from s in db.Users
                where s.Id == id
                select s).FirstOrDefault();
    if (data == null)
    {
        return NotFound();
    }
    db.Users.Remove(data);
    db.SaveChanges();
    return Ok(data);
}


    }
}
