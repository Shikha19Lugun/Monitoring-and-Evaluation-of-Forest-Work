using ForestDeptNew.Models; // Ensure this matches your project name
using HtmlAgilityPack;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;


namespace ForestDeptNew.Controllers
{


    public class ForestDeptController : Controller
    {


        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _context;
        //private readonly ErrorLoggerService _errorLogger;


        public ForestDeptController(ApplicationDbContext context, IConfiguration configuration)
        {
            _configuration = configuration;
            _context = context;
            //_errorLogger = errorLogger;
        }

        public async Task<ActionResult> Introduction()
        {
            string url = "https://haryanaforest.gov.in/about-department/introduction/";
            var httpClient = new HttpClient();

            // Mimic a real browser to avoid being blocked by the govt server
            httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");

            var html = await httpClient.GetStringAsync(url);
            var htmlDocument = new HtmlDocument();
            htmlDocument.LoadHtml(html);

            // TARGETING the ID you found in the code
            var selectedNode = htmlDocument.DocumentNode.SelectSingleNode("//div[@id='row-content']");

            if (selectedNode != null)
            {
                string cleanContent = selectedNode.InnerHtml;

                // FIXED: The code you provided has relative links like "https://cdnbbsr.s3waas.gov.in/..." 
                // and also internal links like "/feedback/". This line ensures those links work.
                cleanContent = cleanContent.Replace("href=\"/", "href=\"https://haryanaforest.gov.in/");

                ViewBag.GovtData = cleanContent;
            }
            else
            {
                ViewBag.GovtData = "Unable to locate the Introduction section.";
            }

            return View();
        }

        public async Task<ActionResult> Services()
        {
            string url = "https://haryanaforest.gov.in/forest-clearance-instructions/";
            var httpClient = new HttpClient();

            // Mimic a real browser to avoid being blocked by the govt server
            httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");

            var html = await httpClient.GetStringAsync(url);
            var htmlDocument = new HtmlDocument();
            htmlDocument.LoadHtml(html);

            // TARGETING the ID you found in the code
            var selectedNode = htmlDocument.DocumentNode.SelectSingleNode("//div[@id='row-content']");

            if (selectedNode != null)
            {
                string cleanContent = selectedNode.InnerHtml;

                // FIXED: The code you provided has relative links like "https://cdnbbsr.s3waas.gov.in/..." 
                // and also internal links like "/feedback/". This line ensures those links work.
                cleanContent = cleanContent.Replace("href=\"/", "href=\"https://haryanaforest.gov.in/");

                ViewBag.GovtData = cleanContent;
            }
            else
            {
                ViewBag.GovtData = "Unable to locate the Services section.";
            }

            return View();
        }

        public IActionResult Index()
        {
            var model = new ForestDept()
            {
                Packages = new List<Package> {
            new Package { Title = "Breakfast With Lion", Price = 19.00, ImageUrl = "/images/banner.png" },
            new Package { Title = "Student Zoo Package", Price = 19.00, ImageUrl = "/images/animal.png" },
            //new Package { Title = "Night at Zoo", Price = 19.00, ImageUrl = "/images/leopard.jpg" }
        }
            };
            return View(model);
        }


        public IActionResult Index1()
        {
            //throw new Exception("Testing Serilog works!");
            return View();
        }

        public IActionResult Map()
        {
            return View();
        }

        //[HttpGet("/api/map/points")]
        //public IActionResult GetPoints()
        //{
        //    try
        //    {
        //        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "data", "VanPlantationPoints.csv");

        //        // Debug: return path if file not found

        //        if (!System.IO.File.Exists(filePath))
        //        {
        //            return BadRequest("File not found at: " + filePath);
        //        }

        //        var lines = System.IO.File.ReadAllLines(filePath);

        //        var points = lines.Skip(1)
        //            .Select(line => line.Split(','))
        //            .Where(cols => cols.Length >= 4)
        //            .Select(cols => new
        //            {
        //                SiteId = cols[0].Trim(),
        //                Direction = cols[1].Trim(),
        //                Latitude = double.Parse(cols[2].Trim()),
        //                Longitude = double.Parse(cols[3].Trim())
        //            }).ToList();

        //        return Ok(points);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest("Error: " + ex.Message);
        //    }
        //}

        public IActionResult AddAPO()
        {
            var model = new ApoViewModel
            {
                // 1. Load Ranges (Text = Name, Value = ID)
                Ranges = _context.Ranges
                    .Where(r => r.IsActive == true)
                    .OrderBy(r => r.Range_name)
                    .Select(r => new SelectListItem
                    {
                        Text = r.Range_name,
                        Value = r.Range_id.ToString()
                    }).ToList(),

                // 2. Load Schemes (Text = Name, Value = ID)
                Schemes = _context.Schemes
                    .Where(s => s.isActive == true)
                    .OrderBy(s => s.SchemeName)
                    .Select(s => new SelectListItem
                    {
                        Text = s.SchemeName,
                        Value = s.Id.ToString()
                    }).ToList(),

                // 3. Static Year List (Text = Display, Value = Actual Value)
                Years = new List<SelectListItem> {
                new SelectListItem { Text = "2024-25", Value = "2024-25" },
                new SelectListItem { Text = "2025-26", Value = "2025-26" }
                },

                // 4. Initialize dependent lists as empty
                // These will be populated via AJAX based on RangeId/BlockId selection
                Blocks = new List<SelectListItem>(),
                Beats = new List<SelectListItem>(),
                SchemeComponents = new List<SelectListItem>()
            };

            return View(model);
        }


        [HttpGet]
        public JsonResult GetBlocks(int rangeId)
        {
            var blocks = _context.Blocks
                .Where(b => b.range_id == rangeId)
                .Select(b => new { value = b.block_id, text = b.block_name })
                .ToList();
            return Json(blocks);
        }

        [HttpGet]
        public JsonResult GetBeats(int blockId)
        {
            var beats = _context.Beats
                .Where(b => b.block_id == blockId)
                .Select(b => new { value = b.beat_id, text = b.beat_name })
                .ToList();
            return Json(beats);
        }


        [HttpGet]
        public JsonResult GetSchemes()
        {
            // Fetch all active schemes for the initial dropdown
            var schemes = _context.Schemes // Ensure this matches your DbSet name for tbl_Scheme
                .Where(s => s.isActive == true)
                .Select(s => new
                {
                    value = s.Id,
                    text = s.SchemeName
                }).ToList();

            return Json(schemes);
        }

        [HttpGet]
        public JsonResult GetComponentsByScheme(int schemeId)
        {
            // Fetch components that belong to the selected Scheme
            var components = _context.SchemeComponents // Ensure this matches your DbSet name for tbl_Scheme_Comp
                .Where(sc => sc.SchemeId == schemeId && sc.isActive == true)
                .Select(sc => new
                {
                    value = sc.Id,
                    text = sc.SchemeComponentName
                }).ToList();

            return Json(components);
        }


        [HttpGet]
        public async Task<IActionResult> GetApoRecords()
        {
            var uploads = await _context.PlantationExcelUploads
                .Where(x => x.isActive == true)      // adjust to == 1 if it's stored as int, not bool
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            var rangeMap = await _context.Ranges
                .ToDictionaryAsync(r => r.Range_id.ToString(), r => r.Range_name ?? "");
            var blockMap = await _context.Blocks
                .ToDictionaryAsync(b => b.block_id.ToString(), b => b.block_name ?? "");
            var beatMap = await _context.Beats
                .ToDictionaryAsync(b => b.beat_id.ToString(), b => b.beat_name ?? "");
            var schemeMap = await _context.Schemes
                .ToDictionaryAsync(s => s.Id.ToString(), s => s.SchemeName ?? "");

            var result = uploads.Select(u => new
            {
                id = u.Id,
                reach = u.ReachName,
                range = rangeMap.TryGetValue(u.Range ?? "", out var rn) ? rn : u.Range,
                block = blockMap.TryGetValue(u.Block ?? "", out var bn) ? bn : u.Block,
                beat = beatMap.TryGetValue(u.Beat ?? "", out var btn) ? btn : u.Beat,
                year = u.APOYear,
                scheme = schemeMap.TryGetValue(u.Scheme ?? "", out var sn) ? sn : u.Scheme
            });

            return Json(result);
        }

        [HttpPost]
        public IActionResult EditApo([FromBody] EditApoRequest req)
        {
            var record = _context.PlantationExcelUploads.FirstOrDefault(x => x.Id == req.Id);
            if (record == null) return NotFound();
            record.ReachName = req.ReachName;
            _context.SaveChanges();
            return Ok();
        }

        [HttpPost]
        public IActionResult DeleteApo([FromBody] DeleteApoRequest req)
        {
            var record = _context.PlantationExcelUploads.FirstOrDefault(x => x.Id == req.Id);
            if (record == null) return NotFound();
            record.isActive = false;
            _context.SaveChanges();
            return Ok();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddAPO(ApoViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var entry = new PlantationExcelUpload
                    {
                        ReachName = model.ReachName,
                        Range = model.SelectedRange.ToString(),
                        Block = model.SelectedBlock.ToString(),
                        Beat = model.SelectedBeat.ToString(),
                        Scheme = model.SelectedScheme.ToString(),
                        // Using int.Parse because your DB APOYear is an int
                        APOYear = model.Year.ToString(),
                        DivisionId = 1
                    };

                    _context.PlantationExcelUploads.Add(entry);
                    await _context.SaveChangesAsync();

                    string databaseName = _context.Database.GetDbConnection().Database;
                    string connectionString = _context.Database.GetDbConnection().ConnectionString;

                    var entityType = _context.Model.FindEntityType(typeof(PlantationExcelUpload));

                    var tableName = entityType.GetTableName();


                    var schema = entityType.GetSchema();




                    var count = await _context.PlantationExcelUploads.CountAsync();

                    TempData["SuccessMessage"] = "APO saved successfully!";
                    return RedirectToAction(nameof(AddAPO));
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving data: " + ex.Message;
                }
            }



            return View(model);
        }



        [HttpGet] // Optional default attribute
        public IActionResult AddSMC()
        {

            var model = new SmcWorksViewModel
            {
                // 1. Load Ranges (Text = Name, Value = ID)
                Ranges = _context.Ranges
                    .Where(r => r.IsActive == true)
                    .OrderBy(r => r.Range_name)
                    .Select(r => new SelectListItem
                    {
                        Text = r.Range_name,
                        Value = r.Range_id.ToString()
                    }).ToList(),

                // 2. Load Schemes (Text = Name, Value = ID)
                Schemes = _context.Schemes
                    .Where(s => s.isActive == true)
                    .OrderBy(s => s.SchemeName)
                    .Select(s => new SelectListItem
                    {
                        Text = s.SchemeName,
                        Value = s.Id.ToString()
                    }).ToList(),

                // 3. Static Year List (Text = Display, Value = Actual Value)
                Years = new List<SelectListItem> {
                new SelectListItem { Text = "2024-25", Value = "2024-25" },
                new SelectListItem { Text = "2025-26", Value = "2025-26" }
                },

                // 4. Initialize dependent lists as empty
                // These will be populated via AJAX based on RangeId/BlockId selection
                Blocks = new List<SelectListItem>(),
                Beats = new List<SelectListItem>(),
                SchemeComponents = new List<SelectListItem>()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddSMC(SmcWorksViewModel model)
        {

            if (ModelState.IsValid)
            {
                try
                {
                    // Create the entry using ONLY the fields that exist in your SMCEntry table model
                    var entry = new SMCEntry
                    {
                        SMCName = model.NameOfSmcWorks,
                        SiteName = model.SiteNameOfSmcWorks,
                        Range = model.SelectedRange.ToString(),
                        Block = model.SelectedBlock.ToString(),
                        Beat = model.SelectedBeat.ToString(),
                        Scheme = model.SelectedScheme.ToString(),
                        APOYear = model.SelectedYear.ToString(),
                        // DivisionId = 1, // Matches your default fallback value
                        isActive = true,
                        CreatedDate = DateTime.Now
                    };

                    // Latitude and Longitude inputs from the view form are simply ignored here 
                    // since they are not tracked in this particular database table entity context.

                    _context.SMCEntrys.Add(entry);
                    await _context.SaveChangesAsync();

                    string databaseName = _context.Database.GetDbConnection().Database;
                    string connectionString = _context.Database.GetDbConnection().ConnectionString;

                    var entityType = _context.Model.FindEntityType(typeof(SMCEntry));

                    var tableName = entityType.GetTableName();


                    var schema = entityType.GetSchema();




                    var count = await _context.SMCEntrys.CountAsync();

                    TempData["SuccessMessage"] = "SMC Data saved successfully!";
                    return RedirectToAction(nameof(AddSMC));
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error saving data: " + ex.Message;
                    return RedirectToAction(nameof(AddSMC));
                }


            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> GetSmcRecords()
        {
            try
            {
                var uploads = await _context.SMCEntrys
                    .Where(x => x.isActive == true)
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();

                var rangeMap = await _context.Ranges
                    .GroupBy(r => r.Range_id.ToString())
                    .ToDictionaryAsync(g => g.Key, g => g.First().Range_name ?? "");
                var blockMap = await _context.Blocks
                    .GroupBy(b => b.block_id.ToString())
                    .ToDictionaryAsync(g => g.Key, g => g.First().block_name ?? "");
                var beatMap = await _context.Beats
                    .GroupBy(b => b.beat_id.ToString())
                    .ToDictionaryAsync(g => g.Key, g => g.First().beat_name ?? "");
                var schemeMap = await _context.Schemes
                    .GroupBy(s => s.Id.ToString())
                    .ToDictionaryAsync(g => g.Key, g => g.First().SchemeName ?? "");

                var result = uploads.Select(u => new
                {
                    id = u.Id,
                    smcName = u.SMCName,
                    siteName = u.SiteName,
                    range = rangeMap.TryGetValue(u.Range ?? "", out var rn) ? rn : u.Range,
                    block = blockMap.TryGetValue(u.Block ?? "", out var bn) ? bn : u.Block,
                    beat = beatMap.TryGetValue(u.Beat ?? "", out var btn) ? btn : u.Beat,
                    year = u.APOYear,
                    scheme = schemeMap.TryGetValue(u.Scheme ?? "", out var sn) ? sn : u.Scheme,
                    status = "Active"   // restored so the JS filter-status dropdown works again
                });

                return Json(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message); // temporary — shows the real cause in Network tab response
            }
        }

        [HttpPost]
        public IActionResult EditSmc([FromBody] EditSmcRequest req)
        {
            var record = _context.SMCEntrys.FirstOrDefault(x => x.Id == req.Id);
            if (record == null) return NotFound();
            record.SMCName = req.SMCName;
            _context.SaveChanges();
            return Ok();
        }

        [HttpPost]
        public IActionResult DeleteSmc([FromBody] DeleteSmcRequest req)
        {
            var record = _context.SMCEntrys.FirstOrDefault(x => x.Id == req.Id);
            if (record == null) return NotFound();
            record.isActive = false;
            _context.SaveChanges();
            return Ok();
        }


        public async Task<IActionResult> Range()
        {

            var ranges = await _context.Ranges.Where(r => r.IsActive == true).ToListAsync();
            return View(ranges);
        }

        public async Task<IActionResult> Block(int id)
        {

            var blocks = await _context.Blocks.Where(b => b.range_id == id && b.IsActive == true).ToListAsync();
            ViewBag.ParentId = id;
            return View(blocks);
        }

        public async Task<IActionResult> Beat(int id)
        {

            var beats = await _context.Beats.Where(bt => bt.block_id == id && bt.IsActive == true).ToListAsync();
            ViewBag.ParentId = id;
            return View(beats);
        }

        [HttpPost]
        public IActionResult AddBeat(int bk_no1, string NewBeatName)
        {
            try
            {
                if (bk_no1 == 0) return Content("Error: Block ID (bk_no1) is missing.");
                else
                {
                    // Calculate the next BK_No specifically for blocks within THIS Range
                    //int nextBKNo = _context.Blocks.Where(b => b.Sr_No1 == sr_no1).Any()
                    //               ? _context.Blocks.Where(b => b.Sr_No1 == sr_no1).Max(r => r.BK_No) + 1
                    //               : 1;

                    //int nextBTNo = (_context.Beats.Max(bt => (int?)bt.beat_id) ?? 0) + 1;

                    //int nextBKNo = (_context.Blocks.Any()) ? _context.Blocks.Max(b => b.BK_No) + 1 : 1;

                    var newBeat = new ForestDeptNew.Models.Beat
                    {
                        block_id = bk_no1,        // THE FOREIGN KEY: Links block to the clicked Range
                        //BT_No = nextBTNo,     // The Block's own number
                        beat_name = NewBeatName,
                        IsActive = true
                    };

                    _context.Beats.Add(newBeat);
                    _context.SaveChanges();

                    // Redirect back to the Block view for this specific range
                    return RedirectToAction("BEAT", new { id = bk_no1 });
                }
            }
            catch (Exception ex)
            {
                return Content("Database Error: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        [HttpGet]
        public IActionResult EditBeat(long id)
        {
            var beat = _context.Beats.FirstOrDefault(r => r.beat_id == id);
            if (beat == null) return NotFound();

            return View(beat);
        }


        [HttpPost]
        public IActionResult UpdateBeat(long BT_No, string Name, int BK_No1)
        {
            try
            {
                var existingBeat = _context.Beats.FirstOrDefault(r => r.beat_id == BT_No);
                if (existingBeat != null)
                {
                    existingBeat.beat_name = Name; // Update the name
                    _context.SaveChanges();
                    return RedirectToAction("Beat", new { id = BK_No1 }); // Go back to the list
                }
                return Content("Beat not found.");
            }
            catch (Exception ex)
            {
                return Content("Update Error: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        [HttpPost]
        public IActionResult DeleteBeat(long id, int bk_no)
        {
            try
            {
                var beat = _context.Beats.FirstOrDefault(r => r.beat_id == id);
                if (beat != null)
                {
                    // Update the flag instead of calling _context.Blocks.Remove()
                    beat.IsActive = false;
                    _context.SaveChanges();
                    return RedirectToAction("Beat", new { id = bk_no }); // Refresh the list
                }
                return Content("Beat not found.");

            }
            catch (Exception ex)
            {
                return Content("Delete Error: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        //Login Page Authorisation(POST)
        [HttpPost]
        public IActionResult Login(ForestDept model)
        {
            // 1. Get Connection String from appsettings.json
            //string connString = "Server=10.228.13.90,59820;Database=ForestDept;User Id=sa;Password=sa;TrustServerCertificate=True;";

            bool isValidUser = false;

            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    // 2. Query to check if user exists with matching password
                    // We use Parameters (@user, @pass) to prevent SQL Injection attacks
                    string sql = "SELECT COUNT(*) FROM UsersNEW WHERE FullName" +
                        " = @user AND Password = @pass";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", model.Username);
                        cmd.Parameters.AddWithValue("@pass", model.Password);

                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        if (count > 0) isValidUser = true;
                    }
                }
                catch (Exception ex)
                {
                    // Log the error (ex.Message) if database connection fails
                    ModelState.AddModelError(string.Empty, "Database connection error.");
                    return Content("NULL VALUE");
                }
            }

            // 3. Logic Check based on Database result
            if (isValidUser)
            {
                HttpContext.Session.SetString("Username", model.Username);
                return RedirectToAction("Index1"); // ← Home page, not Dashboard
            }
            else
            {
                //ModelState.AddModelError(string.Empty, "Invalid Username or Password. Not a registered user.");
                ModelState.AddModelError(string.Empty, $"DEBUG: DB returned 0 for {model.Username}");
                return Content("NULL VALUE 2");
            }
        }



        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }




        [HttpGet]
        public IActionResult Signup()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Signup(SignupViewModel model)
        {
            if (ModelState.IsValid)
            {
                string connectionString = _configuration.GetConnectionString("DefaultConnection");

                // Check if username already exists
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string checkSql = "SELECT COUNT(*) FROM UsersNEW WHERE FullName = @name";
                    using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@name", model.FullName);
                        int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (exists > 0)
                        {
                            ModelState.AddModelError("FullName", "This username already exists.");
                            return View(model);
                        }
                    }

                    // Save only FullName and Password
                    string insertSql = "INSERT INTO UsersNEW (FullName, Password) VALUES (@name, @password)";
                    using (SqlCommand cmd = new SqlCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", model.FullName);
                        cmd.Parameters.AddWithValue("@password", model.Password);
                        cmd.ExecuteNonQuery();
                    }
                }

                //TempData["SuccessMessage"] = "Account created successfully! Please login.";
                return RedirectToAction("Index", new { msg = "success" }); // redirect to Login
            }

            return View(model);
        }
        // You need this method so the RedirectToAction has somewhere to go
        public IActionResult Dashboard()
        {
            return View();
        }

        public IActionResult Horizon()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }



        // 2. Handle the Register Post
        [HttpPost]
        public IActionResult Register(ForestDept model)
        {
            if (ModelState.IsValid)
            {
                string connectionString = _configuration.GetConnectionString("DefaultConnection");

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string sql = "INSERT INTO Users (FullName, Password) VALUES (@NAME, @password)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {

                        cmd.Parameters.AddWithValue("@name", model.Username);
                        cmd.Parameters.AddWithValue("@password", model.Password);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();

                    }
                }
                // Here you could save to a database, but for now, we pass it back to show success
                return Content("Success! New User registered.");
            }
            return View(model);
        }


        [HttpPost]
        public IActionResult AddBlock(int sr_no1, string NewBlockName) // Accept sr_no from the View
        {
            try
            {
                // Calculate the next BK_No specifically for blocks within THIS Range
                //int nextBKNo = _context.Blocks.Where(b => b.Sr_No1 == sr_no1).Any()
                //               ? _context.Blocks.Where(b => b.Sr_No1 == sr_no1).Max(r => r.BK_No) + 1
                //               : 1;

                //int nextBKNo = (_context.Blocks.Max(b => (int?)b.block_id) ?? 0) + 1;

                //int nextBKNo = (_context.Blocks.Any()) ? _context.Blocks.Max(b => b.BK_No) + 1 : 1;

                var newBlock = new ForestDeptNew.Models.Block
                {
                    range_id = sr_no1,        // THE FOREIGN KEY: Links block to the clicked Range
                    //BK_No = nextBKNo,     // The Block's own number
                    block_name = NewBlockName,
                    IsActive = true
                };

                _context.Blocks.Add(newBlock);
                _context.SaveChanges();

                // Redirect back to the Block view for this specific range
                return RedirectToAction("Block", new { id = sr_no1 });
            }
            catch (Exception ex)
            {
                return Content("Database Error: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }


        [HttpGet]
        public IActionResult EditBlock(int id) // id is BK_No
        {
            var block = _context.Blocks.FirstOrDefault(r => r.block_id == id);
            if (block == null) return NotFound();

            return View(block);
        }

        [HttpPost]
        public IActionResult UpdateBlock(int BK_No, string Name, int Sr_No1)
        {
            try
            {
                var existingBlock = _context.Blocks.FirstOrDefault(r => r.block_id == BK_No);
                if (existingBlock != null)
                {
                    existingBlock.block_name = Name; // Update the name
                    _context.SaveChanges();
                    return RedirectToAction("Block", new { id = Sr_No1 }); // Go back to the list
                }
                return Content("Block not found.");
            }
            catch (Exception ex)
            {
                return Content("Update Error: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        [HttpPost]
        public IActionResult DeleteBlock(int id, int sr_no)
        {
            try
            {
                var block = _context.Blocks.FirstOrDefault(r => r.block_id == id);
                if (block != null)
                {
                    // Update the flag instead of calling _context.Blocks.Remove()
                    block.IsActive = false;
                    _context.SaveChanges();
                    return RedirectToAction("Block", new { id = sr_no }); // Refresh the list
                }
                return Content("Block not found.");

            }
            catch (Exception ex)
            {
                return Content("Delete Error: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }




        [HttpPost]
        public IActionResult AddRange(string NewRangeName)
        {
            try
            {
                var newRange = new ForestDeptNew.Models.Range
                {
                    // Range_id: Leave this out if SQL handles Auto-Increment (Identity)
                    Range_name = NewRangeName,
                    division_id = 1, // Set a default or fetch from a dropdown
                    IsActive = true,
                    Created_on = DateTime.Now,
                    Modified_on = DateTime.Now
                };

                _context.Ranges.Add(newRange);
                _context.SaveChanges();

                return RedirectToAction("Range");

            }
            catch (Exception ex)
            {

                return Content("Database Error: " + (ex.InnerException?.Message ?? ex.Message));
            }

        }

        [HttpGet]
        public IActionResult EditRange(int id) // 'id' will be the Sr_No
        {
            var range = _context.Ranges.FirstOrDefault(r => r.Range_id == id);
            if (range == null)
            {
                return NotFound();
            }
            return View(range); // This looks for Views/ForestDept/EditRange.cshtml
        }

        //2. POST: Save the updated Name
        [HttpPost]
        public IActionResult UpdateRange(int Sr_No, string Name)
        {
            try

            {
                var existingRange = _context.Ranges.FirstOrDefault(r => r.Range_id == Sr_No);
                if (existingRange != null)
                {
                    existingRange.Range_name = Name; // Update the name
                    _context.SaveChanges();
                    return RedirectToAction("Range"); // Go back to the list
                }
                return Content("Range not found.");
            }
            catch (Exception ex)
            {
                return Content("Update Error: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        [HttpPost]
        public IActionResult DeleteRange(int id)
        {
            try
            {
                var range = _context.Ranges.FirstOrDefault(r => r.Range_id == id);
                if (range != null)
                {
                    // Update the flag instead of calling _context.Ranges.Remove()
                    range.IsActive = false;
                    _context.SaveChanges();
                    return RedirectToAction("Range"); // Refresh the list
                }
                return Content("Range not found.");
            }
            catch (Exception ex)
            {
                return Content("Delete Error: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        //    private List<PlantationPoint> GetPointsFromDatabase()
        //    {
        //        var points = new List<PlantationPoint>();

        //        string connectionString =
        //            @"Server=DESKTOP-1I8NC0A\SQLEXPRESS;
        //Database=vanmitra02June2026;
        //Trusted_Connection=True;
        //TrustServerCertificate=True";

        //        using (SqlConnection conn = new SqlConnection(connectionString))
        //        {
        //            conn.Open();

        //            string query = @"
        //            SELECT
        //                t.Id,
        //                v.Direction,
        //                CAST(v.Lat AS FLOAT) AS Latitude,
        //                CAST(v.Log AS FLOAT) AS Longitude
        //            FROM dbo.vanPlantationDetails t
        //            CROSS APPLY
        //            (
        //                VALUES
        //                ('North', NorthLog, NorthLat),
        //                ('South', SouthLog, SouthLat),
        //                ('East', EastLog, EastLat),
        //                ('West', WestLog, WestLat)
        //            ) v(Direction, Log, Lat)
        //            WHERE v.Log IS NOT NULL
        //            AND v.Lat IS NOT NULL";

        //            using (SqlCommand cmd = new SqlCommand(query, conn))
        //            using (SqlDataReader reader = cmd.ExecuteReader())
        //            {
        //                while (reader.Read())
        //                {



        //                    points.Add(new PlantationPoint
        //                    {
        //                        SiteId = Convert.ToInt32(reader["Id"]),
        //                        Direction = reader["Direction"].ToString(),
        //                        Latitude = Convert.ToDouble(reader["Latitude"]),
        //                        Longitude = Convert.ToDouble(reader["Longitude"])
        //                    });
        //                }
        //            }
        //        }

        //        return points;
        //    }





        //    private void SavePointsToCsv(List<PlantationPoint> points)
        //    {
        //        var csvLines = new List<string>();

        //        csvLines.Add("SiteId,Direction,Latitude,Longitude");

        //        foreach (var p in points)
        //        {
        //            csvLines.Add(
        //                $"{p.SiteId}," +
        //                $"{p.Direction}," +
        //                $"{p.Latitude}," +
        //                $"{p.Longitude}");
        //        }

        //        string csvPath = Path.Combine(
        //            Directory.GetCurrentDirectory(),
        //            "wwwroot",
        //            "data",
        //            "VanPlantationPoints.csv");

        //        System.IO.File.WriteAllLines(csvPath, csvLines);
        //    }




        [HttpGet("/api/map/points")]
        public IActionResult GetPoints()
        {
            try
            {
                // Step 1: Get data from SQL Server
                var points = GetPointsFromDatabase();

                // Step 2: Save data into CSV
                SavePointsToCsv(points);

                // Step 3: Return data as JSON
                return Ok(points);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        private void SavePointsToCsv(List<PlantationPoint> points)
        {
            var csvLines = new List<string>();

            csvLines.Add("SiteId,Direction,Latitude,Longitude,ImageName"); // Added ImageName column header

            foreach (var p in points)
            {
                csvLines.Add(
                    $"{p.SiteId}," +
                    $"{p.Direction}," +
                    $"{p.Latitude}," +
                    $"{p.Longitude}," +
                    $"{p.ImageName}"); // Added value string mapping
            }

            string csvPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "data",
                "VanPlantationPoints.csv");

            System.IO.File.WriteAllLines(csvPath, csvLines);
        }


        //private void SavePointsToCsv(List<PlantationPoint> points)
        //{
        //    var csvLines = new List<string>();

        //    csvLines.Add("SiteId,Direction,Latitude,Longitude,ImageName"); // Added ImageName column header

        //    foreach (var p in points)
        //    {
        //        csvLines.Add(
        //            $"{p.SiteId}," +
        //            $"{p.Direction}," +
        //            $"{p.Latitude}," +
        //            $"{p.Longitude}," +
        //            $"{p.ImageName}"); // Added value string mapping
        //    }

        //    string csvPath = Path.Combine(
        //        Directory.GetCurrentDirectory(),
        //        "wwwroot",
        //        "data",
        //        "VanPlantationPoints.csv");

        //    System.IO.File.WriteAllLines(csvPath, csvLines);
        //}

        private List<PlantationPoint> GetPointsFromDatabase()
        {
            var points = new List<PlantationPoint>();

            string connectionString =
                @"Server=DESKTOP-3EDLAOL\SQLEXPRESS;
                Database=vanmitra02June2026;
                Trusted_Connection=True;
                TrustServerCertificate=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Updated query to dynamically map each direction to its corresponding image column
                string query = @"
        SELECT
            t.Id,
            t.SiteName,          
            t.PlantationDate,    
            t.Landmark, 
            t.NoOfPlanationDone,
            v.Direction,
            CAST(v.Lat AS FLOAT) AS Latitude,
            CAST(v.Log AS FLOAT) AS Longitude,
            v.ImgName AS ImageName
        FROM dbo.vanPlantationDetails t
        CROSS APPLY
        (
            VALUES
            ('North', NorthLog, NorthLat, NorthUpload),
            ('South', SouthLog, SouthLat, SouthUpload),
            ('East', EastLog, EastLat, EastUplaod),
            ('West', WestLog, WestLat, WestUplaod)
        ) v(Direction, Log, Lat, ImgName)
        WHERE v.Log IS NOT NULL
        AND v.Lat IS NOT NULL";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string rawImagePath = reader["ImageName"] != DBNull.Value
                        ? reader["ImageName"].ToString()
                        : "";

                        string urlSafePath = !string.IsNullOrEmpty(rawImagePath)
                            ? rawImagePath.Replace('\\', '/')   // ✅ just convert slashes, keep full folder structure
                            : "";

                        points.Add(new PlantationPoint
                        {
                            SiteId = Convert.ToInt32(reader["Id"]),
                            Direction = reader["Direction"].ToString(),
                            Latitude = Convert.ToDouble(reader["Latitude"]),
                            Longitude = Convert.ToDouble(reader["Longitude"]),
                            ImageName = !string.IsNullOrEmpty(urlSafePath)
                            ? "https://vanmitra.haryanaforest.gov.in/" + urlSafePath
                            : "/images/default-placeholder.jpg",

                            SiteName = reader["SiteName"] != DBNull.Value ? reader["SiteName"].ToString() : "N/A",
                            PlantationDate = reader["PlantationDate"] != DBNull.Value ? Convert.ToDateTime(reader["PlantationDate"]).ToString("dd-MM-yyyy") : "N/A",
                            Landmark = reader["Landmark"] != DBNull.Value ? reader["Landmark"].ToString() : "N/A",
                            NoOfPlanationDone = reader["NoOfPlanationDone"] != DBNull.Value ? Convert.ToInt32(reader["NoOfPlanationDone"]) : 0
                        });
                    }
                }
            }

            return points;
        }


    }
}