using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeedbackHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class email_encryption_in_use : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Until now STARTTLS was used whatever was chosen, so that is what works for the server that is set up.
            // SSL on port 465 never worked, but does from now on.
            migrationBuilder.Sql(@"
                UPDATE Settings SET [Value] = 'TLS'
                WHERE [Group] = 'EmailSettings' AND [Key] = 'EmailEncryptionMethod'
                    AND NOT ([Value] = 'SSL' AND EXISTS (SELECT 1 FROM Settings p WHERE p.[Group] = 'EmailSettings' AND p.[Key] = 'EmailPort' AND p.[Value] = '465'))");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
