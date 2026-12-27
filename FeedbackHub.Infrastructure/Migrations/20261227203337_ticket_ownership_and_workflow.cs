using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeedbackHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ticket_ownership_and_workflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CanViewAllTickets",
                table: "UserDetails",
                type: "bit",
                nullable: false,
                defaultValue: true);

            // Priority was a free-typed number with no agreed meaning. It is now Low 1, Medium 2, High 3, Critical 4,
            // so every existing ticket starts at Medium. The old numbers are not kept, and Down cannot bring them back.
            migrationBuilder.Sql("UPDATE Feedbacks SET Priority = 2 WHERE Priority <> 2");

            migrationBuilder.AddColumn<int>(
                name: "AssignedToId",
                table: "Feedbacks",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "DueDate",
                table: "Feedbacks",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsInternal",
                table: "FeedbackHistories",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Feedbacks_AssignedToId",
                table: "Feedbacks",
                column: "AssignedToId");

            migrationBuilder.AddForeignKey(
                name: "FK_Feedbacks_UserDetails_AssignedToId",
                table: "Feedbacks",
                column: "AssignedToId",
                principalTable: "UserDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Feedbacks_UserDetails_AssignedToId",
                table: "Feedbacks");

            migrationBuilder.DropIndex(
                name: "IX_Feedbacks_AssignedToId",
                table: "Feedbacks");

            migrationBuilder.DropColumn(
                name: "CanViewAllTickets",
                table: "UserDetails");

            migrationBuilder.DropColumn(
                name: "AssignedToId",
                table: "Feedbacks");

            migrationBuilder.DropColumn(
                name: "DueDate",
                table: "Feedbacks");

            migrationBuilder.DropColumn(
                name: "IsInternal",
                table: "FeedbackHistories");
        }
    }
}
