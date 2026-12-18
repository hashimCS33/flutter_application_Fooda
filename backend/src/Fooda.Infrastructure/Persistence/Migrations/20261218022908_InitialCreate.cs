using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Fooda.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:CollationDefinition:case_insensitive", "und-u-ks-level2,und-u-ks-level2,icu,False");

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Image = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SideOptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false, defaultValue: 0m),
                    Image = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SideOptions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Toppings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false, defaultValue: 0m),
                    Image = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Toppings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, collation: "case_insensitive"),
                    Phone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Image = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Address = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Visa = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    PasswordHash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CategoryId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    Image = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Rating = table.Column<decimal>(type: "numeric(2,1)", precision: 2, scale: 1, nullable: false, defaultValue: 0m),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Total = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false, defaultValue: 0m),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "pending"),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CartItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    ProductId = table.Column<int>(type: "integer", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    Spicy = table.Column<decimal>(type: "numeric(3,2)", precision: 3, scale: 2, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CartItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartItems_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Favorites",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    ProductId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favorites", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Favorites_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Favorites_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OrderId = table.Column<int>(type: "integer", nullable: false),
                    ProductId = table.Column<int>(type: "integer", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    Spicy = table.Column<decimal>(type: "numeric(3,2)", precision: 3, scale: 2, nullable: true),
                    Price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CartItemSideOptions",
                columns: table => new
                {
                    CartItemId = table.Column<int>(type: "integer", nullable: false),
                    SideOptionsId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItemSideOptions", x => new { x.CartItemId, x.SideOptionsId });
                    table.ForeignKey(
                        name: "FK_CartItemSideOptions_CartItems_CartItemId",
                        column: x => x.CartItemId,
                        principalTable: "CartItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartItemSideOptions_SideOptions_SideOptionsId",
                        column: x => x.SideOptionsId,
                        principalTable: "SideOptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CartItemToppings",
                columns: table => new
                {
                    CartItemId = table.Column<int>(type: "integer", nullable: false),
                    ToppingsId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItemToppings", x => new { x.CartItemId, x.ToppingsId });
                    table.ForeignKey(
                        name: "FK_CartItemToppings_CartItems_CartItemId",
                        column: x => x.CartItemId,
                        principalTable: "CartItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartItemToppings_Toppings_ToppingsId",
                        column: x => x.ToppingsId,
                        principalTable: "Toppings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItemSideOptions",
                columns: table => new
                {
                    OrderItemId = table.Column<int>(type: "integer", nullable: false),
                    SideOptionsId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItemSideOptions", x => new { x.OrderItemId, x.SideOptionsId });
                    table.ForeignKey(
                        name: "FK_OrderItemSideOptions_OrderItems_OrderItemId",
                        column: x => x.OrderItemId,
                        principalTable: "OrderItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItemSideOptions_SideOptions_SideOptionsId",
                        column: x => x.SideOptionsId,
                        principalTable: "SideOptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItemToppings",
                columns: table => new
                {
                    OrderItemId = table.Column<int>(type: "integer", nullable: false),
                    ToppingsId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItemToppings", x => new { x.OrderItemId, x.ToppingsId });
                    table.ForeignKey(
                        name: "FK_OrderItemToppings_OrderItems_OrderItemId",
                        column: x => x.OrderItemId,
                        principalTable: "OrderItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItemToppings_Toppings_ToppingsId",
                        column: x => x.ToppingsId,
                        principalTable: "Toppings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAtUtc", "Image", "Name", "UpdatedAtUtc" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc), null, "Burgers", new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc) },
                    { 2, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc), null, "Drinks", new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc) },
                    { 3, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc), null, "Sides", new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "SideOptions",
                columns: new[] { "Id", "CreatedAtUtc", "Image", "Name", "Price", "UpdatedAtUtc" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc), "side_options/Fries.png", "Fries", 1.49m, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc) },
                    { 2, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc), "side_options/Coleslaw.png", "Coleslaw", 1.49m, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc) },
                    { 3, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc), "side_options/Onion_Rings.png", "Onion Rings", 1.49m, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Toppings",
                columns: new[] { "Id", "CreatedAtUtc", "Image", "Name", "Price", "UpdatedAtUtc" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc), "toppings/Extra_Cheese.png", "Extra Cheese", 0.99m, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc) },
                    { 2, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc), "toppings/Bacon.png", "Bacon", 0.99m, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc) },
                    { 3, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc), "toppings/Jalapenos.png", "Jalapenos", 0.99m, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc) },
                    { 4, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc), "toppings/onion.png", "Onions", 0.99m, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc) },
                    { 5, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc), "toppings/pickles.png", "Pickles", 0.99m, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc) },
                    { 6, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc), "toppings/salad.png", "Salad", 0.99m, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "CreatedAtUtc", "Description", "Image", "Name", "Price", "Rating", "UpdatedAtUtc" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc), "Juicy beef patty with lettuce, tomato and our signature sauce.", "products/classic-burger.png", "Classic Burger", 5.99m, 4.5m, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc) },
                    { 2, 1, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc), "Classic burger topped with melted cheddar cheese.", "products/cheese-burger.png", "Cheese Burger", 6.99m, 4.7m, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc) },
                    { 3, 2, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc), "Chilled fizzy soft drink.", "products/soda.png", "Soda", 1.99m, 4.0m, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc) },
                    { 4, 3, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc), "Crispy golden fries.", "products/french-fries.png", "French Fries", 2.49m, 4.3m, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc) },
                    { 5, 1, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc), "Grilled pork loin with ham and barbecue sauce.", "products/Lomito_Pork_Loin_Ham_Barbecue_PNG.png", "Lomito Sandwich", 5.99m, 4.6m, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc) },
                    { 6, 2, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc), "Chilled Pepsi soda.", "products/PEPSI-removebg.png", "Pepsi", 1.49m, 4.2m, new DateTime(2026, 7, 28, 0, 34, 12, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_ProductId",
                table: "CartItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_UserId",
                table: "CartItems",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_CartItemSideOptions_SideOptionsId",
                table: "CartItemSideOptions",
                column: "SideOptionsId");

            migrationBuilder.CreateIndex(
                name: "IX_CartItemToppings_ToppingsId",
                table: "CartItemToppings",
                column: "ToppingsId");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_ProductId",
                table: "Favorites",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_UserId_ProductId",
                table: "Favorites",
                columns: new[] { "UserId", "ProductId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ProductId",
                table: "OrderItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItemSideOptions_SideOptionsId",
                table: "OrderItemSideOptions",
                column: "SideOptionsId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItemToppings_ToppingsId",
                table: "OrderItemToppings",
                column: "ToppingsId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CartItemSideOptions");

            migrationBuilder.DropTable(
                name: "CartItemToppings");

            migrationBuilder.DropTable(
                name: "Favorites");

            migrationBuilder.DropTable(
                name: "OrderItemSideOptions");

            migrationBuilder.DropTable(
                name: "OrderItemToppings");

            migrationBuilder.DropTable(
                name: "CartItems");

            migrationBuilder.DropTable(
                name: "SideOptions");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "Toppings");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
