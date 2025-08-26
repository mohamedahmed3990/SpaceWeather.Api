using SpaceWeather.Api.DTOs;
using SpaceWeather.Api.Entites;

namespace SpaceWeather.Api.Services
{
    public class ReportService : IReportService
    {
        private readonly string _reportFolderPath = @"D:\Reports";

        public ReportInfoDto? GetReportByType(ReportType type)
        {
            var today = DateTime.Today;

            string? expectedFileName = type switch
            {
                ReportType.Daily => $"{type}_{today:yyyy-MM-dd}.pdf",
                ReportType.Monthly => $"{type}_{today:yyyy-MM}.pdf",
                ReportType.Annual => $"{type}_{today:yyyy}.pdf",
                _ => null
            };

            if (expectedFileName == null)
                return null;

            var fullPath = Path.Combine(_reportFolderPath, expectedFileName);

            if (System.IO.File.Exists(fullPath))
            {
                return new ReportInfoDto
                {
                    FilePath = fullPath,
                    Type = type, 
                    ReportDate = type switch
                    {
                        ReportType.Daily => today.Date,
                        ReportType.Monthly => new DateTime(today.Year, today.Month, 1),
                        ReportType.Annual => new DateTime(today.Year, 1, 1),
                        _ => today
                    }
                };
            }

            var pattern = $"{type}_*.pdf";
            var files = Directory.GetFiles(_reportFolderPath, pattern);

            var reports = files
                .Select(file =>
                {
                    var fileName = Path.GetFileNameWithoutExtension(file);
                    var date = ParseReportDate(fileName, type);
                    return date != null ? new ReportInfoDto
                    {
                        FilePath = file,
                        Type = type,
                        ReportDate = date.Value
                    } : null;
                })
                .Where(r => r != null)
                .OrderByDescending(r => r!.ReportDate)
                .ToList();

            return reports.FirstOrDefault();

        }

        public ReportInfoDto? GetArchiveReportByDate(ReportType type, DateTime date)
        {
            string? expectedFileName = type switch
            {
                ReportType.Daily => $"{type}_{date:yyyy-MM-dd}.pdf",
                ReportType.Monthly => $"{type}_{date:yyyy-MM}.pdf",
                ReportType.Annual => $"{type}_{date:yyyy}.pdf",
                _ => null
            };

            if (expectedFileName == null)
                return null;

            var fullPath = Path.Combine(_reportFolderPath, expectedFileName);

            if (System.IO.File.Exists(fullPath))
            {
                var reportDate = type switch
                {
                    ReportType.Daily => date.Date.Date,
                    ReportType.Monthly => new DateTime(date.Year, date.Month, 1).Date,
                    ReportType.Annual => new DateTime(date.Year, 1, 1).Date,
                    _ => date.Date
                };

                return new ReportInfoDto
                {
                    FilePath = fullPath,
                    Type = type,
                    ReportDate = reportDate
                };
            }

            var pattern = $"{type}_*.pdf";
            var files = Directory.GetFiles(_reportFolderPath, pattern);

            var reports = files
                .Select(file =>
                {
                    var fileName = Path.GetFileNameWithoutExtension(file);
                    var parsedDate = ParseReportDate(fileName, type);
                    return parsedDate != null ? new ReportInfoDto
                    {
                        FilePath = file,
                        Type = type,
                        ReportDate = parsedDate.Value
                    } : null;
                })
                .Where(r => r != null)
                .OrderByDescending(r => r!.ReportDate)
                .ToList();

            return reports.FirstOrDefault();
        }



        private DateTime? ParseReportDate(string fileName, ReportType type)
        {
            try
            {
                var datePart = fileName.Replace($"{type}_", "");

                return type switch
                {
                    ReportType.Daily => DateTime.ParseExact(datePart, "yyyy-MM-dd", null),
                    ReportType.Monthly => DateTime.ParseExact(datePart, "yyyy-MM", null),
                    ReportType.Annual => DateTime.ParseExact(datePart, "yyyy", null),
                    _ => null
                };
            }
            catch
            {
                return null;
            }
        }

    }
}
