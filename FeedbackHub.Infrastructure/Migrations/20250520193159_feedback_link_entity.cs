using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeedbackHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class feedback_link_entity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FeedbackLinks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SourceFeedbackId = table.Column<int>(type: "int", nullable: false),
                    TargetFeedbackId = table.Column<int>(type: "int", nullable: false),
                    LinkType = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeedbackLinks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeedbackLinks_Feedbacks_SourceFeedbackId",
                        column: x => x.SourceFeedbackId,
                        principalTable: "Feedbacks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FeedbackLinks_Feedbacks_TargetFeedbackId",
                        column: x => x.TargetFeedbackId,
                        principalTable: "Feedbacks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FeedbackLinks_UserDetails_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "UserDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FeedbackLinks_CreatedBy",
                table: "FeedbackLinks",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FeedbackLinks_SourceFeedbackId",
                table: "FeedbackLinks",
                column: "SourceFeedbackId");

            migrationBuilder.CreateIndex(
                name: "IX_FeedbackLinks_TargetFeedbackId",
                table: "FeedbackLinks",
                column: "TargetFeedbackId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FeedbackLinks");
        }
    }
}
