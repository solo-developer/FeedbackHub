using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeedbackHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class application_fk_in_notification_subscription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_UserFeedbackEmailSubscriptions_ApplicationId",
                table: "UserFeedbackEmailSubscriptions",
                column: "ApplicationId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserFeedbackEmailSubscriptions_Applications_ApplicationId",
                table: "UserFeedbackEmailSubscriptions",
                column: "ApplicationId",
                principalTable: "Applications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserFeedbackEmailSubscriptions_Applications_ApplicationId",
                table: "UserFeedbackEmailSubscriptions");

            migrationBuilder.DropIndex(
                name: "IX_UserFeedbackEmailSubscriptions_ApplicationId",
                table: "UserFeedbackEmailSubscriptions");
        }
    }
}
