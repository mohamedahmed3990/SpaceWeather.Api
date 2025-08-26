using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SpaceWeather.Api.DTOs;
using SpaceWeather.Api.Entites;
using SpaceWeather.Api.Services;

namespace SpaceWeather.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportController(IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet("GetReportInfo")]
        public ActionResult<ReportInfoDto> GetReportInfo(ReportType type)
        {
            var report = _reportService.GetReportByType(type);
            if (report == null)
                return NotFound();

            return Ok(new
            {
                type = report.Type,
                reportDate = report.ReportDate,
                fileName = Path.GetFileName(report.FilePath)
            });
        }


        [HttpGet("GetReportFile")]
        public ActionResult GetReportFile(ReportType type)
        {
            var report = _reportService.GetReportByType(type);
            if (report == null || !System.IO.File.Exists(report.FilePath))
                return NotFound();

            var fileBytes = System.IO.File.ReadAllBytes(report.FilePath);
            return File(fileBytes, "application/pdf", Path.GetFileName(report.FilePath));
        }



        [HttpGet("GetArchiveReport")]
        public ActionResult GetArchiveReport(ReportType type, DateTime date)
        {
            var report = _reportService.GetArchiveReportByDate(type, date);
            if (report == null || !System.IO.File.Exists(report.FilePath))
                return NotFound();

            var fileBytes = System.IO.File.ReadAllBytes(report.FilePath);
            return File(fileBytes, "application/pdf", Path.GetFileName(report.FilePath));
        }


    }
}
