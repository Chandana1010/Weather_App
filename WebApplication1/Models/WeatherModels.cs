using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WeatherWebApp.Models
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

    public class GeocodeResponse
    {
        public double Lat { get; set; }
        public double Lon { get; set; }
    }

    public class HourlyForecast
    {
        public DateTime Time { get; set; }
        public double Temperature { get; set; }
        public double FeelsLike { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public double Humidity { get; set; }
        public double WindSpeed { get; set; }
        public double PrecipitationProbability { get; set; } // ✅ Added
    }

    public class DailyForecast
    {
        public DateTime Date { get; set; }
        public double MinTemperature { get; set; }
        public double MaxTemperature { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
    }

    public class WeatherResponse
    {
        public CurrentWeather Current { get; set; } = new();
        public List<HourlyForecast> Hourly { get; set; } = new();
        public List<DailyForecast> Daily { get; set; } = new();
        public AirQuality AirQuality { get; set; } = new(); // ✅ now it will work
    }

    public class OpenWeatherCurrent
    {
        public string Name { get; set; } = string.Empty;
        public Coord Coord { get; set; } = new();  // ✅ Added
        public MainData Main { get; set; } = new();
        public WeatherInfo[] Weather { get; set; } = new WeatherInfo[0];
        public WindData Wind { get; set; } = new();
    }


    public class OpenWeatherForecast
    {
        public List<HourlyData> List { get; set; } = new();
        public CityData City { get; set; } = new();
    }

    public class MainData
    {
        public double Temp { get; set; }
       public double Feels_Like { get; set; }
        public double Humidity { get; set; }
        public double FeelsLike { get; set; }
    }

    public class WeatherInfo
    {
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
    }

    public class WindData
    {
        public double Speed { get; set; }
        
    }

    public class HourlyData
    {
        public long Dt { get; set; }
        public MainData Main { get; set; } = new();
        public WeatherInfo[] Weather { get; set; } = new WeatherInfo[0];
        public WindData Wind { get; set; } = new();
       
        public double Pop { get; set; } // ✅ Probability of precipitation
    }

    public class CityData
    {
        public string Name { get; set; } = string.Empty;
    }

    public class UnsplashResponse
    {
        public UnsplashPhoto[] Results { get; set; } = new UnsplashPhoto[0];
    }

    public class UnsplashPhoto
    {
        public UnsplashUrls Urls { get; set; } = new();
    }

    public class UnsplashUrls
    {
        public string Regular { get; set; } = string.Empty;
    }
    public class Coord
    {
        public double Lon { get; set; }
        public double Lat { get; set; }
    }


}
