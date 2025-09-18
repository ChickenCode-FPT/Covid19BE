using OData.Models;

namespace OData.Repositories
{
    public interface IDailyDatumRepository : IGenericRepository<DailyDatum>
    {
        Task<IEnumerable<object>> GetTotalConfirmedByCountryAsync();
    }
}
