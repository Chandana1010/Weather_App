// Models/AirPollutionResponse.cs
namespace WeatherWebApp.Models
{
    public class AirPollutionResponse
    {
        public List<AirPollutionData> List { get; set; } = new();
    }

    public class AirPollutionData
    {
        public MainPollution Main { get; set; } = new();
        public PollutionComponents Components { get; set; } = new();
        public long Dt { get; set; }
    }

    public class MainPollution
    {
        public int Aqi { get; set; }
    }

    public class PollutionComponents
    {
        public double Co { get; set; }
        public double No { get; set; }
        public double No2 { get; set; }
        public double O3 { get; set; }
        public double So2 { get; set; }
        public double Pm2_5 { get; set; }
        public double Pm10 { get; set; }
        public double Nh3 { get; set; }
    }

    public class AirQuality
    {
        public int Aqi { get; set; }
        public double Co { get; set; }
        public double No { get; set; }
        public double No2 { get; set; }
        public double O3 { get; set; }
        public double So2 { get; set; }
        public double Pm2_5 { get; set; }
        public double Pm10 { get; set; }
        public double Nh3 { get; set; }
    }

    public class GeoCodingResponse
    {
        public double Lat { get; set; }
        public double Lon { get; set; }
    }
}
