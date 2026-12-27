using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeedbackHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class feedback_revision_user_fk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_FeedbackRevisions_ChangedBy",
                table: "FeedbackRevisions",
                column: "ChangedBy");

            migrationBuilder.AddForeignKey(
                name: "FK_FeedbackRevisions_UserDetails_ChangedBy",
                table: "FeedbackRevisions",
                column: "ChangedBy",
                principalTable: "UserDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FeedbackRevisions_UserDetails_ChangedBy",
                table: "FeedbackRevisions");

            migrationBuilder.DropIndex(
                name: "IX_FeedbackRevisions_ChangedBy",
                table: "FeedbackRevisions");
        }
    }
}
