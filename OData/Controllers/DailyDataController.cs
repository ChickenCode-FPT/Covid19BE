using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using OData.Dtos;
using OData.Models;
using Microsoft.EntityFrameworkCore;

namespace OData.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DailyDataController : ControllerBase
    {
        private readonly COVID19Context _context;

        public DailyDataController(COVID19Context context)
        {
            _context = context;
        }
        [HttpGet]
        [EnableQuery]
        public IQueryable<DailyDatum> Get()
        {
            return _context.DailyData.Include(d => d.Location);
        }

        [HttpGet("countries/confirmed")]
        [EnableQuery]
        public async Task<ActionResult<IEnumerable<CountryStats>>> GetCountriesStats()
        {
            var result = await _context.DailyData
       .Include(d => d.Location)
       .Where(d => d.Confirmed.HasValue &&
                  d.Location != null &&
                  !string.IsNullOrEmpty(d.Location.CountryRegion))
       .GroupBy(d => d.Location.CountryRegion)
       .Select(g => new CountryStats
       {
           Country = g.Key.ToLower(),
           TotalConfirmed = g.Sum(d => (long)d.Confirmed.Value) 
       })
       .OrderByDescending(x => x.TotalConfirmed)
       .ToListAsync();

            return Ok(result);
        }
    }
}
