using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeedbackHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class client_updated_date : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ClientUpdatedDate",
                table: "Feedbacks",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.Sql(@"
                UPDATE f SET ClientUpdatedDate = CASE WHEN c.LastComment > f.ModifiedDate THEN c.LastComment ELSE f.ModifiedDate END
                FROM Feedbacks f
                OUTER APPLY (SELECT MAX(h.CreatedDate) AS LastComment FROM FeedbackHistories h WHERE h.FeedbackId = f.Id AND h.IsInternal = 0) c;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClientUpdatedDate",
                table: "Feedbacks");
        }
    }
}
