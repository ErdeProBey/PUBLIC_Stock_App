using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PokeTradeTracker.Migrations
{
    /// <inheritdoc />
    public partial class UpdateModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Currency",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "StockQuantity",
                table: "Products");

            migrationBuilder.AlterColumn<string>(
                name: "SKU",
                table: "Products",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Products",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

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

            migrationBuilder.CreateTable(
                name: "ProductInkopen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                    WebsiteId = table.Column<int>(type: "INTEGER", nullable: true),
                    AddressId = table.Column<int>(type: "INTEGER", nullable: true),
                    EmailId = table.Column<int>(type: "INTEGER", nullable: true),
                    PaymentMethodId = table.Column<int>(type: "INTEGER", nullable: true),
                    Price = table.Column<decimal>(type: "TEXT", nullable: true),
                    Currency = table.Column<string>(type: "TEXT", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    Location = table.Column<string>(type: "TEXT", nullable: true),
                    Notes = table.Column<string>(type: "TEXT", nullable: true),
                    PurchaseDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductInkopen", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductInkopen_Addresses_AddressId",
                        column: x => x.AddressId,
                        principalTable: "Addresses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProductInkopen_Emails_EmailId",
                        column: x => x.EmailId,
                        principalTable: "Emails",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProductInkopen_PaymentMethods_PaymentMethodId",
                        column: x => x.PaymentMethodId,
                        principalTable: "PaymentMethods",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProductInkopen_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductInkopen_Websites_WebsiteId",
                        column: x => x.WebsiteId,
                        principalTable: "Websites",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ProductVerkopen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                    VerkoopPrijs = table.Column<decimal>(type: "TEXT", nullable: true),
                    Currency = table.Column<string>(type: "TEXT", nullable: false),
                    AantalVerkocht = table.Column<int>(type: "INTEGER", nullable: false),
                    VerkoopLocatie = table.Column<string>(type: "TEXT", nullable: true),
                    Notes = table.Column<string>(type: "TEXT", nullable: true),
                    VerkoopDatum = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductVerkopen", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductVerkopen_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_ProductInkopen_AddressId",
                table: "ProductInkopen",
                column: "AddressId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductInkopen_EmailId",
                table: "ProductInkopen",
                column: "EmailId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductInkopen_PaymentMethodId",
                table: "ProductInkopen",
                column: "PaymentMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductInkopen_ProductId",
                table: "ProductInkopen",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductInkopen_WebsiteId",
                table: "ProductInkopen",
                column: "WebsiteId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductVerkopen_ProductId",
                table: "ProductVerkopen",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Addresses_AddressId1",
                table: "Products",
                column: "AddressId1",
                principalTable: "Addresses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Emails_EmailId1",
                table: "Products",
                column: "EmailId1",
                principalTable: "Emails",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_PaymentMethods_PaymentMethodId1",
                table: "Products",
                column: "PaymentMethodId1",
                principalTable: "PaymentMethods",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Websites_WebsiteId1",
                table: "Products",
                column: "WebsiteId1",
                principalTable: "Websites",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Addresses_AddressId1",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Emails_EmailId1",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_PaymentMethods_PaymentMethodId1",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Websites_WebsiteId1",
                table: "Products");

            migrationBuilder.DropTable(
                name: "ProductInkopen");

            migrationBuilder.DropTable(
                name: "ProductVerkopen");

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

            migrationBuilder.AlterColumn<string>(
                name: "SKU",
                table: "Products",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Products",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AddColumn<string>(
                name: "Currency",
                table: "Products",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "Products",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "Products",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StockQuantity",
                table: "Products",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }
    }
}
