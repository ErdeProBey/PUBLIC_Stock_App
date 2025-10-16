using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PokeTradeTracker.Migrations
{
    /// <inheritdoc />
    public partial class UpdateModels2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Addresses_AddressId",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Addresses_AddressId1",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Emails_EmailId",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Emails_EmailId1",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_PaymentMethods_PaymentMethodId",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_PaymentMethods_PaymentMethodId1",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Websites_WebsiteId",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Websites_WebsiteId1",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_AddressId1",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_EmailId1",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_PaymentMethodId1",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_WebsiteId1",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "AddressId1",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "EmailId1",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PaymentMethodId1",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "WebsiteId1",
                table: "Products");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Addresses_AddressId",
                table: "Products",
                column: "AddressId",
                principalTable: "Addresses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Emails_EmailId",
                table: "Products",
                column: "EmailId",
                principalTable: "Emails",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_PaymentMethods_PaymentMethodId",
                table: "Products",
                column: "PaymentMethodId",
                principalTable: "PaymentMethods",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Websites_WebsiteId",
                table: "Products",
                column: "WebsiteId",
                principalTable: "Websites",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Addresses_AddressId",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Emails_EmailId",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_PaymentMethods_PaymentMethodId",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Websites_WebsiteId",
                table: "Products");

            migrationBuilder.AddColumn<int>(
                name: "AddressId1",
                table: "Products",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EmailId1",
                table: "Products",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PaymentMethodId1",
                table: "Products",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WebsiteId1",
                table: "Products",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_AddressId1",
                table: "Products",
                column: "AddressId1");

            migrationBuilder.CreateIndex(
                name: "IX_Products_EmailId1",
                table: "Products",
                column: "EmailId1");

            migrationBuilder.CreateIndex(
                name: "IX_Products_PaymentMethodId1",
                table: "Products",
                column: "PaymentMethodId1");

            migrationBuilder.CreateIndex(
                name: "IX_Products_WebsiteId1",
                table: "Products",
                column: "WebsiteId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Addresses_AddressId",
                table: "Products",
                column: "AddressId",
                principalTable: "Addresses",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Addresses_AddressId1",
                table: "Products",
                column: "AddressId1",
                principalTable: "Addresses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Emails_EmailId",
                table: "Products",
                column: "EmailId",
                principalTable: "Emails",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Emails_EmailId1",
                table: "Products",
                column: "EmailId1",
                principalTable: "Emails",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_PaymentMethods_PaymentMethodId",
                table: "Products",
                column: "PaymentMethodId",
                principalTable: "PaymentMethods",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_PaymentMethods_PaymentMethodId1",
                table: "Products",
                column: "PaymentMethodId1",
                principalTable: "PaymentMethods",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Websites_WebsiteId",
                table: "Products",
                column: "WebsiteId",
                principalTable: "Websites",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Websites_WebsiteId1",
                table: "Products",
                column: "WebsiteId1",
                principalTable: "Websites",
                principalColumn: "Id");
        }
    }
}
