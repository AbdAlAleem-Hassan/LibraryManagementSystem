using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Library.DAL.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePublicationYearColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Book_PublicationYear",
                table: "Books");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Book_PublicationYear",
                table: "Books",
                sql: "[PublicationYear] >= 1950");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Book_PublicationYear",
                table: "Books");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Book_PublicationYear",
                table: "Books",
                sql: "[PublicationYear] >= 1950 AND [PublicationYear] <= cast(strftime('%Y', 'now') as integer)");
        }
    }
}
