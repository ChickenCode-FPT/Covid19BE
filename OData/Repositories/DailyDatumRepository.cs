using Microsoft.EntityFrameworkCore;
using OData.Models;

namespace OData.Repositories
{
    public class DailyDatumRepository : GenericRepository<DailyDatum>, IDailyDatumRepository
    {
        public DailyDatumRepository(COVID19Context context) : base(context) { }

        public async Task<IEnumerable<object>> GetTotalConfirmedByCountryAsync()
        {
            return await _dbSet
                .Include(d => d.Location)
                .Where(d => d.Confirmed.HasValue && d.Location != null) 
                .GroupBy(d => d.Location.CountryRegion)
                .Select(g => new
                {
                    CountryRegion = g.Key,
                    TotalConfirmed = g.Sum(d => d.Confirmed)
                })
                .OrderByDescending(x => x.TotalConfirmed)
                .ToListAsync();
        }
    }
}
