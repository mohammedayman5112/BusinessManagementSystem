using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApiDotnet.Migrations
{
    /// <inheritdoc />
    public partial class updateProp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "managerNamee",
                table: "Departments",
                newName: "ManagerName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ManagerName",
                table: "Departments",
                newName: "managerNamee");
        }
    }
}
