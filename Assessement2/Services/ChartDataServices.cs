using System.Linq;

namespace Assessement2.Services
{
    public interface IChartDataService
    {
        Task<(int cows, int sheep)> GetTypeCountsAsync();
        Task<Dictionary<string, int>> GetColourCountsAsync();
        Task<(double cowCost, double sheepCost)> GetCostsByTypeAsync();
    }

    public class ChartDataService : IChartDataService
    {
        private readonly Database _db;

        public ChartDataService(Database db) => _db = db;

        public async Task<(int cows, int sheep)> GetTypeCountsAsync()
        {
            var items = await _db.ReadItemsAsync();                  // returns List<Farm>
            return (items.OfType<Cow>().Count(), items.OfType<Sheep>().Count());
        }

        public async Task<Dictionary<string, int>> GetColourCountsAsync()
        {
            var items = await _db.ReadItemsAsync();
            return items
                .GroupBy(x => x.Colour?.Trim() ?? "Unknown", StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);
        }

        public async Task<(double cowCost, double sheepCost)> GetCostsByTypeAsync()
        {
            var items = await _db.ReadItemsAsync();
            return (
                items.OfType<Cow>().Sum(x => x.Expense),
                items.OfType<Sheep>().Sum(x => x.Expense)
            );
        }
    }
}