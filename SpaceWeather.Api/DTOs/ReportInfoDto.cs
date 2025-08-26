using SpaceWeather.Api.Entites;

namespace SpaceWeather.Api.DTOs
{
    public class ReportInfoDto
    {
        public string FilePath { get; set; }
        public ReportType Type { get; set; }

        public DateTime ReportDate { get; set; }
    }
}
