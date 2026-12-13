using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WordDiary.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Words",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ForeignWord = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Translation = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Example = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    IsLearned = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Words", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Words");
        }
    }
}
