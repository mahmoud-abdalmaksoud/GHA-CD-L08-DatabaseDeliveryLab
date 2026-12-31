using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicketFlow.Api.Migrations
{
    /// <summary>
    /// Seeds Application Reference Data (CD Ch.12 pp. 339-341) using idempotent MERGE SQL.
    /// Required in BOTH Staging and Production.
    /// </summary>
    public partial class SeedReferenceCategories : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
MERGE INTO dbo.EventCategories AS target
USING (VALUES
    (N'CONCERT', N'Concerts & Live Music'),
    (N'SPORTS',  N'Sports & Tournaments'),
    (N'TECH',    N'Tech Conferences')
) AS source (Code, Name)
ON target.Code = source.Code
WHEN MATCHED THEN
    UPDATE SET Name = source.Name
WHEN NOT MATCHED THEN
    INSERT (Code, Name) VALUES (source.Code, source.Name);
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM dbo.EventCategories WHERE Code IN (N'CONCERT', N'SPORTS', N'TECH');");
        }
    }
}
