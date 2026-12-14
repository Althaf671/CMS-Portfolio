using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Althaf.Web.Infrastructures.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class RenamePortfolioItemToPortfolioProject : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "portfolio_item");

            migrationBuilder.AddColumn<string>(
                name: "BadgeText",
                table: "portfolio_category",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                table: "portfolio_category",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "IconName",
                table: "portfolio_category",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsFeatured",
                table: "portfolio_category",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "MetaDescription",
                table: "portfolio_category",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MetaTitle",
                table: "portfolio_category",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RelatedOfferingCategoryId",
                table: "portfolio_category",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShortCode",
                table: "portfolio_category",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TagLine",
                table: "portfolio_category",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "offering_category",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AddColumn<string>(
                name: "badge_text",
                table: "offering_category",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "cta_label",
                table: "offering_category",
                type: "character varying(60)",
                maxLength: 60,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "cta_url",
                table: "offering_category",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "delivery_estimate",
                table: "offering_category",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "icon_name",
                table: "offering_category",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "is_featured",
                table: "offering_category",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "meta_description",
                table: "offering_category",
                type: "character varying(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "meta_title",
                table: "offering_category",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "short_code",
                table: "offering_category",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "starting_price",
                table: "offering_category",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tagline",
                table: "offering_category",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "target_audience",
                table: "offering_category",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "portfolio_project",
                columns: table => new
                {
                    portfolio_project_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    title = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    slug = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    portfolio_project_image_public_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    portfolio_project_image_url = table.Column<string>(type: "character varying(2056)", maxLength: 2056, nullable: false),
                    is_published = table.Column<bool>(type: "boolean", nullable: false),
                    display_order = table.Column<int>(type: "integer", nullable: false),
                    view_count = table.Column<int>(type: "integer", nullable: false),
                    gallery_category_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_portfolio_project", x => x.portfolio_project_id);
                    table.ForeignKey(
                        name: "FK_portfolio_project_portfolio_category_gallery_category_id",
                        column: x => x.gallery_category_id,
                        principalTable: "portfolio_category",
                        principalColumn: "gallery_category_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_portfolio_project_gallery_category_id",
                table: "portfolio_project",
                column: "gallery_category_id",
                filter: "\"is_deleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_portfolio_project_slug",
                table: "portfolio_project",
                column: "slug",
                unique: true,
                filter: "\"is_deleted\" = false");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "portfolio_project");

            migrationBuilder.DropColumn(
                name: "BadgeText",
                table: "portfolio_category");

            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                table: "portfolio_category");

            migrationBuilder.DropColumn(
                name: "IconName",
                table: "portfolio_category");

            migrationBuilder.DropColumn(
                name: "IsFeatured",
                table: "portfolio_category");

            migrationBuilder.DropColumn(
                name: "MetaDescription",
                table: "portfolio_category");

            migrationBuilder.DropColumn(
                name: "MetaTitle",
                table: "portfolio_category");

            migrationBuilder.DropColumn(
                name: "RelatedOfferingCategoryId",
                table: "portfolio_category");

            migrationBuilder.DropColumn(
                name: "ShortCode",
                table: "portfolio_category");

            migrationBuilder.DropColumn(
                name: "TagLine",
                table: "portfolio_category");

            migrationBuilder.DropColumn(
                name: "badge_text",
                table: "offering_category");

            migrationBuilder.DropColumn(
                name: "cta_label",
                table: "offering_category");

            migrationBuilder.DropColumn(
                name: "cta_url",
                table: "offering_category");

            migrationBuilder.DropColumn(
                name: "delivery_estimate",
                table: "offering_category");

            migrationBuilder.DropColumn(
                name: "icon_name",
                table: "offering_category");

            migrationBuilder.DropColumn(
                name: "is_featured",
                table: "offering_category");

            migrationBuilder.DropColumn(
                name: "meta_description",
                table: "offering_category");

            migrationBuilder.DropColumn(
                name: "meta_title",
                table: "offering_category");

            migrationBuilder.DropColumn(
                name: "short_code",
                table: "offering_category");

            migrationBuilder.DropColumn(
                name: "starting_price",
                table: "offering_category");

            migrationBuilder.DropColumn(
                name: "tagline",
                table: "offering_category");

            migrationBuilder.DropColumn(
                name: "target_audience",
                table: "offering_category");

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "offering_category",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(2000)",
                oldMaxLength: 2000);

            migrationBuilder.CreateTable(
                name: "portfolio_item",
                columns: table => new
                {
                    portfolio_item_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    display_order = table.Column<int>(type: "integer", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    is_published = table.Column<bool>(type: "boolean", nullable: false),
                    gallery_category_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    slug = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                    title = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    view_count = table.Column<int>(type: "integer", nullable: false),
                    portfolio_item_image_public_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    portfolio_item_image_url = table.Column<string>(type: "character varying(2056)", maxLength: 2056, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_portfolio_item", x => x.portfolio_item_id);
                    table.ForeignKey(
                        name: "FK_portfolio_item_portfolio_category_gallery_category_id",
                        column: x => x.gallery_category_id,
                        principalTable: "portfolio_category",
                        principalColumn: "gallery_category_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_portfolio_item_gallery_category_id",
                table: "portfolio_item",
                column: "gallery_category_id",
                filter: "\"is_deleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_portfolio_item_slug",
                table: "portfolio_item",
                column: "slug",
                unique: true,
                filter: "\"is_deleted\" = false");
        }
    }
}
