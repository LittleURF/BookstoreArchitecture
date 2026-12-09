using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookstoreArchitecture.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPriceNotForbiddenConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE \"Books\" SET \"Price\" = 66 WHERE \"Price\" = 67;");

            migrationBuilder.AddCheckConstraint(
                name: "ck_price_not_forbidden",
                table: "Books",
                sql: "\"Price\" != 67");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_price_not_forbidden",
                table: "Books");
        }
    }
}
