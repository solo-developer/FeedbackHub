using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeedbackHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ticket_entered_by : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EnteredById",
                table: "Feedbacks",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Feedbacks_EnteredById",
                table: "Feedbacks",
                column: "EnteredById");

            migrationBuilder.AddForeignKey(
                name: "FK_Feedbacks_UserDetails_EnteredById",
                table: "Feedbacks",
                column: "EnteredById",
                principalTable: "UserDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Feedbacks_UserDetails_EnteredById",
                table: "Feedbacks");

            migrationBuilder.DropIndex(
                name: "IX_Feedbacks_EnteredById",
                table: "Feedbacks");

            migrationBuilder.DropColumn(
                name: "EnteredById",
                table: "Feedbacks");
        }
    }
}
