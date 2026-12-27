using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeedbackHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class feedback_link : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FeedbackHistories_Feedbacks_FeedbackId1",
                table: "FeedbackHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_FeedbackHistories_UserDetails_UserId",
                table: "FeedbackHistories");

            migrationBuilder.DropIndex(
                name: "IX_FeedbackHistories_FeedbackId1",
                table: "FeedbackHistories");

            migrationBuilder.DropColumn(
                name: "FeedbackId1",
                table: "FeedbackHistories");

            migrationBuilder.AlterColumn<string>(
                name: "OldValue",
                table: "FeedbackChangedFields",
                type: "nvarchar(max)",
                maxLength: 2147483647,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldMaxLength: 2147483647);

            migrationBuilder.AddForeignKey(
                name: "FK_FeedbackHistories_UserDetails_UserId",
                table: "FeedbackHistories",
                column: "UserId",
                principalTable: "UserDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FeedbackHistories_UserDetails_UserId",
                table: "FeedbackHistories");

            migrationBuilder.AddColumn<int>(
                name: "FeedbackId1",
                table: "FeedbackHistories",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OldValue",
                table: "FeedbackChangedFields",
                type: "nvarchar(max)",
                maxLength: 2147483647,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldMaxLength: 2147483647,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FeedbackHistories_FeedbackId1",
                table: "FeedbackHistories",
                column: "FeedbackId1");

            migrationBuilder.AddForeignKey(
                name: "FK_FeedbackHistories_Feedbacks_FeedbackId1",
                table: "FeedbackHistories",
                column: "FeedbackId1",
                principalTable: "Feedbacks",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FeedbackHistories_UserDetails_UserId",
                table: "FeedbackHistories",
                column: "UserId",
                principalTable: "UserDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
