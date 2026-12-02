using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ExportController : ControllerBase
{
    private readonly ReportService _reportService;

    public ExportController(ReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("export-link")]
    public async Task<IActionResult> GetExportLink()
    {
        var fileName = await _reportService.GenerateCsvAsync();
        var downloadUrl = $"{Request.Scheme}://{Request.Host}/exports/{fileName}";

        return Ok(new { downloadUrl });
    }
}