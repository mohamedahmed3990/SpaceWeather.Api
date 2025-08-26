using SpaceWeather.Api.DTOs;
using SpaceWeather.Api.Entites;

namespace SpaceWeather.Api.Services
{
    public interface IReportService
    {
        ReportInfoDto? GetReportByType(ReportType type);

        ReportInfoDto? GetArchiveReportByDate(ReportType type, DateTime date);
    }
}
