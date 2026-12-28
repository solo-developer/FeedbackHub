using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeedbackHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class user_sessions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserSessions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppUserId = table.Column<int>(type: "int", nullable: false),
                    TokenHash = table.Column<string>(type: "nvarchar(44)", maxLength: 44, nullable: false, collation: "Latin1_General_BIN2"),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserSessions_AspNetUsers_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserSessions_AppUserId",
                table: "UserSessions",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserSessions_TokenHash",
                table: "UserSessions",
                column: "TokenHash",
                unique: true);

            // Keeps people logged in. The token was stored as "hash|seconds since 1970".
            migrationBuilder.Sql(@"
                INSERT INTO UserSessions (AppUserId, TokenHash, ExpiresAt)
                SELECT UserId, LEFT([Value], 44), DATEADD(second, TRY_CAST(SUBSTRING([Value], 46, 10) AS int), '1970-01-01')
                FROM AspNetUserTokens
                WHERE LoginProvider = 'JWT' AND [Name] = 'RefreshToken' AND SUBSTRING([Value], 45, 1) = '|' AND TRY_CAST(SUBSTRING([Value], 46, 10) AS int) IS NOT NULL;
                DELETE FROM AspNetUserTokens WHERE LoginProvider = 'JWT' AND [Name] = 'RefreshToken';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserSessions");
        }
    }
}
