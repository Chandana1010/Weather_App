using MongoDB.Driver;
using WeatherWebApp.Models;

namespace WeatherWebApp.Services
{
    public class FavouriteCityService
    {
        private readonly IMongoCollection<FavouriteCity> _favouriteCityCollection;

        public FavouriteCityService(IConfiguration configuration)
        {
            var settings = configuration.GetSection("MongoDbSettings").Get<MongoDbSettings>();
            var client = new MongoClient(settings.ConnectionString);
            var database = client.GetDatabase(settings.DatabaseName);

            _favouriteCityCollection = database.GetCollection<FavouriteCity>(settings.FavouriteCitiesCollectionName);
        }

        public async Task AddFavouriteAsync(FavouriteCity fav)
        {
            var exists = await _favouriteCityCollection.Find(f =>
                f.UserEmail == fav.UserEmail && f.City == fav.City).FirstOrDefaultAsync();

            if (exists == null)
                await _favouriteCityCollection.InsertOneAsync(fav);
        }

        public async Task<List<FavouriteCity>> GetFavouritesAsync(string email)
        {
            return await _favouriteCityCollection.Find(f => f.UserEmail == email).ToListAsync();
        }

        public async Task RemoveFavouriteAsync(string email, string city)
        {
            await _favouriteCityCollection.DeleteOneAsync(f => f.UserEmail == email && f.City == city);
        }
    }
}
