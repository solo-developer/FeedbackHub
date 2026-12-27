using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeedbackHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class fk_in_user_email_subscription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_UserFeedbackEmailSubscriptions_UserId",
                table: "UserFeedbackEmailSubscriptions",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserFeedbackEmailSubscriptions_UserDetails_UserId",
                table: "UserFeedbackEmailSubscriptions",
                column: "UserId",
                principalTable: "UserDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserFeedbackEmailSubscriptions_UserDetails_UserId",
                table: "UserFeedbackEmailSubscriptions");

            migrationBuilder.DropIndex(
                name: "IX_UserFeedbackEmailSubscriptions_UserId",
                table: "UserFeedbackEmailSubscriptions");
        }
    }
}
