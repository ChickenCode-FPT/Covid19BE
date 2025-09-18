using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;
using ODataRecovery.Dtos;
using ODataRecovery.Models;

namespace ODataRecovery.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DailyDataController : ODataController
    {
        private readonly COVID19RecoveryContext _context;

        public DailyDataController(COVID19RecoveryContext context)
        {
            _context = context;
        }
        [HttpGet]
        [EnableQuery]
        public IQueryable<DailyDatum> Get()
        {
            return _context.DailyData.Include(d => d.Location);
        }

        [HttpGet("countries/recovered")]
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
           TotalRecovered = g.Sum(d => (long)d.Confirmed.Value)
       })
       .OrderByDescending(x => x.TotalRecovered)
       .ToListAsync();

            return Ok(result);
        }
    }
}
