namespace WeatherWebApp.Models
{
    public class MongoDbSettings
    {
        public string ConnectionString { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = string.Empty;
        public string SearchHistoryCollectionName { get; set; } = "SearchHistory";
        public string FavouriteCitiesCollectionName { get; set; } = "FavouriteCities";
    }
}
