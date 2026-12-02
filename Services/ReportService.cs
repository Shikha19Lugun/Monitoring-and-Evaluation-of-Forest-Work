using CsvHelper;
//using ForestDeptNew;
using ForestDeptNew.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

public class ReportService
{
    private readonly ApplicationDbContext _db;

    public ReportService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<string> GenerateCsvAsync()
    {
        var data = await _db.LatLong_QGIS_Ready
            .Select(o => new { o.SiteId, o.Direction, o.Latitude, o.Longitude })
            .ToListAsync();

        var fileName = $"orders_{DateTime.Now:yyyyMMddHHmmss}.csv";
        var filePath = Path.Combine("wwwroot", "exports", fileName);

        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

        using var writer = new StreamWriter(filePath);
        using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
        csv.WriteRecords(data);

        return fileName;
    }
}