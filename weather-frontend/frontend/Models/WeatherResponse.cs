namespace Frontend.Models
{
    public class CurrentWeather
    {
        public string City { get; set; } = string.Empty;
        public double Temperature { get; set; }
        public double FeelsLike { get; set; }
        public string Description { get; set; } = string.Empty;
        public double Humidity { get; set; }
        public double WindSpeed { get; set; }
        public string Icon { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public List<string> Recommendations { get; set; } = new();
    }

    public class HourlyForecast
    {
        public DateTime Time { get; set; }
        public double Temperature { get; set; }
        public double FeelsLike { get; set; }
        public double Humidity { get; set; }
        public double WindSpeed { get; set; }
     

        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public double PrecipitationProbability { get; set; } // ✅ NEW
    }


    public class DailyForecast
    {
        public DateTime Date { get; set; }
        public double MinTemperature { get; set; }
        public double MaxTemperature { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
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

    public class WeatherResponse
    {
        public CurrentWeather Current { get; set; } = new();
        public List<HourlyForecast> Hourly { get; set; } = new();
        public List<DailyForecast> Daily { get; set; } = new();
        public AirQuality AirQuality { get; set; } = new();
    }
}
