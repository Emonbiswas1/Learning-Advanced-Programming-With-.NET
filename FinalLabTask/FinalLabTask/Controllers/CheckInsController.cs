using FinalLabTask.EF;
using FinalLabTask.EF.Tables;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinalLabTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CheckInsController : ControllerBase
    {
        GymDbContext db;

        public CheckInsController(GymDbContext db)
        {
            this.db = db;
        }
        [HttpGet("duration")]
        public IActionResult Duration()
        {
            var dada = db.CheckIns.OrderByDescending( d => d.DurationMinutes).ToList();
            return Ok(dada);
        }

        [HttpGet("average")]
        public IActionResult Average()
        {
            var data = db.CheckIns.ToList();
            data= db.CheckIns.OrderByDescending(d => d.DurationMinutes).ToList();
            return Ok(data);
        }

        [HttpGet("Counts")]
        public IActionResult Counts()
        {
            var count = db.CheckIns.Select(d => new
            {
                d.MemberName,
                Counts = db.CheckIns.Count()
            }).ToList();

            return Ok(count);

        }

    }
}
