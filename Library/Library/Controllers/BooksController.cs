using Library.EF;
using Library.EF.Tables;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.NetworkInformation;

namespace Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        LibraryContext db;

        public BooksController (LibraryContext db)
        {
            this.db = db;
        }
        [HttpPost("Create")]
        public IActionResult AddBook(Book b)
        {
            var data = new Book 
            { 
                //Id = b.Id, 
                Name = b.Name,
                Isb = b.Isb,
                Status = b.Status
            }; 
            db.Books.Add(data);
            db.SaveChanges();
            return Ok(data);
        }

        [HttpGet("all")]

        public IActionResult All()
        {
            var data = db.Books.ToList();
            return Ok(data);
        }

        [HttpGet("get/{id}")]

        public IActionResult Get(int id)
        {
            var data = db.Books.FirstOrDefault(x => x.Id == id);
            return Ok(data);
        }

        [HttpPut("update/{id}")]
        public IActionResult UpdateBook(int id, Book x)
        {
            var data = db.Books.FirstOrDefault(x => x.Id == id);

            data.Name = x.Name;
            data.Isb = x.Isb;
            data.Status = x.Status;
            db.SaveChanges();
            return Ok(data);

        }
        [HttpDelete("delete/{id}")]
        public IActionResult DeleteBook(int id)
        {
            var data = db.Books.FirstOrDefault(x => x.Id == id);
            if(data==null)
            {
                return NotFound();
            }
            db.Books.Remove(data);
            db.SaveChanges();
            return Ok(data);
        }

    }
}
