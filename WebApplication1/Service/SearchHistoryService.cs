using MongoDB.Driver;
using WeatherWebApp.Models;

namespace WeatherWebApp.Services
{
    public class SearchHistoryService
    {
        private readonly IMongoCollection<SearchHistory> _searchHistoryCollection;

        public SearchHistoryService(IConfiguration configuration)
        {
            var settings = configuration.GetSection("MongoDbSettings").Get<MongoDbSettings>();
            var client = new MongoClient(settings.ConnectionString);
            var database = client.GetDatabase(settings.DatabaseName);

            _searchHistoryCollection = database.GetCollection<SearchHistory>(settings.SearchHistoryCollectionName);
        }

        public async Task AddSearchAsync(SearchHistory history)
        {
            await _searchHistoryCollection.InsertOneAsync(history);
        }

        public async Task<List<SearchHistory>> GetRecentSearchesAsync(string email, int count = 5)
        {
            return await _searchHistoryCollection
                .Find(h => h.UserEmail == email)
                .SortByDescending(h => h.SearchedAt)
                .Limit(count)
                .ToListAsync();
        }

        // ✅ Remove all entries for a specific user and city
        public async Task RemoveSearchAsync(string email, string city)
        {
            var filter = Builders<SearchHistory>.Filter.Eq(h => h.UserEmail, email) &
                         Builders<SearchHistory>.Filter.Eq(h => h.City, city);

            await _searchHistoryCollection.DeleteManyAsync(filter);
        }
    }
}
