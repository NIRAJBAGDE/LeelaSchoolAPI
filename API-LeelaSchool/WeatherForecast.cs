namespace API_LeelaSchool
{
    public class WeatherForecast
    {
        public DateTime Date { get; set; }

        public int TemperatureC { get; set; }

        public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);

        public string? Summary { get; set; }
    }

    public class ContactUs
    {
        public string? Name { get; set; }

        public string? EmailAddress { get; set; }

        public string? Phone { get; set; }

        public string? Subject { get; set; }

        public string? Message { get; set; }
    }
}
