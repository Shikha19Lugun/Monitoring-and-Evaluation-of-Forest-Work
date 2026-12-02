using Microsoft.EntityFrameworkCore;

namespace ForestDeptNew.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }



        public DbSet<MapLocation> MapLocations { get; set; }

        public DbSet<ErrorLog> ErrorLogs { get; set; }
        public DbSet<Range> Ranges { get; set; }
        public DbSet<Block> Blocks { get; set; }
        public DbSet<Beat> Beats { get; set; }

        public DbSet<Scheme> Schemes { get; set; }
        public DbSet<SchemeComponent> SchemeComponents { get; set; }
        // Inside your ApplicationDbContext class
        public DbSet<PlantationExcelUpload> PlantationExcelUploads { get; set; }

        public DbSet<LatLong_QGIS_Ready> LatLong_QGIS_Ready { get; set; }

        //public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<SMCEntry> SMCEntrys { get; set; }

        //Add this method to use the Fluent
        //


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<LatLong_QGIS_Ready>().HasNoKey();
            modelBuilder.Entity<MapLocation>().HasNoKey();

            // This forces the 'Range' class to map to the 'wbi_range' table
            modelBuilder.Entity<ForestDeptNew.Models.Range>().ToTable("wbi_range", schema: "dbo");
            modelBuilder.Entity<ForestDeptNew.Models.Block>().ToTable("wbi_block");
            modelBuilder.Entity<ForestDeptNew.Models.Beat>().ToTable("wbi_beat");

            modelBuilder.Entity<ForestDeptNew.Models.Scheme>().ToTable("tbl_Scheme");

            modelBuilder.Entity<ForestDeptNew.Models.PlantationExcelUpload>().ToTable("PlantationExcelUpload");

            modelBuilder.Entity<ForestDeptNew.Models.SMCEntry>().ToTable("SMCEntry");

        }
    }
}

