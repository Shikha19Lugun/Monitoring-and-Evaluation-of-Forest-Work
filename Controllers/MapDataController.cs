// Controllers/MapDataController.cs
using CsvHelper;
using CsvHelper.Configuration;
using ForestDeptNew.Models;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

[ApiController]
[Route("api/[controller]")]
public class MapDataController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;

    public MapDataController(ApplicationDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    [HttpPost("import")]
    public async Task<IActionResult> ImportCsv(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded.");

        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
        };

        using var reader = new StreamReader(file.OpenReadStream());
        using var csv = new CsvReader(reader, config);

        var records = csv.GetRecords<MapLocation>().ToList();

        await _context.MapLocations.AddRangeAsync(records);
        await _context.SaveChangesAsync();

        return Ok(new { message = $"{records.Count} records imported successfully." });
    }

    //[HttpGet("polygons")]
    //public async Task<IActionResult> GetSitePolygons()
    //{
    //    var allPoints = await _context.MapLocations.ToListAsync();

    //    var features = new List<object>();

    //    var grouped = allPoints.GroupBy(p => p.SiteID);

    //    foreach (var group in grouped)
    //    {
    //        // Parse lat/lon strings to double, skipping any bad rows
    //        var corners = new List<(double lat, double lon)>();

    //        foreach (var p in group)
    //        {
    //            if (double.TryParse(p.Latitude, out double lat) &&
    //                double.TryParse(p.Longitude, out double lon))
    //            {
    //                corners.Add((lat, lon));
    //            }
    //        }

    //        if (corners.Count < 3)
    //            continue; // not enough points to form a polygon, skip this site

    //        // Sort around centroid so polygon doesn't self-intersect
    //        double cLat = corners.Average(c => c.lat);
    //        double cLon = corners.Average(c => c.lon);

    //        var ordered = corners
    //            .OrderBy(c => Math.Atan2(c.lat - cLat, c.lon - cLon))
    //            .ToList();

    //        var coords = ordered.Select(c => new[] { c.lon, c.lat }).ToList();
    //        coords.Add(coords[0]); // close the ring

    //        features.Add(new
    //        {
    //            type = "Feature",
    //            properties = new { SiteId = group.Key },
    //            geometry = new
    //            {
    //                type = "Polygon",
    //                coordinates = new[] { coords }
    //            }
    //        });
    //    }

    //    return Ok(new { type = "FeatureCollection", features });
    //}


    //[ApiController]
    //[Route("api/images")]
    //public class ImagesController : ControllerBase
    //{
    //    private readonly string _connectionString;

    //    public ImagesController(IConfiguration configuration)
    //    {
    //        _connectionString = configuration.GetConnectionString("DefaultConnection");
    //    }

    //    [HttpGet("{id}")]
    //    public IActionResult GetImage(int id)
    //    {
    //        using (var conn = new SqlConnection(_connectionString))
    //        {
    //            conn.Open();
    //            var query = "SELECT ImageData FROM SitePoints WHERE Id = @Id"; // adjust table/column names

    //            using (var cmd = new SqlCommand(query, conn))
    //            {
    //                cmd.Parameters.AddWithValue("@Id", id);
    //                var result = cmd.ExecuteScalar();

    //                if (result == null || result == DBNull.Value)
    //                    return NotFound();

    //                byte[] imageBytes = (byte[])result;
    //                return File(imageBytes, "image/jpeg"); // adjust content-type if PNG etc.
    //            }
    //        }
    //    }
    //}
}