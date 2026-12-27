using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeedbackHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class admin_user_client_access_n_client_app_sub : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AdminUserApplicationAccesses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdminUserId = table.Column<int>(type: "int", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    ApplicationId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdminUserApplicationAccesses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdminUserApplicationAccesses_Applications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "Applications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AdminUserApplicationAccesses_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AdminUserApplicationAccesses_UserDetails_AdminUserId",
                        column: x => x.AdminUserId,
                        principalTable: "UserDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ClientApplicationSubscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    ApplicationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientApplicationSubscriptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClientApplicationSubscriptions_Applications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "Applications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClientApplicationSubscriptions_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdminUserApplicationAccesses_AdminUserId",
                table: "AdminUserApplicationAccesses",
                column: "AdminUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AdminUserApplicationAccesses_ApplicationId",
                table: "AdminUserApplicationAccesses",
                column: "ApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_AdminUserApplicationAccesses_ClientId",
                table: "AdminUserApplicationAccesses",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientApplicationSubscriptions_ApplicationId",
                table: "ClientApplicationSubscriptions",
                column: "ApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientApplicationSubscriptions_ClientId",
                table: "ClientApplicationSubscriptions",
                column: "ClientId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdminUserApplicationAccesses");

            migrationBuilder.DropTable(
                name: "ClientApplicationSubscriptions");
        }
    }
}
