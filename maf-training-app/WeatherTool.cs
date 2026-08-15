using System.ComponentModel;

public class WeatherTool
{
    public WeatherTool()
    {}

    [Description("Get the weather for the given location.")]
    public static string GetWeather([Description("The location to get the weather for.")]string location)
    {
        return $"The weather in {location} is cloudy with a high of 15°C.";
        
    }
}