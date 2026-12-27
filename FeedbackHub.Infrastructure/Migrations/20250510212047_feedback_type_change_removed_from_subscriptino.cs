using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeedbackHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class feedback_type_change_removed_from_subscriptino : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NotifyOnFeedbackTypeChange",
                table: "UserFeedbackEmailSubscriptions");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "NotifyOnFeedbackTypeChange",
                table: "UserFeedbackEmailSubscriptions",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
