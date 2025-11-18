using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZoomDanismanlik.Migrations
{
    /// <inheritdoc />
    public partial class sldier : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Sliders",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Sliders");
        }
    }
}
