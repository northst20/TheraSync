using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TheraSync.Migrations
{
    /// <inheritdoc />
    public partial class AddUniquePatientIdentify : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Patients_FirstName_LastName_DateOfBirth",
                table: "Patients",
                columns: new[] { "FirstName", "LastName", "DateOfBirth" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Patients_FirstName_LastName_DateOfBirth",
                table: "Patients");
        }
    }
}
