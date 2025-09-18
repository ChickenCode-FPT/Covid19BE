using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;
using ODataDeath.Dtos;
using ODataDeath.Models;

namespace ODataDeath.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DailyDataController : ODataController
    {
        private readonly COVID19DeathContext _context;

        public DailyDataController(COVID19DeathContext context)
        {
            _context = context;
        }
        [HttpGet]
        [EnableQuery]
        public IQueryable<DailyDatum> Get()
        {
            return _context.DailyData.Include(d => d.Location);
        }

        [HttpGet("countries/deaths")]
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
           TotalDeaths = g.Sum(d => (long)d.Confirmed.Value)
       })
       .OrderByDescending(x => x.TotalDeaths)
       .ToListAsync();

            return Ok(result);
        }
    }
}
