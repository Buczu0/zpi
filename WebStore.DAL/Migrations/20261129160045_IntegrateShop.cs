using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebStore.DAL.Migrations
{
    /// <inheritdoc />
    public partial class IntegrateShop : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders");

            migrationBuilder.AddColumn<Guid>(
                name: "CheckoutKey",
                table: "Orders",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Delivery_ApartmentNumber",
                table: "Orders",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Delivery_BuildingNumber",
                table: "Orders",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Delivery_City",
                table: "Orders",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Delivery_DeliveryMethod",
                table: "Orders",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Delivery_PaymentMethod",
                table: "Orders",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Delivery_PostalCode",
                table: "Orders",
                type: "nvarchar(6)",
                maxLength: 6,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Delivery_Street",
                table: "Orders",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Orders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductName",
                table: "OrderProducts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId_CheckoutKey",
                table: "Orders",
                columns: new[] { "CustomerId", "CheckoutKey" },
                unique: true,
                filter: "[CheckoutKey] IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Orders_CheckoutStatus",
                table: "Orders",
                sql: "[CheckoutKey] IS NULL OR [Status] IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Orders_Status",
                table: "Orders",
                sql: "[Status] IS NULL OR [Status] BETWEEN 1 AND 4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Orders_CustomerId_CheckoutKey",
                table: "Orders");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Orders_CheckoutStatus",
                table: "Orders");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Orders_Status",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "CheckoutKey",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Delivery_ApartmentNumber",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Delivery_BuildingNumber",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Delivery_City",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Delivery_DeliveryMethod",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Delivery_PaymentMethod",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Delivery_PostalCode",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Delivery_Street",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "ProductName",
                table: "OrderProducts");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");
        }
    }
}
