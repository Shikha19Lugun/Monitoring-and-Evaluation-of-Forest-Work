using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace ForestDeptNew.Models
{


    public class MapLocation
    {
        public int SiteID { get; set; }
        public string Direction { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }

    }

    public class ForestDept
    {

        public string Title { get; set; }

        // Add this line!
        public List<Package> Packages { get; set; } = new List<Package>();

        [Key]
        [BindNever]
        public int UserId { get; set; }

        // Change this or add this to match Index.cshtml
        [Required(ErrorMessage = "Username is required")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

    }



    public class Package
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public string ImageUrl { get; set; }
    }

    [Table("wbi_range")]
    public class Range
    {
        [Key] // 2. Add this attribute to your primary key
        //public int Sr_No { get; set; }

        //public string Name { get; set; }


        public long Range_id { get; set; }
        public long? division_id { get; set; }
        public string? Range_name { get; set; }
        public DateTime? Created_on { get; set; }
        public DateTime? Modified_on { get; set; }

        public bool? IsActive { get; set; }

    }

    [Table("wbi_block")]
    public class Block
    {
        [Key]

        public int block_id { get; set; }
        //[Column("range_id")]
        public long range_id { get; set; }


        public string? block_name { get; set; }
        public DateTime? Created_on { get; set; }
        public DateTime? Modified_on { get; set; }
        public bool? IsActive { get; set; }
    }

    [Table("wbi_beat")]
    public class Beat
    {
        [Key]
        public long beat_id { get; set; }
        //[Column("bk_no1")]
        public int block_id { get; set; }


        public string? beat_name { get; set; }

        public DateTime? Created_on { get; set; }
        public DateTime? Modified_on { get; set; }
        public bool? IsActive { get; set; }
    }

    public class SignupViewModel
    {
        [Required(ErrorMessage = "Full Name is required")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Please confirm your password")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }
    }

    public class ApoViewModel
    {
        [Display(Name = "Reach Name")]
        public string ReachName { get; set; }

        public long SelectedRange { get; set; }
        public List<SelectListItem> Ranges { get; set; } = new();

        public long SelectedBlock { get; set; }
        public List<SelectListItem> Blocks { get; set; } = new();

        public long SelectedBeat { get; set; }
        public List<SelectListItem> Beats { get; set; } = new();

        [Display(Name = "APO Year")]
        public string Year { get; set; }
        public List<SelectListItem> Years { get; set; } = new();

        public long SelectedScheme { get; set; }
        public List<SelectListItem> Schemes { get; set; } = new();

        [Display(Name = "Scheme Component")]
        public string SelectedSchemeComponent { get; set; }
        public List<SelectListItem> SchemeComponents { get; set; } = new();
    }

    public class SmcWorksViewModel
    {
        public string NameOfSmcWorks { get; set; }
        public string SiteNameOfSmcWorks { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public string SelectedRange { get; set; }
        public List<SelectListItem> Ranges { get; set; } = new();
        public string SelectedBlock { get; set; }
        public List<SelectListItem> Blocks { get; set; } = new();
        public string SelectedBeat { get; set; }
        public List<SelectListItem> Beats { get; set; } = new();
        public string SelectedYear { get; set; }
        public List<SelectListItem> Years { get; set; } = new();
        public string SelectedScheme { get; set; }
        public List<SelectListItem> Schemes { get; set; } = new();
        public string SelectedSchemeComponent { get; set; }
        public List<SelectListItem> SchemeComponents { get; set; } = new();

        public bool? isActive { get; set; }
    }

    [Table("tbl_Scheme")] // Maps the class to the specific table name in SQL
    public class Scheme
    {
        [Key] // Defines 'Id' as the Primary Key
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Auto-increment (Identity)
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string SchemeName { get; set; }

        [StringLength(50)]
        public string SchemeCode { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? ModifiedDate { get; set; }

        // Note: Using 'bool' to match your 'isActive' column
        public bool isActive { get; set; }
    }

    [Table("tbl_Scheme_Comp")]
    public class SchemeComponent
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string SchemeComponentName { get; set; }

        // Foreign Key to tbl_Scheme
        [Required]
        public int SchemeId { get; set; }

        [StringLength(50)]
        public string SchemeCode { get; set; }

        [StringLength(50)]
        public string SchemeCompCode { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? ModifiedDate { get; set; }

        public bool isActive { get; set; }

        // Navigation property (Optional, but helpful for EF joins)
        [ForeignKey("SchemeId")]
        public virtual Scheme Scheme { get; set; }
    }

    public class EditApoRequest
    {
        public int Id { get; set; }
        public string ReachName { get; set; }
    }
    public class DeleteApoRequest
    {
        public int Id { get; set; }
    }

    public class EditSmcRequest
    {
        public int Id { get; set; }
        public string SMCName { get; set; }
    }
    public class DeleteSmcRequest
    {
        public int Id { get; set; }
    }


    [Table("PlantationExcelUpload")] // Maps exactly to your SQL table name
    public class PlantationExcelUpload
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        public string Range { get; set; } // Stores Range ID

        [Required]
        public string Block { get; set; } // Stores Block ID

        [Required]
        public string Beat { get; set; }  // Stores Beat ID

        [Required]
        public string Scheme { get; set; } // Stores Scheme ID

        [StringLength(255)]
        public string ReachName { get; set; }

        //[StringLength(20)]
        public string APOYear { get; set; } // e.g., "2024-25"

        public int DivisionId { get; set; } = 1; // Defaulting to 1 if not provided

        // Optional: Add a timestamp for when the record was created
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool isActive { get; set; } = true;
    }






    [Table("SMCEntry")] // Maps exactly to your SQL table name
    public class SMCEntry
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        public string? Range { get; set; } // Stores Range ID

        [Required]
        public string? Block { get; set; } // Stores Block ID

        [Required]
        public string? Beat { get; set; }  // Stores Beat ID

        [Required]
        public string? Scheme { get; set; } // Stores Scheme ID

        [StringLength(255)]
        public string? SMCName { get; set; }

        public string? SiteName { get; set; }


        public string? APOYear { get; set; } // e.g., "2024-25"

        public int DivisionId { get; set; } = 1; // Defaulting to 1 if not provided
        public bool isActive { get; set; } = true;

        // Optional: Add a timestamp for when the record was created
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }


}





