using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Althaf.Web.Infrastructures.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class AddOfferingModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "offering_category",
                columns: table => new
                {
                    offering_category_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    slug = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    offering_category_image_public_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    offering_category_image_url = table.Column<string>(type: "character varying(2056)", maxLength: 2056, nullable: false),
                    type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    requires_schedule = table.Column<bool>(type: "boolean", nullable: false),
                    display_order = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_offering_category", x => x.offering_category_id);
                });

            migrationBuilder.CreateTable(
                name: "offering_service",
                columns: table => new
                {
                    offering_service_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    slug = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    offering_service_image_public_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    offering_service_image_url = table.Column<string>(type: "character varying(2056)", maxLength: 2056, nullable: false),
                    offering_service_price_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    offering_service_price_currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    duration_in_minutes = table.Column<int>(type: "integer", nullable: true),
                    max_participant = table.Column<int>(type: "integer", nullable: true),
                    inclusions = table.Column<List<string>>(type: "text[]", nullable: false),
                    display_order = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    opened_count = table.Column<int>(type: "integer", nullable: false),
                    offering_category_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_offering_service", x => x.offering_service_id);
                    table.ForeignKey(
                        name: "FK_offering_service_offering_category_offering_category_id",
                        column: x => x.offering_category_id,
                        principalTable: "offering_category",
                        principalColumn: "offering_category_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_offering_category_name",
                table: "offering_category",
                column: "name",
                unique: true,
                filter: "\"is_deleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_offering_category_slug",
                table: "offering_category",
                column: "slug",
                unique: true,
                filter: "\"is_deleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_offering_service_offering_category_id",
                table: "offering_service",
                column: "offering_category_id",
                filter: "\"is_deleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_offering_service_slug",
                table: "offering_service",
                column: "slug",
                unique: true,
                filter: "\"is_deleted\" = false");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "offering_service");

            migrationBuilder.DropTable(
                name: "offering_category");
        }
    }
}
