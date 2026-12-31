using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicketFlow.Api.Migrations
{
    /// <summary>
    /// Creates dbo.Venues and seeds Application Reference Data using idempotent MERGE SQL.
    /// Required in BOTH Staging and Production.
    /// </summary>
    public partial class AddVenuesAndSeedReferenceData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Venues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Venues", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Venues_Code",
                table: "Venues",
                column: "Code",
                unique: true);

            migrationBuilder.Sql(@"
MERGE INTO dbo.Venues AS target
USING (VALUES
    (N'MAIN_ARENA', N'Main Arena', N'Cairo'),
    (N'CITY_HALL',  N'City Hall',  N'Alexandria')
) AS source (Code, Name, City)
ON target.Code = source.Code
WHEN MATCHED THEN
    UPDATE SET Name = source.Name, City = source.City
WHEN NOT MATCHED THEN
    INSERT (Code, Name, City) VALUES (source.Code, source.Name, source.City);
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Venues");
        }
    }
}
