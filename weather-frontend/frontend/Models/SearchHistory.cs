namespace Frontend.Models
{
    public class SearchHistory
    {
        public string? Id { get; set; } // MongoDB ObjectId if needed
        public string UserEmail { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public DateTime SearchedAt { get; set; }
    }
}