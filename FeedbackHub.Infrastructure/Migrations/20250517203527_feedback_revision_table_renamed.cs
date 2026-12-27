using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeedbackHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class feedback_revision_table_renamed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FeedbackChangedField_FeedbackRevision_FeedbackRevisionId",
                table: "FeedbackChangedField");

            migrationBuilder.DropForeignKey(
                name: "FK_FeedbackRevision_Feedbacks_FeedbackId",
                table: "FeedbackRevision");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FeedbackRevision",
                table: "FeedbackRevision");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FeedbackChangedField",
                table: "FeedbackChangedField");

            migrationBuilder.RenameTable(
                name: "FeedbackRevision",
                newName: "FeedbackRevisions");

            migrationBuilder.RenameTable(
                name: "FeedbackChangedField",
                newName: "FeedbackChangedFields");

            migrationBuilder.RenameIndex(
                name: "IX_FeedbackRevision_FeedbackId",
                table: "FeedbackRevisions",
                newName: "IX_FeedbackRevisions_FeedbackId");

            migrationBuilder.RenameIndex(
                name: "IX_FeedbackChangedField_FeedbackRevisionId",
                table: "FeedbackChangedFields",
                newName: "IX_FeedbackChangedFields_FeedbackRevisionId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FeedbackRevisions",
                table: "FeedbackRevisions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FeedbackChangedFields",
                table: "FeedbackChangedFields",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FeedbackChangedFields_FeedbackRevisions_FeedbackRevisionId",
                table: "FeedbackChangedFields",
                column: "FeedbackRevisionId",
                principalTable: "FeedbackRevisions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FeedbackRevisions_Feedbacks_FeedbackId",
                table: "FeedbackRevisions",
                column: "FeedbackId",
                principalTable: "Feedbacks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FeedbackChangedFields_FeedbackRevisions_FeedbackRevisionId",
                table: "FeedbackChangedFields");

            migrationBuilder.DropForeignKey(
                name: "FK_FeedbackRevisions_Feedbacks_FeedbackId",
                table: "FeedbackRevisions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FeedbackRevisions",
                table: "FeedbackRevisions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FeedbackChangedFields",
                table: "FeedbackChangedFields");

            migrationBuilder.RenameTable(
                name: "FeedbackRevisions",
                newName: "FeedbackRevision");

            migrationBuilder.RenameTable(
                name: "FeedbackChangedFields",
                newName: "FeedbackChangedField");

            migrationBuilder.RenameIndex(
                name: "IX_FeedbackRevisions_FeedbackId",
                table: "FeedbackRevision",
                newName: "IX_FeedbackRevision_FeedbackId");

            migrationBuilder.RenameIndex(
                name: "IX_FeedbackChangedFields_FeedbackRevisionId",
                table: "FeedbackChangedField",
                newName: "IX_FeedbackChangedField_FeedbackRevisionId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FeedbackRevision",
                table: "FeedbackRevision",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FeedbackChangedField",
                table: "FeedbackChangedField",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FeedbackChangedField_FeedbackRevision_FeedbackRevisionId",
                table: "FeedbackChangedField",
                column: "FeedbackRevisionId",
                principalTable: "FeedbackRevision",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FeedbackRevision_Feedbacks_FeedbackId",
                table: "FeedbackRevision",
                column: "FeedbackId",
                principalTable: "Feedbacks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
