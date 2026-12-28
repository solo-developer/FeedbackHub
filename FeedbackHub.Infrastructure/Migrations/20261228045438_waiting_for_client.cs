using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeedbackHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class waiting_for_client : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "WaitingSince",
                table: "Feedbacks",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Reason",
                table: "FeedbackRevisions",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            // People who chose which statuses to be emailed about could not choose this one yet, and would miss the team's questions.
            migrationBuilder.Sql(@"
                INSERT INTO UserNotificationTriggerStates (SubscriptionId, TriggerState)
                SELECT s.Id, 7 FROM UserFeedbackEmailSubscriptions s
                WHERE s.NotifyOnStatusChange = 1
                    AND EXISTS (SELECT 1 FROM UserNotificationTriggerStates t WHERE t.SubscriptionId = s.Id)
                    AND NOT EXISTS (SELECT 1 FROM UserNotificationTriggerStates t WHERE t.SubscriptionId = s.Id AND t.TriggerState = 7);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM UserNotificationTriggerStates WHERE TriggerState = 7;");

            migrationBuilder.DropColumn(
                name: "WaitingSince",
                table: "Feedbacks");

            migrationBuilder.DropColumn(
                name: "Reason",
                table: "FeedbackRevisions");
        }
    }
}
