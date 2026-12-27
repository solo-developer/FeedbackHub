using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeedbackHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class user_feedback_subscriptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserFeedbackEmailSubscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ApplicationId = table.Column<int>(type: "int", nullable: false),
                    FeedbackTypeId = table.Column<int>(type: "int", nullable: false),
                    NotifyOnCommentMade = table.Column<bool>(type: "bit", nullable: false),
                    NotifyOnStatusChange = table.Column<bool>(type: "bit", nullable: false),
                    NotifyOnFeedbackTypeChange = table.Column<bool>(type: "bit", nullable: false),
                    TriggerState = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserFeedbackEmailSubscriptions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserSubscribedFeedbackTypeNotifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FeedbackSubscriptionId = table.Column<int>(type: "int", nullable: false),
                    FeedbackTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSubscribedFeedbackTypeNotifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserSubscribedFeedbackTypeNotifications_FeedbackTypes_FeedbackTypeId",
                        column: x => x.FeedbackTypeId,
                        principalTable: "FeedbackTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserSubscribedFeedbackTypeNotifications_UserFeedbackEmailSubscriptions_FeedbackSubscriptionId",
                        column: x => x.FeedbackSubscriptionId,
                        principalTable: "UserFeedbackEmailSubscriptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserSubscribedFeedbackTypeNotifications_FeedbackSubscriptionId_FeedbackTypeId",
                table: "UserSubscribedFeedbackTypeNotifications",
                columns: new[] { "FeedbackSubscriptionId", "FeedbackTypeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserSubscribedFeedbackTypeNotifications_FeedbackTypeId",
                table: "UserSubscribedFeedbackTypeNotifications",
                column: "FeedbackTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserSubscribedFeedbackTypeNotifications");

            migrationBuilder.DropTable(
                name: "UserFeedbackEmailSubscriptions");
        }
    }
}
