using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeedbackHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class test : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TriggerState",
                table: "UserFeedbackEmailSubscriptions");

            migrationBuilder.CreateTable(
                name: "UserNotificationTriggerStates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubscriptionId = table.Column<int>(type: "int", nullable: false),
                    TriggerState = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserNotificationTriggerStates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserNotificationTriggerStates_UserFeedbackEmailSubscriptions_SubscriptionId",
                        column: x => x.SubscriptionId,
                        principalTable: "UserFeedbackEmailSubscriptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserNotificationTriggerStates_SubscriptionId",
                table: "UserNotificationTriggerStates",
                column: "SubscriptionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserNotificationTriggerStates");

            migrationBuilder.AddColumn<int>(
                name: "TriggerState",
                table: "UserFeedbackEmailSubscriptions",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
