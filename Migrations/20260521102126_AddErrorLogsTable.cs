using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ForestDeptNew.Migrations
{
    /// <inheritdoc />
    public partial class AddErrorLogsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.CreateTable(
                name: "PlantationExcelUpload",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Range = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Block = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Beat = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Scheme = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReachName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    APOYear = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlantationExcelUpload", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SMCEntry",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Range = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Block = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Beat = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Scheme = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SMCName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    APOYear = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    isActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SMCEntry", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tbl_Scheme",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SchemeName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SchemeCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Scheme", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "wbi_beat",
                columns: table => new
                {
                    beat_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    block_id = table.Column<int>(type: "int", nullable: false),
                    beat_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Modified_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_wbi_beat", x => x.beat_id);
                });

            migrationBuilder.CreateTable(
                name: "wbi_block",
                columns: table => new
                {
                    block_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    range_id = table.Column<long>(type: "bigint", nullable: false),
                    block_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Modified_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_wbi_block", x => x.block_id);
                });

            migrationBuilder.CreateTable(
                name: "wbi_range",
                schema: "dbo",
                columns: table => new
                {
                    Range_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    division_id = table.Column<long>(type: "bigint", nullable: true),
                    Range_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Modified_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_wbi_range", x => x.Range_id);
                });

            migrationBuilder.CreateTable(
                name: "tbl_Scheme_Comp",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SchemeComponentName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SchemeId = table.Column<int>(type: "int", nullable: false),
                    SchemeCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SchemeCompCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Scheme_Comp", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tbl_Scheme_Comp_tbl_Scheme_SchemeId",
                        column: x => x.SchemeId,
                        principalTable: "tbl_Scheme",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Scheme_Comp_SchemeId",
                table: "tbl_Scheme_Comp",
                column: "SchemeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlantationExcelUpload");

            migrationBuilder.DropTable(
                name: "SMCEntry");

            migrationBuilder.DropTable(
                name: "tbl_Scheme_Comp");

            migrationBuilder.DropTable(
                name: "wbi_beat");

            migrationBuilder.DropTable(
                name: "wbi_block");

            migrationBuilder.DropTable(
                name: "wbi_range",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "tbl_Scheme");
        }
    }
}
